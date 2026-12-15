using UnityEngine;
using UnityEngine.InputSystem;

// 같은 WASD 입력을 예전 방식과 새 방식으로 읽어서 비교해요
public class InputCompare : MonoBehaviour
{
    InputAction _move;
    Vector2 _last;

    void Start()
    {
        // 새 방식 2: "Move"라는 액션을 만들고 WASD를 묶어요
        _move = new InputAction("Move", InputActionType.Value);
        _move.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        _move.Enable();
    }

    void Update()
    {
        // 액션 값이 바뀐 프레임에만 찍어요
        Vector2 move = _move.ReadValue<Vector2>();
        if (move == _last)
            return;
        _last = move;

        // 예전 방식: Input 클래스에 키 이름, 축 이름으로 물어봐요
        bool oldW = Input.GetKey(KeyCode.W);
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        // 새 방식 1: 키보드 장치에 직접 물어봐요
        bool newW = Keyboard.current.wKey.isPressed;

        Debug.Log($"예전 GetKey(W) {oldW}, GetAxisRaw ({h}, {v})");
        Debug.Log($"새 wKey {newW}, Move 액션 {move}");
    }

    void OnDestroy()
    {
        _move.Disable();
        _move.Dispose();
    }
}
