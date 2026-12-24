using UnityEngine;

// 강물과 폭포의 물결 무늬를 한 방향으로 흘려보낸다.
public class WaterFlow : MonoBehaviour
{
    [SerializeField] Vector2 tilesPerSecond = new Vector2(0f, .1f);

    static readonly int BaseMapST = Shader.PropertyToID("_BaseMap_ST");
    Renderer target;
    MaterialPropertyBlock block;

    void Awake()
    {
        target = GetComponent<Renderer>();
        block = new MaterialPropertyBlock();
    }

    void Update()
    {
        Vector2 offset = tilesPerSecond * Time.time;
        block.SetVector(BaseMapST, new Vector4(1, 1, Mathf.Repeat(offset.x, 1), Mathf.Repeat(offset.y, 1)));
        target.SetPropertyBlock(block);
    }
}
