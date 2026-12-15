using UnityEngine;

// 회전한 Player를 기준으로 월드 방향과 로컬 방향을 비교해요
public class SpaceCheck : MonoBehaviour
{
    void Start()
    {
        Debug.Log($"Player 회전 {transform.eulerAngles}");

        // 로컬 앞(0, 0, 1)이 월드에서는 어느 쪽일까요?
        Vector3 localForward = Vector3.forward;
        Debug.Log("TransformDirection(forward) = " +
                  transform.TransformDirection(localForward));
        Debug.Log($"transform.forward = {transform.forward}");

        // 월드 앞(0, 0, 1)은 Player에게 어느 쪽일까요?
        Debug.Log("InverseTransformDirection(forward) = " +
                  transform.InverseTransformDirection(Vector3.forward));

        // 자식의 Position은 부모 기준(로컬)이에요
        Transform visor = transform.Find("Visor");
        Debug.Log($"Visor localPosition {visor.localPosition}, " +
                  $"position {visor.position}");
    }
}
