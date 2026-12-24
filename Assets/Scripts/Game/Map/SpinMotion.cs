using UnityEngine;

// 풍차 날개, 광산 수레 고리처럼 제자리에서 계속 도는 것.
public class SpinMotion : MonoBehaviour
{
    [SerializeField] Vector3 axis = Vector3.up;
    [SerializeField] float degreesPerSecond = 20f;

    void Update() => transform.Rotate(axis, degreesPerSecond * Time.deltaTime, Space.Self);
}
