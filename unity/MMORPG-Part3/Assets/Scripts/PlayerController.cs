using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float _speed = 10f;

    void Update()
    {
        // 누른 키들을 모아 방향 하나로 만들어요
        Vector3 dir = Vector3.zero;
        if (Input.GetKey(KeyCode.W)) dir += Vector3.forward;
        if (Input.GetKey(KeyCode.S)) dir += Vector3.back;
        if (Input.GetKey(KeyCode.A)) dir += Vector3.left;
        if (Input.GetKey(KeyCode.D)) dir += Vector3.right;

        // 대각선이라고 더 빨라지지 않게 길이를 1로 맞춰요
        dir = dir.normalized;

        // Translate는 플레이어가 바라보는 방향(로컬)을 기준으로 움직여요
        transform.Translate(dir * _speed * Time.deltaTime);
    }
}
