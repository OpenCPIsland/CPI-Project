using DisneyMobile.CoreUnitySystems;
using HydroHopper;
using MinigameFramework;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;

public class mg_hh_InstructionScreen : MinigameScreen
{
	private Button m_btnReady;

	private bool m_closing;

	public override void LoadUI(Dictionary<string, string> propertyList = null)
	{
		base.LoadUI(propertyList);
		foreach (TMP_Text item in base.gameObject.GetComponentsInChildren<TMP_Text>(true))
		{
			if (item.gameObject.name == "mg_hh_instruction")
			{
				item.text = mg_hh_Constants.IS_MOBILE ? mg_hh_Constants.Translate(mg_hh_Constants.TOKEN_INSTRUCTIONS_MOBILE, "DRAG TO MOVE.\nTAP TO JUMP!") : mg_hh_Constants.Translate(mg_hh_Constants.TOKEN_INSTRUCTIONS, "USE YOUR MOUSE TO MOVE.\nCLICK TO JUMP!");
			}
		}
		foreach (Button button in base.gameObject.GetComponentsInChildren<Button>(true))
		{
			if (button.gameObject.name == "mg_hh_Ready")
			{
				m_btnReady = button;
				m_btnReady.onClick.AddListener(OnReadyClicked);
			}
		}
	}

	public override void UnloadUI()
	{
		if (m_btnReady != null)
		{
			m_btnReady.onClick.RemoveListener(OnReadyClicked);
		}
		base.UnloadUI();
	}

	private void Update()
	{
		if (!MinigameManager.IsPaused && UIManager.Instance.GetTopScreen() == this && mg_hh_Input.ConfirmPressed())
		{
			OnReadyClicked();
		}
	}

	public void OnReadyClicked()
	{
		if (!m_closing)
		{
			m_closing = true;
			MinigameManager.GetActive().PlaySFX(mg_hh_Constants.SFX_UI_SELECT);
			UIManager.Instance.PopScreen();
			UIManager.Instance.OpenScreen("mg_hh_GameScreen", false, null, null);
		}
	}
}
