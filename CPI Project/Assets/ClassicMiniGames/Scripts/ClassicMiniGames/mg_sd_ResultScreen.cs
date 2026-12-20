using ClubPenguin.Classic;
using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using SushiDrop;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;

public class mg_sd_ResultScreen : MinigameScreen
{
	private mg_SushiDrop m_minigame;

	private bool m_closing;

	protected override void Awake()
	{
		base.Awake();
		base.HasPauseButton = false;
		base.ShouldShowPauseOver = false;
		m_minigame = MinigameManager.GetActive<mg_SushiDrop>();
	}

	public override void LoadUI(Dictionary<string, string> propertyList = null)
	{
		base.HasPauseButton = false;
		base.LoadUI(propertyList);
		Button[] componentsInChildren = base.gameObject.GetComponentsInChildren<Button>(true);
		foreach (Button button in componentsInChildren)
		{
			if (button.gameObject.name == "mg_sd_result_exit")
			{
				button.onClick.AddListener(OnBackClicked);
			}
			if (button.gameObject.name == "mg_sd_result_replay")
			{
				button.onClick.AddListener(OnReplayClicked);
				button.gameObject.SetActive(true);
			}
		}
		ClassicMiniGames.PushBackButtonHandler(OnBackClicked);
		mg_sd_GameLogic logic = (m_minigame != null) ? m_minigame.Logic : null;
		TMP_Text[] componentsInChildren2 = base.gameObject.GetComponentsInChildren<TMP_Text>(true);
		foreach (TMP_Text tMP_Text in componentsInChildren2)
		{
			if (logic == null)
			{
				break;
			}
			if (tMP_Text.gameObject.name == "mg_sd_sushi_fed_count")
			{
				tMP_Text.text = logic.SushiFed.ToString();
			}
			else if (tMP_Text.gameObject.name == "mg_sd_coins_round_count")
			{
				tMP_Text.text = logic.RoundCoins.ToString("n0");
			}
			else if (tMP_Text.gameObject.name == "mg_sd_total_coins_count")
			{
				tMP_Text.text = logic.TotalCoins.ToString("n0");
			}
		}
	}

	public override void UnloadUI()
	{
		Button[] componentsInChildren = base.gameObject.GetComponentsInChildren<Button>(true);
		foreach (Button button in componentsInChildren)
		{
			if (button.gameObject.name == "mg_sd_result_exit")
			{
				button.onClick.RemoveListener(OnBackClicked);
			}
			if (button.gameObject.name == "mg_sd_result_replay")
			{
				button.onClick.RemoveListener(OnReplayClicked);
			}
		}
		ClassicMiniGames.RemoveBackButtonHandler(OnBackClicked);
		base.UnloadUI();
	}

	private void Update()
	{
		if (!m_closing && UIManager.Instance.GetTopScreen() == this && mg_sd_Input.ConfirmPressed())
		{
			OnReplayClicked();
		}
	}

	public void OnBackClicked()
	{
		if (!m_closing)
		{
			m_closing = true;
			ClassicMiniGames.RemoveBackButtonHandler(OnBackClicked);
			MinigameManager.GetActive().PlaySFX(mg_sd_Constants.SFX_GAME_OVER_SELECT);
			UIManager.Instance.PopScreen();
			MinigameManager.Instance.OnMinigameEnded();
		}
	}

	public void OnReplayClicked()
	{
		if (!m_closing)
		{
			m_closing = true;
			MinigameManager.GetActive().PlaySFX(mg_sd_Constants.SFX_GAME_OVER_SELECT);
			UIManager.Instance.PopScreen();
			if (m_minigame != null && m_minigame.Logic != null)
			{
				m_minigame.Logic.Restart();
			}
		}
	}
}
