using System;
using UnityEngine;

// MonoBehaviour가 아닌 일반 C# 클래스예요
// Managers가 하나 만들어 들고 있다가 매 프레임 불러 줘요
public class InputManager
{
    // 키 입력이 있을 때 불러 줄 함수들을 담아 둬요
    public Action KeyAction = null;

    public void OnUpdate()
    {
        // 아무 키도 안 눌렸으면 할 일이 없어요
        if (Input.anyKey == false)
            return;

        KeyAction?.Invoke();
    }
}
