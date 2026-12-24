using UnityEngine;
using UnityEngine.Rendering.Universal;

// 탑뷰 카메라 거리에서도 그림자가 보이도록, 이 씬이 켜져 있는 동안만 URP 그림자 거리를 늘린다.
[ExecuteAlways]
public class MapShadowDistance : MonoBehaviour
{
    [SerializeField] private float shadowDistance = 90f;

    private UniversalRenderPipelineAsset asset;
    private float originalDistance;

    private void OnEnable()
    {
        asset = UniversalRenderPipeline.asset;
        if (asset == null) return;

        originalDistance = asset.shadowDistance;
        asset.shadowDistance = shadowDistance;
    }

    private void OnDisable()
    {
        if (asset == null) return;

        asset.shadowDistance = originalDistance;
        asset = null;
    }
}
