using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using PuffleRescue;
using System.Collections.Generic;
using UnityEngine.UI;

public class mg_pres_TitleScreen : MinigameScreen
{
	private Button m_btnPlay;

	private Button m_btnPlayCave;

	private Button m_btnPlayVolcano;

	private Button m_btnInstructions;

	public override void LoadUI(Dictionary<string, string> propertyList = null)
	{
		base.LoadUI(propertyList);
		Button[] componentsInChildren = base.gameObject.GetComponentsInChildren<Button>(true);
		foreach (Button button in componentsInChildren)
		{
			if (button.gameObject.name == "mg_pres_PlayBlue")
			{
				m_btnPlay = button;
			}
			else if (button.gameObject.name == "mg_pres_PlayPink")
			{
				m_btnPlayCave = button;
			}
			else if (button.gameObject.name == "mg_pres_PlayBlack")
			{
				m_btnPlayVolcano = button;
			}
			else if (button.gameObject.name == "mg_pres_Instructions")
			{
				m_btnInstructions = button;
			}
		}
		if (m_btnPlay != null)
		{
			m_btnPlay.onClick.AddListener(OnPlayClicked);
		}
		if (m_btnPlayCave != null)
		{
			m_btnPlayCave.interactable = mg_pres_Constants.IsThemeReady(mg_pres_Constants.THEME_CAVE);
			m_btnPlayCave.onClick.AddListener(OnPlayCaveClicked);
		}
		if (m_btnPlayVolcano != null)
		{
			m_btnPlayVolcano.interactable = mg_pres_Constants.IsThemeReady(mg_pres_Constants.THEME_VOLCANO);
			m_btnPlayVolcano.onClick.AddListener(OnPlayVolcanoClicked);
		}
		if (m_btnInstructions != null)
		{
			m_btnInstructions.onClick.AddListener(OnInstructionsClicked);
		}
		Minigame active = MinigameManager.GetActive();
		if (active != null)
		{
			active.PlaySFX(mg_pres_Constants.SFX_UI_AMBIENCE);
		}
	}

	public override void UnloadUI()
	{
		if (m_btnPlay != null)
		{
			m_btnPlay.onClick.RemoveListener(OnPlayClicked);
		}
		if (m_btnPlayCave != null)
		{
			m_btnPlayCave.onClick.RemoveListener(OnPlayCaveClicked);
		}
		if (m_btnPlayVolcano != null)
		{
			m_btnPlayVolcano.onClick.RemoveListener(OnPlayVolcanoClicked);
		}
		if (m_btnInstructions != null)
		{
			m_btnInstructions.onClick.RemoveListener(OnInstructionsClicked);
		}
		base.UnloadUI();
	}

	private float m_dripClock;

	private int m_dripTimer = 100;

	private void Update()
	{
		if (!MinigameManager.IsPaused && UIManager.Instance.GetTopScreen() == this && mg_pres_Input.ConfirmPressed())
		{
			OnPlayClicked();
		}
		UpdateDrips();
	}

	private void UpdateDrips()
	{
		if (MinigameManager.IsPaused || UIManager.Instance.GetTopScreen() != this)
		{
			return;
		}
		m_dripClock += UnityEngine.Time.deltaTime;
		while (m_dripClock >= 1f / 24f)
		{
			m_dripClock -= 1f / 24f;
			if (m_dripTimer > 0)
			{
				m_dripTimer--;
				if ((m_dripTimer == 80 || m_dripTimer == 50) && UnityEngine.Random.Range(0, 2) == 0)
				{
					Drip();
				}
			}
			else
			{
				m_dripTimer = 100;
				Drip();
			}
		}
	}

	private void Drip()
	{
		int num = UnityEngine.Random.Range(1, 7);
		Minigame active = MinigameManager.GetActive();
		if (num <= 4 && active != null)
		{
			active.PlaySFX(mg_pres_Constants.SFX_UI_DRIP + num);
		}
	}

	public void OnPlayClicked()
	{
		StartTheme(mg_pres_Constants.THEME_SNOW);
	}

	public void OnPlayCaveClicked()
	{
		StartTheme(mg_pres_Constants.THEME_CAVE);
	}

	public void OnPlayVolcanoClicked()
	{
		StartTheme(mg_pres_Constants.THEME_VOLCANO);
	}

	private void StartTheme(string _theme)
	{
		if (!mg_pres_Constants.IsThemeReady(_theme))
		{
			return;
		}
		mg_PuffleRescue active = MinigameManager.GetActive<mg_PuffleRescue>();
		if (active == null)
		{
			return;
		}
		active.Theme = _theme;
		active.StopSFX(mg_pres_Constants.SFX_UI_AMBIENCE);
		active.PlaySFX(mg_pres_Constants.SFX_START_GAME);
		UIManager.Instance.PopScreen();
		UIManager.Instance.OpenScreen("mg_pres_GameScreen", false, null, null);
	}

	public void OnInstructionsClicked()
	{
		MinigameManager.GetActive().PlaySFX(mg_pres_Constants.SFX_UI_SELECT);
		UIManager.Instance.OpenScreen("mg_pres_InstructionScreen", false, null, null);
	}
}
