#if !UNITY_WEBGL
using ClubPenguin.Chat;
using ClubPenguin.Halloween;
using ClubPenguin.Net.Client;
using ClubPenguin.Tubes;
using ClubPenguin.UI;
using Disney.Kelowna.Common;
using Disney.LaunchPadFramework;
using Disney.MobileNetwork;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using Tweaker.Core;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace ClubPenguin.Net.Lan
{
	[AutoStaticsCleanup]
	public static partial class LanTweaks
	{
		private const double HostTimeoutSeconds = 6.0;

		private const float ServerStopDelaySeconds = 3f;

		private const string HostPref = "LAN.Host";

		private const string JoinPref = "LAN.Join";

		private const string RememberPref = "LAN.Remember";

		private const string BotsPref = "LAN.Bots";

		private const string BotChatPref = "LAN.BotChat";

		private const string BotEmotesPref = "LAN.BotEmotes";

		private const string BotTubesPref = "LAN.BotTubes";

		private const string BotPropsPref = "LAN.BotProps";

		private const string BotFollowPref = "LAN.BotFollow";

		private const string BotActivitiesPref = "LAN.BotActivities";

		private const string HostPartyPref = "LAN.HostParty";

		private const string JoinAddressPref = "LAN.JoinAddress";

		private const string PasswordPref = "LAN.Password";

		private const double HostClothesChance = 0.5;

		private const int MaxBots = 99;

		[NoAutoStaticsCleanup]
		private static readonly object owner = new object();

		private static LanServer server;

		private static LanBeacon beacon;

		private static LanFinder finder;

		private static string joinedAddress;

		private static string joinedName;

		private static bool joinEnabled;

		private static string directAddress;

		private static bool directActive;

		private static string directError;

		private static bool watching;

		private static bool quitHooked;

		private static AndroidJavaObject multicastLock = null;

		[Tweakable("LAN.Host", Description = "Hosts a LAN game on this device. Devices on the same network with LAN.Join on connect by themselves.")]
		[PublicTweak]
		public static bool Host
		{
			get
			{
				return server != null;
			}
			set
			{
				if (value)
				{
					StartHosting();
				}
				else
				{
					StopHosting();
				}
				SavePrefs();
			}
		}

		[Tweakable("LAN.LocalNetworkJoin", Description = "Joins a LAN game: the host in LAN.JoinAddress when one is set, otherwise the first one found on this network. Turn off to go back to Offline Mode.")]
		[PublicTweak]
		public static bool Join
		{
			get
			{
				return joinEnabled || directActive;
			}
			set
			{
				if (value)
				{
					string address = PlayerPrefs.GetString(JoinAddressPref, "").Trim();
					if (address.Length > 0)
					{
						StartDirectJoin(address);
					}
					else
					{
						StartJoining();
					}
				}
				else
				{
					StopJoining();
					StopDirectJoin();
				}
				SavePrefs();
			}
		}

		[Tweakable("LAN.RemoteTailscaleSettings.JoinAddress", Description = "Connects to a LAN host by its IP address or name instead of searching this network, for example a Tailscale or ZeroTier address. Entering one turns LAN.Join on, clearing it disconnects.")]
		[PublicTweak]
		public static string JoinAddress
		{
			get
			{
				return PlayerPrefs.GetString(JoinAddressPref, "");
			}
			set
			{
				string address = (value ?? "").Trim();
				PlayerPrefs.SetString(JoinAddressPref, address);
				PlayerPrefs.Save();
				if (address.Length > 0)
				{
					StartDirectJoin(address);
				}
				else if (directActive)
				{
					StopDirectJoin();
				}
				SavePrefs();
			}
		}

		[Tweakable("LAN.RemoteTailscaleSettings.Password", Description = "Password for LAN. When hosting, players must use the same password to join. When joining, it is sent to the host. Leave empty for no password.")]
		[PublicTweak]
		public static string Password
		{
			get
			{
				return PlayerPrefs.GetString(PasswordPref, "");
			}
			set
			{
				PlayerPrefs.SetString(PasswordPref, value ?? "");
				PlayerPrefs.Save();
				ApplyPassword();
			}
		}

		private static void ApplyPassword()
		{
			string password = PlayerPrefs.GetString(PasswordPref, "");
			LanAccess.Password = password;
			LanGameServerHost.Password = password;
		}

		[Tweakable("LAN.Remember", Description = "Saves LAN.Host and LAN.Join so they turn back on the next time the game starts. Turn off to start in Offline Mode every time.")]
		[PublicTweak]
		public static bool Remember
		{
			get
			{
				return PlayerPrefs.GetInt(RememberPref, 1) == 1;
			}
			set
			{
				PlayerPrefs.SetInt(RememberPref, value ? 1 : 0);
				if (value)
				{
					SavePrefs();
				}
				else
				{
					PlayerPrefs.DeleteKey(HostPref);
					PlayerPrefs.DeleteKey(JoinPref);
					PlayerPrefs.DeleteKey(BluetoothPref);
					PlayerPrefs.Save();
				}
			}
		}

		[Tweakable("LAN.Settings.HostParty", Description = "When hosting, everyone who joins gets the party you set with the force party options. Their home screen or room reloads when the party changes. Turn off to let everyone use their own party settings.")]
		[PublicTweak]
		public static bool HostParty
		{
			get
			{
				return PlayerPrefs.GetInt(HostPartyPref, 0) != 0;
			}
			set
			{
				PlayerPrefs.SetInt(HostPartyPref, value ? 1 : 0);
				PlayerPrefs.Save();
			}
		}

		[Tweakable("LAN.Settings.Experimental.Bots", Description = "EXPERIMENTAL (more bots there are, the buggier they are): Number of bot penguins the LAN host adds. Bots play Crate Co, dance battles and party games. Only the device with LAN.Host on runs them. It's not recommended to use this experimental feature.")]
		[TweakerRange(0, MaxBots)]
		[PublicTweak]
		public static int Bots
		{
			get
			{
				return PlayerPrefs.GetInt(BotsPref, 0);
			}
			set
			{
				PlayerPrefs.SetInt(BotsPref, Mathf.Clamp(value, 0, MaxBots));
				PlayerPrefs.Save();
				ApplyBots();
			}
		}

		[Tweakable("LAN.Settings.Experimental.BotChat", Description = "Lets LAN bots use the chat service.")]
		[PublicTweak]
		public static bool BotChat
		{
			get
			{
				return PlayerPrefs.GetInt(BotChatPref, 1) != 0;
			}
			set
			{
				PlayerPrefs.SetInt(BotChatPref, value ? 1 : 0);
				PlayerPrefs.Save();
				ApplyBotTalk();
			}
		}

		[Tweakable("LAN.Settings.Experimental.BotEmotes", Description = "Lets LAN bots send emotes and sizzle clips.")]
		[PublicTweak]
		public static bool BotEmotes
		{
			get
			{
				return PlayerPrefs.GetInt(BotEmotesPref, 1) != 0;
			}
			set
			{
				PlayerPrefs.SetInt(BotEmotesPref, value ? 1 : 0);
				PlayerPrefs.Save();
				ApplyBotTalk();
			}
		}

		[Tweakable("LAN.Settings.Experimental.BotTubes", Description = "Lets LAN bots ride tubes.")]
		[PublicTweak]
		public static bool BotTubesEnabled
		{
			get
			{
				return PlayerPrefs.GetInt(BotTubesPref, 1) != 0;
			}
			set
			{
				PlayerPrefs.SetInt(BotTubesPref, value ? 1 : 0);
				PlayerPrefs.Save();
				ApplyBotTalk();
			}
		}

		[Tweakable("LAN.Settings.Experimental.BotProps", Description = "Lets LAN bots pick up props and gear and eat food.")]
		[PublicTweak]
		public static bool BotPropsEnabled
		{
			get
			{
				return PlayerPrefs.GetInt(BotPropsPref, 1) != 0;
			}
			set
			{
				PlayerPrefs.SetInt(BotPropsPref, value ? 1 : 0);
				PlayerPrefs.Save();
				ApplyBotTalk();
			}
		}

		[Tweakable("LAN.Settings.Experimental.BotFollow", Description = "Makes LAN bots follow your penguin around the room and into other rooms.")]
		[PublicTweak]
		public static bool BotFollow
		{
			get
			{
				return PlayerPrefs.GetInt(BotFollowPref, 0) != 0;
			}
			set
			{
				PlayerPrefs.SetInt(BotFollowPref, value ? 1 : 0);
				PlayerPrefs.Save();
				ApplyBotTalk();
			}
		}

		[Tweakable("LAN.Settings.Experimental.BotActivities", Description = "Lets LAN bots play Crate Co and join dance battles.")]
		[PublicTweak]
		public static bool BotActivitiesEnabled
		{
			get
			{
				return PlayerPrefs.GetInt(BotActivitiesPref, 1) != 0;
			}
			set
			{
				PlayerPrefs.SetInt(BotActivitiesPref, value ? 1 : 0);
				PlayerPrefs.Save();
				ApplyBotTalk();
			}
		}

		[Tweakable("LAN.Status", Description = "Current LAN state.")]
		[PublicTweak]
		public static string Status
		{
			get
			{
				if (LanGameServerClient.Instance == null)
				{
					return "LAN requires Offline Mode";
				}
				if (server != null)
				{
					return "Hosting on " + LanBeacon.LocalAddress() + " (" + (server.PlayerCount - server.Bots.Count) + " connected, " + server.Bots.Count + " bots)" + BluetoothHostStatus();
				}
				if (joinedAddress != null)
				{
					return "Connected to " + (string.IsNullOrEmpty(joinedName) ? joinedAddress : joinedName);
				}
				string bluetooth = BluetoothStatus();
				if (bluetooth != null)
				{
					return bluetooth;
				}
				if (directAddress != null)
				{
					return "Connecting to " + directAddress;
				}
				if (directError != null)
				{
					return directError;
				}
				if (joinEnabled)
				{
					return "Searching for a LAN game";
				}
				return "Offline";
			}
			set
			{
			}
		}

		[Invokable("LAN.Settings.Help", Description = "Lists the chat commands that start with ! that are in the game.")]
		[PublicTweak]
		public static void Help()
		{
			DPrompt prompt = new DPrompt("LAN Commands", string.Join("\n", LanServer.CommandHelp), DPrompt.ButtonFlags.OK, null, true, true, true);
			PromptManager promptManager = Service.Get<PromptManager>();
			promptManager.ShowPrompt(prompt, delegate
			{
			}, promptManager.ErrorPrefab);
		}

		private static void SavePrefs()
		{
			if (!Remember)
			{
				return;
			}
			PlayerPrefs.SetInt(HostPref, (server != null) ? 1 : 0);
			PlayerPrefs.SetInt(JoinPref, (joinEnabled || directActive) ? 1 : 0);
			PlayerPrefs.SetInt(BluetoothPref, bluetoothJoinEnabled ? 1 : 0);
			PlayerPrefs.Save();
		}

		public static bool RestorePrefs()
		{
			if (LanGameServerClient.Instance == null)
			{
				return false;
			}
			ApplyPassword();
			if (!Remember)
			{
				return true;
			}
			string address = PlayerPrefs.GetString(JoinAddressPref, "").Trim();
			if (PlayerPrefs.GetInt(HostPref, 0) == 1)
			{
				StartHosting();
			}
			else if (PlayerPrefs.GetInt(JoinPref, 0) == 1)
			{
				if (address.Length > 0)
				{
					StartDirectJoin(address);
				}
				else
				{
					StartJoining();
				}
			}
			else if (PlayerPrefs.GetInt(BluetoothPref, 0) == 1)
			{
				StartBluetoothJoin();
			}
			return true;
		}

		private static void StartHosting()
		{
			LanGameServerClient client = LanGameServerClient.Instance;
			if (client == null || server != null)
			{
				return;
			}
			HookQuit();
			ApplyPassword();
			LanServicesClient.Ensure();
			StopJoining();
			StopDirectJoin();
			StopBluetoothJoin();
			RequestLocalNetwork();
			LanServerData data = new LanServerData();
			data.PartyGames = LoadText("Lan/party-games");
			data.TubeRaces = LoadText("Lan/tube-races");
			data.WorldObjects = LoadText("Lan/world-objects");
			LanStore.Prime(LanStore.CatalogKey, "LanCatalog.json");
			LanStore.Prime(LanStore.BotsKey, "LanBots.json");
			LanStore.Prime(LanStore.IgloosKey, null);
			data.CatalogPath = LanStore.CatalogKey;
			data.BotsPath = LanStore.BotsKey;
			data.IgloosPath = LanStore.IgloosKey;
			LanServer created = new LanServer(data);
			if (!created.Start())
			{
				return;
			}
			server = created;
			if (!storeFlushing)
			{
				storeFlushing = true;
				CoroutineRunner.StartPersistent(flushStore(), owner, "LanStoreFlush");
			}
			beacon = new LanBeacon(SystemInfo.deviceName);
			beacon.Start();
			client.SetHost(IPAddress.Loopback.ToString());
			ReloadZone();
			ApplyBots();
			StartBluetoothHost();
		}

		private static void ApplyBots()
		{
			if (server == null)
			{
				return;
			}
			ApplyBotTalk();
			server.Bots.SetTarget(Mathf.Clamp(PlayerPrefs.GetInt(BotsPref, 0), 0, MaxBots), BotColours(), BotTubes(), BotOutfits(), BotEmoteCodes(), BotSizzleClips());
			if (!watchingHostClothes)
			{
				watchingHostClothes = true;
				CoroutineRunner.StartPersistent(watchHostClothes(), owner, "LanBotHostClothes");
			}
			if (!server.Bots.HasTubes && !waitingForTubes)
			{
				waitingForTubes = true;
				CoroutineRunner.StartPersistent(waitForTubes(), owner, "LanBotTubes");
			}
		}

		private static bool waitingForTubes;

		private static bool watchingHostClothes;

		private static string hostClothesKey;

		private static IEnumerator watchHostClothes()
		{
			while (true)
			{
				if (server != null)
				{
					string key = HostClothesKey();
					if (key != hostClothesKey)
					{
						hostClothesKey = key;
						server.Bots.Redress(BotOutfits());
					}
				}
				else
				{
					hostClothesKey = null;
				}
				yield return new WaitForSeconds(5f);
			}
		}

		private static string HostClothesKey()
		{
			if (!Service.IsSet<global::ClubPenguin.Net.Client.OfflineDatabase>())
			{
				return "off";
			}
			try
			{
				global::ClubPenguin.Net.Client.OfflineDatabase database = Service.Get<global::ClubPenguin.Net.Client.OfflineDatabase>();
				global::ClubPenguin.Net.Offline.CustomEquipmentCollection collection = database.Read<global::ClubPenguin.Net.Offline.CustomEquipmentCollection>();
				long sum = 0L;
				int count = 0;
				if (collection.Equipment != null)
				{
					foreach (global::ClubPenguin.Net.Domain.CustomEquipment item in collection.Equipment)
					{
						sum += item.equipmentId;
						count++;
					}
				}
				return database.AccessToken + ":" + count + ":" + sum;
			}
			catch (System.Exception)
			{
				return "error";
			}
		}

		private static IEnumerator waitForTubes()
		{
			while (server != null && !server.Bots.HasTubes)
			{
				yield return new WaitForSeconds(5f);
				RefreshBotLooks();
			}
			waitingForTubes = false;
		}

		private static void ApplyBotTalk()
		{
			if (server == null)
			{
				return;
			}
			server.Bots.ChatEnabled = PlayerPrefs.GetInt(BotChatPref, 1) != 0;
			server.Bots.EmotesEnabled = PlayerPrefs.GetInt(BotEmotesPref, 1) != 0;
			server.Bots.TubesEnabled = PlayerPrefs.GetInt(BotTubesPref, 1) != 0;
			server.Bots.PropsEnabled = PlayerPrefs.GetInt(BotPropsPref, 1) != 0;
			server.Bots.FollowEnabled = PlayerPrefs.GetInt(BotFollowPref, 0) != 0;
			server.Bots.ActivitiesEnabled = PlayerPrefs.GetInt(BotActivitiesPref, 1) != 0;
		}

		private static int[] BotColours()
		{
			try
			{
				return Service.Get<GameData>().Get<Dictionary<int, AvatarColorDefinition>>().Keys.ToArray();
			}
			catch (System.Exception)
			{
				return new int[0];
			}
		}

		private static string CategoryOf(TemplateDefinition template)
		{
			return (template.CategoryKey != null && template.CategoryKey.Key != null) ? template.CategoryKey.Key.ToLowerInvariant() : "";
		}

		private static string[] BotOutfits()
		{
			try
			{
				List<TemplateDefinition> all = Service.Get<GameData>().Get<Dictionary<int, TemplateDefinition>>().Values.Where((TemplateDefinition t) => t != null && !t.WorkInProgress && CategoryOf(t).Length > 0).ToList();
				List<TemplateDefinition> designed = all.Where((TemplateDefinition t) => !t.IsEditable).ToList();
				List<TemplateDefinition> pool = (designed.Count >= 8) ? designed : all;
				Dictionary<string, List<TemplateDefinition>> byCategory = pool.GroupBy(CategoryOf).ToDictionary((IGrouping<string, TemplateDefinition> g) => g.Key, (IGrouping<string, TemplateDefinition> g) => g.ToList());
				List<string> categories = byCategory.Keys.ToList();
				System.Random random = new System.Random();
				Dictionary<int, TemplateDefinition> templates = Service.Get<GameData>().Get<Dictionary<int, TemplateDefinition>>();
				List<KeyValuePair<string, global::ClubPenguin.Net.Domain.CustomEquipment>> hostPieces = HostClothes(templates);
				Debug.Log("[LAN Bots] Building bot outfits with " + hostPieces.Count + " designed pieces from the host");
				List<string> outfits = new List<string>();
				for (int i = 0; i < 80 && categories.Count > 0; i++)
				{
					List<string> picked = categories.OrderBy((string c) => random.Next()).Take(random.Next(2, 5)).ToList();
					string hostCategory = null;
					string hostPart = null;
					if (hostPieces.Count > 0 && random.NextDouble() < HostClothesChance)
					{
						KeyValuePair<string, global::ClubPenguin.Net.Domain.CustomEquipment> piece = hostPieces[random.Next(hostPieces.Count)];
						global::ClubPenguin.Net.Domain.CustomEquipment copy = piece.Value;
						copy.equipmentId = random.Next(1, int.MaxValue);
						hostPart = Service.Get<JsonService>().Serialize(copy);
						hostCategory = piece.Key;
						picked.Remove(hostCategory);
						if (hostCategory.EndsWith("fulllength"))
						{
							picked.RemoveAll((string c) => c.EndsWith("/tops") || c.EndsWith("/bottoms"));
						}
						else if (hostCategory.EndsWith("/tops") || hostCategory.EndsWith("/bottoms"))
						{
							picked.RemoveAll((string c) => c.EndsWith("fulllength"));
						}
					}
					if (picked.Any((string c) => c.EndsWith("fulllength")))
					{
						picked.RemoveAll((string c) => c.EndsWith("/tops") || c.EndsWith("/bottoms"));
					}
					StringBuilder sb = new StringBuilder("{\"parts\":[");
					for (int j = 0; j < picked.Count; j++)
					{
						List<TemplateDefinition> choices = byCategory[picked[j]];
						TemplateDefinition template = choices[random.Next(choices.Count)];
						if (j > 0)
						{
							sb.Append(',');
						}
						sb.Append("{\"equipmentId\":").Append(random.Next(1, int.MaxValue)).Append(",\"dateTimeCreated\":0,\"definitionId\":").Append(template.Id).Append(",\"parts\":[]}");
					}
					if (hostPart != null)
					{
						if (picked.Count > 0)
						{
							sb.Append(',');
						}
						sb.Append(hostPart);
					}
					sb.Append("]}");
					outfits.Add(sb.ToString());
				}
				return outfits.ToArray();
			}
			catch (System.Exception ex)
			{
				Debug.LogWarning("[LAN Bots] Building bot outfits failed: " + ex);
				return new string[0];
			}
		}

		private static List<KeyValuePair<string, global::ClubPenguin.Net.Domain.CustomEquipment>> HostClothes(Dictionary<int, TemplateDefinition> templates)
		{
			List<KeyValuePair<string, global::ClubPenguin.Net.Domain.CustomEquipment>> result = new List<KeyValuePair<string, global::ClubPenguin.Net.Domain.CustomEquipment>>();
			if (!Service.IsSet<global::ClubPenguin.Net.Client.OfflineDatabase>())
			{
				return result;
			}
			try
			{
				global::ClubPenguin.Net.Offline.CustomEquipmentCollection collection = Service.Get<global::ClubPenguin.Net.Client.OfflineDatabase>().Read<global::ClubPenguin.Net.Offline.CustomEquipmentCollection>();
				if (collection.Equipment == null)
				{
					return result;
				}
				Debug.Log("[LAN Bots] Host has " + collection.Equipment.Count + " designed clothing items");
				foreach (global::ClubPenguin.Net.Domain.CustomEquipment item in collection.Equipment)
				{
					TemplateDefinition template;
					if (templates.TryGetValue(item.definitionId, out template) && template != null && CategoryOf(template).Length > 0)
					{
						result.Add(new KeyValuePair<string, global::ClubPenguin.Net.Domain.CustomEquipment>(CategoryOf(template), item));
					}
				}
			}
			catch (System.Exception ex)
			{
				Debug.LogWarning("[LAN Bots] Reading designed clothing failed: " + ex);
			}
			return result;
		}

		private static int[] BotEmoteCodes()
		{
			try
			{
				return Service.Get<GameData>().Get<Dictionary<string, EmoteDefinition>>().Values.Where((EmoteDefinition e) => e != null && e.CharacterCode > 0 && e.CharacterCode <= char.MaxValue).Select((EmoteDefinition e) => e.CharacterCode).ToArray();
			}
			catch (System.Exception)
			{
				return new int[0];
			}
		}

		private static int[] BotSizzleClips()
		{
			try
			{
				return Service.Get<GameData>().Get<Dictionary<int, SizzleClipDefinition>>().Keys.Where((int id) => id > 0).ToArray();
			}
			catch (System.Exception)
			{
				return new int[0];
			}
		}

		private static int[] BotTubes()
		{
			HashSet<int> ids = new HashSet<int>();
			try
			{
				foreach (int id in Service.Get<GameData>().Get<Dictionary<int, TubeDefinition>>().Keys)
				{
					ids.Add(id);
				}
			}
			catch (System.Exception)
			{
			}
			if (ids.Count == 0)
			{
				try
				{
					foreach (TubeDefinition def in Resources.FindObjectsOfTypeAll<TubeDefinition>())
					{
						if (def != null)
						{
							ids.Add(def.Id);
						}
					}
				}
				catch (System.Exception)
				{
				}
			}
			return ids.ToArray();
		}

		public static void RefreshBotLooks()
		{
			if (server == null)
			{
				return;
			}
			int[] tubes = BotTubes();
			if (tubes.Length > 0)
			{
				server.Bots.SetTarget(Mathf.Clamp(PlayerPrefs.GetInt(BotsPref, 0), 0, MaxBots), BotColours(), tubes, BotOutfits(), BotEmoteCodes(), BotSizzleClips());
			}
		}

		private static void StopHosting()
		{
			if (server == null)
			{
				return;
			}
			LanGameServerClient client = LanGameServerClient.Instance;
			if (client != null)
			{
				client.SetHost(null);
				ReloadZone();
			}
			if (beacon != null)
			{
				beacon.Stop();
				beacon = null;
			}
			StopBluetoothHost();
			server.DisconnectRemote();
			CoroutineRunner.StartPersistent(stopServerLater(server), owner, "LanStopServer");
			server = null;
		}

		private static void StartJoining()
		{
			if (LanGameServerClient.Instance == null || server != null || joinEnabled)
			{
				return;
			}
			HookQuit();
			ApplyPassword();
			StopDirectJoin();
			StopBluetoothJoin();
			LanServicesClient.Ensure();
			joinEnabled = true;
			AcquireMulticast();
			CoroutineRunner.StartPersistent(startFinder(), owner, "LanFinderStart");
			if (!watching)
			{
				watching = true;
				CoroutineRunner.StartPersistent(watchHosts(), owner, "LanJoin");
			}
		}

		private static void StopJoining()
		{
			if (!joinEnabled)
			{
				return;
			}
			joinEnabled = false;
			if (finder != null)
			{
				finder.Stop();
				finder = null;
			}
			ReleaseMulticast();
			Disconnect();
		}

		private static void StartDirectJoin(string address)
		{
			if (LanGameServerClient.Instance == null || server != null)
			{
				return;
			}
			if (directActive && (directAddress == address || joinedName == address))
			{
				return;
			}
			HookQuit();
			ApplyPassword();
			StopJoining();
			StopBluetoothJoin();
			Disconnect();
			LanServicesClient.Ensure();
			directActive = true;
			directAddress = address;
			directError = null;
			CoroutineRunner.StartPersistent(directJoin(address), owner, "LanDirectJoin");
		}

		private static void StopDirectJoin()
		{
			if (!directActive && directError == null)
			{
				return;
			}
			directActive = false;
			directAddress = null;
			directError = null;
			Disconnect();
		}

		private static IEnumerator directJoin(string address)
		{
			string host = HostPart(address);
			IPAddress resolved = null;
			if (host.Length > 0 && !IPAddress.TryParse(host, out resolved))
			{
				for (int attempt = 0; attempt < 3 && resolved == null; attempt++)
				{
					if (attempt > 0)
					{
						yield return new WaitForSeconds(2f);
						if (directAddress != address)
						{
							yield break;
						}
					}
					System.Threading.Tasks.Task<IPAddress[]> lookup = System.Threading.Tasks.Task.Run(() => Dns.GetHostAddresses(host));
					while (!lookup.IsCompleted)
					{
						yield return null;
					}
					if (directAddress != address)
					{
						yield break;
					}
					if (!lookup.IsFaulted && !lookup.IsCanceled && lookup.Result != null)
					{
						resolved = lookup.Result.FirstOrDefault((IPAddress a) => a.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork) ?? lookup.Result.FirstOrDefault();
					}
				}
			}
			if (resolved == null)
			{
				directActive = false;
				directAddress = null;
				directError = "Couldn't find " + (host.Length > 0 ? host : address) + ". Check Tailscale is connected, or use the host's 100.x.x.x address.";
				yield break;
			}
			while (!CanTransition())
			{
				yield return new WaitForSeconds(1f);
				if (directAddress != address)
				{
					yield break;
				}
			}
			LanGameServerClient client = LanGameServerClient.Instance;
			if (client == null || server != null)
			{
				directActive = false;
				directAddress = null;
				yield break;
			}
			directAddress = null;
			joinedAddress = resolved.ToString();
			joinedName = address;
			client.SetHost(joinedAddress);
			ReloadZone();
		}

		private static string HostPart(string address)
		{
			string host = (address ?? "").Trim();
			int scheme = host.IndexOf("://", System.StringComparison.Ordinal);
			if (scheme >= 0)
			{
				host = host.Substring(scheme + 3);
			}
			int slash = host.IndexOfAny(new char[2] { '/', '\\' });
			if (slash >= 0)
			{
				host = host.Substring(0, slash);
			}
			if (host.StartsWith("[", System.StringComparison.Ordinal))
			{
				int close = host.IndexOf(']');
				host = (close > 0) ? host.Substring(1, close - 1) : host.Substring(1);
			}
			else if (host.IndexOf(':') == host.LastIndexOf(':') && host.IndexOf(':') >= 0)
			{
				host = host.Substring(0, host.IndexOf(':'));
			}
			return host.Trim().TrimEnd('.');
		}

		private static void Disconnect()
		{
			if (joinedAddress == null)
			{
				return;
			}
			joinedAddress = null;
			joinedName = null;
			LanGameServerClient client = LanGameServerClient.Instance;
			if (client != null)
			{
				client.SetHost(null);
				ReloadZone();
			}
		}

		private static IEnumerator watchHosts()
		{
			while (joinEnabled)
			{
				LanFinder current = finder;
				LanGameServerClient client = LanGameServerClient.Instance;
				if (current != null && client != null)
				{
					if (joinedAddress == null)
					{
						string address;
						string name;
						if (current.TryGetHost(HostTimeoutSeconds, out address, out name) && CanTransition())
						{
							joinedAddress = address;
							joinedName = name;
							client.SetHost(address);
							ReloadZone();
						}
					}
					else if (!current.IsFresh(joinedAddress, HostTimeoutSeconds) && CanTransition())
					{
						Disconnect();
					}
				}
				yield return new WaitForSeconds(1f);
			}
			watching = false;
		}

		private static IEnumerator stopServerLater(LanServer stopping)
		{
			yield return new WaitForSeconds(ServerStopDelaySeconds);
			stopping.Stop();
			yield return new WaitForSeconds(1f);
			LanStore.Flush();
		}

		private static bool storeFlushing;

		private static IEnumerator flushStore()
		{
			WaitForSecondsRealtime wait = new WaitForSecondsRealtime(5f);
			while (server != null)
			{
				yield return wait;
				LanStore.Flush();
			}
			storeFlushing = false;
		}

		[PublicTweak]
		[Invokable("LAN.Settings.ClearSavedIgloos", Description = "Deletes the igloos and profiles this device saved for LAN players who are offline. On the host it also deletes the ones it shares with everyone.")]
		public static void ClearSavedIgloos()
		{
			if (server != null)
			{
				server.Services.ClearIgloos();
			}
			else
			{
				LanStore.Clear(LanStore.IgloosKey);
			}
			LanServicesClient.ClearIglooCache();
		}

		[PublicTweak]
		[Invokable("LAN.Settings.Experimental.ResetSavedData", Description = "Deletes what LAN bots have learned (zones, chair points, rides and props) and the LAN clothing catalog. Hosting restarts by itself if it was on.")]
		public static void ResetSavedData()
		{
			bool wasHosting = server != null;
			if (wasHosting)
			{
				StopHosting();
			}
			LanStore.Clear(LanStore.CatalogKey);
			LanStore.Clear(LanStore.BotsKey);
			if (wasHosting)
			{
				CoroutineRunner.StartPersistent(restartHostingLater(), owner, "LanRestartHosting");
			}
		}

		[PublicTweak]
		[Invokable("LAN.Settings.CFC.ResetTotal", Description = "Resets the Coins for Change total to 0 for everyone on this LAN. This can only be used while hosting.")]
		public static void ResetCFCTotal()
		{
			if (server == null)
			{
				Debug.LogWarning("[LAN] Resetting the CFC total requires LAN.Host.");
				return;
			}
			ProgressOverTime.ResetDeviceDonationProgress();
			CoinsForChangeTracker cfc = Object.FindAnyObjectByType<CoinsForChangeTracker>();
			if (cfc != null)
			{
				cfc.ResetCoinCount();
			}
			SetCFCTotal(0L);
		}

		[PublicTweak]
		[Invokable("LAN.Settings.CFC.SetMaxTotal", Description = "Sets the Coins for Change total to 999999999 for everyone on this LAN. This can only be used while hosting.")]
		public static void SetCFCTotalToMax()
		{
			if (server == null)
			{
				Debug.LogWarning("[LAN] Setting the CFC total to max requires LAN.Host.");
				return;
			}
			CoinsForChangeTracker cfc = Object.FindAnyObjectByType<CoinsForChangeTracker>();
			if (cfc != null)
			{
				cfc.SetCoinCount(LanCfc.MaxTotal);
			}
			SetCFCTotal(LanCfc.MaxTotal);
		}

		private static void SetCFCTotal(long total)
		{
			LanCfc.SetTotal(total, true);
			server.Services.SetCfcTotal(total);
		}

		private static IEnumerator restartHostingLater()
		{
			yield return new WaitForSeconds(ServerStopDelaySeconds + 2f);
			if (server == null)
			{
				StartHosting();
			}
		}

		private static string LoadText(string path)
		{
			TextAsset asset = Resources.Load<TextAsset>(path);
			return (asset != null) ? asset.text : null;
		}

		private static void HookQuit()
		{
			if (quitHooked)
			{
				return;
			}
			quitHooked = true;
			Application.quitting += delegate
			{
				joinEnabled = false;
				ShutdownBluetooth();
				if (finder != null)
				{
					finder.Stop();
				}
				if (beacon != null)
				{
					beacon.Stop();
				}
				if (server != null)
				{
					server.Shutdown();
				}
				LanServicesClient.Shutdown();
				LanStore.Flush();
			};
		}

		private const string LocalNetworkPermission = "android.permission.ACCESS_LOCAL_NETWORK";

		private static IEnumerator startFinder()
		{
			RequestLocalNetwork();
			float waited = 0f;
			while (joinEnabled && !HasLocalNetwork() && waited < 30f)
			{
				waited += Time.unscaledDeltaTime;
				yield return null;
			}
			if (joinEnabled && finder == null)
			{
				finder = new LanFinder();
				finder.Start();
			}
		}

#if UNITY_ANDROID && !UNITY_EDITOR
		private static int needsLocalNetworkPermission = -1;
#endif

		private static bool NeedsLocalNetworkPermission()
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			if (needsLocalNetworkPermission >= 0)
			{
				return needsLocalNetworkPermission == 1;
			}
			try
			{
				using (AndroidJavaClass version = new AndroidJavaClass("android.os.Build$VERSION"))
				using (AndroidJavaClass player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
				using (AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
				using (AndroidJavaObject info = activity.Call<AndroidJavaObject>("getApplicationInfo"))
				{
					needsLocalNetworkPermission = (version.GetStatic<int>("SDK_INT") >= 37 && info.Get<int>("targetSdkVersion") >= 37) ? 1 : 0;
				}
			}
			catch (System.Exception)
			{
				needsLocalNetworkPermission = 0;
			}
			return needsLocalNetworkPermission == 1;
#else
			return false;
#endif
		}

		private static bool HasLocalNetwork()
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			return !NeedsLocalNetworkPermission() || UnityEngine.Android.Permission.HasUserAuthorizedPermission(LocalNetworkPermission);
#else
			return true;
#endif
		}

		private static void RequestLocalNetwork()
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			if (!HasLocalNetwork())
			{
				UnityEngine.Android.Permission.RequestUserPermission(LocalNetworkPermission);
			}
#endif
		}

		private static void AcquireMulticast()
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			if (multicastLock != null)
			{
				return;
			}
			try
			{
				using (AndroidJavaClass player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
				using (AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
				using (AndroidJavaObject context = activity.Call<AndroidJavaObject>("getApplicationContext"))
				using (AndroidJavaObject wifi = context.Call<AndroidJavaObject>("getSystemService", "wifi"))
				{
					if (wifi == null)
					{
						return;
					}
					AndroidJavaObject created = wifi.Call<AndroidJavaObject>("createMulticastLock", "CPI LAN");
					created.Call("setReferenceCounted", false);
					created.Call("acquire");
					multicastLock = created;
				}
			}
			catch (System.Exception)
			{
				multicastLock = null;
			}
#endif
		}

		private static void ReleaseMulticast()
		{
			if (multicastLock == null)
			{
				return;
			}
			try
			{
				multicastLock.Call("release");
			}
			catch (System.Exception)
			{
			}
			multicastLock.Dispose();
			multicastLock = null;
		}

		private static bool CanTransition()
		{
			if (!Service.IsSet<ZoneTransitionService>())
			{
				return true;
			}
			return !Service.Get<ZoneTransitionService>().IsTransitioning;
		}

		private static void ReloadZone()
		{
			if (!Service.IsSet<ZoneTransitionService>())
			{
				return;
			}
			ZoneTransitionService zones = Service.Get<ZoneTransitionService>();
			if (zones.IsTransitioning || zones.CurrentZone == null || string.IsNullOrEmpty(zones.CurrentZone.SceneName) || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != zones.CurrentZone.SceneName)
			{
				return;
			}
			zones.LoadZone(zones.CurrentZone);
		}
	}
}
#endif
