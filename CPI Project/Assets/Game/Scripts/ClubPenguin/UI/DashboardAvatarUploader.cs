using ClubPenguin.Core;
using ClubPenguin.Net;
using Disney.Kelowna.Common;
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

		private const int ThumbnailSize = 128;

		private const float FieldOfView = 27f;

		private const string AnimationStateName = "Base Layer.Idle";

		private const float AnimationNormalizedTime = 0.5f;

		private static readonly Vector3 ModelOffset = new Vector3(0f, -1f, 2.4f);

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
			if (isOfflineOrLan())
			{
				uploadedKey = null;
				pendingKey = null;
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
			if (key == null)
			{
				Destroy(icon);
				return;
			}
			int width = icon.width;
			int height = icon.height;
			Color32[] pixels;
			Color32[] thumbnailPixels;
			int thumbnailWidth;
			int thumbnailHeight;
			try
			{
				pixels = icon.GetPixels32();
				Texture2D thumbnail = downscale(icon, ThumbnailSize);
				thumbnailWidth = thumbnail.width;
				thumbnailHeight = thumbnail.height;
				thumbnailPixels = thumbnail.GetPixels32();
				if (thumbnail != icon)
				{
					Destroy(thumbnail);
				}
			}
			catch (Exception)
			{
				Destroy(icon);
				return;
			}
			Destroy(icon);
			StartCoroutine(encodeAndUpload(key, pixels, width, height, thumbnailPixels, thumbnailWidth, thumbnailHeight));
		}

		private IEnumerator encodeAndUpload(string key, Color32[] pixels, int width, int height, Color32[] thumbnailPixels, int thumbnailWidth, int thumbnailHeight)
		{
			encoding = true;
			System.Threading.Tasks.Task<byte[]> task = System.Threading.Tasks.Task.Run(() => encodePng(pixels, width, height));
			System.Threading.Tasks.Task<byte[]> thumbnailTask = System.Threading.Tasks.Task.Run(() => encodePng(thumbnailPixels, thumbnailWidth, thumbnailHeight));
			while (!task.IsCompleted || !thumbnailTask.IsCompleted)
			{
				yield return null;
			}
			if (task.IsFaulted || task.IsCanceled || task.Result == null || task.Result.Length == 0)
			{
				encoding = false;
				yield break;
			}
			if (isOfflineOrLan() || !Service.IsSet<CPDataEntityCollection>() || Service.Get<CPDataEntityCollection>().LocalPlayerHandle.IsNull)
			{
				encoding = false;
				yield break;
			}
			int result = 0;
			byte[] thumbnailPng = (thumbnailTask.IsFaulted || thumbnailTask.IsCanceled) ? null : thumbnailTask.Result;
			try
			{
				Service.Get<INetworkServicesManager>().PlayerStateService.UploadAvatarImage(task.Result, thumbnailPng, delegate(bool ok)
				{
					result = ok ? 1 : -1;
				});
			}
			catch (Exception)
			{
				result = -1;
			}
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

		private static Texture2D downscale(Texture2D source, int size)
		{
			int width = source.width;
			int height = source.height;
			if (width <= size && height <= size)
			{
				return source;
			}
			source.filterMode = FilterMode.Bilinear;
			Texture current = source;
			RenderTexture currentTarget = null;
			while (width > size || height > size)
			{
				width = Mathf.Max(size, width / 2);
				height = Mathf.Max(size, height / 2);
				RenderTexture next = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
				next.filterMode = FilterMode.Bilinear;
				Graphics.Blit(current, next);
				if (currentTarget != null)
				{
					RenderTexture.ReleaseTemporary(currentTarget);
				}
				currentTarget = next;
				current = next;
			}
			RenderTexture previous = RenderTexture.active;
			RenderTexture.active = currentTarget;
			Texture2D result = new Texture2D(width, height, TextureFormat.RGBA32, false);
			result.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
			result.Apply();
			RenderTexture.active = previous;
			RenderTexture.ReleaseTemporary(currentTarget);
			return result;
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

		// Offline mode with a custom CPAPI service host still talks to a real server, so it counts as online.
		// Until settings are registered, treat as offline so nothing uploads before we know.
		private static bool isOffline()
		{
			if (!Service.IsSet<ICommonGameSettings>())
			{
				return true;
			}
			ICommonGameSettings settings = Service.Get<ICommonGameSettings>();
			return settings.OfflineMode && string.IsNullOrEmpty(settings.CPAPIServicehost.Value);
		}

		private static bool isLan()
		{
#if !UNITY_WEBGL
			return ClubPenguin.Net.Lan.LanTweaks.Host || ClubPenguin.Net.Lan.LanTweaks.Join;
#else
			return false;
#endif
		}

		private static bool isOfflineOrLan()
		{
			return isOffline() || isLan();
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
