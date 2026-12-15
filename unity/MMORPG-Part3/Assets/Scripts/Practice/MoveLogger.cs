using UnityEngine;

// 움직이다 멈출 때마다 얼마나 움직였는지 Console에 찍어요
public class MoveLogger : MonoBehaviour
{
    Vector3 _last;
    int _frames;
    float _time;
    float _distance;

    void Start()
    {
        _last = transform.position;
    }

    // LateUpdate는 모든 Update가 끝난 뒤에 불려요
    void LateUpdate()
    {
        float step = Vector3.Distance(transform.position, _last);
        if (step > 0f)
        {
            _frames++;
            _time += Time.deltaTime;
            _distance += step;
        }
        else if (_frames > 0)
        {
            Debug.Log($"{_frames}프레임, {_time:F2}초 동안 " +
                      $"{_distance:F2}만큼 움직였어요. " +
                      $"위치 {transform.position}");
            _frames = 0;
            _time = 0f;
            _distance = 0f;
        }
        _last = transform.position;
    }
}
