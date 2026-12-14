using UnityEngine;

public class Rotator : MonoBehaviour
{
    // [SerializeField]를 붙이면 private 변수도 Inspector에 보여요
    [SerializeField] float _degreesPerSecond = 90f;

    void Update()
    {
        // 1초에 _degreesPerSecond도씩 Y축을 기준으로 돌아요
        transform.Rotate(0f, _degreesPerSecond * Time.deltaTime, 0f);
    }
}
