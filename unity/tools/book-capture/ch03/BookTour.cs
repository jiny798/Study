// 블로그 3편용 Unity 에디터 자동 조작 + 캡처 요청 스크립트
//
// 2편 버전에 더한 것
//   - Dir/<이름>.key 파일로 감시 스크립트에 키 입력을 부탁해요.
//     ("W 500"이면 W를 0.5초 누르고 떼요. 플레이 중 Input.GetKey 확인용)
//   - 기다리는 파일 이름(.done / .keydone)과 그 뒤 대기 시간을 같이 기억해요.
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;
using Object = UnityEngine.Object;

[InitializeOnLoad]
public static class BookTour
{
    const string Dir = @"F:\study\captures\ch03";
    const string Src = @"F:\study\captures\ch03\src";
    const string StepKey = "BookTour3.Step";
    const string WaitKey = "BookTour3.WaitUntil";
    const string PendingKey = "BookTour3.Pending";
    const string AfterKey = "BookTour3.After";

    const string ScenePath = "Assets/Scenes/SampleScene.unity";
    const string PlayerPath = "Assets/Scripts/PlayerController.cs";
    const string LoggerPath = "Assets/Scripts/Practice/MoveLogger.cs";
    const string MyVectorPath = "Assets/Scripts/Practice/MyVector.cs";
    const string VectorPath = "Assets/Scripts/Practice/VectorPractice.cs";
    const string SpacePath = "Assets/Scripts/Practice/SpaceCheck.cs";
    const string ChaserPath = "Assets/Scripts/Practice/Chaser.cs";
    const string PracticeFolder = "Assets/Scripts/Practice";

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
            Log($"{pending}: {File.ReadAllText(path).Trim()}");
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

    // 감시 스크립트에 키 입력을 부탁해요. after: 키를 뗀 뒤 기다릴 시간(초)
    static void PressKeys(string name, string spec, float after)
    {
        if (EditorApplication.isPlaying)
            EditorWindow.FocusWindowIfItsOpen(EditorType("UnityEditor.GameView"));
        File.WriteAllText(Path.Combine(Dir, name + ".key"), spec);
        SessionState.SetString(PendingKey, name + ".keydone");
        SessionState.SetFloat(AfterKey, after);
        Log($"keys {name} [{spec}]");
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

    static void FramePlayer()
    {
        Sv.LookAt(new Vector3(0f, 1f, 0f), Quaternion.Euler(20f, -35f, 0f), 3.2f, false, true);
        Sv.Repaint();
    }

    static void TopView()
    {
        Sv.LookAt(new Vector3(1f, 0f, 2.5f), Quaternion.Euler(90f, 0f, 0f), 5f, true, true);
        Sv.Repaint();
    }

    static void CollapsePlayer() =>
        Collapse(Obj("Player"), typeof(CapsuleCollider), typeof(MeshFilter), typeof(MeshRenderer),
                 ScriptType(LoggerPath));

    const string ProbePath = "Assets/Scripts/Practice/KeyProbe.cs";
    const string GameClick = "@460,800";   // Game 창 가운데 (창 기준 좌표)

    static void FrameFront()
    {
        Sv.LookAt(new Vector3(0f, 1.1f, 0f), Quaternion.Euler(15f, 155f, 0f), 2.6f, false, true);
        Sv.Repaint();
    }

    static void Keys(string name, string keys, float after = 1f) =>
        PressKeys(name, $"{keys} {GameClick}", after);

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
                SessionState.SetBool("BookTour3.RunBg", PlayerSettings.runInBackground);
                Log($"runInBackground was {PlayerSettings.runInBackground}");
                PlayerSettings.runInBackground = true;
                LogMenus("Assets/Create/Scripting");
                Next(3, 2); break;

            // --- 바닥 색, 카메라 ---
            case 3:
            {
                var ground = Obj("Ground");
                ground.GetComponent<MeshRenderer>().sharedMaterial =
                    CreateMat("Ground", new Color(0.45f, 0.62f, 0.42f));
                var cam = Obj("Main Camera");
                Undo.RecordObject(cam.transform, "Camera");
                cam.transform.position = new Vector3(0f, 8f, -8f);
                cam.transform.rotation = Quaternion.Euler(45f, 0f, 0f);
                Describe(ground); Describe(cam);
                Save();
                Next(4, 2); break;
            }
            case 4:
                FramePlayer2();
                Select(Obj("Visor"));
                Collapse(Obj("Visor"), typeof(MeshFilter), typeof(MeshRenderer), typeof(BoxCollider));
                ShowWindow("UnityEditor.ProjectBrowser");
                EditorApplication.RepaintHierarchyWindow();
                Next(5, 4); break;
            case 5: Capture("01-player-setup"); Next(6); break;
            case 6:
                Selection.activeObject = null;
                Sv.cameraMode = SceneView.GetBuiltinCameraMode(DrawCameraMode.Wireframe);
                FrameFront();
                Next(7, 3); break;
            case 7: Capture("02-wireframe"); Next(8); break;
            case 8:
                Sv.cameraMode = SceneView.GetBuiltinCameraMode(DrawCameraMode.TexturedWire);
                Sv.Repaint();
                Next(9, 3); break;
            case 9: Capture("02b-shaded-wireframe"); Next(10); break;
            case 10:
                Sv.cameraMode = SceneView.GetBuiltinCameraMode(DrawCameraMode.Textured);
                Sv.Repaint();
                CopySrc("PlayerController_v1.cs", PlayerPath);
                CopySrc("KeyProbe.cs", ProbePath);
                AssetDatabase.Refresh();
                Next(11, 13); break;

            // --- v1 ---
            case 11:
                AddScript(Obj("Player"), LoggerPath);
                AddScript(Obj("Player"), ProbePath);
                Save();
                ShowWindow("UnityEditor.ConsoleWindow");
                ClearConsole();
                Next(12, 1); break;
            case 12: EditorApplication.EnterPlaymode(); Next(13, 3); break;
            case 13: Keys("v1-w", "W 500"); Next(14); break;
            case 14:
                ShowWindow("UnityEditor.ConsoleWindow");
                Select(Obj("Player"));
                CollapsePlayer();
                Next(15, 1.5); break;
            case 15: Capture("04-v1-too-fast"); Next(16); break;
            case 16: EditorApplication.ExitPlaymode(); Next(17, 3); break;

            // --- v2 ---
            case 17:
                CopySrc("PlayerController_v2.cs", PlayerPath);
                AssetDatabase.Refresh();
                Next(18, 13); break;
            case 18: ClearConsole(); EditorApplication.EnterPlaymode(); Next(19, 3); break;
            case 19: Keys("v2-w", "W 500"); Next(20); break;
            case 20: Keys("v2-wd", "W+D 500"); Next(21); break;
            case 21:
                ShowWindow("UnityEditor.ConsoleWindow");
                Select(Obj("Player"));
                CollapsePlayer();
                Next(22, 1.5); break;
            case 22: Capture("05-v2-speed"); Next(23); break;
            case 23: EditorApplication.ExitPlaymode(); Next(24, 3); break;

            // --- v3 ---
            case 24:
                CopySrc("PlayerController_v3.cs", PlayerPath);
                AssetDatabase.Refresh();
                Next(25, 13); break;
            case 25: ClearConsole(); EditorApplication.EnterPlaymode(); Next(26, 3); break;
            case 26: Keys("v3-wd", "W+D 500"); Next(27); break;
            case 27: Keys("v3-w", "W 500"); Next(28); break;
            case 28: ShowWindow("UnityEditor.ConsoleWindow"); Select(Obj("Player")); Next(29, 1); break;
            case 29: Capture("06-v3-console"); Next(30); break;
            case 30: EditorApplication.ExitPlaymode(); Next(31, 3); break;

            // --- 돌려 놓은 플레이어 + v3 (월드 기준) ---
            case 31:
            {
                var p = Obj("Player");
                Undo.RecordObject(p.transform, "Rotate");
                p.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
                Save();
                Next(32, 1); break;
            }
            case 32: ClearConsole(); EditorApplication.EnterPlaymode(); Next(33, 3); break;
            case 33: TopView(); Select(Obj("Player")); Next(34, 1.5); break;
            case 34: Capture("07-rot-start"); Next(35); break;
            case 35: Keys("v3-rot-w", "W 500"); Next(36); break;
            case 36: TopView(); Next(37, 0.5); break;
            case 37: Capture("08-rot-world-after"); Next(38); break;
            case 38: EditorApplication.ExitPlaymode(); Next(39, 3); break;

            // --- 핸들 Global / Local ---
            case 39:
                Select(Obj("Player"));
                Tools.current = Tool.Move;
                Tools.pivotRotation = PivotRotation.Global;
                Sv.LookAt(new Vector3(0f, 1f, 0f), Quaternion.Euler(30f, -40f, 0f), 3.5f, false, true);
                Next(40, 2); break;
            case 40: Capture("09-handle-global"); Next(41); break;
            case 41: Tools.pivotRotation = PivotRotation.Local; Sv.Repaint(); Next(42, 2); break;
            case 42: Capture("10-handle-local"); Next(43); break;
            case 43:
                Tools.pivotRotation = PivotRotation.Global;
                CopySrc("PlayerController.cs", PlayerPath);
                AssetDatabase.Refresh();
                Next(44, 13); break;

            // --- v4 (Translate) ---
            case 44: ClearConsole(); EditorApplication.EnterPlaymode(); Next(45, 3); break;
            case 45: TopView(); Select(Obj("Player")); Next(46, 1.5); break;
            case 46: Keys("v4-rot-w", "W 500"); Next(47); break;
            case 47: TopView(); Next(48, 0.5); break;
            case 48: Capture("12-rot-local-after"); Next(49); break;
            case 49: Keys("v4-rot-wd", "W+D 500"); Next(50); break;
            case 50: ShowWindow("UnityEditor.ConsoleWindow"); Next(51, 1); break;
            case 51: Capture("13-v4-console"); Next(52); break;
            case 52: EditorApplication.ExitPlaymode(); Next(53, 3); break;

            // --- Chaser ---
            case 53:
            {
                var p = Obj("Player");
                Undo.RecordObject(p.transform, "Rotate back");
                p.transform.rotation = Quaternion.identity;
                var cube = Obj("MyCube");
                AddScript(cube, ChaserPath);
                var ch = cube.GetComponent(ScriptType(ChaserPath));
                var so = new SerializedObject(ch);
                so.FindProperty("_target").objectReferenceValue = p.transform;
                so.ApplyModifiedProperties();
                Save();
                ShowWindow("UnityEditor.ProjectBrowser");
                Select(cube);
                Collapse(cube, typeof(MeshFilter), typeof(MeshRenderer), typeof(BoxCollider));
                Next(54, 3); break;
            }
            case 54: Capture("15-chaser-inspector"); Next(55); break;
            case 55: ClearConsole(); EditorApplication.EnterPlaymode(); Next(56, 4); break;
            case 56: Select(Obj("MyCube")); Next(57, 1); break;
            case 57: Capture("16-chaser-arrived"); Next(58); break;
            case 58: Keys("chase-w", "W 700", 0.2f); Next(59); break;
            case 59: Capture("17-chaser-follow"); Next(60); break;
            case 60: Next(61, 3); break;
            case 61: Capture("18-chaser-caught"); Next(62); break;
            case 62: EditorApplication.ExitPlaymode(); Next(63, 3); break;

            // --- 정리 ---
            case 63:
                RemoveScript(Obj("MyCube"), ChaserPath);
                RemoveScript(Obj("Player"), LoggerPath);
                RemoveScript(Obj("Player"), ProbePath);
                PlayerSettings.runInBackground = SessionState.GetBool("BookTour3.RunBg", false);
                Log($"runInBackground restored to {PlayerSettings.runInBackground}");
                Tools.pivotRotation = PivotRotation.Global;
                Selection.activeObject = null;
                Describe(Obj("Ground")); Describe(Obj("Player")); Describe(Obj("Visor"));
                Describe(Obj("MyCube")); Describe(Obj("Main Camera"));
                Save();
                AssetDatabase.DeleteAsset(ProbePath);
                AssetDatabase.SaveAssets();
                ShowWindow("UnityEditor.ProjectBrowser");
                Next(999, 13); break;

            default: Finish(); break;
        }
    }

    static void FramePlayer2()
    {
        Sv.LookAt(new Vector3(0f, 1.1f, 0f), Quaternion.Euler(15f, 155f, 0f), 3.4f, false, true);
        Sv.Repaint();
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
