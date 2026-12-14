// 블로그 2편용 Unity 에디터 자동 조작 + 캡처 요청 스크립트
//
// 1편 버전과 다른 점
//   - Assets/Editor 대신 임시 로컬 패키지(Packages/com.study.booktour)로 넣어서
//     Project 창의 Assets 아래에 캡처 도구가 보이지 않아요.
//   - 실습 스크립트는 저장소 밖 Src 폴더에 버전별로 두고, 단계마다 복사해 넣어요.
//   - Dir/tour.start 파일이 있으면 에디터가 뜨자마자 자동으로 시작해요.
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
    const string Dir = @"F:\study\captures\ch02";
    const string Src = @"F:\study\captures\ch02\src";
    const string StepKey = "BookTour2.Step";
    const string WaitKey = "BookTour2.WaitUntil";
    const string PendingKey = "BookTour2.Pending";

    const string ScenePath = "Assets/Scenes/SampleScene.unity";
    const string RotatorPath = "Assets/Scripts/Rotator.cs";
    const string ManagersPath = "Assets/Scripts/Managers/Managers.cs";
    const string CheckPath = "Assets/Scripts/Practice/MonoBehaviourCheck.cs";
    const string TestPath = "Assets/Scripts/Practice/ManagersTest.cs";
    const string CounterPath = "Assets/Scripts/Practice/PlayCounter.cs";
    const string ProbePath = "Assets/Scripts/Practice/FakeNullProbe.cs";
    const string BenchPath = "Assets/Scripts/Practice/FindBenchmark.cs";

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

    public static void Begin() => StartAt(1, "begin");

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
            string done = Path.Combine(Dir, pending + ".done");
            if (!File.Exists(done)) return;
            File.Delete(done);
            SessionState.SetString(PendingKey, "");
            Log("captured " + pending);
            Wait(0.5);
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
        SessionState.SetString(PendingKey, name);
        Log("request " + name);
    }

    // ---------- helpers ----------
    static Type EditorType(string name) => typeof(EditorWindow).Assembly.GetType(name);

    static void CopySrc(string srcName, string dst)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(dst));
        File.Copy(Path.Combine(Src, srcName), dst, true);
        Log($"copy {srcName} -> {dst}");
    }

    static Type ScriptType(string path) => AssetDatabase.LoadAssetAtPath<MonoScript>(path).GetClass();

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
        Log($"{go.name}: [{string.Join(", ", go.GetComponents<Component>().Select(c => c.GetType().Name))}]");
        var mf = go.GetComponent<MeshFilter>();
        if (mf) Log($"  mesh = {(mf.sharedMesh ? mf.sharedMesh.name : "null")}");
        var mr = go.GetComponent<MeshRenderer>();
        if (mr) Log($"  materials({mr.sharedMaterials.Length}) = {string.Join(",", mr.sharedMaterials.Select(m => m ? m.name : "null"))}");
        var bc = go.GetComponent<BoxCollider>();
        if (bc) Log($"  box center={bc.center} size={bc.size}");
    }

    static void FrameCubes()
    {
        var sv = SceneView.lastActiveSceneView;
        if (sv == null) { Log("no scene view"); return; }
        sv.LookAt(new Vector3(0f, 0f, -6f), Quaternion.Euler(25f, -20f, 0f), 2.4f, false, true);
        sv.Repaint();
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

    static GameObject CreateManagersObject()
    {
        var go = new GameObject("@Managers");
        Undo.RegisterCreatedObjectUndo(go, "Create @Managers");
        AddScript(go, ManagersPath);
        return go;
    }

    // ---------- steps ----------
    static void Run(int step)
    {
        switch (step)
        {
            // --- 준비: 2 by 3 레이아웃, 씬 열기, Console 을 Project 옆에 ---
            case 1:
                EditorUtility.LoadWindowLayout(
                    EditorApplication.applicationContentsPath + "/Resources/Layouts/2 by 3.wlt");
                Next(2, 4); break;
            case 2:
                EditorSceneManager.OpenScene(ScenePath);
                DockNextTo("UnityEditor.ConsoleWindow", "UnityEditor.ProjectBrowser");
                ClearConsole();
                Selection.activeObject = null;
                Next(3, 3); break;

            // --- 파트 1: 큐브 뜯어보기 ---
            case 3:
            {
                bool ok = EditorApplication.ExecuteMenuItem("GameObject/3D Object/Cube");
                Log("menu GameObject/3D Object/Cube: " + ok);
                var cube = Selection.activeGameObject;
                Undo.RecordObject(cube.transform, "Move Cube");
                cube.transform.position = new Vector3(-1.2f, 0f, -6f);
                Describe(cube);
                FrameCubes();
                Selection.activeObject = null;
                Next(4, 2); break;
            }
            case 4:
                Select(Obj("Cube"));
                Collapse(Obj("Cube"), typeof(MeshRenderer), typeof(BoxCollider));
                Next(5, 4); break;
            case 5: Capture("01-cube"); Next(6); break;

            case 6:
            {
                var cube = Obj("Cube");
                var go = new GameObject("MyCube");
                Undo.RegisterCreatedObjectUndo(go, "Create MyCube");
                go.transform.position = new Vector3(1.2f, 0f, -6f);
                var mf = Undo.AddComponent<MeshFilter>(go);
                mf.sharedMesh = cube.GetComponent<MeshFilter>().sharedMesh;
                Undo.AddComponent<MeshRenderer>(go);
                Undo.AddComponent<BoxCollider>(go);
                Describe(go);
                Selection.activeObject = null;
                Next(7, 2); break;
            }
            case 7:
                Select(Obj("MyCube"));
                Collapse(Obj("MyCube"), typeof(BoxCollider));
                FrameCubes();
                Next(8, 4); break;
            case 8: Capture("02-mycube-raw"); Next(9); break;

            case 9:
            {
                var mr = Obj("MyCube").GetComponent<MeshRenderer>();
                bool missing = mr.sharedMaterials.Length == 0 || mr.sharedMaterials.Any(m => m == null);
                Log("MyCube material missing: " + missing);
                if (missing)
                {
                    Undo.RecordObject(mr, "Set material");
                    mr.sharedMaterial = Obj("Cube").GetComponent<MeshRenderer>().sharedMaterial;
                }
                Describe(Obj("MyCube"));
                Selection.activeObject = null;
                Next(10, 1); break;
            }
            case 10:
                Select(Obj("MyCube"));
                Collapse(Obj("MyCube"), typeof(BoxCollider));
                Next(11, 4); break;
            case 11: Capture("03-mycube-material"); Next(12); break;

            // --- 파트 1: Rotator ---
            case 12:
                Save();
                CopySrc("Rotator.cs", RotatorPath);
                AssetDatabase.Refresh();
                Next(13, 12); break;
            case 13:
                AddScript(Obj("MyCube"), RotatorPath);
                Selection.activeObject = null;
                Next(14, 2); break;
            case 14:
                Select(Obj("MyCube"));
                Collapse(Obj("MyCube"), typeof(MeshRenderer), typeof(BoxCollider), typeof(MeshFilter));
                Next(15, 4); break;
            case 15: Capture("04-rotator-edit"); Next(16); break;
            case 16: Save(); EditorApplication.EnterPlaymode(); Next(17, 2.5); break;
            case 17: Select(Obj("MyCube")); Next(18, 1); break;
            case 18: Capture("05-rotator-play"); Next(19); break;
            case 19: EditorApplication.ExitPlaymode(); Next(20, 3); break;
            case 20:
                Undo.DestroyObjectImmediate(Obj("Cube"));
                Save();
                Next(21, 1); break;

            // --- 파트 2: MonoBehaviour 확인 ---
            case 21:
                CopySrc("MonoBehaviourCheck.cs", CheckPath);
                AssetDatabase.Refresh();
                Next(22, 12); break;
            case 22:
                AddScript(Obj("HelloObject"), CheckPath);
                Save();
                ShowWindow("UnityEditor.ConsoleWindow");
                ClearConsole();
                Next(23, 1); break;
            case 23: EditorApplication.EnterPlaymode(); Next(24, 3); break;
            case 24: ShowWindow("UnityEditor.ConsoleWindow"); Select(Obj("HelloObject")); Next(25, 1.5); break;
            case 25: Capture("06-check-console"); Next(26); break;
            case 26: EditorApplication.ExitPlaymode(); Next(27, 3); break;
            case 27:
                RemoveScript(Obj("HelloObject"), CheckPath);
                Save();
                Next(28, 1); break;

            // --- 파트 2: @Managers 와 Find ---
            case 28:
                CopySrc("Managers_v1.cs", ManagersPath);
                CopySrc("ManagersTest_v1.cs", TestPath);
                AssetDatabase.Refresh();
                Next(29, 12); break;
            case 29:
                CreateManagersObject();
                AddScript(Obj("HelloObject"), TestPath);
                Save();
                Selection.activeObject = null;
                ShowWindow("UnityEditor.ProjectBrowser");
                Next(30, 2); break;
            case 30:
                EditorGUIUtility.PingObject(AssetDatabase.LoadAssetAtPath<MonoScript>(TestPath));
                Next(31, 1.5); break;
            case 31:
                Select(Obj("@Managers"));
                EditorGUIUtility.PingObject(AssetDatabase.LoadAssetAtPath<MonoScript>(ManagersPath));
                Next(32, 4); break;
            case 32: Capture("07-managers-setup"); Next(33); break;
            case 33:
                ShowWindow("UnityEditor.ConsoleWindow");
                ClearConsole();
                EditorApplication.EnterPlaymode();
                Next(34, 3); break;
            case 34: ShowWindow("UnityEditor.ConsoleWindow"); Select(Obj("HelloObject")); Next(35, 1.5); break;
            case 35: Capture("08-find-log"); Next(36); break;
            case 36: EditorApplication.ExitPlaymode(); Next(37, 3); break;

            case 37:
            {
                var m = Obj("@Managers");
                Undo.RecordObject(m, "Rename");
                m.name = "Managers";
                ClearConsole();
                EditorApplication.EnterPlaymode();
                Next(38, 3); break;
            }
            case 38: ShowWindow("UnityEditor.ConsoleWindow"); Select(Obj("Managers")); Next(39, 1.5); break;
            case 39: Capture("09-nullref"); Next(40); break;
            case 40: EditorApplication.ExitPlaymode(); Next(41, 3); break;
            case 41:
            {
                var m = Obj("Managers");
                Undo.RecordObject(m, "Rename");
                m.name = "@Managers";
                Save();
                Next(42, 1); break;
            }

            // --- 파트 3: 싱글톤 ---
            case 42:
                CopySrc("Managers.cs", ManagersPath);
                CopySrc("ManagersTest.cs", TestPath);
                AssetDatabase.Refresh();
                Next(43, 12); break;
            case 43: ClearConsole(); EditorApplication.EnterPlaymode(); Next(44, 3); break;
            case 44: ShowWindow("UnityEditor.ConsoleWindow"); Select(Obj("@Managers")); Next(45, 2); break;
            case 45: Capture("10-ddol"); Next(46); break;
            case 46: EditorApplication.ExitPlaymode(); Next(47, 3); break;

            case 47: // 씬에 @Managers 가 없을 때
                Undo.DestroyObjectImmediate(Obj("@Managers"));
                ClearConsole();
                EditorApplication.EnterPlaymode();
                Next(48, 3); break;
            case 48: ShowWindow("UnityEditor.ConsoleWindow"); Select(Obj("@Managers")); Next(49, 2); break;
            case 49: Capture("11-ddol-auto"); Next(50); break;
            case 50: EditorApplication.ExitPlaymode(); Next(51, 3); break;
            case 51:
                if (Obj("@Managers") == null) CreateManagersObject();
                Save();
                Next(52, 1); break;

            case 52: // 매니저가 두 개일 때
            {
                var dup = Object.Instantiate(Obj("@Managers"));
                dup.name = "@Managers (1)";
                Undo.RegisterCreatedObjectUndo(dup, "Duplicate");
                ClearConsole();
                EditorApplication.EnterPlaymode();
                Next(53, 3); break;
            }
            case 53: ShowWindow("UnityEditor.ConsoleWindow"); Select(Obj("@Managers")); Next(54, 2); break;
            case 54: Capture("12-duplicate"); Next(55); break;
            case 55: EditorApplication.ExitPlaymode(); Next(56, 3); break;
            case 56:
            {
                var dup = Obj("@Managers (1)");
                if (dup != null) Undo.DestroyObjectImmediate(dup);
                Save();
                Next(57, 1); break;
            }

            // --- 파트 3: 도메인 리로드와 static ---
            case 57:
                CopySrc("PlayCounter_v1.cs", CounterPath);
                CopySrc("FakeNullProbe.cs", ProbePath);
                AssetDatabase.Refresh();
                Next(58, 12); break;
            case 58:
                AddScript(Obj("HelloObject"), CounterPath);
                AddScript(Obj("HelloObject"), ProbePath);
                Save();
                ClearConsole();
                Log("counter v1 play 1");
                EditorApplication.EnterPlaymode();
                Next(59, 3); break;
            case 59: EditorApplication.ExitPlaymode(); Next(60, 3); break;
            case 60: Log("counter v1 play 2"); EditorApplication.EnterPlaymode(); Next(61, 3); break;
            case 61: ShowWindow("UnityEditor.ConsoleWindow"); Select(Obj("HelloObject")); Next(62, 1.5); break;
            case 62: Capture("13-counter-v1"); Next(63); break;
            case 63: EditorApplication.ExitPlaymode(); Next(64, 3); break;

            case 64:
                CopySrc("PlayCounter.cs", CounterPath);
                AssetDatabase.Refresh();
                Next(65, 12); break;
            case 65: ClearConsole(); Log("counter fixed play 1"); EditorApplication.EnterPlaymode(); Next(66, 3); break;
            case 66: EditorApplication.ExitPlaymode(); Next(67, 3); break;
            case 67: Log("counter fixed play 2"); EditorApplication.EnterPlaymode(); Next(68, 3); break;
            case 68: ShowWindow("UnityEditor.ConsoleWindow"); Select(Obj("HelloObject")); Next(69, 1.5); break;
            case 69: Capture("14-counter-fixed"); Next(70); break;
            case 70: EditorApplication.ExitPlaymode(); Next(71, 3); break;
            case 71:
                RemoveScript(Obj("HelloObject"), CounterPath);
                RemoveScript(Obj("HelloObject"), ProbePath);
                Save();
                AssetDatabase.DeleteAsset(ProbePath);
                Next(72, 12); break;

            // --- 직접 해 보기: Find 와 Instance 비교 ---
            case 72:
                CopySrc("FindBenchmark.cs", BenchPath);
                AssetDatabase.Refresh();
                Next(73, 12); break;
            case 73:
                AddScript(Obj("HelloObject"), BenchPath);
                Save();
                ClearConsole();
                EditorApplication.EnterPlaymode();
                Next(74, 5); break;
            case 74: ShowWindow("UnityEditor.ConsoleWindow"); Select(Obj("HelloObject")); Next(75, 1.5); break;
            case 75: Capture("15-benchmark"); Next(76); break;
            case 76: EditorApplication.ExitPlaymode(); Next(77, 3); break;
            case 77:
                RemoveScript(Obj("HelloObject"), BenchPath);
                Save();
                Next(78, 1); break;

            // --- Project Settings > Editor (Enter Play Mode Settings) ---
            case 78:
                DockNextTo("UnityEditor.ProjectSettingsWindow", "UnityEditor.InspectorWindow");
                SettingsService.OpenProjectSettings("Project/Editor");
                Next(79, 4); break;
            case 79: Capture("16-project-settings-editor"); Next(80); break;
            case 80:
            {
                var w = Resources.FindObjectsOfTypeAll(EditorType("UnityEditor.ProjectSettingsWindow"))
                    .Cast<EditorWindow>().FirstOrDefault();
                if (w != null) w.Close();
                ShowWindow("UnityEditor.ProjectBrowser");
                Select(Obj("HelloObject"));
                Describe(Obj("HelloObject"));
                Describe(Obj("MyCube"));
                Describe(Obj("@Managers"));
                Save();
                Next(999, 2); break;
            }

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
        EditorApplication.update -= Tick;
    }
}
