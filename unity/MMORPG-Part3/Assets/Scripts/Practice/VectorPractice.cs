using UnityEngine;

public class VectorPractice : MonoBehaviour
{
    void Start()
    {
        // 1. 위치 + 이동량 = 새 위치
        MyVector pos = new MyVector(1f, 0f, 2f);
        MyVector move = new MyVector(0f, 0f, 3f);
        Debug.Log($"위치 {pos} + 이동량 {move} = {pos + move}");

        // 2. 목적지 - 내 위치 = 방향 벡터
        MyVector me = new MyVector(1f, 0f, 1f);
        MyVector target = new MyVector(4f, 0f, 5f);
        MyVector dir = target - me;
        Debug.Log($"방향 {dir}, 길이 {dir.magnitude}");

        // 3. 길이를 1로 맞추면 순수한 방향만 남아요
        MyVector unit = dir.normalized;
        Debug.Log($"normalized {unit}, 길이 {unit.magnitude}");

        // 4. 방향 * 속도 * 시간 = 이번에 움직일 양
        Debug.Log($"0.5초 동안 속도 10으로: {unit * 10f * 0.5f}");

        // 5. 같은 계산을 Vector3로
        Vector3 d = new Vector3(4f, 0f, 5f) - new Vector3(1f, 0f, 1f);
        Debug.Log($"Vector3: {d}, magnitude {d.magnitude}, " +
                  $"normalized {d.normalized}");

        // 6. 길이가 0인 벡터를 normalized 하면?
        Debug.Log($"Vector3.zero.normalized = {Vector3.zero.normalized}");
    }
}
