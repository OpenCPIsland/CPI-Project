using ClubPenguin.Core;
using ClubPenguin.Net;
using Disney.Kelowna.Common.DataModel;
using Disney.MobileNetwork;
using System;
using System.Collections;
using System.Text;
using UnityEngine;

namespace ClubPenguin.UI
{
	public class DashboardAvatarUploader : MonoBehaviour
	{
		private const float CheckInterval = 2f;

		private const float SettleSeconds = 3f;

		private const float RenderTimeoutSeconds = 30f;

		private const float UploadTimeoutSeconds = 120f;

		private const float RetryDelaySeconds = 60f;

		private const int IconSize = 4096;

		private const float FieldOfView = 40f;

		private const string AnimationStateName = "Base Layer.Idle";

		private const float AnimationNormalizedTime = 0.5f;

		private static readonly Vector3 ModelOffset = new Vector3(0f, -0.86f, 2.4f);

		private static readonly Vector3 ModelRotation = new Vector3(0f, 180f, 0f);

		private static readonly Vector3 CameraRotation = new Vector3(11.8f, 0f, 0f);

		private AvatarImageComponent avatarImageComponent;

		private string uploadedKey;

		private string pendingKey;

		private float pendingSince;

		private string renderingKey;

		private string renderingDisplayName;

		private float renderStartedAt;

		private bool encoding;

		private float retryAt;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void create()
		{
			GameObject go = new GameObject("DashboardAvatarUploader");
			DontDestroyOnLoad(go);
			go.AddComponent<DashboardAvatarUploader>();
		}

		private IEnumerator Start()
		{
			WaitForSecondsRealtime wait = new WaitForSecondsRealtime(CheckInterval);
			while (true)
			{
				yield return wait;
				check();
			}
		}

		private void check()
		{
			if (!Service.IsSet<CPDataEntityCollection>() || !Service.IsSet<INetworkServicesManager>() || !Service.IsSet<OtherPlayerDetailsRequestBatcher>())
			{
				return;
			}
			CPDataEntityCollection collection = Service.Get<CPDataEntityCollection>();
			DataEntityHandle handle = collection.LocalPlayerHandle;
			if (handle.IsNull)
			{
				uploadedKey = null;
				pendingKey = null;
				return;
			}
			AvatarDetailsData details;
			DisplayNameData displayName;
			if (!collection.TryGetComponent(handle, out details) || details.Outfit == null || !collection.TryGetComponent(handle, out displayName) || string.IsNullOrEmpty(displayName.DisplayName))
			{
				return;
			}
			if (encoding)
			{
				return;
			}
			float now = Time.realtimeSinceStartup;
			if (now < retryAt)
			{
				return;
			}
			if (renderingKey != null)
			{
				if (now - renderStartedAt < RenderTimeoutSeconds)
				{
					return;
				}
				avatarImageComponent.CancelRender(renderingDisplayName);
				renderingKey = null;
				renderingDisplayName = null;
			}
			string key = keyFor(displayName.DisplayName, details);
			if (key == uploadedKey)
			{
				pendingKey = null;
				return;
			}
			if (key != pendingKey)
			{
				pendingKey = key;
				pendingSince = now;
				return;
			}
			if (now - pendingSince < SettleSeconds)
			{
				return;
			}
			if (avatarImageComponent == null)
			{
				avatarImageComponent = createImageComponent();
			}
			renderingKey = key;
			renderingDisplayName = displayName.DisplayName;
			renderStartedAt = now;
			avatarImageComponent.RequestImage(handle, new AvatarAnimationFrame(AnimationStateName, AnimationNormalizedTime));
		}

		private AvatarImageComponent createImageComponent()
		{
			ImageBuilderCameraData cameraData = gameObject.AddComponent<ImageBuilderCameraData>();
			cameraData.ModelOffset = ModelOffset;
			cameraData.ModelRotation = ModelRotation;
			cameraData.CameraRotation = CameraRotation;
			cameraData.IconSize = IconSize;
			cameraData.FieldOfView = FieldOfView;
			AvatarImageComponent component = gameObject.AddComponent<AvatarImageComponent>();
			component.UseCache = false;
			component.OnImageReady = (Action<DataEntityHandle, Texture2D>)Delegate.Combine(component.OnImageReady, new Action<DataEntityHandle, Texture2D>(onImageReady));
			return component;
		}

		private void onImageReady(DataEntityHandle handle, Texture2D icon)
		{
			string key = renderingKey;
			renderingKey = null;
			renderingDisplayName = null;
			if (icon == null)
			{
				return;
			}
			int width = icon.width;
			int height = icon.height;
			Color32[] pixels = icon.GetPixels32();
			Destroy(icon);
			if (key == null)
			{
				return;
			}
			StartCoroutine(encodeAndUpload(key, pixels, width, height));
		}

		private IEnumerator encodeAndUpload(string key, Color32[] pixels, int width, int height)
		{
			encoding = true;
			System.Threading.Tasks.Task<byte[]> task = System.Threading.Tasks.Task.Run(() => encodePng(pixels, width, height));
			while (!task.IsCompleted)
			{
				yield return null;
			}
			if (task.IsFaulted || task.IsCanceled || task.Result == null || task.Result.Length == 0)
			{
				encoding = false;
				yield break;
			}
			if (!Service.IsSet<CPDataEntityCollection>() || Service.Get<CPDataEntityCollection>().LocalPlayerHandle.IsNull)
			{
				encoding = false;
				yield break;
			}
			int result = 0;
			Service.Get<INetworkServicesManager>().PlayerStateService.UploadAvatarImage(task.Result, delegate(bool ok)
			{
				result = ok ? 1 : -1;
			});
			float startedAt = Time.realtimeSinceStartup;
			while (result == 0 && Time.realtimeSinceStartup - startedAt < UploadTimeoutSeconds)
			{
				yield return null;
			}
			if (result == 1)
			{
				uploadedKey = key;
			}
			else
			{
				pendingKey = null;
				retryAt = Time.realtimeSinceStartup + RetryDelaySeconds;
			}
			encoding = false;
		}

		private static byte[] encodePng(Color32[] pixels, int width, int height)
		{
			byte[] raw = new byte[pixels.Length * 4];
			for (int i = 0, j = 0; i < pixels.Length; i++, j += 4)
			{
				Color32 pixel = pixels[i];
				raw[j] = pixel.r;
				raw[j + 1] = pixel.g;
				raw[j + 2] = pixel.b;
				raw[j + 3] = pixel.a;
			}
			return ImageConversion.EncodeArrayToPNG(raw, UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm, (uint)width, (uint)height);
		}

		private static string keyFor(string displayName, AvatarDetailsData details)
		{
			StringBuilder builder = new StringBuilder(displayName);
			builder.Append('|').Append(ColorUtility.ToHtmlStringRGBA(details.BodyColor));
			for (int i = 0; i < details.Outfit.Length; i++)
			{
				builder.Append('|').Append(details.Outfit[i].Id);
			}
			return builder.ToString();
		}
	}
}
