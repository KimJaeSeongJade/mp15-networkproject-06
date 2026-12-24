using UnityEngine;

// 광산 위 수레를 모서리가 둥근 네모 궤도를 따라 계속 돌린다. 궤도 중심은 부모의 원점이다.
public class TrackLoopMotion : MonoBehaviour
{
    [SerializeField] Vector2 halfSize = new Vector2(7f, 10f);
    [SerializeField] float cornerRadius = 3.6f;
    [SerializeField] float speed = 3f;
    [SerializeField] float startDistance;

    void Update() => Place(startDistance + Time.time * speed);

    // 오른쪽 변 가운데에서 출발해 위에서 볼 때 반시계 방향으로 돈다.
    public void Place(float distance)
    {
        float x = halfSize.x - cornerRadius, z = halfSize.y - cornerRadius;
        float arc = cornerRadius * Mathf.PI / 2;
        float d = Mathf.Repeat(distance, 4 * (x + z + arc));

        // 네 변마다 직선 하나와 모서리 하나를 지난다.
        for (int side = 0; ; side++)
        {
            float along = side % 2 == 0 ? z : x, across = side % 2 == 0 ? x : z;
            Quaternion turn = Quaternion.Euler(0, -90 * side, 0);
            if (d < 2 * along)
            {
                Set(turn, new Vector3(across + cornerRadius, 0, d - along), 0);
                return;
            }
            d -= 2 * along;
            if (d < arc || side == 3)
            {
                float a = d / cornerRadius;
                Set(turn, new Vector3(across + cornerRadius * Mathf.Cos(a), 0, along + cornerRadius * Mathf.Sin(a)), -a * Mathf.Rad2Deg);
                return;
            }
            d -= arc;
        }
    }

    void Set(Quaternion turn, Vector3 position, float yaw)
    {
        transform.localPosition = turn * position;
        transform.localRotation = turn * Quaternion.Euler(0, yaw, 0);
    }
}
