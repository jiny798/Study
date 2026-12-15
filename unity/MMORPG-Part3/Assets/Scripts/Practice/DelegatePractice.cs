using System;
using UnityEngine;

public class DelegatePractice : MonoBehaviour
{
    // 함수를 담아 두는 변수예요. 여러 개를 담을 수 있어요
    Action _onKey;

    void Hello() => Debug.Log("Hello가 불렸어요");
    void Bye() => Debug.Log("Bye가 불렸어요");

    void Start()
    {
        _onKey += Hello;
        _onKey += Bye;
        Debug.Log("--- Hello, Bye를 구독하고 Invoke");
        _onKey.Invoke();

        _onKey += Hello;   // 실수로 한 번 더
        Debug.Log("--- Hello를 한 번 더 구독하고 Invoke");
        _onKey.Invoke();

        _onKey -= Hello;
        _onKey -= Hello;
        _onKey -= Hello;   // 없는 함수를 빼도 오류는 안 나요
        Debug.Log("--- Hello를 세 번 빼고 Invoke");
        _onKey.Invoke();

        _onKey -= Bye;
        Debug.Log($"--- Bye까지 빼면 null일까요? {_onKey == null}");
        _onKey?.Invoke();   // null이면 아무것도 안 해요
    }
}
