using ClubPenguin.Core;
using DevonLocalization.Core;
using Disney.Kelowna.Common;
using Disney.Kelowna.Common.DataModel;
using Disney.LaunchPadFramework;
using Disney.MobileNetwork;
using ClubPenguin.Audio;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

namespace ClubPenguin.Igloo.UI
{
	public class IglooOwnerMusicDisplay : MonoBehaviour
	{
		private const string ANIM_IS_OPEN = "IsOpen";

		public GameObject Root;

		public Button TrackButton;

		public Image Icon;

		public Image GenreIconBackgroundToTint;

		public RectTransform SpinTarget;

		public float SpinDegreesPerSecond = -90f;

		public Animator[] TrackAnimators;

		public Animator TooltipAnimator;

		public RectTransform TooltipBubble;

		public TMP_Text TrackNameText;

		public string ClickSound = "SFX/UI/MainTray/ButtonSmall";

		private Dictionary<int, MusicTrackDefinition> musicDefinitions;

		private Dictionary<int, MusicGenreDefinition> musicGenres;

		private EventChannel eventChannel;

		private DataEventListener sceneLayoutListener;

		private Sprite loadedSprite;

		private Sprite defaultSprite;

		private int currentTrackId;

		private int loadingIconTrackId;

		private Canvas rootCanvas;

		private bool isTooltipOpen;

		private void Awake()
		{
			if (Icon != null)
			{
				defaultSprite = Icon.sprite;
			}
			if (TrackButton != null)
			{
				TrackButton.onClick.AddListener(OnTrackButton);
			}
			setVisible(false);
			setTooltipVisible(false);
		}

		private void Start()
		{
			musicDefinitions = Service.Get<IGameData>().Get<Dictionary<int, MusicTrackDefinition>>();
			musicGenres = Service.Get<IGameData>().Get<Dictionary<int, MusicGenreDefinition>>();
			eventChannel = new EventChannel(Service.Get<EventDispatcher>());
			eventChannel.AddListener<IglooMusicEvents.SetMusicTrack>(onSetMusicTrack);
			eventChannel.AddListener<IglooMusicEvents.StopAllMusic>(onStopAllMusic);
			sceneLayoutListener = Service.Get<CPDataEntityCollection>().Whenever<SceneLayoutData>("ActiveSceneData", onLayoutAdded, onLayoutRemoved);
		}

		private void Update()
		{
			if (currentTrackId != 0 && SpinTarget != null && SpinDegreesPerSecond != 0f)
			{
				SpinTarget.Rotate(0f, 0f, SpinDegreesPerSecond * Time.unscaledDeltaTime);
			}
			if (isTooltipOpen)
			{
				Vector2 pressPosition;
				if (wasAnyKeyPressed() || (tryGetPressPosition(out pressPosition) && !isOverTrackOrTooltip(pressPosition)))
				{
					setTooltipVisible(false);
				}
			}
		}

		private bool wasAnyKeyPressed()
		{
			Keyboard keyboard = Keyboard.current;
			return keyboard != null && keyboard.anyKey.wasPressedThisFrame;
		}

		private bool tryGetPressPosition(out Vector2 position)
		{
			Mouse mouse = Mouse.current;
			if (mouse != null && (mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame))
			{
				position = mouse.position.ReadValue();
				return true;
			}
			Touchscreen touchscreen = Touchscreen.current;
			if (touchscreen != null && touchscreen.primaryTouch.press.wasPressedThisFrame)
			{
				position = touchscreen.primaryTouch.position.ReadValue();
				return true;
			}
			position = Vector2.zero;
			return false;
		}

		private bool isOverTrackOrTooltip(Vector2 screenPosition)
		{
			if (rootCanvas == null)
			{
				Canvas canvas = GetComponentInParent<Canvas>();
				rootCanvas = (canvas != null) ? canvas.rootCanvas : null;
			}
			Camera eventCamera = (rootCanvas == null || rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay) ? null : rootCanvas.worldCamera;
			if (TrackButton != null && RectTransformUtility.RectangleContainsScreenPoint((RectTransform)TrackButton.transform, screenPosition, eventCamera))
			{
				return true;
			}
			return TooltipBubble != null && RectTransformUtility.RectangleContainsScreenPoint(TooltipBubble, screenPosition, eventCamera);
		}

		public void OnTrackButton()
		{
			if (currentTrackId != 0)
			{
				if (isTooltipOpen)
				{
					playSound(ClickSound);
				}
				setTooltipVisible(!isTooltipOpen);
			}
		}

		private void onLayoutAdded(SceneLayoutData layout)
		{
			setTrack(layout.MusicTrackId);
		}

		private void onLayoutRemoved(SceneLayoutData layout)
		{
			setTrack(0);
		}

		private bool onSetMusicTrack(IglooMusicEvents.SetMusicTrack evt)
		{
			setTrack((evt.Definition != null) ? evt.Definition.Id : 0);
			return false;
		}

		private bool onStopAllMusic(IglooMusicEvents.StopAllMusic evt)
		{
			setTrack(0);
			return false;
		}

		private void setTrack(int trackId)
		{
			MusicTrackDefinition definition = null;
			if (trackId != 0 && (musicDefinitions == null || !musicDefinitions.TryGetValue(trackId, out definition)))
			{
				trackId = 0;
			}
			if (trackId == currentTrackId)
			{
				return;
			}
			currentTrackId = trackId;
			setTooltipVisible(false);
			if (definition == null)
			{
				loadingIconTrackId = 0;
				resetSprite();
				resetSpin();
				setVisible(false);
				return;
			}
			if (TrackNameText != null)
			{
				TrackNameText.text = Localizer.Instance.GetTokenTranslation(definition.Name);
			}
			MusicGenreDefinition genre;
			if (GenreIconBackgroundToTint != null && musicGenres != null && musicGenres.TryGetValue(definition.MusicGenre.Id, out genre))
			{
				GenreIconBackgroundToTint.color = genre.GenreColor;
			}
			resetSprite();
			if (Icon != null && definition.Icon != null && !string.IsNullOrEmpty(definition.Icon.Key))
			{
				loadingIconTrackId = definition.Id;
				Content.LoadAsync(onTrackIconLoaded, definition.Icon);
			}
			resetSpin();
			setVisible(true);
		}

		private void onTrackIconLoaded(string path, Texture2D texture)
		{
			if (this == null || Icon == null || texture == null || loadingIconTrackId != currentTrackId || currentTrackId == 0)
			{
				return;
			}
			resetSprite();
			loadedSprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
			Icon.sprite = loadedSprite;
		}

		private void resetSprite()
		{
			if (loadedSprite != null)
			{
				if (Icon != null)
				{
					Icon.sprite = defaultSprite;
				}
				Object.Destroy(loadedSprite);
				loadedSprite = null;
			}
		}

		private void resetSpin()
		{
			if (SpinTarget != null)
			{
				SpinTarget.localRotation = Quaternion.identity;
			}
		}

		private void setVisible(bool visible)
		{
			GameObject target = (Root != null) ? Root : ((TrackButton != null) ? TrackButton.gameObject : null);
			if (target != null && target != base.gameObject)
			{
				target.SetActive(visible);
			}
			if (TrackAnimators != null)
			{
				for (int i = 0; i < TrackAnimators.Length; i++)
				{
					if (TrackAnimators[i] != null)
					{
						TrackAnimators[i].enabled = visible;
					}
				}
			}
		}

		private void playSound(string eventName)
		{
			if (!string.IsNullOrEmpty(eventName) && EventManager.Instance != null)
			{
				EventManager.Instance.PostEvent(eventName, EventAction.PlaySound, base.gameObject);
			}
		}

		private void setTooltipVisible(bool visible)
		{
			isTooltipOpen = visible;
			if (TooltipAnimator != null && TooltipAnimator.isActiveAndEnabled)
			{
				TooltipAnimator.SetBool(ANIM_IS_OPEN, visible);
			}
		}

		private void OnDisable()
		{
			isTooltipOpen = false;
		}

		private void OnDestroy()
		{
			if (TrackButton != null)
			{
				TrackButton.onClick.RemoveListener(OnTrackButton);
			}
			if (eventChannel != null)
			{
				eventChannel.RemoveAllListeners();
			}
			if (sceneLayoutListener != null)
			{
				sceneLayoutListener.StopListening();
			}
			resetSprite();
		}
	}
}
