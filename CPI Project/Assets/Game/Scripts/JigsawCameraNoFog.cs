using UnityEngine;
using UnityEngine.Rendering;

public class JigsawCameraNoFog : MonoBehaviour
{
	private bool originalFogState = false;

	private bool fogOverridden = false;

	private Camera targetCamera;

	private void Awake()
	{
		targetCamera = GetComponent<Camera>();
	}

	private void OnEnable()
	{
		RenderPipelineManager.beginCameraRendering += onBeginCameraRendering;
		RenderPipelineManager.endCameraRendering += onEndCameraRendering;
	}

	private void OnDisable()
	{
		RenderPipelineManager.beginCameraRendering -= onBeginCameraRendering;
		RenderPipelineManager.endCameraRendering -= onEndCameraRendering;
		restoreFog();
	}

	private void onBeginCameraRendering(ScriptableRenderContext context, Camera camera)
	{
		if (camera != targetCamera || fogOverridden)
		{
			return;
		}
		originalFogState = RenderSettings.fog;
		RenderSettings.fog = false;
		fogOverridden = true;
	}

	private void onEndCameraRendering(ScriptableRenderContext context, Camera camera)
	{
		if (camera == targetCamera)
		{
			restoreFog();
		}
	}

	private void restoreFog()
	{
		if (!fogOverridden)
		{
			return;
		}
		RenderSettings.fog = originalFogState;
		fogOverridden = false;
	}
}
