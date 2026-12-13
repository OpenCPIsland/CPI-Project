#if !UNITY_WEBGL
using ClubPenguin.Net.Client;
using Disney.Kelowna.Common;
using System.Collections;
using Tweaker.Core;
using UnityEngine;

namespace ClubPenguin.Net.Lan
{
	public static partial class LanTweaks
	{
		private const string BluetoothPref = "LAN.Bluetooth";

		private const string BluetoothHostPref = "LAN.BluetoothHost";

		private const string BluetoothLastPref = "LAN.BluetoothLast";

		private const string BluetoothHostAddress = "localhost";

		private const float BluetoothPermissionWaitSeconds = 30f;

		private static bool bluetoothJoinEnabled;

		private static int bluetoothGeneration;

		private static LanBtJoin bluetoothJoin;

		private static LanBtSearch bluetoothSearch;

		private static bool bluetoothJoined;

		private static string bluetoothState;

		private static LanBtHost bluetoothHost;

		private static string bluetoothHostError;

		private static int bluetoothHostGeneration;

		[Tweakable("LAN.Bluetooth", Description = "Joins a LAN game over Bluetooth instead of a network: tries paired devices first, then searches for nearby ones. The host needs LAN.Host on with LAN.BluetoothHost. Turn off to go back to Offline Mode.")]
		[PublicTweak]
		public static bool Bluetooth
		{
			get
			{
				return bluetoothJoinEnabled;
			}
			set
			{
				if (value)
				{
					StartBluetoothJoin();
				}
				else
				{
					StopBluetoothJoin();
				}
				SavePrefs();
			}
		}

		[Tweakable("LAN.BluetoothHost", Description = "When hosting, also lets nearby devices join over Bluetooth with LAN.Bluetooth.")]
		[PublicTweak]
		public static bool BluetoothHost
		{
			get
			{
				return PlayerPrefs.GetInt(BluetoothHostPref, 1) != 0;
			}
			set
			{
				PlayerPrefs.SetInt(BluetoothHostPref, value ? 1 : 0);
				PlayerPrefs.Save();
				if (value)
				{
					StartBluetoothHost();
				}
				else
				{
					StopBluetoothHost();
				}
			}
		}

		[Invokable("LAN.BluetoothMakeDiscoverable", Description = "Makes this device visible to nearby devices so they can find it with LAN.Bluetooth without pairing first. Use it on the host.")]
		[PublicTweak]
		public static void BluetoothMakeDiscoverable()
		{
			ILanBtPlatform platform = LanBluetooth.Platform;
			if (platform == null)
			{
				Debug.LogWarning("[LAN] " + LanBluetooth.UnsupportedReason);
				return;
			}
			platform.Prepare();
			platform.MakeDiscoverable();
		}

		private static string BluetoothStatus()
		{
			if (!bluetoothJoinEnabled || bluetoothJoined)
			{
				return null;
			}
			return bluetoothState ?? "Searching for a Bluetooth LAN game";
		}

		private static string BluetoothHostStatus()
		{
			if (bluetoothHost != null)
			{
				return ", Bluetooth on (" + bluetoothHost.LinkCount + " connected)";
			}
			if (bluetoothHostError != null)
			{
				return ", Bluetooth off: " + bluetoothHostError;
			}
			return "";
		}

		private static void StartBluetoothJoin()
		{
			if (LanGameServerClient.Instance == null || server != null || bluetoothJoinEnabled)
			{
				return;
			}
			HookQuit();
			ApplyPassword();
			StopJoining();
			StopDirectJoin();
			LanServicesClient.Ensure();
			bluetoothJoinEnabled = true;
			bluetoothState = null;
			int generation = ++bluetoothGeneration;
			CoroutineRunner.StartPersistent(bluetoothJoinLoop(generation), owner, "LanBluetoothJoin");
		}

		private static void StopBluetoothJoin()
		{
			if (!bluetoothJoinEnabled && bluetoothJoin == null && bluetoothSearch == null)
			{
				return;
			}
			bluetoothJoinEnabled = false;
			bluetoothGeneration++;
			bluetoothState = null;
			if (bluetoothSearch != null)
			{
				bluetoothSearch.Cancel();
				bluetoothSearch = null;
			}
			CloseBluetoothJoin();
		}

		private static void CloseBluetoothJoin()
		{
			LanBtJoin join = bluetoothJoin;
			bluetoothJoin = null;
			if (bluetoothJoined)
			{
				bluetoothJoined = false;
				Disconnect();
			}
			if (join != null)
			{
				join.Close();
			}
		}

		private static IEnumerator bluetoothJoinLoop(int generation)
		{
			ILanBtPlatform platform = LanBluetooth.Platform;
			if (platform == null)
			{
				bluetoothState = LanBluetooth.UnsupportedReason;
				yield break;
			}
			platform.Prepare();
			if (!platform.PermissionsGranted(false))
			{
				platform.RequestPermissions(false);
				float waited = 0f;
				while (!platform.PermissionsGranted(false) && waited < BluetoothPermissionWaitSeconds)
				{
					waited += Time.unscaledDeltaTime;
					yield return null;
				}
			}
			if (generation != bluetoothGeneration)
			{
				yield break;
			}
			if (!platform.PermissionsGranted(false))
			{
				bluetoothState = "Bluetooth permission was denied";
				yield break;
			}
			while (generation == bluetoothGeneration)
			{
				string unsupported = LanBluetooth.UnsupportedReason;
				if (unsupported != null)
				{
					bluetoothState = unsupported;
					yield return new WaitForSeconds(3f);
					continue;
				}
				bluetoothState = "Searching for a Bluetooth LAN game";
				LanBtSearch search = new LanBtSearch(platform, PlayerPrefs.GetString(BluetoothLastPref, ""), SystemInfo.deviceName);
				bluetoothSearch = search;
				search.Start();
				while (!search.Done)
				{
					if (generation != bluetoothGeneration)
					{
						search.Cancel();
						yield break;
					}
					if (search.State != null)
					{
						bluetoothState = search.State;
					}
					yield return null;
				}
				if (bluetoothSearch == search)
				{
					bluetoothSearch = null;
				}
				LanBtJoin join = search.Result;
				if (generation != bluetoothGeneration)
				{
					if (join != null)
					{
						join.Close();
					}
					yield break;
				}
				if (join == null)
				{
					bluetoothState = search.Error ?? "No Bluetooth LAN game found nearby, searching again";
					yield return new WaitForSeconds(5f);
					continue;
				}
				PlayerPrefs.SetString(BluetoothLastPref, join.Address);
				PlayerPrefs.Save();
				bluetoothJoin = join;
				bluetoothState = "Connecting to " + join.HostName;
				while (!CanTransition() && generation == bluetoothGeneration && !join.IsClosed)
				{
					yield return new WaitForSeconds(1f);
				}
				if (generation != bluetoothGeneration)
				{
					yield break;
				}
				LanGameServerClient client = LanGameServerClient.Instance;
				if (!join.IsClosed && client != null && server == null)
				{
					joinedAddress = BluetoothHostAddress;
					joinedName = join.HostName + " (Bluetooth)";
					bluetoothJoined = true;
					client.SetHost(BluetoothHostAddress);
					ReloadZone();
					while (generation == bluetoothGeneration && !join.IsClosed)
					{
						yield return new WaitForSeconds(1f);
					}
				}
				if (generation != bluetoothGeneration)
				{
					yield break;
				}
				bluetoothState = "Lost the Bluetooth connection, searching again";
				while (!CanTransition())
				{
					yield return new WaitForSeconds(1f);
				}
				if (generation != bluetoothGeneration)
				{
					yield break;
				}
				CloseBluetoothJoin();
				yield return new WaitForSeconds(3f);
			}
		}

		private static void StartBluetoothHost()
		{
			if (server == null || bluetoothHost != null || !BluetoothHost)
			{
				return;
			}
			bluetoothHostError = null;
			int generation = ++bluetoothHostGeneration;
			CoroutineRunner.StartPersistent(bluetoothHostLoop(generation), owner, "LanBluetoothHost");
		}

		private static void StopBluetoothHost()
		{
			bluetoothHostGeneration++;
			bluetoothHostError = null;
			LanBtHost host = bluetoothHost;
			bluetoothHost = null;
			if (host != null)
			{
				host.Stop();
			}
		}

		private static IEnumerator bluetoothHostLoop(int generation)
		{
			ILanBtPlatform platform = LanBluetooth.Platform;
			if (platform == null)
			{
				bluetoothHostError = LanBluetooth.UnsupportedReason;
				yield break;
			}
			platform.Prepare();
			if (!platform.PermissionsGranted(true))
			{
				platform.RequestPermissions(true);
				float waited = 0f;
				while (!platform.PermissionsGranted(true) && waited < BluetoothPermissionWaitSeconds)
				{
					waited += Time.unscaledDeltaTime;
					yield return null;
				}
			}
			while (generation == bluetoothHostGeneration && server != null)
			{
				if (!platform.PermissionsGranted(true))
				{
					bluetoothHostError = "Bluetooth permission was denied";
					yield break;
				}
				string unsupported = LanBluetooth.UnsupportedReason;
				if (unsupported == null)
				{
					string error;
					LanBtHost host = LanBtHost.Start(SystemInfo.deviceName, out error);
					if (generation != bluetoothHostGeneration || server == null)
					{
						if (host != null)
						{
							host.Stop();
						}
						yield break;
					}
					if (host != null)
					{
						bluetoothHost = host;
						bluetoothHostError = null;
						yield break;
					}
					unsupported = error;
				}
				bluetoothHostError = unsupported;
				yield return new WaitForSeconds(5f);
			}
		}

		private static void ShutdownBluetooth()
		{
			bluetoothJoinEnabled = false;
			bluetoothGeneration++;
			bluetoothHostGeneration++;
			if (bluetoothSearch != null)
			{
				bluetoothSearch.Cancel();
			}
			if (bluetoothJoin != null)
			{
				bluetoothJoin.Close();
			}
			if (bluetoothHost != null)
			{
				bluetoothHost.Stop();
			}
		}
	}
}
#endif
