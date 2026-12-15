using UnityEngine;

public class Chaser : MonoBehaviour
{
    [SerializeField] Transform _target;
    [SerializeField] float _speed = 3f;
    [SerializeField] float _stopDistance = 1.5f;

    void Update()
    {
        // 목적지 - 내 위치 = 목적지를 향하는 방향 벡터
        Vector3 toTarget = _target.position - transform.position;
        toTarget.y = 0f;   // 높이 차이는 무시해요

        // 충분히 가까우면 멈춰요
        if (toTarget.magnitude < _stopDistance)
            return;

        // 방향만 남기고(normalized) 속도와 시간을 곱해요
        transform.position +=
            toTarget.normalized * _speed * Time.deltaTime;
    }
}
