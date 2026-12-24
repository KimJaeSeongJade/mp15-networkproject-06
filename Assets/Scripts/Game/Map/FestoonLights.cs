using UnityEngine;

// 축제 줄: 전구 불빛을 줄을 따라 흘려보내고(텍스처 세로 이동) 줄을 살짝 흔든다.
public class FestoonLights : MonoBehaviour
{
    static readonly int BaseMapST = Shader.PropertyToID("_BaseMap_ST");
    static readonly int Scroll = Shader.PropertyToID("_Scroll");

    [SerializeField] Renderer bulbs;
    [SerializeField] Renderer glow;
    [SerializeField] Vector3 axis = Vector3.right;
    [SerializeField] float swayDegrees = 5f;
    [SerializeField] float cyclesPerSecond = 1f;

    MaterialPropertyBlock block;
    Quaternion rest;
    float phase;

    void Awake()
    {
        block = new MaterialPropertyBlock();
        rest = transform.localRotation;
        phase = transform.position.x * .37f + transform.position.z * .53f;
    }

    void Update()
    {
        transform.localRotation = Quaternion.AngleAxis(Mathf.Sin(Time.time * 1.3f + phase) * swayDegrees, axis) * rest;
        if (!bulbs) return;
        float scroll = Mathf.Repeat(phase - Time.time * cyclesPerSecond, 1);
        block.SetVector(BaseMapST, new Vector4(1, 1, 0, scroll));
        block.SetFloat(Scroll, scroll);
        bulbs.SetPropertyBlock(block);
        if (glow) glow.SetPropertyBlock(block);
    }
}
