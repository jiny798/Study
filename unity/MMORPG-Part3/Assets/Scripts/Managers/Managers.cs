using UnityEngine;

public class Managers : MonoBehaviour
{
    static Managers s_instance;

    // 어디서든 Managers.Instance로 꺼내 써요
    public static Managers Instance
    {
        get
        {
            Init();
            return s_instance;
        }
    }

    // 세부 매니저는 일반 C# 클래스라서 new로 만들어 들고 있어요
    InputManager _input = new InputManager();

    // Managers.Input으로 어디서든 꺼내 써요
    public static InputManager Input => Instance._input;

    void Update()
    {
        // 매 프레임 입력을 확인해서 구독한 함수들을 불러 줘요
        _input.OnUpdate();
    }

    void Awake()
    {
        if (s_instance == null)
        {
            s_instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (s_instance != this)
        {
            // 이미 매니저가 있으면 나중에 생긴 쪽을 지워요
            Debug.LogWarning($"{name}: 매니저가 이미 있어서 지웠어요");
            Destroy(gameObject);
        }
    }

    static void Init()
    {
        if (s_instance != null)
            return;

        // 씬에 놓아 둔 @Managers를 찾고, 없으면 새로 만들어요
        GameObject go = GameObject.Find("@Managers");
        if (go == null)
            go = new GameObject("@Managers");

        Managers mgr = go.GetComponent<Managers>();
        if (mgr == null)
            mgr = go.AddComponent<Managers>();

        s_instance = mgr;
        DontDestroyOnLoad(go);   // 씬이 바뀌어도 지워지지 않아요
    }

    // 도메인 리로드를 건너뛰는 설정에서도
    // 플레이를 시작할 때마다 static 값을 비워요
    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        s_instance = null;
    }
}
