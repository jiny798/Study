using UnityEngine;

public class ManagersTest : MonoBehaviour
{
    void Start()
    {
        Managers mgr = Managers.Instance;
        Debug.Log($"Instance로 꺼냈어요: {mgr.name}");
    }
}
