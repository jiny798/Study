using UnityEngine;

// Vector3가 속에서 하는 일을 흉내 내 본 구조체예요
public struct MyVector
{
    public float x;
    public float y;
    public float z;

    public MyVector(float x, float y, float z)
    {
        this.x = x;
        this.y = y;
        this.z = z;
    }

    // 피타고라스 정리로 길이를 구해요
    public float magnitude => Mathf.Sqrt(x * x + y * y + z * z);

    // 방향은 그대로 두고 길이만 1로 맞춰요
    public MyVector normalized =>
        new MyVector(x / magnitude, y / magnitude, z / magnitude);

    public static MyVector operator +(MyVector a, MyVector b) =>
        new MyVector(a.x + b.x, a.y + b.y, a.z + b.z);

    public static MyVector operator -(MyVector a, MyVector b) =>
        new MyVector(a.x - b.x, a.y - b.y, a.z - b.z);

    public static MyVector operator *(MyVector a, float d) =>
        new MyVector(a.x * d, a.y * d, a.z * d);

    public override string ToString() => $"({x:F2}, {y:F2}, {z:F2})";
}
