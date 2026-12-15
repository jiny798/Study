using UnityEngine;

// Q, E를 누를 때마다 제자리에서 90도씩 돌아요
public class TurnInPlace : MonoBehaviour
{
    void Start()
    {
        Managers.Input.KeyAction -= OnKeyboard;
        Managers.Input.KeyAction += OnKeyboard;
    }

    void OnKeyboard()
    {
        if (Input.GetKeyDown(KeyCode.Q))
            Turn(-90f);
        if (Input.GetKeyDown(KeyCode.E))
            Turn(90f);
    }

    void Turn(float degrees)
    {
        transform.Rotate(0f, degrees, 0f);
        Debug.Log($"{degrees}도 돌았어요. Y {transform.eulerAngles.y}");
    }
}
