using UnityEngine;

public class PlayCounter : MonoBehaviour
{
    static int s_playCount;

    void Start()
    {
        s_playCount++;
        Debug.Log($"플레이 {s_playCount}번째");
    }

    // 플레이를 시작할 때마다 (씬을 불러오기 전에) 한 번 불려요
    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        s_playCount = 0;
    }
}
