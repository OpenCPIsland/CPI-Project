using ClubPenguin.Configuration;
using Disney.MobileNetwork;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ClubPenguin
{
	[AutoStaticsCleanup]
	[RequireComponent(typeof(Camera))]
	[DisallowMultipleComponent]
	public partial class CameraHalfBackBuffer : MonoBehaviour
	{
		private const float HALF_RENDER_SCALE = 0.5f;

		private static int activeCount;

		private static UniversalRenderPipelineAsset scaledAsset;

		private static float originalRenderScale = 1f;

		private bool applied;

		public void Awake()
		{
			base.enabled = Service.Get<ConditionalConfiguration>().Get("Camera.HalfBackBuffer.property", false);
		}

		public void OnEnable()
		{
			if (applied)
			{
				return;
			}
			if (activeCount == 0)
			{
				UniversalRenderPipelineAsset asset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
				if (asset == null)
				{
					return;
				}
				scaledAsset = asset;
				originalRenderScale = asset.renderScale;
				asset.renderScale = HALF_RENDER_SCALE;
			}
			activeCount++;
			applied = true;
		}

		public void OnDisable()
		{
			if (!applied)
			{
				return;
			}
			applied = false;
			activeCount--;
			if (activeCount == 0 && scaledAsset != null)
			{
				scaledAsset.renderScale = originalRenderScale;
				scaledAsset = null;
			}
		}
	}
}
