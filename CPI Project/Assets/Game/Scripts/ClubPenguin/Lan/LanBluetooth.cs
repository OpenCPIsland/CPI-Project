#if !UNITY_WEBGL
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace ClubPenguin.Net.Lan
{
	public struct LanBtDevice
	{
		public string Address;

		public string Name;
	}

	public interface ILanBtStream
	{
		string Remote
		{
			get;
		}

		int Read(byte[] buffer, int offset, int count);

		void Write(byte[] buffer, int offset, int count);

		void Close();
	}

	public interface ILanBtListener
	{
		ILanBtStream Accept();

		void Close();
	}

	public interface ILanBtPlatform
	{
		string Unsupported
		{
			get;
		}

		void Prepare();

		bool PermissionsGranted(bool hosting);

		void RequestPermissions(bool hosting);

		void EnterThread();

		void ExitThread();

		List<LanBtDevice> Paired();

		List<LanBtDevice> Discover();

		ILanBtStream Connect(string address);

		ILanBtListener Listen(string name);

		void MakeDiscoverable();
	}

	[AutoStaticsCleanup]
	public static partial class LanBluetooth
	{
		public const int Channel = 23;

		public const string ServiceName = "CPI LAN";

		public const string ServiceUuid = "8d6a3c52-1f4e-4b7a-9c3d-43504c414e42";

		public static readonly Guid ServiceId = new Guid(ServiceUuid);

		[NoAutoStaticsCleanup]
		private static readonly object gate = new object();

		private static readonly Dictionary<int, string> bridged = new Dictionary<int, string>();

		private static ILanBtPlatform platform;

		private static bool chosen;

		public static ILanBtPlatform Platform
		{
			get
			{
				lock (gate)
				{
					if (!chosen)
					{
						chosen = true;
						platform = Create();
					}
					return platform;
				}
			}
		}

		public static string UnsupportedReason
		{
			get
			{
				ILanBtPlatform p = Platform;
				if (p == null)
				{
					return "Bluetooth LAN isn't available on this platform";
				}
				try
				{
					return p.Unsupported;
				}
				catch (Exception ex)
				{
					return "Bluetooth isn't available: " + ex.Message;
				}
			}
		}

		private static ILanBtPlatform Create()
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			return new LanBluetoothAndroid();
#elif UNITY_EDITOR_WIN || (UNITY_STANDALONE_WIN && !UNITY_EDITOR)
			return new LanBluetoothWindows();
#elif UNITY_EDITOR_OSX || (UNITY_STANDALONE_OSX && !UNITY_EDITOR)
			return new LanBluetoothMac();
#elif UNITY_EDITOR_LINUX || (UNITY_STANDALONE_LINUX && !UNITY_EDITOR)
			return new LanBluetoothLinux();
#else
			return null;
#endif
		}

		public static void Register(int port, string remote)
		{
			lock (gate)
			{
				bridged[port] = remote;
			}
		}

		public static void Unregister(int port)
		{
			lock (gate)
			{
				bridged.Remove(port);
			}
		}

		public static string BridgedAddress(IPEndPoint ep)
		{
			if (ep == null || !IPAddress.IsLoopback(ep.Address))
			{
				return null;
			}
			lock (gate)
			{
				string remote;
				return bridged.TryGetValue(ep.Port, out remote) ? remote : null;
			}
		}

		public static bool IsLocal(IPEndPoint ep)
		{
			return ep != null && IPAddress.IsLoopback(ep.Address) && BridgedAddress(ep) == null;
		}

		public static void StartThread(string name, Action body)
		{
			Thread thread = new Thread((ThreadStart)delegate
			{
				ILanBtPlatform p = Platform;
				if (p != null)
				{
					try
					{
						p.EnterThread();
					}
					catch (Exception)
					{
					}
				}
				try
				{
					body();
				}
				catch (Exception)
				{
				}
				finally
				{
					if (p != null)
					{
						try
						{
							p.ExitThread();
						}
						catch (Exception)
						{
						}
					}
				}
			});
			thread.IsBackground = true;
			thread.Name = name;
			thread.Start();
		}

		public static string FormatAddress(ulong value)
		{
			StringBuilder sb = new StringBuilder(17);
			for (int i = 5; i >= 0; i--)
			{
				sb.Append(((value >> (8 * i)) & 0xFF).ToString("X2"));
				if (i > 0)
				{
					sb.Append(':');
				}
			}
			return sb.ToString();
		}

		public static bool TryParseAddress(string text, out ulong value)
		{
			value = 0uL;
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			string[] parts = text.Trim().Split(':', '-');
			if (parts.Length != 6)
			{
				return false;
			}
			foreach (string part in parts)
			{
				byte b;
				if (!byte.TryParse(part, System.Globalization.NumberStyles.HexNumber, null, out b))
				{
					return false;
				}
				value = (value << 8) | b;
			}
			return true;
		}

		public static string NormalizeAddress(string text)
		{
			ulong value;
			return TryParseAddress(text, out value) ? FormatAddress(value) : (text ?? "");
		}

		public static byte[] UuidBytes()
		{
			string hex = ServiceId.ToString("N");
			byte[] result = new byte[16];
			for (int i = 0; i < 16; i++)
			{
				result[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
			}
			return result;
		}

		public static List<LanBtDevice> ParseDevices(string[] lines)
		{
			List<LanBtDevice> result = new List<LanBtDevice>();
			if (lines == null)
			{
				return result;
			}
			foreach (string line in lines)
			{
				if (string.IsNullOrEmpty(line))
				{
					continue;
				}
				int bar = line.IndexOf('|');
				LanBtDevice device = default(LanBtDevice);
				device.Address = NormalizeAddress((bar >= 0) ? line.Substring(0, bar) : line);
				device.Name = (bar >= 0) ? line.Substring(bar + 1) : "";
				result.Add(device);
			}
			return result;
		}
	}

	[AutoStaticsCleanup]
	public sealed partial class LanBtMainThread : MonoBehaviour
	{
		private static readonly ConcurrentQueue<Action> queue = new ConcurrentQueue<Action>();

		private static readonly List<Action> pumps = new List<Action>();

		private static Thread mainThread;

		private static LanBtMainThread instance;

		public static bool IsMainThread
		{
			get
			{
				return mainThread != null && Thread.CurrentThread == mainThread;
			}
		}

		public static void Ensure()
		{
			if (instance != null)
			{
				return;
			}
			mainThread = Thread.CurrentThread;
			GameObject go = new GameObject("LanBluetooth");
			go.hideFlags = HideFlags.HideAndDontSave;
			UnityEngine.Object.DontDestroyOnLoad(go);
			instance = go.AddComponent<LanBtMainThread>();
		}

		public static void AddPump(Action pump)
		{
			lock (pumps)
			{
				if (!pumps.Contains(pump))
				{
					pumps.Add(pump);
				}
			}
		}

		public static void Post(Action action)
		{
			if (IsMainThread)
			{
				try
				{
					action();
				}
				catch (Exception)
				{
				}
				return;
			}
			queue.Enqueue(action);
		}

		public static T Invoke<T>(Func<T> func, int timeoutMs)
		{
			if (IsMainThread)
			{
				return func();
			}
			T result = default(T);
			Exception error = null;
			ManualResetEventSlim done = new ManualResetEventSlim(false);
			queue.Enqueue(delegate
			{
				try
				{
					result = func();
				}
				catch (Exception ex)
				{
					error = ex;
				}
				done.Set();
			});
			if (!done.Wait(timeoutMs))
			{
				throw new IOException("Timed out waiting for the main thread");
			}
			if (error != null)
			{
				throw new IOException(error.Message, error);
			}
			return result;
		}

		private void Update()
		{
			Action action;
			while (queue.TryDequeue(out action))
			{
				try
				{
					action();
				}
				catch (Exception)
				{
				}
			}
			Action[] list;
			lock (pumps)
			{
				list = pumps.ToArray();
			}
			foreach (Action pump in list)
			{
				try
				{
					pump();
				}
				catch (Exception)
				{
				}
			}
		}
	}
}
#endif
