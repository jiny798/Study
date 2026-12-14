using System.Diagnostics;
using UnityEngine;
using Debug = UnityEngine.Debug;

public class FindBenchmark : MonoBehaviour
{
    const int Count = 100000;

    void Start()
    {
        var sw = Stopwatch.StartNew();
        for (int i = 0; i < Count; i++)
            GameObject.Find("@Managers");
        long findMs = sw.ElapsedMilliseconds;

        sw.Restart();
        for (int i = 0; i < Count; i++)
            _ = Managers.Instance;
        long instanceMs = sw.ElapsedMilliseconds;

        Debug.Log($"Find {Count}번: {findMs}ms");
        Debug.Log($"Instance {Count}번: {instanceMs}ms");
    }
}
