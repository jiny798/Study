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

    // ---------- steps ----------
    static void Run(int step)
    {
        switch (step)
        {
            // --- 준비 ---
            case 1:
                EditorUtility.LoadWindowLayout(
                    EditorApplication.applicationContentsPath + "/Resources/Layouts/2 by 3.wlt");
                Next(2, 4); break;
            case 2:
                EditorSceneManager.OpenScene(ScenePath);
                DockNextTo("UnityEditor.ConsoleWindow", "UnityEditor.ProjectBrowser");
                ClearConsole();
                Selection.activeObject = null;
                LogMenus("GameObject/3D Object");
                LogMenus("Assets/Create");
                LogMenus("Assets/Create/Scripting");
                LogMenus("Assets/Create/Rendering");
                Log($"pivotRotation={Tools.pivotRotation} pivotMode={Tools.pivotMode}");
                Next(3, 2); break;

            // --- 파트 1: 바닥과 플레이어 만들기 ---
            case 3:
            {
                var ground = MenuCreate("GameObject/3D Object/Plane", "Ground");
                Undo.RecordObject(ground.transform, "Ground");
                ground.transform.position = Vector3.zero;
                ground.transform.localScale = new Vector3(2f, 1f, 2f);

                var player = MenuCreate("GameObject/3D Object/Capsule", "Player");
                Undo.RecordObject(player.transform, "Player");
                player.transform.position = new Vector3(0f, 1f, 0f);
                player.transform.rotation = Quaternion.identity;

                var visor = MenuCreate("GameObject/3D Object/Cube", "Visor");
                Undo.SetTransformParent(visor.transform, player.transform, "Parent");
                Undo.RecordObject(visor.transform, "Visor");
                visor.transform.localPosition = new Vector3(0f, 0.5f, 0.4f);
                visor.transform.localRotation = Quaternion.identity;
                visor.transform.localScale = new Vector3(0.7f, 0.25f, 0.3f);

                player.GetComponent<MeshRenderer>().sharedMaterial =
                    CreateMat("PlayerBody", new Color(0.25f, 0.55f, 0.95f));
                visor.GetComponent<MeshRenderer>().sharedMaterial =
                    CreateMat("Visor", new Color(0.12f, 0.12f, 0.15f));

                var cube = Obj("MyCube");
                Undo.RecordObject(cube.transform, "MyCube");
                cube.transform.position = new Vector3(4f, 0.5f, 4f);

                var cam = Obj("Main Camera");
                Undo.RecordObject(cam.transform, "Camera");
                cam.transform.position = new Vector3(0f, 10f, -10f);
                cam.transform.rotation = Quaternion.Euler(45f, 0f, 0f);

                Describe(ground); Describe(player); Describe(visor); Describe(cube); Describe(cam);
                Save();
                Selection.activeObject = null;
                Next(4, 2); break;
            }
            case 4:
                FramePlayer();
                Select(Obj("Visor"));
                Collapse(Obj("Visor"), typeof(MeshFilter), typeof(MeshRenderer), typeof(BoxCollider));
                ShowWindow("UnityEditor.ProjectBrowser");
                Next(5, 4); break;
            case 5: Capture("01-player-setup"); Next(6); break;
            case 6:
                Selection.activeObject = null;
                Sv.cameraMode = SceneView.GetBuiltinCameraMode(DrawCameraMode.Wireframe);
                FramePlayer();
                Next(7, 3); break;
            case 7: Capture("02-wireframe"); Next(8); break;
            case 8:
                Sv.cameraMode = SceneView.GetBuiltinCameraMode(DrawCameraMode.Textured);
                Sv.Repaint();
                Next(9, 1); break;

            // --- 스크립트 템플릿 확인 ---
            case 9:
                LogMenus("Assets/Create/Scripting");
                ShowWindow("UnityEditor.ProjectBrowser");
                Selection.activeObject = AssetDatabase.LoadAssetAtPath<Object>(PracticeFolder);
                EditorUtility.FocusProjectWindow();
                Next(10, 2); break;
            case 10:
            {
                bool ok = EditorApplication.ExecuteMenuItem("Assets/Create/Scripting/MonoBehaviour Script");
                Log("menu Assets/Create/Scripting/MonoBehaviour Script: " + ok);
                Next(11, 2); break;
            }
            case 11: Capture("03-template-rename"); Next(12); break;
            case 12:
                EditorUtility.FocusProjectWindow();
                PressKeys("template-enter", "ENTER 80", 13f);
                Next(13); break;
            case 13:
            {
                foreach (var guid in AssetDatabase.FindAssets("NewMonoBehaviourScript"))
                {
                    string p = AssetDatabase.GUIDToAssetPath(guid);
                    Log($"created {p}:\n{File.ReadAllText(p)}\n--- end");
                    AssetDatabase.DeleteAsset(p);
                    Log("deleted " + p);
                }
                Next(14, 13); break;
            }

            // --- 파트 2: v1 (deltaTime 없이) ---
            case 14:
                CopySrc("PlayerController_v1.cs", PlayerPath);
                CopySrc("MoveLogger.cs", LoggerPath);
                AssetDatabase.Refresh();
                Next(15, 13); break;
            case 15:
                AddScript(Obj("Player"), PlayerPath);
                AddScript(Obj("Player"), LoggerPath);
                Save();
                ShowWindow("UnityEditor.ConsoleWindow");
                ClearConsole();
                Next(16, 1); break;
            case 16: EditorApplication.EnterPlaymode(); Next(17, 3); break;
            case 17: PressKeys("v1-w", "W 500", 1f); Next(18); break;
            case 18:
                ShowWindow("UnityEditor.ConsoleWindow");
                Select(Obj("Player"));
                CollapsePlayer();
                Next(19, 1.5); break;
            case 19: Capture("04-v1-too-fast"); Next(20); break;
            case 20: EditorApplication.ExitPlaymode(); Next(21, 3); break;

            // --- v2 (speed, deltaTime) ---
            case 21:
                CopySrc("PlayerController_v2.cs", PlayerPath);
                AssetDatabase.Refresh();
                Next(22, 13); break;
            case 22: ClearConsole(); EditorApplication.EnterPlaymode(); Next(23, 3); break;
            case 23: PressKeys("v2-w", "W 500", 1f); Next(24); break;
            case 24: PressKeys("v2-wd", "W+D 500", 1f); Next(25); break;
            case 25:
                ShowWindow("UnityEditor.ConsoleWindow");
                Select(Obj("Player"));
                CollapsePlayer();
                Next(26, 1.5); break;
            case 26: Capture("05-v2-speed"); Next(27); break;
            case 27: EditorApplication.ExitPlaymode(); Next(28, 3); break;

            // --- v3 (방향 모으기 + normalized) ---
            case 28:
                CopySrc("PlayerController_v3.cs", PlayerPath);
                AssetDatabase.Refresh();
                Next(29, 13); break;
            case 29: ClearConsole(); EditorApplication.EnterPlaymode(); Next(30, 3); break;
            case 30: PressKeys("v3-wd", "W+D 500", 1f); Next(31); break;
            case 31: PressKeys("v3-w", "W 500", 1f); Next(32); break;
            case 32: ShowWindow("UnityEditor.ConsoleWindow"); Next(33, 1); break;
            case 33: Capture("06-v3-console"); Next(34); break;
            case 34: EditorApplication.ExitPlaymode(); Next(35, 3); break;

            // --- 파트 4: 돌려 놓은 플레이어 (월드 기준 이동) ---
            case 35:
            {
                var p = Obj("Player");
                Undo.RecordObject(p.transform, "Rotate");
                p.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
                Describe(p); Describe(Obj("Visor"));
                Save();
                Next(36, 1); break;
            }
            case 36: ClearConsole(); EditorApplication.EnterPlaymode(); Next(37, 3); break;
            case 37: TopView(); Select(Obj("Player")); Next(38, 1.5); break;
            case 38: Capture("07-rot-start"); Next(39); break;
            case 39: PressKeys("v3-rot-w", "W 500", 1f); Next(40); break;
            case 40: TopView(); Next(41, 0.5); break;
            case 41: Capture("08-rot-world-after"); Next(42); break;
            case 42: EditorApplication.ExitPlaymode(); Next(43, 3); break;

            // --- 이동 도구 핸들: Global / Local ---
            case 43:
                Select(Obj("Player"));
                Tools.current = Tool.Move;
                Tools.pivotRotation = PivotRotation.Global;
                Sv.LookAt(new Vector3(0f, 1f, 0f), Quaternion.Euler(30f, -40f, 0f), 3.5f, false, true);
                Next(44, 2); break;
            case 44: Capture("09-handle-global"); Next(45); break;
            case 45:
                Tools.pivotRotation = PivotRotation.Local;
                Sv.Repaint();
                Next(46, 2); break;
            case 46: Capture("10-handle-local"); Next(47); break;
            case 47:
                Tools.pivotRotation = PivotRotation.Global;
                Next(48, 0.5); break;

            // --- 로컬과 월드 방향 확인 ---
            case 48:
                CopySrc("SpaceCheck.cs", SpacePath);
                AssetDatabase.Refresh();
                Next(49, 13); break;
            case 49:
                AddScript(Obj("Player"), SpacePath);
                Save();
                ClearConsole();
                EditorApplication.EnterPlaymode();
                Next(50, 3); break;
            case 50: ShowWindow("UnityEditor.ConsoleWindow"); Select(Obj("Player")); Next(51, 1.5); break;
            case 51: Capture("11-spacecheck-console"); Next(52); break;
            case 52: EditorApplication.ExitPlaymode(); Next(53, 3); break;
            case 53: RemoveScript(Obj("Player"), SpacePath); Save(); Next(54, 1); break;

            // --- v4 (Translate, 로컬 기준 이동) ---
            case 54:
                CopySrc("PlayerController.cs", PlayerPath);
                AssetDatabase.Refresh();
                Next(55, 13); break;
            case 55: ClearConsole(); EditorApplication.EnterPlaymode(); Next(56, 3); break;
            case 56: TopView(); Select(Obj("Player")); Next(57, 1.5); break;
            case 57: PressKeys("v4-rot-w", "W 500", 1f); Next(58); break;
            case 58: TopView(); Next(59, 0.5); break;
            case 59: Capture("12-rot-local-after"); Next(60); break;
            case 60: PressKeys("v4-rot-wd", "W+D 500", 1f); Next(61); break;
            case 61: ShowWindow("UnityEditor.ConsoleWindow"); Next(62, 1); break;
            case 62: Capture("13-v4-console"); Next(63); break;
            case 63: EditorApplication.ExitPlaymode(); Next(64, 3); break;

            // --- 파트 3: Vector3 흉내 내기 ---
            case 64:
                CopySrc("MyVector.cs", MyVectorPath);
                CopySrc("VectorPractice.cs", VectorPath);
                AssetDatabase.Refresh();
                Next(65, 13); break;
            case 65:
                AddScript(Obj("HelloObject"), VectorPath);
                Save();
                ClearConsole();
                EditorApplication.EnterPlaymode();
                Next(66, 3); break;
            case 66: ShowWindow("UnityEditor.ConsoleWindow"); Select(Obj("HelloObject")); Next(67, 1.5); break;
            case 67: Capture("14-vector-console"); Next(68); break;
            case 68: EditorApplication.ExitPlaymode(); Next(69, 3); break;
            case 69: RemoveScript(Obj("HelloObject"), VectorPath); Save(); Next(70, 1); break;

            // --- 직접 해 보기: Chaser ---
            case 70:
            {
                var p = Obj("Player");
                Undo.RecordObject(p.transform, "Rotate back");
                p.transform.rotation = Quaternion.identity;
                Save();
                CopySrc("Chaser.cs", ChaserPath);
                AssetDatabase.Refresh();
                Next(71, 13); break;
            }
            case 71:
            {
                var cube = Obj("MyCube");
                AddScript(cube, ChaserPath);
                var ch = cube.GetComponent(ScriptType(ChaserPath));
                var so = new SerializedObject(ch);
                so.FindProperty("_target").objectReferenceValue = Obj("Player").transform;
                so.ApplyModifiedProperties();
                Save();
                ShowWindow("UnityEditor.ProjectBrowser");
                Select(cube);
                Collapse(cube, typeof(MeshFilter), typeof(MeshRenderer), typeof(BoxCollider));
                Next(72, 3); break;
            }
            case 72: Capture("15-chaser-inspector"); Next(73); break;
            case 73: ClearConsole(); EditorApplication.EnterPlaymode(); Next(74, 4); break;
            case 74: Select(Obj("MyCube")); Next(75, 1); break;
            case 75: Capture("16-chaser-arrived"); Next(76); break;
            case 76: PressKeys("chase-w", "W 700", 0.2f); Next(77); break;
            case 77: Capture("17-chaser-follow"); Next(78); break;
            case 78: Next(79, 3); break;
            case 79: Capture("18-chaser-caught"); Next(80); break;
            case 80: EditorApplication.ExitPlaymode(); Next(81, 3); break;

            // --- 정리 ---
            case 81:
                RemoveScript(Obj("MyCube"), ChaserPath);
                RemoveScript(Obj("Player"), LoggerPath);
                Tools.pivotRotation = PivotRotation.Global;
                Selection.activeObject = null;
                Describe(Obj("Ground")); Describe(Obj("Player")); Describe(Obj("Visor"));
                Describe(Obj("MyCube")); Describe(Obj("HelloObject")); Describe(Obj("@Managers"));
                Describe(Obj("Main Camera"));
                Save();
                ShowWindow("UnityEditor.ProjectBrowser");
                Next(999, 2); break;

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
