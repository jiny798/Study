using UnityEngine;

public class RotationPractice : MonoBehaviour
{
    void Start()
    {
        // 1. Inspector의 Rotation은 각도, 코드의 rotation은 Quaternion
        transform.eulerAngles = new Vector3(0f, 90f, 0f);
        Debug.Log($"eulerAngles {transform.eulerAngles}");
        Debug.Log($"rotation {transform.rotation}");

        // 2. 각도는 0 ~ 360 사이로 정리돼서 돌아와요
        transform.eulerAngles = new Vector3(0f, -90f, 0f);
        Debug.Log($"-90을 넣으면 {transform.eulerAngles}");
        transform.eulerAngles = new Vector3(0f, 450f, 0f);
        Debug.Log($"450을 넣으면 {transform.eulerAngles}");

        // 3. Quaternion을 방향 벡터에 곱하면 그 벡터가 돌아가요
        Quaternion turnRight = Quaternion.Euler(0f, 90f, 0f);
        Debug.Log($"앞을 오른쪽으로 90도: {turnRight * Vector3.forward}");

        // 4. Quaternion끼리 곱하면 차례로 돈 결과예요
        Quaternion twice = turnRight * turnRight;
        Debug.Log($"90도를 두 번: {twice.eulerAngles}");

        // 5. 짐벌 락: X가 90도면 Y와 Z가 같은 쪽으로 돌려요
        Quaternion a = Quaternion.Euler(90f, 30f, 0f);
        Quaternion b = Quaternion.Euler(90f, 0f, -30f);
        Debug.Log($"(90, 30, 0)과 (90, 0, -30)의 차이 " +
                  $"{Quaternion.Angle(a, b)}도");
        Quaternion c = Quaternion.Euler(0f, 30f, 0f);
        Quaternion d = Quaternion.Euler(0f, 0f, -30f);
        Debug.Log($"(0, 30, 0)과 (0, 0, -30)의 차이 " +
                  $"{Quaternion.Angle(c, d)}도");

        // 6. 방향을 주면 그쪽을 바라보는 회전을 만들어 줘요
        Quaternion lookRight = Quaternion.LookRotation(Vector3.right);
        Quaternion lookBack = Quaternion.LookRotation(Vector3.back);
        Debug.Log($"LookRotation(right) {lookRight.eulerAngles}, " +
                  $"LookRotation(back) {lookBack.eulerAngles}");

        // 7. 길이 0인 방향은 바라볼 수 없어요
        Quaternion zero = Quaternion.LookRotation(Vector3.zero);
        Debug.Log($"LookRotation(zero) {zero.eulerAngles}");

        transform.rotation = Quaternion.identity;   // 원래대로
    }
}
