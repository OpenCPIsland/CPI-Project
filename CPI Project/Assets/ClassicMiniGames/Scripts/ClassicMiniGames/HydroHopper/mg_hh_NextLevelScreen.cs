using DisneyMobile.CoreUnitySystems;
using HydroHopper;
using MinigameFramework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class mg_hh_NextLevelScreen : MinigameScreen
{
	private Button m_btnNext;

	private bool m_closing;

	public override void LoadUI(Dictionary<string, string> propertyList = null)
	{
		base.LoadUI(propertyList);
		mg_HydroHopper active = MinigameManager.GetActive<mg_HydroHopper>();
		int num = (active != null && active.Logic != null) ? active.Logic.CurrentLevel : 2;
		int num2 = (num < 10) ? Mathf.Max(1, num - 1) : 8;
		foreach (Transform item in base.gameObject.GetComponentsInChildren<Transform>(true))
		{
			string name = item.gameObject.name;
			if (name.StartsWith("mg_hh_help") && name.Length == "mg_hh_help".Length + 1)
			{
				item.gameObject.SetActive(name == "mg_hh_help" + num2);
			}
		}
		foreach (Button button in base.gameObject.GetComponentsInChildren<Button>(true))
		{
			if (button.gameObject.name == "mg_hh_NextLevel")
			{
				m_btnNext = button;
				m_btnNext.onClick.AddListener(OnNextClicked);
			}
		}
	}

	public override void UnloadUI()
	{
		if (m_btnNext != null)
		{
			m_btnNext.onClick.RemoveListener(OnNextClicked);
		}
		base.UnloadUI();
	}

	private void Update()
	{
		if (!MinigameManager.IsPaused && UIManager.Instance.GetTopScreen() == this && mg_hh_Input.ConfirmPressed())
		{
			OnNextClicked();
		}
	}

	public void OnNextClicked()
	{
		if (!m_closing)
		{
			m_closing = true;
			mg_HydroHopper active = MinigameManager.GetActive<mg_HydroHopper>();
			if (active != null)
			{
				active.PlaySFX(mg_hh_Constants.SFX_UI_SELECT);
			}
			UIManager.Instance.PopScreen();
			if (active != null)
			{
				active.StartGame();
			}
		}
	}
}
