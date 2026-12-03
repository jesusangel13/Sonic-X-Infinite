using UnityEngine;
using UnityEngine.Rendering;

// Audit after the final camera collision filter, not between physics and camera updates.
public static class LoopCameraRenderProbe
{
    public static void Listen()
    {
        RenderPipelineManager.beginCameraRendering-=Observe;
        RenderPipelineManager.beginCameraRendering+=Observe;
    }
    static void Observe(ScriptableRenderContext context,Camera camera){LoopCameraValidation.ObserveRenderedFrame(camera);}
}
