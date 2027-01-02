using System;
using System.Collections.Generic;
using System.Globalization;
using MinigameFramework;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

[AutoStaticsCleanup]
public static partial class ClassicMinigameDoubleCoins
{
	private const string GAME_KEY = "ClassicMiniGames.DailyDoubleCoins.Game";
	private const string DATE_KEY = "ClassicMiniGames.DailyDoubleCoins.Date";

	public static bool ForceAllGames { get; private set; }

	public static int GamesPerDay { get; private set; } = 1;

	public static List<string> BlockedGameIds { get; private set; } = new List<string>();

	private static readonly string[] GAME_IDS =
	{
		"mg_BeanCounter",
		"mg_IceFishing",
		"mg_JetpackReboot",
		"mg_PuffleRoundup",
		"mg_Pizzatron",
		"mg_SmoothieSmash",
		"mg_SushiDrop",
		"mg_PuffleRescue",
		"mg_HydroHopper",
		"mg_SystemDefender",
		"mg_AquaGrabber",
		"mg_CatchinWaves",
		"mg_ThinIce",
		"mg_PuffleScape",
		"mg_CardJitsu",
		"mg_DanceContest",
		"mg_CartSurfer",
		"mg_PuffleLaunch",
		"mg_SmoothieSmashClassic",
		"mg_IceFishingClassic"
	};

	public static List<string> GetActiveGameIds()
	{
		List<string> gameIds = GetDailyOrder();
		gameIds.RemoveAll(BlockedGameIds.Contains);
		int count = ForceAllGames ? gameIds.Count : Mathf.Clamp(GamesPerDay, 0, gameIds.Count);
		return gameIds.GetRange(0, count);
	}

	private static List<string> GetDailyOrder()
	{
		string utcDate = DateTime.UtcNow.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
		string savedGames = PlayerPrefs.GetString(DATE_KEY, string.Empty) == utcDate ? PlayerPrefs.GetString(GAME_KEY, string.Empty) : string.Empty;
		List<string> order = new List<string>();
		foreach (string savedGame in savedGames.Split(','))
		{
			if (Array.IndexOf(GAME_IDS, savedGame) >= 0 && !order.Contains(savedGame))
			{
				order.Add(savedGame);
			}
		}

		if (order.Count == GAME_IDS.Length)
		{
			return order;
		}

		List<string> remaining = new List<string>(GAME_IDS);
		remaining.RemoveAll(order.Contains);
		while (remaining.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, remaining.Count);
			order.Add(remaining[index]);
			remaining.RemoveAt(index);
		}

		PlayerPrefs.SetString(DATE_KEY, utcDate);
		PlayerPrefs.SetString(GAME_KEY, string.Join(",", order.ToArray()));
		PlayerPrefs.Save();
		return order;
	}

	public static bool IsActive(Minigame minigame)
	{
		return minigame != null && GetActiveGameIds().Contains(minigame.GetType().Name);
	}

	public static void SetForceAllGames(bool forceAllGames)
	{
		ForceAllGames = forceAllGames;
	}

	public static void SetGamesPerDay(int gamesPerDay)
	{
		GamesPerDay = gamesPerDay;
	}

	public static void SetBlockedGames(mg_PlatformPopup platformPopup)
	{
		BlockedGameIds = new List<string>();
		foreach (EMinigameTypes minigame in Enum.GetValues(typeof(EMinigameTypes)))
		{
			if (!platformPopup.Blocks(minigame))
			{
				continue;
			}
			string blockedId = "mg_" + minigame.ToString().Replace("_", string.Empty);
			foreach (string gameId in GAME_IDS)
			{
				if (string.Equals(gameId, blockedId, StringComparison.OrdinalIgnoreCase))
				{
					BlockedGameIds.Add(gameId);
				}
			}
		}
	}
}

public class mg_DailyDoubleCoins : MonoBehaviour
{
	private const int GAME_COUNT = 20;

	[Header("Double Coins")]
	[Range(0, GAME_COUNT)]
	public int gamesPerDay = 1;
	public bool forceAllGamesDoubleCoins;
	public List<string> todaysGames = new List<string>();
	public mg_PlatformPopup platformPopup;

	[Header("2x Badges")]
	public GameObject beanCounterObject;
	public GameObject iceFishingObject;
	public GameObject jetpackRebootObject;
	public GameObject puffleRoundupObject;
	public GameObject pizzatronObject;
	public GameObject smoothieSmashObject;
	public GameObject sushiDropObject;
	public GameObject puffleRescueObject;
	public GameObject hydroHopperObject;
	public GameObject systemDefenderObject;
	public GameObject aquaGrabberObject;
	public GameObject catchinWavesObject;
	public GameObject thinIceObject;
	public GameObject puffleScapeObject;
	public GameObject cardJitsuObject;
	public GameObject danceContestObject;
	public GameObject cartSurferObject;
	public GameObject puffleLaunchObject;
	public GameObject smoothieSmashClassicObject;

	public GameObject iceFishingClassicObject;

	private DateTime m_nextUtcDay;
	private bool m_previousForceAllGames;
	private int m_previousGamesPerDay;

	private void Start()
	{
		ClassicMinigameDoubleCoins.SetBlockedGames(platformPopup);
		ApplySettings();
	}

	private void Update()
	{
		if (m_previousForceAllGames != forceAllGamesDoubleCoins || m_previousGamesPerDay != gamesPerDay)
		{
			ApplySettings();
		}

		if (DateTime.UtcNow >= m_nextUtcDay)
		{
			RefreshGameObjects();
		}
	}

	private void ApplySettings()
	{
		m_previousForceAllGames = forceAllGamesDoubleCoins;
		m_previousGamesPerDay = gamesPerDay;
		ClassicMinigameDoubleCoins.SetForceAllGames(forceAllGamesDoubleCoins);
		ClassicMinigameDoubleCoins.SetGamesPerDay(gamesPerDay);
		RefreshGameObjects();
	}

	private void RefreshGameObjects()
	{
		DateTime utcDate = DateTime.UtcNow.Date;
		todaysGames = ClassicMinigameDoubleCoins.GetActiveGameIds();
		SetGameObjectActive(beanCounterObject, todaysGames.Contains("mg_BeanCounter"));
		SetGameObjectActive(iceFishingObject, todaysGames.Contains("mg_IceFishing"));
		SetGameObjectActive(jetpackRebootObject, todaysGames.Contains("mg_JetpackReboot"));
		SetGameObjectActive(puffleRoundupObject, todaysGames.Contains("mg_PuffleRoundup"));
		SetGameObjectActive(pizzatronObject, todaysGames.Contains("mg_Pizzatron"));
		SetGameObjectActive(smoothieSmashObject, todaysGames.Contains("mg_SmoothieSmash"));
		SetGameObjectActive(sushiDropObject, todaysGames.Contains("mg_SushiDrop"));
		SetGameObjectActive(puffleRescueObject, todaysGames.Contains("mg_PuffleRescue"));
		SetGameObjectActive(hydroHopperObject, todaysGames.Contains("mg_HydroHopper"));
		SetGameObjectActive(systemDefenderObject, todaysGames.Contains("mg_SystemDefender"));
		SetGameObjectActive(aquaGrabberObject, todaysGames.Contains("mg_AquaGrabber"));
		SetGameObjectActive(catchinWavesObject, todaysGames.Contains("mg_CatchinWaves"));
		SetGameObjectActive(thinIceObject, todaysGames.Contains("mg_ThinIce"));
		SetGameObjectActive(puffleScapeObject, todaysGames.Contains("mg_PuffleScape"));
		SetGameObjectActive(cardJitsuObject, todaysGames.Contains("mg_CardJitsu"));
		SetGameObjectActive(danceContestObject, todaysGames.Contains("mg_DanceContest"));
		SetGameObjectActive(cartSurferObject, todaysGames.Contains("mg_CartSurfer"));
		SetGameObjectActive(puffleLaunchObject, todaysGames.Contains("mg_PuffleLaunch"));
		SetGameObjectActive(smoothieSmashClassicObject, todaysGames.Contains("mg_SmoothieSmashClassic"));
		SetGameObjectActive(iceFishingClassicObject, todaysGames.Contains("mg_IceFishingClassic"));
		m_nextUtcDay = utcDate.AddDays(1);
	}

	private static void SetGameObjectActive(GameObject target, bool isActive)
	{
		if (target != null && target.activeSelf != isActive)
		{
			target.SetActive(isActive);
		}
	}
}
