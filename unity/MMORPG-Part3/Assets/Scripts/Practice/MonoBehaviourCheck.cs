using System;
using UnityEngine;

public class MonoBehaviourCheck : MonoBehaviour
{
    void Start()
    {
        // Rotator부터 부모 클래스를 하나씩 따라 올라가요
        for (Type t = typeof(Rotator); t != null; t = t.BaseType)
            Debug.Log(t.FullName);

        // 컴포넌트를 new로 만들면 어떻게 될까요?
        Rotator r = new Rotator();
        Debug.Log($"r == null : {r == null}");
    }
}
