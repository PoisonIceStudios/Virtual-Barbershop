using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class OnTilePostProcessFeatureSafe : OnTilePostProcessFeature
{
    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        GraphicsDeviceType device = SystemInfo.graphicsDeviceType;
        if (device != GraphicsDeviceType.Vulkan && device != GraphicsDeviceType.Metal && device != GraphicsDeviceType.Direct3D12)
            return;

        base.AddRenderPasses(renderer, ref renderingData);
    }
}
