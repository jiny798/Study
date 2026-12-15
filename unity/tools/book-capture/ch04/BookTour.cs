// 블로그 4편용 Unity 에디터 자동 조작 + 캡처 요청 스크립트
//
// 3편 버전(키 입력, Run In Background 임시 켜기)에 더한 것
//   - Inspector를 Debug 모드로 바꿔 Quaternion 값을 찍어요.
//   - Package Manager 창을 Scene 창 옆에 붙여서 찍어요.
//   - (다시 찍기) 키 입력을 진짜 키보드 대신, 감시 스크립트가 Game 창(HWND)에
//     WM_KEYDOWN/UP 메시지를 직접 보내게 해요(.post). Unity를 앞으로 꺼내지 않아서
//     사용자가 다른 창을 써도 방해하지 않아요. (에디터 안에서 이벤트를 넣는 방법은
//     Input.GetKey에 안 잡혔어요: probe 기록 참고)
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;
using PMWindow = UnityEditor.PackageManager.UI.Window;
using Object = UnityEngine.Object;

[InitializeOnLoad]
public static class BookTour
{
    const string Dir = @"F:\study\captures\ch04";
    const string Src = @"F:\study\captures\ch04\src";
    const string StepKey = "BookTour4.Step";
    const string WaitKey = "BookTour4.WaitUntil";
    const string PendingKey = "BookTour4.Pending";
    const string AfterKey = "BookTour4.After";

    const string ScenePath = "Assets/Scenes/SampleScene.unity";
    const string PlayerPath = "Assets/Scripts/PlayerController.cs";
    const string MoveLog = "Assets/Scripts/Practice/MoveLogger.cs";
    const string TurnLog = "Assets/Scripts/Practice/TurnLogger.cs";
    const string RotPrac = "Assets/Scripts/Practice/RotationPractice.cs";
    const string DelPrac = "Assets/Scripts/Practice/DelegatePractice.cs";
    const string Compare = "Assets/Scripts/Practice/InputCompare.cs";
    const string TurnIn = "Assets/Scripts/Practice/TurnInPlace.cs";

    static BookTour()
    {
        if (SessionState.GetInt(StepKey, 0) > 0)
        {
            EditorApplication.update += Tick;
            return;
        }
        string start = Path.Combine(Dir, "tour.start");
        if (File.Exists(start))
        {
            File.Delete(start);
            StartAt(1, "auto begin");
        }
    }

    static void StartAt(int step, string message)
    {
        Directory.CreateDirectory(Dir);
        Log(message);
        SessionState.SetInt(StepKey, step);
        Wait(10);
        EditorApplication.update -= Tick;
        EditorApplication.update += Tick;
    }

    static double Now => EditorApplication.timeSinceStartup;
    static void Wait(double s) => SessionState.SetFloat(WaitKey, (float)(Now + s));
    static void Next(int step, double wait = 0) { SessionState.SetInt(StepKey, step); Wait(wait); }
    static void Log(string msg) =>
        File.AppendAllText(Path.Combine(Dir, "tour.log"), $"{DateTime.Now:HH:mm:ss.fff} {msg}\n");

    static void Tick()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;

        string pending = SessionState.GetString(PendingKey, "");
        if (pending != "")
        {
            string path = Path.Combine(Dir, pending);
            if (!File.Exists(path)) return;
            string info = File.ReadAllText(path).Trim();
            var pl = GameObject.Find("Player");
            Log($"{pending}: {info}" + (pending.EndsWith(".postdone")
                ? $" -> player pos={pl?.transform.position} y={pl?.transform.eulerAngles.y}" : ""));
            File.Delete(path);
            SessionState.SetString(PendingKey, "");
            Wait(SessionState.GetFloat(AfterKey, 0.5f));
        }
        if (Now < SessionState.GetFloat(WaitKey, 0)) return;

        int step = SessionState.GetInt(StepKey, 0);
        try { Run(step); }
        catch (Exception e) { Log($"ERROR step {step}: {e}"); Finish(); }
    }

    static void Capture(string name)
    {
        InternalEditorUtility.RepaintAllViews();
        File.WriteAllText(Path.Combine(Dir, name + ".req"), name);
        SessionState.SetString(PendingKey, name + ".done");
        SessionState.SetFloat(AfterKey, 0.5f);
        Log("request " + name);
    }

    // 감시 스크립트에 키 메시지를 부탁해요. spec: "D 500", "W+D 500"
    // after: 키를 뗀 뒤 기다릴 시간(초)
    static void PressKeys(string name, string spec, float after)
    {
        var pl = GameObject.Find("Player");
        Log($"keys {name} [{spec}] player pos={pl?.transform.position}");
        File.WriteAllText(Path.Combine(Dir, name + ".post"), spec);
        SessionState.SetString(PendingKey, name + ".postdone");
        SessionState.SetFloat(AfterKey, after);
    }

    // ---------- helpers ----------
    static Type EditorType(string name) => typeof(EditorWindow).Assembly.GetType(name);

    static void CopySrc(string srcName, string dst)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(dst));
        File.Copy(Path.Combine(Src, srcName), dst, true);
        Log($"copy {srcName} -> {dst}");
    }

    static Type ScriptType(string path) => AssetDatabase.LoadAssetAtPath<MonoScript>(path)?.GetClass();

    static GameObject Obj(string name) => GameObject.Find(name);

    static void Save()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) { Log("skip save (playing)"); return; }
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Log("scene saved");
    }

    static void Select(GameObject go)
    {
        Selection.activeGameObject = go;
        if (go != null) EditorGUIUtility.PingObject(go);
    }

    static EditorWindow DockNextTo(string typeName, string nextToTypeName)
    {
        var getWindow = typeof(EditorWindow).GetMethods(BindingFlags.Public | BindingFlags.Static)
            .First(m => m.Name == "GetWindow" && m.IsGenericMethodDefinition
                     && m.GetParameters().Length == 1
                     && m.GetParameters()[0].ParameterType == typeof(Type[]));
        return (EditorWindow)getWindow.MakeGenericMethod(EditorType(typeName))
            .Invoke(null, new object[] { new[] { EditorType(nextToTypeName) } });
    }

    static void ShowWindow(string typeName)
    {
        var w = Resources.FindObjectsOfTypeAll(EditorType(typeName)).Cast<EditorWindow>().FirstOrDefault();
        if (w != null) { w.Show(); w.Focus(); }
        else Log("no window " + typeName);
    }

    static void ClearConsole() =>
        EditorType("UnityEditor.LogEntries").GetMethod("Clear", BindingFlags.Static | BindingFlags.Public)
            .Invoke(null, null);

    static void Collapse(GameObject go, params Type[] types)
    {
        foreach (var c in go.GetComponents<Component>())
            InternalEditorUtility.SetIsInspectorExpanded(c, !types.Contains(c.GetType()));
        ActiveEditorTracker.sharedTracker.ForceRebuild();
    }

    static void Describe(GameObject go)
    {
        if (go == null) { Log("describe: null"); return; }
        var t = go.transform;
        Log($"{go.name}: [{string.Join(", ", go.GetComponents<Component>().Select(c => c.GetType().Name))}]"
            + $" parent={(t.parent ? t.parent.name : "-")} localPos={t.localPosition} pos={t.position}"
            + $" euler={t.eulerAngles} scale={t.localScale}");
        var mr = go.GetComponent<Renderer>();
        if (mr) Log($"  materials = {string.Join(",", mr.sharedMaterials.Select(m => m ? m.name : "null"))}");
    }

    static void LogMenus(string path)
    {
        var m = typeof(Unsupported).GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
            .FirstOrDefault(x => x.Name == "GetSubmenus" && x.GetParameters().Length == 1);
        if (m == null) { Log("no GetSubmenus"); return; }
        var items = (string[])m.Invoke(null, new object[] { path });
        Log($"menus {path}: {string.Join(" | ", items)}");
    }

    static void AddScript(GameObject go, string path)
    {
        var t = ScriptType(path);
        if (t == null) { Log("no class for " + path); return; }
        if (go.GetComponent(t) != null) { Log($"{t.Name} already on {go.name}"); return; }
        Undo.AddComponent(go, t);
        Log($"add {t.Name} to {go.name}");
    }

    static void RemoveScript(GameObject go, string path)
    {
        var t = ScriptType(path);
        var c = t != null ? go.GetComponent(t) : null;
        if (c != null) { Undo.DestroyObjectImmediate(c); Log($"remove {t.Name} from {go.name}"); }
    }

    static GameObject MenuCreate(string menu, string name)
    {
        Selection.activeObject = null;
        bool ok = EditorApplication.ExecuteMenuItem(menu);
        var go = Selection.activeGameObject;
        Log($"menu {menu}: {ok} -> {(go ? go.name : "null")}");
        Undo.RecordObject(go, "Rename");
        go.name = name;
        return go;
    }

    static Material CreateMat(string name, Color color)
    {
        if (!AssetDatabase.IsValidFolder("Assets/Materials")) AssetDatabase.CreateFolder("Assets", "Materials");
        var mat = new Material(Shader.Find("Standard")) { color = color };
        string path = $"Assets/Materials/{name}.mat";
        AssetDatabase.CreateAsset(mat, path);
        Log($"material {path} shader={mat.shader.name}");
        return AssetDatabase.LoadAssetAtPath<Material>(path);
    }

    static SceneView Sv => SceneView.lastActiveSceneView;

    static void View(Vector3 pivot, Vector3 euler, float size, bool ortho)
    {
        Sv.LookAt(pivot, Quaternion.Euler(euler), size, ortho, true);
        Sv.Repaint();
    }

    static void TopView() => View(new Vector3(1.5f, 0f, -1f), new Vector3(90f, 0f, 0f), 7f, true);

    static void CollapsePlayer() =>
        Collapse(Obj("Player"), typeof(CapsuleCollider), typeof(MeshFilter), typeof(MeshRenderer),
                 ScriptType(MoveLog), ScriptType(TurnLog));

    static void Keys(string name, string keys, float after = 1f) =>
        PressKeys(name, keys, after);

    static void SetRot(string name, Vector3 euler)
    {
        var t = Obj(name).transform;
        Undo.RecordObject(t, "Rotate");
        t.eulerAngles = euler;
        Log($"{name} rotation <- {euler} (now {t.eulerAngles}, q={t.rotation})");
    }

    static void SetInspectorMode(InspectorMode mode)
    {
        var type = EditorType("UnityEditor.InspectorWindow");
        foreach (var w in Resources.FindObjectsOfTypeAll(type))
        {
            var m = type.GetMethod("SetMode", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            if (m != null) { m.Invoke(w, new object[] { mode }); Log($"inspector SetMode {mode}"); }
            else
            {
                var p = type.GetProperty("inspectorMode", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                if (p != null && p.CanWrite) { p.SetValue(w, mode); Log($"inspector inspectorMode={mode}"); }
                else { ActiveEditorTracker.sharedTracker.inspectorMode = mode; Log($"tracker mode {mode}"); }
            }
            ((EditorWindow)w).Repaint();
        }
    }

    static Type FindType(string name) =>
        AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(name)).FirstOrDefault(t => t != null);

    static void LogInputHandler()
    {
        var getter = typeof(Unsupported).GetMethod("GetSerializedAssetInterfaceSingleton",
            BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
        var ps = getter?.Invoke(null, new object[] { "PlayerSettings" }) as Object;
        if (ps == null) { Log("no PlayerSettings singleton"); return; }
        var prop = new SerializedObject(ps).FindProperty("activeInputHandler");
        Log($"activeInputHandler = {(prop != null ? prop.intValue.ToString() : "?")}");
    }

    static void ExpandLocalRotation()
    {
        var so = new SerializedObject(Obj("Player").transform);
        var prop = so.FindProperty("m_LocalRotation");
        if (prop != null) { prop.isExpanded = true; Log("m_LocalRotation expanded"); }
        else Log("no m_LocalRotation");
    }

    static void Reload(string src)
    {
        CopySrc(src, PlayerPath);
        AssetDatabase.Refresh();
    }

    // ---------- steps (다시 찍기) ----------
    static void Run(int step)
    {
        switch (step)
        {
            case 1:
                EditorUtility.LoadWindowLayout(
                    EditorApplication.applicationContentsPath + "/Resources/Layouts/2 by 3.wlt");
                Next(2, 4); break;
            case 2:
                EditorSceneManager.OpenScene(ScenePath);
                DockNextTo("UnityEditor.ConsoleWindow", "UnityEditor.ProjectBrowser");
                ClearConsole();
                Selection.activeObject = null;
                SessionState.SetBool("BookTour4.RunBg", PlayerSettings.runInBackground);
                Log($"runInBackground was {PlayerSettings.runInBackground}");
                PlayerSettings.runInBackground = true;
                Next(3, 2); break;

            // --- Inspector Debug (Local Rotation 펼치기) ---
            case 3:
                SetRot("Player", new Vector3(0f, 90f, 0f));
                Select(Obj("Player"));
                ExpandLocalRotation();
                SetInspectorMode(InspectorMode.Debug);
                Next(4, 3); break;
            case 4: Capture("02-rot-debug"); Next(5); break;
            case 5:
                SetInspectorMode(InspectorMode.Normal);
                SetRot("Player", Vector3.zero);
                AddScript(Obj("Player"), MoveLog);
                AddScript(Obj("Player"), TurnLog);
                Save();
                Next(6, 2); break;

            // --- r1: LookRotation + Translate ---
            case 6: ClearConsole(); EditorApplication.EnterPlaymode(); Next(7, 3); break;
            case 7: TopView(); Select(Obj("Player")); CollapsePlayer(); Next(8, 1.5); break;
            case 8: Capture("06-top-start"); Next(9); break;
            case 9: Keys("r1-d", "D 500"); Next(10); break;
            case 10: TopView(); Next(11, 0.5); break;
            case 11: Capture("07-r1-translate"); Next(12); break;
            case 12: EditorApplication.ExitPlaymode(); Next(13, 3); break;

            // --- r2: LookRotation + position ---
            case 13: Reload("PlayerController_r2.cs"); Next(14, 13); break;
            case 14: ClearConsole(); EditorApplication.EnterPlaymode(); Next(15, 3); break;
            case 15: TopView(); Select(Obj("Player")); Next(16, 1); break;
            case 16: Keys("r2-d", "D 500"); Next(17); break;
            case 17: TopView(); Next(18, 0.5); break;
            case 18: Capture("08-r2-position"); Next(19); break;
            case 19: Keys("r2-wd", "W+D 500"); Next(20); break;
            case 20: EditorApplication.ExitPlaymode(); Next(21, 3); break;

            // --- r3: Slerp ---
            case 21: Reload("PlayerController_r3.cs"); Next(22, 13); break;
            case 22: ClearConsole(); EditorApplication.EnterPlaymode(); Next(23, 3); break;
            case 23: Keys("r3-d", "D 800"); Next(24); break;
            case 24: Keys("r3-a", "A 800"); Next(25); break;
            case 25: EditorApplication.ExitPlaymode(); Next(26, 3); break;

            // --- 최종: InputManager 구독 ---
            case 26: Reload("PlayerController.cs"); Next(27, 13); break;
            case 27: ClearConsole(); EditorApplication.EnterPlaymode(); Next(28, 3); break;
            case 28: Keys("fin-d", "D 800"); Next(29); break;
            case 29: Keys("fin-w", "W 500"); Next(30); break;
            case 30:
                Select(GameObject.Find("@Managers"));
                ShowWindow("UnityEditor.ConsoleWindow");
                Next(31, 1.5); break;
            case 31: Capture("10-final-play"); Next(32); break;
            case 32: EditorApplication.ExitPlaymode(); Next(33, 3); break;

            // --- 직접 해 보기: TurnInPlace ---
            case 33: AddScript(Obj("Player"), TurnIn); Save(); Next(34, 1); break;
            case 34: ClearConsole(); EditorApplication.EnterPlaymode(); Next(35, 3); break;
            case 35: Keys("tip-e1", "E 150"); Next(36); break;
            case 36: Keys("tip-e2", "E 150"); Next(37); break;
            case 37: Keys("tip-q", "Q 150"); Next(38); break;
            case 38: EditorApplication.ExitPlaymode(); Next(39, 3); break;

            // --- Input Manager vs Input System ---
            case 39:
                RemoveScript(Obj("Player"), TurnIn);
                AddScript(Obj("HelloObject"), Compare);
                Save();
                Next(40, 1); break;
            case 40: ClearConsole(); EditorApplication.EnterPlaymode(); Next(41, 3); break;
            case 41: Keys("cmp-w", "W 500"); Next(42); break;
            case 42: Keys("cmp-wd", "W+D 500"); Next(43); break;
            case 43: EditorApplication.ExitPlaymode(); Next(44, 3); break;

            // --- 정리 ---
            case 44:
                RemoveScript(Obj("HelloObject"), Compare);
                RemoveScript(Obj("Player"), MoveLog);
                RemoveScript(Obj("Player"), TurnLog);
                SetRot("Player", Vector3.zero);
                PlayerSettings.runInBackground = SessionState.GetBool("BookTour4.RunBg", false);
                Log($"runInBackground restored to {PlayerSettings.runInBackground}");
                LogInputHandler();
                Selection.activeObject = null;
                foreach (var n in new[] { "Player", "Visor", "HelloObject", "MyCube", "@Managers" })
                    Describe(Obj(n));
                Save();
                AssetDatabase.SaveAssets();
                Next(999, 3); break;

            default: Finish(); break;
        }
    }

    static void Finish()
    {
        Log("finish");
        File.WriteAllText(Path.Combine(Dir, "tour.finished"), DateTime.Now.ToString("O"));
        SessionState.EraseInt(StepKey);
        SessionState.EraseFloat(WaitKey);
        SessionState.EraseString(PendingKey);
        SessionState.EraseFloat(AfterKey);
        EditorApplication.update -= Tick;
    }
}
