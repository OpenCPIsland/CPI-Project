using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using SushiDrop;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class mg_sd_InstructionScreen : MinigameScreen
{
	private const float PanelSize = 600f;

	private const float PanelHeightFraction = 0.74f;

	private const float PanelWidthFraction = 0.9f;

	private const float PanelDownOffset = 0.05f;

	private RectTransform m_root;

	private RectTransform m_panel;

	public override void LoadUI(Dictionary<string, string> propertyList = null)
	{
		base.HasPauseButton = true;
		base.LoadUI(propertyList);
		Button[] componentsInChildren = base.gameObject.GetComponentsInChildren<Button>();
		foreach (Button button in componentsInChildren)
		{
			if (button.gameObject.name == "mg_sd_Back")
			{
				button.onClick.AddListener(OnBackClicked);
			}
			if (button.gameObject.name == "mg_sd_PlayGame")
			{
				button.onClick.AddListener(OnPlayClicked);
			}
		}
		BuildPanel();
	}

	private void BuildPanel()
	{
		m_root = null;
		RectTransform[] componentsInChildren = base.gameObject.GetComponentsInChildren<RectTransform>(true);
		foreach (RectTransform rectTransform in componentsInChildren)
		{
			if (rectTransform.name == "mg_sd_pf_InstructionScreen")
			{
				m_root = rectTransform;
				break;
			}
		}
		if (m_root == null)
		{
			m_root = (RectTransform)base.transform;
		}
		List<Transform> list = new List<Transform>();
		foreach (Transform item in m_root)
		{
			if (item.name != "mg_sd_Back" && item.name != "mg_sd_PlayGame")
			{
				list.Add(item);
			}
		}
		GameObject gameObject = new GameObject("mg_sd_tip_panel", typeof(RectTransform));
		gameObject.layer = m_root.gameObject.layer;
		m_panel = (RectTransform)gameObject.transform;
		m_panel.SetParent(m_root, false);
		m_panel.SetAsFirstSibling();
		m_panel.anchorMin = new Vector2(0.5f, 0.5f);
		m_panel.anchorMax = new Vector2(0.5f, 0.5f);
		m_panel.pivot = new Vector2(0.5f, 0.5f);
		m_panel.sizeDelta = new Vector2(PanelSize, PanelSize);
		foreach (Transform item2 in list)
		{
			item2.SetParent(m_panel, false);
		}
		UpdatePanel();
	}

	private void UpdatePanel()
	{
		if (m_panel == null || m_root == null)
		{
			return;
		}
		Rect rect = m_root.rect;
		if (rect.height <= 0f || rect.width <= 0f)
		{
			return;
		}
		float num = Mathf.Min(rect.height * PanelHeightFraction / PanelSize, rect.width * PanelWidthFraction / PanelSize);
		m_panel.localScale = new Vector3(num, num, 1f);
		m_panel.anchoredPosition = new Vector2(0f, (0f - rect.height) * PanelDownOffset);
	}

	public override void UnloadUI()
	{
		Button[] componentsInChildren = base.gameObject.GetComponentsInChildren<Button>();
		foreach (Button button in componentsInChildren)
		{
			if (button.gameObject.name == "mg_sd_Back")
			{
				button.onClick.RemoveListener(OnBackClicked);
			}
			if (button.gameObject.name == "mg_sd_PlayGame")
			{
				button.onClick.RemoveListener(OnPlayClicked);
			}
		}
		base.UnloadUI();
	}

	private void Update()
	{
		UpdatePanel();
		if (!MinigameManager.IsPaused && UIManager.Instance.GetTopScreen() == this)
		{
			if (mg_sd_Input.ConfirmPressed())
			{
				OnPlayClicked();
			}
			else if (mg_sd_Input.BackPressed())
			{
				OnBackClicked();
			}
		}
	}

	public override void CloseScreen()
	{
		base.CloseScreen();
	}

	public void OnBackClicked()
	{
		UIManager.Instance.PopScreen();
	}

	public void OnPlayClicked()
	{
		MinigameManager.GetActive().PlaySFX(mg_sd_Constants.SFX_UI_SELECT);
		UIManager.Instance.PopScreen();
		UIManager.Instance.PopScreen();
		UIManager.Instance.OpenScreen("mg_sd_GameScreen", false, null, null);
	}
}
