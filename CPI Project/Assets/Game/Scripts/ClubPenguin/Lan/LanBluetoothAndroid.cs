#if !UNITY_WEBGL && UNITY_ANDROID && !UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using UnityEngine;
using UnityEngine.Android;

namespace ClubPenguin.Net.Lan
{
	public sealed class LanBluetoothAndroid : ILanBtPlatform
	{
		private const string PluginClass = "com.clubpenguin.lan.LanBluetoothPlugin";

		private const int ReadChunk = 16384;

		private const int DiscoverMs = 12000;

		private AndroidJavaClass plugin;

		private int sdk = -1;

		private AndroidJavaClass Plugin
		{
			get
			{
				if (plugin == null)
				{
					plugin = new AndroidJavaClass(PluginClass);
				}
				return plugin;
			}
		}

		private int Sdk
		{
			get
			{
				if (sdk < 0)
				{
					try
					{
						using (AndroidJavaClass version = new AndroidJavaClass("android.os.Build$VERSION"))
						{
							sdk = version.GetStatic<int>("SDK_INT");
						}
					}
					catch (Exception)
					{
						sdk = 0;
					}
				}
				return sdk;
			}
		}

		public string Unsupported
		{
			get
			{
				if (!Plugin.CallStatic<bool>("isSupported"))
				{
					return "No Bluetooth adapter found";
				}
				if (!Plugin.CallStatic<bool>("isEnabled"))
				{
					return "Bluetooth is turned off";
				}
				return null;
			}
		}

		public void Prepare()
		{
			AndroidJavaClass unused = Plugin;
			int unusedSdk = Sdk;
		}

		private string[] Needed(bool hosting)
		{
			if (Sdk >= 31)
			{
				return hosting ? new string[2]
				{
					"android.permission.BLUETOOTH_CONNECT",
					"android.permission.BLUETOOTH_ADVERTISE"
				} : new string[2]
				{
					"android.permission.BLUETOOTH_CONNECT",
					"android.permission.BLUETOOTH_SCAN"
				};
			}
			return hosting ? new string[0] : new string[1]
			{
				"android.permission.ACCESS_FINE_LOCATION"
			};
		}

		public bool PermissionsGranted(bool hosting)
		{
			foreach (string permission in Needed(hosting))
			{
				if (!Permission.HasUserAuthorizedPermission(permission))
				{
					return false;
				}
			}
			return true;
		}

		public void RequestPermissions(bool hosting)
		{
			List<string> missing = new List<string>();
			foreach (string permission in Needed(hosting))
			{
				if (!Permission.HasUserAuthorizedPermission(permission))
				{
					missing.Add(permission);
				}
			}
			if (missing.Count > 0)
			{
				Permission.RequestUserPermissions(missing.ToArray());
			}
		}

		public void EnterThread()
		{
			AndroidJNI.AttachCurrentThread();
		}

		public void ExitThread()
		{
			AndroidJNI.DetachCurrentThread();
		}

		public List<LanBtDevice> Paired()
		{
			return LanBluetooth.ParseDevices(Plugin.CallStatic<string[]>("paired"));
		}

		public List<LanBtDevice> Discover()
		{
			if (!Plugin.CallStatic<bool>("startDiscovery"))
			{
				return new List<LanBtDevice>();
			}
			Thread.Sleep(DiscoverMs);
			return LanBluetooth.ParseDevices(Plugin.CallStatic<string[]>("stopDiscovery"));
		}

		public ILanBtStream Connect(string address)
		{
			AndroidJavaObject socket;
			try
			{
				socket = Plugin.CallStatic<AndroidJavaObject>("connect", address, LanBluetooth.ServiceUuid, LanBluetooth.Channel);
			}
			catch (Exception ex)
			{
				throw new IOException(ex.Message);
			}
			if (socket == null)
			{
				throw new IOException("Bluetooth connect failed");
			}
			return new AndroidStream(Plugin, socket, address);
		}

		public ILanBtListener Listen(string name)
		{
			AndroidJavaObject server;
			try
			{
				server = Plugin.CallStatic<AndroidJavaObject>("listen", name ?? LanBluetooth.ServiceName, LanBluetooth.ServiceUuid);
			}
			catch (Exception ex)
			{
				throw new IOException(ex.Message);
			}
			if (server == null)
			{
				throw new IOException("Bluetooth listen failed");
			}
			return new AndroidListener(Plugin, server);
		}

		public void MakeDiscoverable()
		{
			try
			{
				Plugin.CallStatic("requestDiscoverable", 300);
			}
			catch (Exception)
			{
			}
		}

		private sealed class AndroidStream : ILanBtStream
		{
			private readonly AndroidJavaClass plugin;

			private readonly AndroidJavaObject socket;

			private readonly string remote;

			private int closed;

			public string Remote
			{
				get
				{
					return remote;
				}
			}

			public AndroidStream(AndroidJavaClass plugin, AndroidJavaObject socket, string remote)
			{
				this.plugin = plugin;
				this.socket = socket;
				this.remote = LanBluetooth.NormalizeAddress(remote);
			}

			public int Read(byte[] buffer, int offset, int count)
			{
				if (closed != 0)
				{
					return 0;
				}
				sbyte[] data;
				try
				{
					data = plugin.CallStatic<sbyte[]>("read", socket, Math.Min(count, ReadChunk));
				}
				catch (Exception)
				{
					return 0;
				}
				if (data == null || data.Length == 0)
				{
					return 0;
				}
				Buffer.BlockCopy(data, 0, buffer, offset, data.Length);
				return data.Length;
			}

			public void Write(byte[] buffer, int offset, int count)
			{
				if (closed != 0)
				{
					throw new IOException("Bluetooth connection closed");
				}
				sbyte[] data = new sbyte[count];
				Buffer.BlockCopy(buffer, offset, data, 0, count);
				try
				{
					plugin.CallStatic("write", socket, data);
				}
				catch (Exception ex)
				{
					throw new IOException(ex.Message);
				}
			}

			public void Close()
			{
				if (Interlocked.Exchange(ref closed, 1) != 0)
				{
					return;
				}
				try
				{
					plugin.CallStatic("closeSocket", socket);
				}
				catch (Exception)
				{
				}
			}
		}

		private sealed class AndroidListener : ILanBtListener
		{
			private readonly AndroidJavaClass plugin;

			private readonly AndroidJavaObject server;

			private int closed;

			public AndroidListener(AndroidJavaClass plugin, AndroidJavaObject server)
			{
				this.plugin = plugin;
				this.server = server;
			}

			public ILanBtStream Accept()
			{
				AndroidJavaObject socket;
				try
				{
					socket = plugin.CallStatic<AndroidJavaObject>("accept", server);
				}
				catch (Exception ex)
				{
					throw new IOException(ex.Message);
				}
				if (socket == null)
				{
					throw new IOException("Bluetooth accept failed");
				}
				string remote = "";
				try
				{
					remote = plugin.CallStatic<string>("remoteAddress", socket);
				}
				catch (Exception)
				{
				}
				return new AndroidStream(plugin, socket, remote);
			}

			public void Close()
			{
				if (Interlocked.Exchange(ref closed, 1) != 0)
				{
					return;
				}
				try
				{
					plugin.CallStatic("closeServer", server);
				}
				catch (Exception)
				{
				}
			}
		}
	}
}
#endif
