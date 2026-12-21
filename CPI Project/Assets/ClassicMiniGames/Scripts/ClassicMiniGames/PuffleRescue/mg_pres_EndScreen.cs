using ClubPenguin.Classic;
using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using PuffleRescue;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class mg_pres_EndScreen : MinigameScreen
{
	private static readonly int[] PUFFLE_TIERS = new int[7]
	{
		1,
		2,
		3,
		4,
		6,
		10,
		20
	};

	private static readonly int[] COIN_TIERS = new int[6]
	{
		1,
		10,
		30,
		60,
		100,
		200
	};

	private static readonly string[,] END_IMAGES = new string[8, 2]
	{
		{ "mg_pres_end_frame", "end_bg" },
		{ "mg_pres_end_puffles1", "end_puffle1" },
		{ "mg_pres_end_puffles2", "end_puffle2" },
		{ "mg_pres_end_puffles3", "end_puffle3" },
		{ "mg_pres_end_puffles4", "end_puffle4" },
		{ "mg_pres_end_puffles5", "end_puffle5" },
		{ "mg_pres_end_puffles6", "end_puffle6" },
		{ "mg_pres_end_puffles7", "end_puffle7" }
	};

	private Button m_btnGetCoins;

	private bool m_closing;

	protected override void Awake()
	{
		base.Awake();
		base.HasPauseButton = false;
		base.ShouldShowPauseOver = false;
	}

	public override void LoadUI(Dictionary<string, string> propertyList = null)
	{
		base.HasPauseButton = false;
		base.LoadUI(propertyList);
		mg_PuffleRescue active = MinigameManager.GetActive<mg_PuffleRescue>();
		mg_pres_GameLogic logic = (active != null) ? active.Logic : null;
		int num = (logic != null) ? logic.TotalPuffles : 0;
		int num2 = (logic != null) ? logic.Coins : 0;
		int num3 = Tier(PUFFLE_TIERS, num);
		int num4 = Tier(COIN_TIERS, num2);
		Transform[] componentsInChildren = base.gameObject.GetComponentsInChildren<Transform>(true);
		foreach (Transform transform in componentsInChildren)
		{
			string name = transform.gameObject.name;
			if (name.StartsWith("mg_pres_end_puffles") && name.Length == "mg_pres_end_puffles".Length + 1)
			{
				transform.gameObject.SetActive(name == "mg_pres_end_puffles" + num3);
			}
			else if (name.StartsWith("mg_pres_end_coins") && name.Length == "mg_pres_end_coins".Length + 1)
			{
				transform.gameObject.SetActive(name == "mg_pres_end_coins" + num4);
			}
			else if (name == "mg_pres_end_message")
			{
				transform.GetComponent<TMP_Text>().text = ((num > 29) ? mg_pres_Constants.Translate("Activity.MiniGames.RescueEpic", "Epic Rescue!") : ((num > 14) ? mg_pres_Constants.Translate("Activity.MiniGames.RescueAmazing", "Amazing Rescue!") : ((num > 0) ? mg_pres_Constants.Translate("Activity.MiniGames.RescueGreat", "Great Rescue!") : mg_pres_Constants.Translate("Activity.MiniGames.RescueNiceTry", "Nice Try!"))));
			}
			else if (name == "mg_pres_end_puffles_count")
			{
				transform.GetComponent<TMP_Text>().text = string.Format((num == 1) ? mg_pres_Constants.Translate("Activity.MiniGames.RescuePuffle", "{0} Puffle") : mg_pres_Constants.Translate("Activity.MiniGames.RescuePuffles", "{0} Puffles"), num);
			}
			else if (name == "mg_pres_end_coins_count")
			{
				transform.GetComponent<TMP_Text>().text = string.Format((num2 == 1) ? mg_pres_Constants.Translate("Activity.MiniGames.RescueCoin", "{0} Coin") : mg_pres_Constants.Translate("Activity.MiniGames.RescueCoins", "{0} Coins"), num2.ToString("n0"));
			}
			else if (name == "mg_pres_end_frame")
			{
				transform.gameObject.SetActive(active != null && active.Theme != mg_pres_Constants.THEME_SNOW);
			}
			else if (name == "mg_pres_end_getcoins")
			{
				m_btnGetCoins = transform.GetComponent<Button>();
			}
		}
		if (active != null && active.Theme != mg_pres_Constants.THEME_SNOW)
		{
			mg_pres_GameScreen.ApplyThemeImages(base.gameObject, active.Theme, END_IMAGES, new Dictionary<Image, Sprite>(), new Dictionary<Image, Vector2>());
		}
		if (m_btnGetCoins != null)
		{
			m_btnGetCoins.onClick.AddListener(OnGetCoinsClicked);
		}
		ClassicMiniGames.PushBackButtonHandler(OnGetCoinsClicked);
	}

	public override void UnloadUI()
	{
		if (m_btnGetCoins != null)
		{
			m_btnGetCoins.onClick.RemoveListener(OnGetCoinsClicked);
		}
		ClassicMiniGames.RemoveBackButtonHandler(OnGetCoinsClicked);
		base.UnloadUI();
	}

	private void Update()
	{
		if (!m_closing && UIManager.Instance.GetTopScreen() == this && mg_pres_Input.ConfirmPressed())
		{
			OnGetCoinsClicked();
		}
	}

	public void OnGetCoinsClicked()
	{
		if (!m_closing)
		{
			m_closing = true;
			ClassicMiniGames.RemoveBackButtonHandler(OnGetCoinsClicked);
			MinigameManager.GetActive().PlaySFX(mg_pres_Constants.SFX_COINS);
			UIManager.Instance.PopScreen();
			MinigameManager.Instance.OnMinigameEnded();
		}
	}

	private static int Tier(int[] _tiers, int _value)
	{
		int result = 0;
		for (int i = 0; i < _tiers.Length; i++)
		{
			if (_value >= _tiers[i])
			{
				result = i + 1;
			}
		}
		return result;
	}
}
