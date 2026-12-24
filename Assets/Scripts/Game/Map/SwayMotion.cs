using UnityEngine;

// 피에로·간판을 제자리에서 좌우로 까딱까딱 흔든다.
public class SwayMotion : MonoBehaviour
{
    [SerializeField] float degrees = 10f;
    [SerializeField] float swingsPerSecond = .5f;

    Quaternion rest;

    void Awake() => rest = transform.rotation;

    void Update()
    {
        float angle = Mathf.Sin(Time.time * swingsPerSecond * 2 * Mathf.PI) * degrees;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward) * rest;
    }
}
