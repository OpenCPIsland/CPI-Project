using DisneyMobile.CoreUnitySystems;
using HydroHopper;
using MinigameFramework;
using System.Collections.Generic;
using UnityEngine.UI;

public class mg_hh_TitleScreen : MinigameScreen
{
	private Button m_btnPlay;

	private bool m_closing;

	public override void LoadUI(Dictionary<string, string> propertyList = null)
	{
		base.LoadUI(propertyList);
		foreach (Button button in base.gameObject.GetComponentsInChildren<Button>(true))
		{
			if (button.gameObject.name == "mg_hh_Play")
			{
				m_btnPlay = button;
				m_btnPlay.onClick.AddListener(OnPlayClicked);
			}
		}
	}

	public override void UnloadUI()
	{
		if (m_btnPlay != null)
		{
			m_btnPlay.onClick.RemoveListener(OnPlayClicked);
		}
		base.UnloadUI();
	}

	private void Update()
	{
		if (!MinigameManager.IsPaused && UIManager.Instance.GetTopScreen() == this && mg_hh_Input.ConfirmPressed())
		{
			OnPlayClicked();
		}
	}

	public void OnPlayClicked()
	{
		if (!m_closing)
		{
			m_closing = true;
			MinigameManager.GetActive().PlaySFX(mg_hh_Constants.SFX_UI_SELECT);
			UIManager.Instance.PopScreen();
			UIManager.Instance.OpenScreen("mg_hh_InstructionScreen", false, null, null);
		}
	}
}
