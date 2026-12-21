using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using PuffleRescue;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class mg_pres_InstructionScreen : MinigameScreen
{
	private Button m_btnClose;

	private bool m_closing;

	public override void LoadUI(Dictionary<string, string> propertyList = null)
	{
		base.HasPauseButton = false;
		base.LoadUI(propertyList);
		Transform[] componentsInChildren2 = base.gameObject.GetComponentsInChildren<Transform>(true);
		foreach (Transform transform in componentsInChildren2)
		{
			TMP_Text component = transform.GetComponent<TMP_Text>();
			if (component == null)
			{
				continue;
			}
			if (transform.gameObject.name == "mg_pres_tip1")
			{
				component.text = mg_pres_Constants.IS_MOBILE ? mg_pres_Constants.Translate("Activity.MiniGames.RescueTip1Mobile", "Use the arrows on screen, or tap beside your penguin to move.") : mg_pres_Constants.Translate("Activity.MiniGames.RescueTip1", "Use the arrow keys or WASD to move.");
			}
			else if (transform.gameObject.name == "mg_pres_tap")
			{
				component.text = mg_pres_Constants.ContinueText();
			}
		}
		Button[] componentsInChildren = base.gameObject.GetComponentsInChildren<Button>(true);
		foreach (Button button in componentsInChildren)
		{
			if (button.gameObject.name == "mg_pres_InstructionsClose")
			{
				m_btnClose = button;
				m_btnClose.onClick.AddListener(OnCloseInstructions);
			}
		}
	}

	public override void UnloadUI()
	{
		if (m_btnClose != null)
		{
			m_btnClose.onClick.RemoveListener(OnCloseInstructions);
		}
		base.UnloadUI();
	}

	private void Update()
	{
		Keyboard current = Keyboard.current;
		if (!m_closing && UIManager.Instance.GetTopScreen() == this && current != null && current.anyKey.wasPressedThisFrame)
		{
			OnCloseInstructions();
		}
	}

	public void OnCloseInstructions()
	{
		if (!m_closing)
		{
			m_closing = true;
			MinigameManager.GetActive().PlaySFX(mg_pres_Constants.SFX_UI_SELECT);
			UIManager.Instance.PopScreen();
		}
	}
}
