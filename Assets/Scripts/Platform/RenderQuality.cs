#if UNITY_WEBGL && !UNITY_EDITOR
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Computers draw at full size with 4x MSAA, so edges are clean on a 1x display. Phones keep the asset's 0.8 scale: their dense screens hide it.
public static class RenderQuality
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Apply()
    {
        if (Application.isMobilePlatform)
        {
            return;
        }

        UniversalRenderPipelineAsset pipeline = UniversalRenderPipeline.asset;
        pipeline.renderScale = 1f;
        pipeline.msaaSampleCount = 4;
    }
}
#endif
