using MinigameFramework;
using SushiDrop;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class mg_sd_GameScreen : MinigameScreen
{
	private mg_SushiDrop m_minigame;

	private GameObject m_gameBoard;

	private TMP_Text m_sushiCount;

	private TMP_Text m_coinsCount;

	private int m_shownSushi = -1;

	private int m_shownCoins = -1;

	private TMP_Text[] m_hint;

	private TMP_Text[] m_hudSushi;

	private TMP_Text[] m_hudCoins;

	private RectTransform m_hudTop;

	private RectTransform m_hudBottom;

	private static readonly Color HudStrokeColor = new Color32(0, 51, 85, 255);

	private const float BoardViewWidth = 1024f;

	private const float BoardViewHeight = 646.7f;

	private const float HudStroke = 2.5f;

	private GameObject m_prizeRoot;

	private RectTransform m_prizePanel;

	private System.Action m_prizeCallback;

	private float m_prizeAge;

	private static readonly Color PrizeTextColor = new Color(0.227f, 0.165f, 0.071f, 1f);

	private const float PrizeWidth = 528f;

	private const float PrizeHeight = 588f;

	public override void LoadUI(Dictionary<string, string> propertyList = null)
	{
		base.LoadUI(propertyList);
		m_minigame = MinigameManager.GetActive<mg_SushiDrop>();
		TMP_Text[] componentsInChildren = base.gameObject.GetComponentsInChildren<TMP_Text>(true);
		foreach (TMP_Text tMP_Text in componentsInChildren)
		{
			if (tMP_Text.gameObject.name == "mg_sd_sushi_count")
			{
				m_sushiCount = tMP_Text;
			}
			else if (tMP_Text.gameObject.name == "mg_sd_coins_count")
			{
				m_coinsCount = tMP_Text;
			}
		}
		m_gameBoard = m_minigame.Resources.GetInstancedResource(mg_sd_EResourceList.GAME_ASSET_BACKGROUND);
		m_gameBoard.transform.SetParent(m_minigame.transform, false);
		m_minigame.Logic = m_gameBoard.GetComponent<mg_sd_GameLogic>();
		m_minigame.GameScreen = this;
		m_minigame.Logic.Init(m_minigame);
		CreateHud();
		Refresh();
	}

	public override void UnloadUI()
	{
		ClosePrize();
		if (m_minigame != null && m_minigame.GameScreen == this)
		{
			m_minigame.GameScreen = null;
		}
		if (m_gameBoard != null)
		{
			Object.Destroy(m_gameBoard);
			m_gameBoard = null;
		}
		if (m_minigame != null)
		{
			m_minigame.Logic = null;
		}
		base.UnloadUI();
	}

	private void Update()
	{
		UpdateHudScale();
		Refresh();
		UpdatePrize();
	}

	private void Refresh()
	{
		if (m_minigame == null || m_minigame.Logic == null)
		{
			return;
		}
		mg_sd_GameLogic logic = m_minigame.Logic;
		if (logic.SushiRemaining != m_shownSushi)
		{
			m_shownSushi = logic.SushiRemaining;
			SetLabelText(m_hudSushi, "x " + m_shownSushi);
		}
		if (logic.RoundCoins != m_shownCoins)
		{
			m_shownCoins = logic.RoundCoins;
			SetLabelText(m_hudCoins, m_shownCoins.ToString());
		}
		SetLabelText(m_hint, (m_prizeRoot == null) ? logic.HintText : string.Empty);
	}

	private static void SetLabelText(TMP_Text[] _labels, string _text)
	{
		if (_labels == null)
		{
			return;
		}
		foreach (TMP_Text tMP_Text in _labels)
		{
			if (tMP_Text != null && tMP_Text.text != _text)
			{
				tMP_Text.text = _text;
			}
		}
	}

	private TMP_FontAsset GetLabelFont()
	{
		if (m_coinsCount != null)
		{
			return m_coinsCount.font;
		}
		if (m_sushiCount != null)
		{
			return m_sushiCount.font;
		}
		return null;
	}

	private void CreateHud()
	{
		if (m_hudTop != null)
		{
			return;
		}
		Sprite sprite = null;
		Sprite sprite2 = null;
		Image[] componentsInChildren = base.gameObject.GetComponentsInChildren<Image>(true);
		foreach (Image image in componentsInChildren)
		{
			if (image.gameObject.name == "mg_sd_sushi_icon")
			{
				sprite = image.sprite;
			}
			else if (image.gameObject.name == "mg_sd_coin_icon")
			{
				sprite2 = image.sprite;
			}
		}
		Transform[] componentsInChildren2 = base.gameObject.GetComponentsInChildren<Transform>(true);
		foreach (Transform hudChild in componentsInChildren2)
		{
			if (hudChild.name == "mg_sd_hud_left" || hudChild.name == "mg_sd_hud_right")
			{
				hudChild.gameObject.SetActive(false);
			}
		}
		m_hudTop = CreateRect("mg_sd_hud_top", base.transform);
		m_hudTop.anchorMin = new Vector2(0.5f, 1f);
		m_hudTop.anchorMax = new Vector2(0.5f, 1f);
		m_hudTop.pivot = new Vector2(0.5f, 1f);
		m_hudTop.anchoredPosition = Vector2.zero;
		m_hudTop.sizeDelta = new Vector2(BoardViewWidth, BoardViewHeight);
		m_hudBottom = CreateRect("mg_sd_hud_bottom", base.transform);
		m_hudBottom.anchorMin = new Vector2(0.5f, 0f);
		m_hudBottom.anchorMax = new Vector2(0.5f, 0f);
		m_hudBottom.pivot = new Vector2(0.5f, 0f);
		m_hudBottom.anchoredPosition = Vector2.zero;
		m_hudBottom.sizeDelta = new Vector2(BoardViewWidth, 80f);
		CreateHudIcon("mg_sd_hud_sushi_icon", sprite, new Vector2(34f, 30f), new Vector2(53f, 53f));
		m_hudSushi = CreateOutlinedLabel("mg_sd_hud_sushi_count", m_hudTop, new Vector2(62f, 30f), new Vector2(0f, 0.5f), 26f, TextAlignmentOptions.MidlineLeft);
		CreateHudIcon("mg_sd_hud_coin_icon", sprite2, new Vector2(BoardViewWidth * 0.5f - 54f, 28f), new Vector2(54f, 55f));
		m_hudCoins = CreateOutlinedLabel("mg_sd_hud_coins_count", m_hudTop, new Vector2(BoardViewWidth * 0.5f - 18f, 28f), new Vector2(0f, 0.5f), 24f, TextAlignmentOptions.MidlineLeft);
		m_hint = CreateOutlinedLabel("mg_sd_hint", m_hudBottom, new Vector2(BoardViewWidth * 0.5f, 40f), new Vector2(0.5f, 0.5f), 24f, TextAlignmentOptions.Center);
		RectTransform rectTransform = (RectTransform)m_hint[0].transform.parent;
		rectTransform.anchorMin = Vector2.zero;
		rectTransform.anchorMax = Vector2.zero;
		rectTransform.anchoredPosition = new Vector2(BoardViewWidth * 0.5f, 40f);
		m_shownSushi = -1;
		m_shownCoins = -1;
		UpdateHudScale();
	}

	private void UpdateHudScale()
	{
		if (m_hudTop == null)
		{
			return;
		}
		float num = ((RectTransform)base.transform).rect.width / BoardViewWidth;
		if (num <= 0f)
		{
			num = 1f;
		}
		Vector3 localScale = new Vector3(num, num, 1f);
		m_hudTop.localScale = localScale;
		m_hudBottom.localScale = localScale;
	}

	private void CreateHudIcon(string _name, Sprite _sprite, Vector2 _center, Vector2 _size)
	{
		if (_sprite == null)
		{
			return;
		}
		RectTransform rectTransform = CreateRect(_name, m_hudTop);
		rectTransform.anchorMin = new Vector2(0f, 1f);
		rectTransform.anchorMax = new Vector2(0f, 1f);
		rectTransform.pivot = new Vector2(0.5f, 0.5f);
		rectTransform.anchoredPosition = new Vector2(_center.x, 0f - _center.y);
		rectTransform.sizeDelta = _size;
		Image image = rectTransform.gameObject.AddComponent<Image>();
		image.sprite = _sprite;
		image.preserveAspect = true;
		image.raycastTarget = false;
	}

	private TMP_Text[] CreateOutlinedLabel(string _name, RectTransform _parent, Vector2 _position, Vector2 _pivot, float _size, TextAlignmentOptions _alignment)
	{
		RectTransform rectTransform = CreateRect(_name, _parent);
		rectTransform.anchorMin = new Vector2(0f, 1f);
		rectTransform.anchorMax = new Vector2(0f, 1f);
		rectTransform.pivot = _pivot;
		rectTransform.anchoredPosition = new Vector2(_position.x, 0f - _position.y);
		rectTransform.sizeDelta = new Vector2((_pivot.x == 0f) ? 400f : 1000f, _size * 2f);
		TMP_Text[] array = new TMP_Text[9];
		for (int i = 0; i < 8; i++)
		{
			float f = (float)i * Mathf.PI * 0.25f;
			array[i] = CreateLabel(rectTransform, string.Empty, _size, HudStrokeColor);
			array[i].alignment = _alignment;
			RectTransform rectTransform2 = array[i].rectTransform;
			Vector2 vector = new Vector2(Mathf.Cos(f), Mathf.Sin(f)) * HudStroke;
			rectTransform2.offsetMin = vector;
			rectTransform2.offsetMax = vector;
		}
		array[8] = CreateLabel(rectTransform, string.Empty, _size, Color.white);
		array[8].alignment = _alignment;
		return array;
	}

	public void ShowPrize(string _title, string _text, System.Action _onOk)
	{
		ClosePrize();
		mg_sd_GameLogic logic = m_minigame.Logic;
		m_prizeCallback = _onOk;
		RectTransform rectTransform = CreateRect("mg_sd_prize_popup", base.transform);
		m_prizeRoot = rectTransform.gameObject;
		rectTransform.anchorMin = Vector2.zero;
		rectTransform.anchorMax = Vector2.one;
		rectTransform.offsetMin = Vector2.zero;
		rectTransform.offsetMax = Vector2.zero;
		rectTransform.SetAsLastSibling();
		Image image = m_prizeRoot.AddComponent<Image>();
		image.color = new Color(0f, 0f, 0f, 0.35f);
		m_prizePanel = CreateRect("panel", rectTransform);
		m_prizePanel.sizeDelta = new Vector2(PrizeWidth, PrizeHeight);
		CreateImage("background", m_prizePanel, logic.PrizeBackground, Vector2.zero, new Vector2(PrizeWidth, PrizeHeight), false);
		RectTransform rectTransform2 = CreateRect("title", m_prizePanel);
		rectTransform2.anchoredPosition = new Vector2(0f, 235f);
		rectTransform2.sizeDelta = new Vector2(460f, 60f);
		CreateLabel(rectTransform2, _title, 34f, PrizeTextColor);
		CreateImage("item_background", m_prizePanel, logic.PrizeItemBackground, new Vector2(0f, 85f), Vector2.zero, true);
		Image image2 = CreateImage("picture", m_prizePanel, logic.PrizeCoinBag, new Vector2(0f, 85f), Vector2.zero, true);
		if (image2 != null && logic.PrizeCoinBag != null)
		{
			Vector2 size = logic.PrizeCoinBag.rect.size;
			float num = Mathf.Min(240f / Mathf.Max(1f, size.x), 180f / Mathf.Max(1f, size.y), 1.2f);
			image2.rectTransform.sizeDelta = size * num;
		}
		RectTransform rectTransform3 = CreateRect("text", m_prizePanel);
		rectTransform3.anchoredPosition = new Vector2(0f, -75f);
		rectTransform3.sizeDelta = new Vector2(470f, 100f);
		TMP_Text tMP_Text = CreateLabel(rectTransform3, _text, 22f, PrizeTextColor);
		tMP_Text.fontStyle = FontStyles.Bold;
		Image image3 = CreateImage("ok", m_prizePanel, logic.PrizeOkButton, new Vector2(0f, -190f), new Vector2(240f, 90f), true);
		image3.raycastTarget = true;
		Button button = image3.gameObject.AddComponent<Button>();
		button.targetGraphic = image3;
		if (logic.PrizeOkButtonPressed != null)
		{
			button.transition = Selectable.Transition.SpriteSwap;
			SpriteState spriteState = default(SpriteState);
			spriteState.highlightedSprite = logic.PrizeOkButtonPressed;
			spriteState.pressedSprite = logic.PrizeOkButtonPressed;
			spriteState.selectedSprite = logic.PrizeOkButton;
			button.spriteState = spriteState;
		}
		button.onClick.AddListener(OnPrizeOk);
		CreateLabel(image3.rectTransform, "OK", 28f, PrizeTextColor);
		m_prizeAge = 0f;
		UpdatePrize();
	}

	private void UpdatePrize()
	{
		if (m_prizeRoot == null)
		{
			return;
		}
		m_prizeAge += Time.deltaTime;
		float num = Mathf.Clamp01(m_prizeAge / 0.22f) - 1f;
		float num2 = 1f + (2.70158f * num * num * num + 1.70158f * num * num);
		Rect rect = ((RectTransform)m_prizeRoot.transform).rect;
		float num3 = Mathf.Min(1f, rect.width * 0.92f / PrizeWidth, rect.height * 0.92f / PrizeHeight);
		if (num3 <= 0f)
		{
			num3 = 1f;
		}
		float num4 = Mathf.LerpUnclamped(0.6f, 1f, num2) * num3;
		m_prizePanel.localScale = new Vector3(num4, num4, 1f);
		if (m_prizeAge > 0.22f && mg_sd_Input.ConfirmPressed())
		{
			OnPrizeOk();
		}
	}

	private void OnPrizeOk()
	{
		System.Action prizeCallback = m_prizeCallback;
		ClosePrize();
		if (prizeCallback != null)
		{
			prizeCallback();
		}
	}

	private void ClosePrize()
	{
		m_prizeCallback = null;
		if (m_prizeRoot != null)
		{
			Object.Destroy(m_prizeRoot);
			m_prizeRoot = null;
			m_prizePanel = null;
		}
	}

	private static RectTransform CreateRect(string _name, Transform _parent)
	{
		GameObject gameObject = new GameObject(_name, typeof(RectTransform));
		gameObject.layer = _parent.gameObject.layer;
		RectTransform rectTransform = (RectTransform)gameObject.transform;
		rectTransform.SetParent(_parent, false);
		return rectTransform;
	}

	private static Image CreateImage(string _name, RectTransform _parent, Sprite _sprite, Vector2 _position, Vector2 _size, bool _nativeSize)
	{
		RectTransform rectTransform = CreateRect(_name, _parent);
		rectTransform.anchoredPosition = _position;
		Image image = rectTransform.gameObject.AddComponent<Image>();
		image.raycastTarget = false;
		image.sprite = _sprite;
		if (_sprite == null)
		{
			image.enabled = _size != Vector2.zero;
			image.color = new Color(0.86f, 0.82f, 0.71f, 1f);
		}
		if (_nativeSize && _sprite != null)
		{
			image.SetNativeSize();
		}
		else
		{
			rectTransform.sizeDelta = _size;
		}
		return image;
	}

	private TMP_Text CreateLabel(RectTransform _parent, string _text, float _size, Color _color)
	{
		RectTransform rectTransform = CreateRect("label", _parent);
		rectTransform.anchorMin = Vector2.zero;
		rectTransform.anchorMax = Vector2.one;
		rectTransform.offsetMin = Vector2.zero;
		rectTransform.offsetMax = Vector2.zero;
		TextMeshProUGUI textMeshProUGUI = rectTransform.gameObject.AddComponent<TextMeshProUGUI>();
		TMP_FontAsset tMP_FontAsset = GetLabelFont();
		if (tMP_FontAsset != null)
		{
			textMeshProUGUI.font = tMP_FontAsset;
		}
		textMeshProUGUI.text = _text;
		textMeshProUGUI.fontSize = _size;
		textMeshProUGUI.color = _color;
		textMeshProUGUI.alignment = TextAlignmentOptions.Center;
		textMeshProUGUI.raycastTarget = false;
		return textMeshProUGUI;
	}
}
