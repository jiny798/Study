using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float _speed = 10f;
    [SerializeField] float _turnSpeed = 10f;

    void Start()
    {
        // 두 번 구독되지 않게 먼저 빼고 다시 넣어요
        Managers.Input.KeyAction -= OnKeyboard;
        Managers.Input.KeyAction += OnKeyboard;
    }

    // 키가 하나라도 눌린 프레임에만 InputManager가 불러 줘요
    void OnKeyboard()
    {
        Vector3 dir = Vector3.zero;
        if (Input.GetKey(KeyCode.W)) dir += Vector3.forward;
        if (Input.GetKey(KeyCode.S)) dir += Vector3.back;
        if (Input.GetKey(KeyCode.A)) dir += Vector3.left;
        if (Input.GetKey(KeyCode.D)) dir += Vector3.right;

        // WASD가 아닌 키만 눌렸으면 할 일이 없어요
        if (dir == Vector3.zero)
            return;
        dir = dir.normalized;

        // 가려는 쪽을 향해 조금씩 돌아요
        Quaternion target = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(
            transform.rotation, target, _turnSpeed * Time.deltaTime);

        // 이동은 월드 기준으로 해요
        transform.position += dir * _speed * Time.deltaTime;
    }
}
