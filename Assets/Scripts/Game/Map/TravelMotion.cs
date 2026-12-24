using UnityEngine;

// 기차·수레·회전초를 정해진 길을 따라 움직인다. 씬에 놓인 자리는 길의 startFraction 지점이다.
public class TravelMotion : MonoBehaviour
{
    [SerializeField] Vector3 travel = Vector3.right * 50f;
    [SerializeField] float speed = 8f;
    [SerializeField] float pauseSeconds = 2f;
    [SerializeField, Range(0, 1)] float startFraction = .5f;
    [SerializeField] bool pingPong;
    [SerializeField] float rollRadius;

    Vector3 from;
    Quaternion rest;

    void Awake()
    {
        from = transform.position - travel * startFraction;
        rest = transform.rotation;
    }

    void Update()
    {
        float length = travel.magnitude;
        float leg = length / speed + pauseSeconds;
        float t = Time.time + startFraction * length / speed;
        float part = Mathf.Clamp01(Mathf.Repeat(t, leg) * speed / length);
        if (pingPong && Mathf.FloorToInt(t / leg) % 2 == 1) part = 1 - part;
        Vector3 position = from + travel * part;
        if (rollRadius > 0)
        {
            float distance = length * part;
            position.y += Mathf.Abs(Mathf.Sin(distance * .45f)) * .7f;
            transform.rotation = Quaternion.AngleAxis(distance / rollRadius * Mathf.Rad2Deg, Vector3.Cross(Vector3.up, travel)) * rest;
        }
        transform.position = position;
    }
}
