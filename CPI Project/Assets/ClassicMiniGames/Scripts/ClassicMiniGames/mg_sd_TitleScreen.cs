using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using SushiDrop;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class mg_sd_TitleScreen : MinigameScreen
{
	private GameObject m_background;

	private Button m_btnPlay;

	private Button m_btnInstructions;

	private TMP_Text m_title;

	private TMP_Text[] m_titleOutline;

	private static readonly Color TitleStrokeColor = new Color32(0, 51, 85, 255);

	private const float TitleStrokeRatio = 0.065f;

	private const int TitleStrokeSteps = 16;

	private const float TitleStrokeSoften = 0.3f;

	private Material m_titleOutlineMaterial;

	protected override void Awake()
	{
		base.Awake();
		mg_SushiDrop active = MinigameManager.GetActive<mg_SushiDrop>();
		m_background = active.Resources.GetInstancedResource(mg_sd_EResourceList.TITLE_ASSET_BACKGROUND);
		LayoutBackground(active.MainCamera);
	}

	private void LayoutBackground(Camera _camera)
	{
		if (_camera == null || m_background == null)
		{
			return;
		}
		float num = _camera.orthographicSize * 2f;
		float num2 = num * _camera.aspect;
		Vector3 position = _camera.transform.position;
		float num3 = position.y + num * 0.5f;
		SpriteRenderer component = m_background.GetComponent<SpriteRenderer>();
		float num4 = 1f;
		if (component != null && component.sprite != null)
		{
			Vector2 vector = component.sprite.bounds.size;
			num4 = Mathf.Max(num2 / vector.x, num / vector.y);
			m_background.transform.localScale = new Vector3(num4, num4, 1f);
			m_background.transform.position = new Vector3(position.x, num3 - vector.y * num4 * 0.5f, 0f);
		}
		Transform transform = m_background.transform.Find("mg_sd_TopArt");
		if (transform == null)
		{
			return;
		}
		SpriteRenderer component2 = transform.GetComponent<SpriteRenderer>();
		if (component2 != null && component2.sprite != null)
		{
			Vector2 vector2 = component2.sprite.bounds.size;
			float num5 = num2 / vector2.x;
			transform.localScale = new Vector3(num5 / num4, num5 / num4, 1f);
			transform.position = new Vector3(position.x, num3 - vector2.y * num5 * 0.5f, 0f);
		}
	}

	private void SetupTitle()
	{
		TMP_Text[] componentsInChildren = base.gameObject.GetComponentsInChildren<TMP_Text>(true);
		foreach (TMP_Text tMP_Text in componentsInChildren)
		{
			if (tMP_Text.gameObject.name == "mg_sd_title")
			{
				m_title = tMP_Text;
				break;
			}
		}
		if (m_title == null)
		{
			return;
		}
		m_title.color = Color.white;
		float num = m_title.fontSize * TitleStrokeRatio;
		RectTransform rectTransform = m_title.rectTransform;
		int siblingIndex = rectTransform.GetSiblingIndex();
		m_titleOutlineMaterial = new Material(m_title.fontSharedMaterial);
		m_titleOutlineMaterial.EnableKeyword(ShaderUtilities.Keyword_Outline);
		m_titleOutlineMaterial.SetFloat(ShaderUtilities.ID_OutlineWidth, TitleStrokeSoften);
		m_titleOutlineMaterial.SetColor(ShaderUtilities.ID_OutlineColor, TitleStrokeColor);
		m_titleOutline = new TMP_Text[TitleStrokeSteps];
		for (int i = 0; i < TitleStrokeSteps; i++)
		{
			GameObject gameObject = new GameObject("mg_sd_title_outline", typeof(RectTransform));
			gameObject.layer = m_title.gameObject.layer;
			RectTransform rectTransform2 = (RectTransform)gameObject.transform;
			rectTransform2.SetParent(rectTransform.parent, false);
			rectTransform2.SetSiblingIndex(siblingIndex);
			rectTransform2.anchorMin = rectTransform.anchorMin;
			rectTransform2.anchorMax = rectTransform.anchorMax;
			rectTransform2.pivot = rectTransform.pivot;
			rectTransform2.sizeDelta = rectTransform.sizeDelta;
			float f = (float)i * Mathf.PI * 2f / (float)TitleStrokeSteps;
			rectTransform2.anchoredPosition = rectTransform.anchoredPosition + new Vector2(Mathf.Cos(f), Mathf.Sin(f)) * num;
			TextMeshProUGUI textMeshProUGUI = gameObject.AddComponent<TextMeshProUGUI>();
			textMeshProUGUI.font = m_title.font;
			textMeshProUGUI.fontSharedMaterial = m_titleOutlineMaterial;
			textMeshProUGUI.fontSize = m_title.fontSize;
			textMeshProUGUI.fontStyle = m_title.fontStyle;
			textMeshProUGUI.alignment = m_title.alignment;
			textMeshProUGUI.textWrappingMode = m_title.textWrappingMode;
			textMeshProUGUI.color = TitleStrokeColor;
			textMeshProUGUI.raycastTarget = false;
			textMeshProUGUI.text = m_title.text;
			m_titleOutline[i] = textMeshProUGUI;
		}
	}

	private void SyncTitleOutline()
	{
		if (m_title == null || m_titleOutline == null)
		{
			return;
		}
		foreach (TMP_Text tMP_Text in m_titleOutline)
		{
			if (tMP_Text != null && tMP_Text.text != m_title.text)
			{
				tMP_Text.text = m_title.text;
			}
		}
	}

	public override void LoadUI(Dictionary<string, string> propertyList = null)
	{
		base.LoadUI(propertyList);
		Button[] componentsInChildren = base.gameObject.GetComponentsInChildren<Button>(true);
		foreach (Button button in componentsInChildren)
		{
			if (button.gameObject.name == "mg_sd_PlayGame")
			{
				m_btnPlay = button;
			}
			else if (button.gameObject.name == "mg_sd_Instructions")
			{
				m_btnInstructions = button;
			}
		}
		m_btnPlay.onClick.AddListener(OnPlayClicked);
		m_btnInstructions.onClick.AddListener(OnInstructionsClicked);
		SetupTitle();
	}

	public override void UnloadUI()
	{
		m_btnPlay.onClick.RemoveListener(OnPlayClicked);
		m_btnInstructions.onClick.RemoveListener(OnInstructionsClicked);
		base.UnloadUI();
		if (m_titleOutlineMaterial != null)
		{
			Object.Destroy(m_titleOutlineMaterial);
			m_titleOutlineMaterial = null;
		}
		Object.Destroy(m_background);
		mg_SushiDrop active = MinigameManager.GetActive<mg_SushiDrop>();
		if (active != null)
		{
			active.Resources.UnloadResource(mg_sd_EResourceList.TITLE_ASSET_BACKGROUND);
		}
	}

	private void Update()
	{
		SyncTitleOutline();
		if (!MinigameManager.IsPaused && UIManager.Instance.GetTopScreen() == this && m_btnPlay != null && m_btnPlay.gameObject.activeInHierarchy && mg_sd_Input.ConfirmPressed())
		{
			OnPlayClicked();
		}
	}

	public void OnPlayClicked()
	{
		MinigameManager.GetActive().PlaySFX(mg_sd_Constants.SFX_UI_SELECT);
		UIManager.Instance.PopScreen();
		UIManager.Instance.OpenScreen("mg_sd_GameScreen", false, null, null);
	}

	public void OnInstructionsClicked()
	{
		MinigameManager.GetActive().PlaySFX(mg_sd_Constants.SFX_UI_SELECT);
		UIManager.Instance.OpenScreen("mg_sd_InstructionScreen", false, null, null);
		SetButtonsVisible(false);
	}

	public override void CloseScreen()
	{
		base.CloseScreen();
	}

	public override void OnPoppedToTop(string prevTopName)
	{
		SetButtonsVisible(true);
		base.OnPoppedToTop(prevTopName);
	}

	private void SetButtonsVisible(bool p_visible)
	{
		m_btnInstructions.gameObject.SetActive(p_visible);
		m_btnPlay.gameObject.SetActive(p_visible);
	}
}
