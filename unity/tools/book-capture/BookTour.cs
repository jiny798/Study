// 블로그 글용 Unity 에디터 자동 조작 + 캡처 요청 스크립트 (1편에서 실제로 쓴 버전)
//
// 쓰는 법 (자세한 순서는 unity/HANDOVER.md 의 "화면 캡처" 참고)
//   1. 이 파일을 <프로젝트>/Assets/Editor/BookCapture/BookTour.cs 로 복사해요.
//   2. Dir(캡처 저장 폴더)와 Run() 안의 단계를 이번 편에 맞게 고쳐요.
//   3. capture-on-request.ps1 을 먼저 띄워 두고, 에디터를 이렇게 실행해요.
//        Unity.exe -projectPath <프로젝트> -executeMethod BookTour.Begin
//   4. 끝나면 Dir 에 tour.finished 가 생겨요. 에디터를 닫고
//      Assets/Editor/BookCapture 폴더(.meta 포함)를 꼭 지운 뒤 커밋해요.
//
// 동작 원리
//   - EditorApplication.update 에서 단계(step)를 하나씩 실행하는 상태 머신이에요.
//   - 스크립트를 고치면 컴파일과 도메인 리로드가 일어나서 static 값이 사라지므로,
//     진행 상태는 SessionState 에 저장하고 [InitializeOnLoad] 에서 다시 이어 가요.
//   - Capture("이름") 은 Dir/이름.req 파일을 만들고, 감시 스크립트가 창을 찍은 뒤
//     이름.done 을 만들 때까지 기다려요.
//
// 1편에서 겪은 점
//   - LoadWindowLayout 을 부르면 창이 최대화돼서 그 뒤 캡처 크기가 바뀌어요 (1600x900 → 1934x1039).
//   - 스크립트 파일을 고친 직후에 Selection 을 바꾸면 도메인 리로드 때문에 선택이 풀려요.
//     파일 변경 → 10초 정도 기다림 → 선택 → 캡처 순서로 해야 해요 (case 100~105 참고).
//   - AddComponent 직후 3초 뒤 캡처에서는 Inspector 가 아직 새 컴포넌트를 그리지 않았어요.
//     다음에는 더 오래 기다리거나, 에디터를 다시 열어 선택한 상태로 찍어요 (case 100~ 방식).
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class BookTour
{
    const string Dir = @"F:\study\captures\ch01";   // 편마다 바꿔요
    const string StepKey = "BookTour.Step";
    const string WaitKey = "BookTour.WaitUntil";
    const string PendingKey = "BookTour.Pending";

    const string ScenePath = "Assets/Scenes/SampleScene.unity";
    const string ScriptPath = "Assets/Scripts/HelloUnity.cs";

    const string TemplateCode =
        "using UnityEngine;\n\n" +
        "public class HelloUnity : MonoBehaviour\n{\n" +
        "    // Start is called once before the first execution of Update after the MonoBehaviour is created\n" +
        "    void Start()\n    {\n        \n    }\n\n" +
        "    // Update is called once per frame\n" +
        "    void Update()\n    {\n        \n    }\n}\n";
    const string FinalCode =
        "using UnityEngine;\n\n" +
        "public class HelloUnity : MonoBehaviour\n{\n" +
        "    void Start()\n    {\n        Debug.Log(\"Hello Unity\");\n    }\n}\n";

    static BookTour()
    {
        if (SessionState.GetInt(StepKey, 0) > 0)
            EditorApplication.update += Tick;
    }

    // 1편 전체 순서
    public static void Begin() => StartAt(1, "begin");

    // 스크립트 화면만 다시 찍기 (템플릿 상태 → 최종 코드 상태)
    public static void BeginScriptShots() => StartAt(100, "begin script shots");

    static void StartAt(int step, string message)
    {
        Directory.CreateDirectory(Dir);
        Log(message);
        SessionState.SetInt(StepKey, step);
        Wait(8);   // 에디터가 다 뜰 때까지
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
        UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
        File.WriteAllText(Path.Combine(Dir, name + ".req"), name);
        SessionState.SetString(PendingKey, name);
        Log("request " + name);
    }

    static Type EditorType(string name) => typeof(EditorWindow).Assembly.GetType(name);

    static void SelectScript()
    {
        var s = AssetDatabase.LoadAssetAtPath<MonoScript>(ScriptPath);
        Selection.activeObject = s;
        EditorGUIUtility.PingObject(s);
    }

    static void Run(int step)
    {
        switch (step)
        {
            case 1: // 3D 템플릿처럼 Main Camera, Directional Light 가 있는 기본 씬 준비
                if (!File.Exists(ScenePath))
                {
                    Directory.CreateDirectory("Assets/Scenes");
                    var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                    EditorSceneManager.SaveScene(scene, ScenePath);
                    AssetDatabase.Refresh();
                }
                else EditorSceneManager.OpenScene(ScenePath);
                Selection.activeObject = null;
                Next(2, 4); break;

            case 2: Capture("01-default-layout"); Next(3); break;

            case 3: // 레이아웃 바꾸기 (창이 최대화됨)
                EditorUtility.LoadWindowLayout(
                    EditorApplication.applicationContentsPath + "/Resources/Layouts/2 by 3.wlt");
                Next(4, 4); break;

            case 4: Capture("02-layout-2by3"); Next(5); break;

            case 5:
                var go = new GameObject("HelloObject");
                Undo.RegisterCreatedObjectUndo(go, "Create HelloObject");
                Selection.activeGameObject = go;
                Next(6, 3); break;

            case 6: Capture("03-create-empty"); Next(7); break;

            case 7: // MonoBehaviour Script 템플릿 그대로 만든 상태
                Directory.CreateDirectory("Assets/Scripts");
                File.WriteAllText(ScriptPath, TemplateCode);
                AssetDatabase.Refresh();
                Next(8, 3); break;

            case 8: SelectScript(); Next(9, 3); break;   // 리로드 때문에 선택이 풀렸음

            case 9: Capture("04-script-created"); Next(10); break;

            case 10: // Start 에서 Hello Unity 를 찍는 코드로 바꾼다
                File.WriteAllText(ScriptPath, FinalCode);
                AssetDatabase.Refresh();
                Next(11, 3); break;

            case 11: SelectScript(); Next(12, 3); break;

            case 12: Capture("05-script-code"); Next(13); break;

            case 13:
                var obj = GameObject.Find("HelloObject");
                var script = AssetDatabase.LoadAssetAtPath<MonoScript>(ScriptPath);
                Undo.AddComponent(obj, script.GetClass());
                EditorSceneManager.MarkSceneDirty(obj.scene);
                Selection.activeGameObject = obj;
                Next(14, 3); break;   // 3초로는 Inspector 가 갱신되지 않았음

            case 14: Capture("06-component-attached"); Next(15); break;

            case 15: // Console 을 Project 창 옆 탭으로 열고 비운다 (내부 타입이라 리플렉션 사용)
                var consoleType = EditorType("UnityEditor.ConsoleWindow");
                var projectType = EditorType("UnityEditor.ProjectBrowser");
                var getWindow = typeof(EditorWindow).GetMethods(BindingFlags.Public | BindingFlags.Static)
                    .First(m => m.Name == "GetWindow" && m.IsGenericMethodDefinition
                             && m.GetParameters().Length == 1
                             && m.GetParameters()[0].ParameterType == typeof(Type[]));
                getWindow.MakeGenericMethod(consoleType).Invoke(null, new object[] { new[] { projectType } });
                EditorType("UnityEditor.LogEntries").GetMethod("Clear", BindingFlags.Static | BindingFlags.Public)
                    .Invoke(null, null);
                Next(16, 2); break;

            case 16: EditorApplication.EnterPlaymode(); Next(17, 4); break;

            case 17:
                var console = Resources.FindObjectsOfTypeAll(EditorType("UnityEditor.ConsoleWindow"))
                    .Cast<EditorWindow>().FirstOrDefault();
                if (console != null) console.Show();
                Selection.activeGameObject = GameObject.Find("HelloObject");
                Next(18, 2); break;

            case 18: Capture("07-play-console"); Next(19); break;

            case 19: EditorApplication.ExitPlaymode(); Next(20, 3); break;

            case 20: Selection.activeGameObject = GameObject.Find("HelloObject"); Next(21, 2); break;

            case 21: Capture("08-before-save"); Next(22); break;

            case 22: EditorSceneManager.SaveOpenScenes(); Next(23, 3); break;

            case 23: Capture("09-after-save"); Next(999); break;

            // --- 스크립트 화면 다시 찍기: 파일 변경 → 10초 대기 → 선택 → 캡처 ---
            case 100:
                File.WriteAllText(ScriptPath, TemplateCode);
                AssetDatabase.Refresh();
                Next(101, 10); break;
            case 101: SelectScript(); Next(102, 3); break;
            case 102: Capture("04-script-template"); Next(103); break;
            case 103:
                File.WriteAllText(ScriptPath, FinalCode);
                AssetDatabase.Refresh();
                Next(104, 10); break;
            case 104: SelectScript(); Next(105, 3); break;
            case 105: Capture("05-script-final"); Next(106); break;
            case 106:
                Selection.activeGameObject = GameObject.Find("HelloObject");
                EditorSceneManager.SaveOpenScenes();
                Next(999, 1); break;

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
