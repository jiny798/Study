using UnityEngine;

// 돌다가 멈출 때마다 Y축으로 몇 도를 얼마 동안 돌았는지 찍어요
public class TurnLogger : MonoBehaviour
{
    float _lastY;
    int _frames;
    float _time;
    float _angle;

    void Start()
    {
        _lastY = transform.eulerAngles.y;
    }

    void LateUpdate()
    {
        // 지난 프레임과 이번 프레임의 Y 차이 (359도와 1도는 2도 차이)
        float y = transform.eulerAngles.y;
        float step = Mathf.Abs(Mathf.DeltaAngle(_lastY, y));
        _lastY = y;

        if (step > 0.0001f)
        {
            _frames++;
            _time += Time.deltaTime;
            _angle += step;
            return;
        }
        if (_frames == 0)
            return;

        Debug.Log($"{_frames}프레임, {_time:F2}초 동안 " +
                  $"{_angle:F1}도 돌았어요. Y {y:F1}");
        _frames = 0;
        _time = 0f;
        _angle = 0f;
    }
}
