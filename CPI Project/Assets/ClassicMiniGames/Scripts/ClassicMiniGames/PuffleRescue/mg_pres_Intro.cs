using System;
using MinigameFramework;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using System.Collections.Generic;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace PuffleRescue
{
	public class mg_pres_Intro : MonoBehaviour
	{
		private const string BUNDLE = "classicminigames/mg-pufflerescue.sa.unity3d.txt";

		private static T LoadFromBundle<T>(string _path) where T : UnityEngine.Object
		{
			AsyncOperationHandle<IList<IResourceLocation>> locations = Addressables.LoadResourceLocationsAsync(new List<object> { _path, BUNDLE }, Addressables.MergeMode.Intersection, typeof(T));
			IList<IResourceLocation> found = locations.WaitForCompletion();
			T asset = (found != null && found.Count > 0) ? Addressables.LoadAssetAsync<T>(found[0]).WaitForCompletion() : null;
			Addressables.Release(locations);
			return asset;
		}

		private const string ROOT = "PuffleRescue/Intros/";

		private const float STAGE_W = 760f;

		private const float STAGE_H = 480f;

		private VideoPlayer m_player;

		private RenderTexture m_texture;

		private Action m_done;

		private bool m_finished;

		private static string ClipName(string _theme)
		{
			if (_theme == mg_pres_Constants.THEME_CAVE)
			{
				return "Cave";
			}
			if (_theme == mg_pres_Constants.THEME_VOLCANO)
			{
				return "Underwater";
			}
			return "Ice";
		}

		internal static mg_pres_Intro Play(string _theme, Transform _parent, Action _done)
		{
			VideoClip videoClip = LoadFromBundle<VideoClip>(ROOT + "mg_pres_intro_" + ClipName(_theme));
			if (videoClip == null || _parent == null)
			{
				_done?.Invoke();
				return null;
			}
			GameObject gameObject = new GameObject("mg_pres_intro", typeof(RectTransform));
			gameObject.transform.SetParent(_parent, false);
			gameObject.transform.SetAsLastSibling();
			Stretch((RectTransform)gameObject.transform);
			Image image = gameObject.AddComponent<Image>();
			image.color = Color.black;
			image.raycastTarget = true;
			GameObject gameObject2 = new GameObject("mg_pres_intro_video", typeof(RectTransform));
			gameObject2.transform.SetParent(gameObject.transform, false);
			Stretch((RectTransform)gameObject2.transform);
			RawImage rawImage = gameObject2.AddComponent<RawImage>();
			rawImage.raycastTarget = false;
			AspectRatioFitter aspectRatioFitter = gameObject2.AddComponent<AspectRatioFitter>();
			aspectRatioFitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
			aspectRatioFitter.aspectRatio = STAGE_W / STAGE_H;
			Button button = AddSkip(gameObject2.transform);
			mg_pres_Intro mg_pres_Intro = gameObject.AddComponent<mg_pres_Intro>();
			mg_pres_Intro.Setup(videoClip, rawImage, _done);
			if (button != null)
			{
				button.onClick.AddListener(mg_pres_Intro.Finish);
			}
			return mg_pres_Intro;
		}

		private static void Stretch(RectTransform _rect)
		{
			_rect.anchorMin = Vector2.zero;
			_rect.anchorMax = Vector2.one;
			_rect.offsetMin = Vector2.zero;
			_rect.offsetMax = Vector2.zero;
		}

		private static Sprite LoadSprite(string _name)
		{
			return LoadFromBundle<Sprite>(ROOT + "mg_pres_intro_skip_" + _name);
		}

		private static Button AddSkip(Transform _parent)
		{
			Sprite sprite = LoadSprite("up");
			if (sprite == null)
			{
				return null;
			}
			GameObject gameObject = new GameObject("mg_pres_intro_skip", typeof(RectTransform));
			gameObject.transform.SetParent(_parent, false);
			RectTransform rectTransform = (RectTransform)gameObject.transform;
			rectTransform.anchorMin = new Vector2(649.8f / STAGE_W, 1f - 478.3f / STAGE_H);
			rectTransform.anchorMax = new Vector2(759.2f / STAGE_W, 1f - 417.05f / STAGE_H);
			rectTransform.offsetMin = Vector2.zero;
			rectTransform.offsetMax = Vector2.zero;
			Image image = gameObject.AddComponent<Image>();
			image.sprite = sprite;
			Button button = gameObject.AddComponent<Button>();
			button.targetGraphic = image;
			button.transition = Selectable.Transition.SpriteSwap;
			SpriteState spriteState = default(SpriteState);
			spriteState.highlightedSprite = LoadSprite("over");
			spriteState.pressedSprite = LoadSprite("down");
			spriteState.selectedSprite = sprite;
			button.spriteState = spriteState;
			return button;
		}

		private void Setup(VideoClip _clip, RawImage _image, Action _done)
		{
			m_done = _done;
			m_texture = new RenderTexture(Mathf.RoundToInt(STAGE_W * 2f), Mathf.RoundToInt(STAGE_H * 2f), 0);
			m_texture.Create();
			RenderTexture active = RenderTexture.active;
			RenderTexture.active = m_texture;
			GL.Clear(true, true, Color.black);
			RenderTexture.active = active;
			_image.texture = m_texture;
			AudioSource audioSource = base.gameObject.AddComponent<AudioSource>();
			audioSource.playOnAwake = false;
			Minigame minigame = MinigameManager.GetActive();
			if (minigame != null)
			{
				MinigameAudioGain.Apply(audioSource, minigame.MusicVolume);
			}
			m_player = base.gameObject.AddComponent<VideoPlayer>();
			m_player.playOnAwake = false;
			m_player.isLooping = false;
			m_player.skipOnDrop = true;
			m_player.source = VideoSource.VideoClip;
			m_player.clip = _clip;
			m_player.renderMode = VideoRenderMode.RenderTexture;
			m_player.targetTexture = m_texture;
			m_player.audioOutputMode = VideoAudioOutputMode.AudioSource;
			m_player.controlledAudioTrackCount = 1;
			m_player.EnableAudioTrack(0, true);
			m_player.SetTargetAudioSource(0, audioSource);
			m_player.loopPointReached += OnEnded;
			m_player.errorReceived += OnError;
			m_player.prepareCompleted += OnPrepared;
			m_player.Prepare();
		}

		private void OnPrepared(VideoPlayer _player)
		{
			if (!m_finished)
			{
				_player.Play();
			}
		}

		private void OnEnded(VideoPlayer _player)
		{
			Finish();
		}

		private void OnError(VideoPlayer _player, string _message)
		{
			Debug.LogWarning("Puffle Rescue: intro video failed: " + _message);
			Finish();
		}

		internal void Finish()
		{
			if (m_finished)
			{
				return;
			}
			m_finished = true;
			Action done = m_done;
			m_done = null;
			UnityEngine.Object.Destroy(base.gameObject);
			done?.Invoke();
		}

		private void OnDestroy()
		{
			if (m_player != null)
			{
				m_player.Stop();
			}
			if (m_texture != null)
			{
				m_texture.Release();
				UnityEngine.Object.Destroy(m_texture);
				m_texture = null;
			}
		}
	}
}
