using MinigameFramework;
using PuffleRescue;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

public class mg_pres_GameScreen : MinigameScreen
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

	private GameObject[] m_lives = new GameObject[5];

	private Sprite m_lifeEmpty;

	private Sprite m_lifeFull;

	private GameObject[] m_holders = new GameObject[3];

	private GameObject[] m_puffles = new GameObject[3];

	private TMP_Text m_score;

	private TMP_Text m_level;

	private GameObject m_stageComplete;

	private GameObject[] m_stagePuffles = new GameObject[3];

	private GameObject m_stageFrame;

	private TMP_Text m_stageTitle;

	private mg_PuffleRescue m_minigame;

	private readonly Dictionary<Image, Sprite> m_snowSprites = new Dictionary<Image, Sprite>();

	private readonly Dictionary<Image, Vector2> m_snowSizes = new Dictionary<Image, Vector2>();

	private string m_appliedTheme = mg_pres_Constants.THEME_SNOW;

	private static readonly string[,] THEME_IMAGES = new string[10, 2]
	{
		{ "mg_pres_hud_bg", "hud_bg" },
		{ "mg_pres_puffle1", "hud_puffle" },
		{ "mg_pres_puffle2", "hud_puffle" },
		{ "mg_pres_puffle3", "hud_puffle" },
		{ "mg_pres_side_left", "side_left" },
		{ "mg_pres_side_right", "side_right" },
		{ "mg_pres_stagecomplete_frame", "end_bg" },
		{ "mg_pres_stagecomplete_puffles1", "end_puffle1" },
		{ "mg_pres_stagecomplete_puffles2", "end_puffle2" },
		{ "mg_pres_stagecomplete_puffles3", "end_puffle3" }
	};

	public override void LoadUI(Dictionary<string, string> propertyList = null)
	{
		base.LoadUI(propertyList);
		Transform[] componentsInChildren = base.gameObject.GetComponentsInChildren<Transform>(true);
		foreach (Transform transform in componentsInChildren)
		{
			string name = transform.gameObject.name;
			for (int j = 0; j < 5; j++)
			{
				if (name == "mg_pres_life" + (j + 1))
				{
					m_lives[j] = transform.gameObject;
				}
			}
			for (int k = 0; k < 3; k++)
			{
				if (name == "mg_pres_holder" + (k + 1))
				{
					m_holders[k] = transform.gameObject;
				}
				else if (name == "mg_pres_puffle" + (k + 1))
				{
					m_puffles[k] = transform.gameObject;
				}
				else if (name == "mg_pres_stagecomplete_puffles" + (k + 1))
				{
					m_stagePuffles[k] = transform.gameObject;
				}
			}
			if (name == "mg_pres_score")
			{
				m_score = transform.GetComponent<TMP_Text>();
			}
			else if (name == "mg_pres_level")
			{
				m_level = transform.GetComponent<TMP_Text>();
			}
			else if (name == "mg_pres_stagecomplete")
			{
				m_stageComplete = transform.gameObject;
			}
			else if (name == "mg_pres_stagecomplete_frame")
			{
				m_stageFrame = transform.gameObject;
			}
			else if (name == "mg_pres_stagecomplete_title")
			{
				m_stageTitle = transform.GetComponent<TMP_Text>();
			}
			else if (name == "mg_pres_life_tint")
			{
				Image component2 = transform.GetComponent<Image>();
				if (component2 != null && MinigameManager.Instance != null)
				{
					component2.color = MinigameManager.Instance.GetPenguinColor();
				}
			}
			else if (name == "mg_pres_stagecomplete_hint")
			{
				TMP_Text component = transform.GetComponent<TMP_Text>();
				if (component != null)
				{
					component.text = mg_pres_Constants.ContinueText();
				}
			}
			else if (name == "mg_pres_dpad")
			{
				transform.gameObject.SetActive(mg_pres_Constants.IS_MOBILE);
			}
		}
		if (m_stageTitle != null)
		{
			string text = (MinigameManager.Instance != null) ? MinigameManager.Instance.GetPenguinName() : null;
			m_stageTitle.text = string.Format(mg_pres_Constants.Translate(mg_pres_Constants.TOKEN_THANK_YOU, "Thank you {0}!"), string.IsNullOrEmpty(text) ? "Penguin" : text);
		}
		m_minigame = MinigameManager.GetActive<mg_PuffleRescue>();
		if (m_minigame != null)
		{
			if (m_minigame.Logic != null)
			{
				m_minigame.Logic.Destroy();
			}
			m_minigame.Logic = new mg_pres_GameLogic(m_minigame, this);
			m_minigame.Logic.StartGame();
			m_minigame.StopGameMusic();
			m_minigame.IntroPlaying = true;
			mg_PuffleRescue minigame = m_minigame;
			mg_pres_Intro.Play(m_minigame.Theme, base.transform, delegate
			{
				minigame.IntroPlaying = false;
				minigame.PlayGameMusic();
			});
		}
	}

	internal void ShowPoints(int _points, Vector3 _world, Camera _camera)
	{
		if (m_score == null || _camera == null || m_score.canvas == null)
		{
			return;
		}
		Canvas rootCanvas = m_score.canvas.rootCanvas;
		GameObject gameObject = new GameObject("mg_pres_points", typeof(RectTransform));
		gameObject.transform.SetParent(rootCanvas.transform, false);
		TextMeshProUGUI textMeshProUGUI = gameObject.AddComponent<TextMeshProUGUI>();
		textMeshProUGUI.font = m_score.font;
		textMeshProUGUI.fontSize = 38f;
		textMeshProUGUI.enableAutoSizing = false;
		textMeshProUGUI.textWrappingMode = TextWrappingModes.NoWrap;
		textMeshProUGUI.alignment = TextAlignmentOptions.Center;
		textMeshProUGUI.color = Color.white;
		textMeshProUGUI.raycastTarget = false;
		textMeshProUGUI.text = "+ " + _points;
		textMeshProUGUI.outlineWidth = 0.25f;
		textMeshProUGUI.outlineColor = new Color32(0, 0, 0, byte.MaxValue);
		((RectTransform)gameObject.transform).sizeDelta = new Vector2(240f, 60f);
		gameObject.AddComponent<mg_pres_PointsPopup>().Setup(_world, _camera, rootCanvas, textMeshProUGUI);
	}

	public override void UnloadUI()
	{
		if (m_minigame != null && m_minigame.Logic != null)
		{
			m_minigame.Logic.Destroy();
			m_minigame.Logic = null;
		}
		if (m_minigame != null)
		{
			m_minigame.IntroPlaying = false;
			m_minigame.StopGameMusic();
		}
		base.UnloadUI();
	}

	internal void ApplyTheme(string _theme)
	{
		if (_theme == m_appliedTheme)
		{
			return;
		}
		m_appliedTheme = _theme;
		if (m_stageFrame != null)
		{
			m_stageFrame.SetActive(_theme != mg_pres_Constants.THEME_SNOW);
		}
		ApplyThemeImages(base.gameObject, _theme, THEME_IMAGES, m_snowSprites, m_snowSizes);
		for (int i = 0; i < m_puffles.Length; i++)
		{
			if (m_puffles[i] != null)
			{
				mg_pres_HudBlink mg_pres_HudBlink = m_puffles[i].GetComponent<mg_pres_HudBlink>();
				if (mg_pres_HudBlink == null)
				{
					mg_pres_HudBlink = m_puffles[i].AddComponent<mg_pres_HudBlink>();
				}
				mg_pres_HudBlink.SetTheme(_theme);
			}
		}
	}

	internal static void ApplyThemeImages(GameObject _root, string _theme, string[,] _map, Dictionary<Image, Sprite> _snowSprites, Dictionary<Image, Vector2> _snowSizes)
	{
		Image[] componentsInChildren = _root.GetComponentsInChildren<Image>(true);
		foreach (Image image in componentsInChildren)
		{
			string text = null;
			for (int j = 0; j < _map.GetLength(0); j++)
			{
				if (_map[j, 0] == image.gameObject.name)
				{
					text = _map[j, 1];
				}
			}
			if (text == null)
			{
				continue;
			}
			if (!_snowSprites.ContainsKey(image))
			{
				_snowSprites[image] = image.sprite;
				_snowSizes[image] = image.rectTransform.sizeDelta;
			}
			Sprite sprite = _snowSprites[image];
			Vector2 sizeDelta = _snowSizes[image];
			if (_theme != mg_pres_Constants.THEME_SNOW)
			{
				Sprite uISprite = mg_pres_ThemeArt.GetUISprite(_theme, text);
				if (uISprite != null)
				{
					if (sprite != null && sprite.rect.width > 0f && sprite.rect.height > 0f)
					{
						sizeDelta = new Vector2(sizeDelta.x * uISprite.rect.width / sprite.rect.width, sizeDelta.y * uISprite.rect.height / sprite.rect.height);
					}
					sprite = uISprite;
				}
			}
			image.sprite = sprite;
			image.rectTransform.sizeDelta = sizeDelta;
		}
	}

	internal void SetLives(int _lives)
	{
		for (int i = 0; i < m_lives.Length; i++)
		{
			if (m_lives[i] == null)
			{
				continue;
			}
			bool flag = i < _lives;
			Image component = m_lives[i].GetComponent<Image>();
			if (component != null)
			{
				if (m_lifeEmpty == null)
				{
					m_lifeEmpty = LoadFromBundle<Sprite>("PuffleRescue/mg_pres_life_empty");
				}
				if (m_lifeFull == null)
				{
					m_lifeFull = component.sprite;
				}
				if (m_lifeEmpty != null)
				{
					component.sprite = (flag ? m_lifeFull : m_lifeEmpty);
				}
			}
			foreach (Transform item in m_lives[i].transform)
			{
				item.gameObject.SetActive(flag);
			}
			m_lives[i].SetActive(flag || m_lifeEmpty != null);
		}
	}

	internal void SetPuffles(int _saved, int _goal)
	{
		for (int i = 0; i < 3; i++)
		{
			if (m_holders[i] != null)
			{
				m_holders[i].SetActive(i < _goal);
			}
			if (m_puffles[i] != null)
			{
				m_puffles[i].SetActive(i < _saved);
			}
		}
	}

	internal void SetLevel(int _level)
	{
		if (m_level != null)
		{
			m_level.text = mg_pres_Constants.Translate(mg_pres_Constants.TOKEN_LEVEL, "Level") + ": " + _level;
		}
	}

	internal void SetScore(int _score)
	{
		if (m_score != null)
		{
			m_score.text = _score.ToString("n0");
		}
	}

	internal void ShowStageComplete(bool _show, int _puffles)
	{
		int num = Mathf.Clamp(_puffles, 1, m_stagePuffles.Length);
		for (int i = 0; i < m_stagePuffles.Length; i++)
		{
			if (m_stagePuffles[i] != null)
			{
				m_stagePuffles[i].SetActive(i + 1 == num);
			}
		}
		if (m_stageComplete != null)
		{
			m_stageComplete.SetActive(_show);
		}
	}
}
