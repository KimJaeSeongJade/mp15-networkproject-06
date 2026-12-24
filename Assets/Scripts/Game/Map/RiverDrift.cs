using UnityEngine;

// 페인트통을 레일(path)을 따라 옮긴다. 끝에 닿으면 처음으로 돌아간다. path는 부모 기준 좌표라 맵을 옮겨 놓아도 된다.
public class RiverDrift : MonoBehaviour
{
    [SerializeField] Vector3[] path;
    [SerializeField] float speed = 1.6f;
    [SerializeField] float startDistance;
    [SerializeField] float turnDegreesPerSecond = 8f;

    float length;

    void Awake()
    {
        for (int i = 1; i < path.Length; i++) length += Vector3.Distance(path[i - 1], path[i]);
    }

    void Update()
    {
        float d = Mathf.Repeat(startDistance + Time.time * speed, length);
        int i = 1;
        while (i < path.Length - 1 && d > Vector3.Distance(path[i - 1], path[i]))
        {
            d -= Vector3.Distance(path[i - 1], path[i]);
            i++;
        }

        Vector3 position = Vector3.MoveTowards(path[i - 1], path[i], d);
        position.y += Mathf.Sin(Time.time * 1.3f + startDistance) * .05f;
        transform.localPosition = position;
        transform.localRotation = Quaternion.Euler(0, startDistance * 40 + Time.time * turnDegreesPerSecond, 0);
    }
}
