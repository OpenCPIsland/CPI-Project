#if !UNITY_WEBGL && (UNITY_EDITOR_WIN || (UNITY_STANDALONE_WIN && !UNITY_EDITOR))
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace ClubPenguin.Net.Lan
{
	[NoAutoStaticsCleanup]
	public sealed class LanBluetoothWindows : ILanBtPlatform
	{
		private const int AF_BTH = 32;

		private const int SOCK_STREAM = 1;

		private const int BTHPROTO_RFCOMM = 3;

		private const int NS_BTH = 16;

		private const uint BT_PORT_ANY = 0xFFFFFFFFu;

		private const int SockaddrSize = 30;

		private const int RNRSERVICE_REGISTER = 0;

		private const int RNRSERVICE_DELETE = 2;

		private static readonly IntPtr InvalidSocket = new IntPtr(-1);

		[StructLayout(LayoutKind.Sequential)]
		private struct RadioParams
		{
			public int dwSize;
		}

		[StructLayout(LayoutKind.Sequential)]
		private struct SearchParams
		{
			public int dwSize;

			public int fReturnAuthenticated;

			public int fReturnRemembered;

			public int fReturnUnknown;

			public int fReturnConnected;

			public int fIssueInquiry;

			public byte cTimeoutMultiplier;

			public IntPtr hRadio;
		}

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		private struct DeviceInfo
		{
			public int dwSize;

			public ulong Address;

			public uint ulClassofDevice;

			public int fConnected;

			public int fRemembered;

			public int fAuthenticated;

			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
			public ushort[] stLastSeen;

			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
			public ushort[] stLastUsed;

			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 248)]
			public string szName;
		}

		[StructLayout(LayoutKind.Sequential)]
		private struct SocketAddressInfo
		{
			public IntPtr lpSockaddr;

			public int iSockaddrLength;
		}

		[StructLayout(LayoutKind.Sequential)]
		private struct CsAddrInfo
		{
			public SocketAddressInfo LocalAddr;

			public SocketAddressInfo RemoteAddr;

			public int iSocketType;

			public int iProtocol;
		}

		[StructLayout(LayoutKind.Sequential)]
		private struct QuerySet
		{
			public int dwSize;

			public IntPtr lpszServiceInstanceName;

			public IntPtr lpServiceClassId;

			public IntPtr lpVersion;

			public IntPtr lpszComment;

			public int dwNameSpace;

			public IntPtr lpNSProviderId;

			public IntPtr lpszContext;

			public int dwNumberOfProtocols;

			public IntPtr lpafpProtocols;

			public IntPtr lpszQueryString;

			public int dwNumberOfCsAddrs;

			public IntPtr lpcsaBuffer;

			public int dwOutputFlags;

			public IntPtr lpBlob;
		}

		[DllImport("ws2_32.dll", SetLastError = true)]
		private static extern int WSAStartup(ushort version, [Out] byte[] data);

		[DllImport("ws2_32.dll")]
		private static extern int WSAGetLastError();

		[DllImport("ws2_32.dll", SetLastError = true)]
		private static extern IntPtr socket(int af, int type, int protocol);

		[DllImport("ws2_32.dll", SetLastError = true)]
		private static extern int bind(IntPtr s, [In] byte[] addr, int len);

		[DllImport("ws2_32.dll", SetLastError = true)]
		private static extern int listen(IntPtr s, int backlog);

		[DllImport("ws2_32.dll", SetLastError = true)]
		private static extern IntPtr accept(IntPtr s, [In, Out] byte[] addr, ref int len);

		[DllImport("ws2_32.dll", SetLastError = true)]
		private static extern int connect(IntPtr s, [In] byte[] addr, int len);

		[DllImport("ws2_32.dll", SetLastError = true)]
		private static extern int recv(IntPtr s, [In, Out] byte[] buf, int len, int flags);

		[DllImport("ws2_32.dll", SetLastError = true)]
		private static extern int send(IntPtr s, [In] byte[] buf, int len, int flags);

		[DllImport("ws2_32.dll", SetLastError = true)]
		private static extern int shutdown(IntPtr s, int how);

		[DllImport("ws2_32.dll", SetLastError = true)]
		private static extern int closesocket(IntPtr s);

		[DllImport("ws2_32.dll", SetLastError = true)]
		private static extern int getsockname(IntPtr s, [In, Out] byte[] addr, ref int len);

		[DllImport("ws2_32.dll", SetLastError = true)]
		private static extern int WSASetServiceW(ref QuerySet set, int op, int flags);

		[DllImport("bthprops.cpl", SetLastError = true)]
		private static extern IntPtr BluetoothFindFirstDevice(ref SearchParams search, ref DeviceInfo info);

		[DllImport("bthprops.cpl", SetLastError = true)]
		private static extern bool BluetoothFindNextDevice(IntPtr find, ref DeviceInfo info);

		[DllImport("bthprops.cpl", SetLastError = true)]
		private static extern bool BluetoothFindDeviceClose(IntPtr find);

		[DllImport("bthprops.cpl", SetLastError = true)]
		private static extern IntPtr BluetoothFindFirstRadio(ref RadioParams search, out IntPtr radio);

		[DllImport("bthprops.cpl", SetLastError = true)]
		private static extern bool BluetoothFindRadioClose(IntPtr find);

		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern bool CloseHandle(IntPtr handle);

		[DllImport("bthprops.cpl", SetLastError = true)]
		private static extern bool BluetoothEnableDiscovery(IntPtr radio, bool enabled);

		[DllImport("bthprops.cpl", SetLastError = true)]
		private static extern bool BluetoothEnableIncomingConnections(IntPtr radio, bool enabled);

		private static bool started;

		private static void Startup()
		{
			if (started)
			{
				return;
			}
			started = true;
			WSAStartup(0x0202, new byte[1024]);
		}

		public string Unsupported
		{
			get
			{
				Startup();
				if (!RadioOn())
				{
					return "Bluetooth is turned off";
				}
				IntPtr s = socket(AF_BTH, SOCK_STREAM, BTHPROTO_RFCOMM);
				if (s == InvalidSocket)
				{
					return "No Bluetooth adapter found, or Bluetooth is turned off";
				}
				closesocket(s);
				return null;
			}
		}

		private static bool RadioOn()
		{
			RadioParams search = new RadioParams();
			search.dwSize = Marshal.SizeOf(typeof(RadioParams));
			IntPtr radio;
			IntPtr find;
			try
			{
				find = BluetoothFindFirstRadio(ref search, out radio);
			}
			catch (Exception)
			{
				return false;
			}
			if (find == IntPtr.Zero)
			{
				return false;
			}
			if (radio != IntPtr.Zero)
			{
				CloseHandle(radio);
			}
			BluetoothFindRadioClose(find);
			return true;
		}

		public void Prepare()
		{
			Startup();
		}

		public bool PermissionsGranted(bool hosting)
		{
			return true;
		}

		public void RequestPermissions(bool hosting)
		{
		}

		public void EnterThread()
		{
		}

		public void ExitThread()
		{
		}

		private static byte[] Sockaddr(ulong address, Guid service, uint port)
		{
			byte[] b = new byte[SockaddrSize];
			b[0] = AF_BTH;
			Buffer.BlockCopy(BitConverter.GetBytes(address), 0, b, 2, 8);
			Buffer.BlockCopy(service.ToByteArray(), 0, b, 10, 16);
			Buffer.BlockCopy(BitConverter.GetBytes(port), 0, b, 26, 4);
			return b;
		}

		private static List<LanBtDevice> Find(bool inquiry)
		{
			List<LanBtDevice> result = new List<LanBtDevice>();
			SearchParams search = new SearchParams();
			search.dwSize = Marshal.SizeOf(typeof(SearchParams));
			search.fReturnAuthenticated = 1;
			search.fReturnRemembered = 1;
			search.fReturnUnknown = inquiry ? 1 : 0;
			search.fReturnConnected = inquiry ? 1 : 0;
			search.fIssueInquiry = inquiry ? 1 : 0;
			search.cTimeoutMultiplier = (byte)(inquiry ? 8 : 0);
			DeviceInfo info = NewInfo();
			IntPtr find;
			try
			{
				find = BluetoothFindFirstDevice(ref search, ref info);
			}
			catch (Exception)
			{
				return result;
			}
			if (find == IntPtr.Zero)
			{
				return result;
			}
			try
			{
				do
				{
					if (inquiry || info.fAuthenticated != 0 || info.fRemembered != 0)
					{
						LanBtDevice device = default(LanBtDevice);
						device.Address = LanBluetooth.FormatAddress(info.Address);
						device.Name = info.szName ?? "";
						result.Add(device);
					}
					info = NewInfo();
				}
				while (BluetoothFindNextDevice(find, ref info));
			}
			finally
			{
				BluetoothFindDeviceClose(find);
			}
			return result;
		}

		private static DeviceInfo NewInfo()
		{
			DeviceInfo info = new DeviceInfo();
			info.stLastSeen = new ushort[8];
			info.stLastUsed = new ushort[8];
			info.szName = "";
			info.dwSize = Marshal.SizeOf(typeof(DeviceInfo));
			return info;
		}

		public List<LanBtDevice> Paired()
		{
			return Find(false);
		}

		public List<LanBtDevice> Discover()
		{
			return Find(true);
		}

		public ILanBtStream Connect(string address)
		{
			Startup();
			ulong value;
			if (!LanBluetooth.TryParseAddress(address, out value))
			{
				throw new IOException("Bad Bluetooth address " + address);
			}
			int error = 0;
			for (int attempt = 0; attempt < 2; attempt++)
			{
				IntPtr s = socket(AF_BTH, SOCK_STREAM, BTHPROTO_RFCOMM);
				if (s == InvalidSocket)
				{
					throw new IOException("Bluetooth socket failed (" + WSAGetLastError() + ")");
				}
				byte[] addr = (attempt == 0) ? Sockaddr(value, LanBluetooth.ServiceId, 0u) : Sockaddr(value, Guid.Empty, (uint)LanBluetooth.Channel);
				if (connect(s, addr, SockaddrSize) == 0)
				{
					return new WinStream(s, LanBluetooth.FormatAddress(value));
				}
				error = WSAGetLastError();
				closesocket(s);
			}
			throw new IOException("Bluetooth connect failed (" + error + ")");
		}

		public ILanBtListener Listen(string name)
		{
			Startup();
			IntPtr s = socket(AF_BTH, SOCK_STREAM, BTHPROTO_RFCOMM);
			if (s == InvalidSocket)
			{
				throw new IOException("Bluetooth socket failed (" + WSAGetLastError() + ")");
			}
			if (bind(s, Sockaddr(0uL, Guid.Empty, (uint)LanBluetooth.Channel), SockaddrSize) != 0 && bind(s, Sockaddr(0uL, Guid.Empty, BT_PORT_ANY), SockaddrSize) != 0)
			{
				int error = WSAGetLastError();
				closesocket(s);
				throw new IOException("Bluetooth bind failed (" + error + ")");
			}
			if (listen(s, 8) != 0)
			{
				int error = WSAGetLastError();
				closesocket(s);
				throw new IOException("Bluetooth listen failed (" + error + ")");
			}
			byte[] local = new byte[SockaddrSize];
			int len = SockaddrSize;
			getsockname(s, local, ref len);
			WinListener listener = new WinListener(s);
			listener.Register(name, local);
			return listener;
		}

		public void MakeDiscoverable()
		{
			try
			{
				BluetoothEnableIncomingConnections(IntPtr.Zero, true);
				BluetoothEnableDiscovery(IntPtr.Zero, true);
			}
			catch (Exception)
			{
			}
			Application.OpenURL("ms-settings:bluetooth");
		}

		private sealed class WinStream : ILanBtStream
		{
			private readonly IntPtr s;

			private readonly string remote;

			private int closed;

			public string Remote
			{
				get
				{
					return remote;
				}
			}

			public WinStream(IntPtr s, string remote)
			{
				this.s = s;
				this.remote = remote;
			}

			public int Read(byte[] buffer, int offset, int count)
			{
				if (closed != 0)
				{
					return 0;
				}
				byte[] target = (offset == 0) ? buffer : new byte[count];
				int n = recv(s, target, count, 0);
				if (n <= 0)
				{
					return 0;
				}
				if (target != buffer)
				{
					Buffer.BlockCopy(target, 0, buffer, offset, n);
				}
				return n;
			}

			public void Write(byte[] buffer, int offset, int count)
			{
				byte[] source = buffer;
				if (offset != 0)
				{
					source = new byte[count];
					Buffer.BlockCopy(buffer, offset, source, 0, count);
				}
				int sent = 0;
				while (sent < count)
				{
					if (closed != 0)
					{
						throw new IOException("Bluetooth connection closed");
					}
					byte[] chunk = source;
					if (sent != 0)
					{
						chunk = new byte[count - sent];
						Buffer.BlockCopy(source, sent, chunk, 0, chunk.Length);
					}
					int n = send(s, chunk, count - sent, 0);
					if (n <= 0)
					{
						throw new IOException("Bluetooth send failed (" + WSAGetLastError() + ")");
					}
					sent += n;
				}
			}

			public void Close()
			{
				if (Interlocked.Exchange(ref closed, 1) != 0)
				{
					return;
				}
				shutdown(s, 2);
				closesocket(s);
			}
		}

		private sealed class WinListener : ILanBtListener
		{
			private readonly IntPtr s;

			private int closed;

			private IntPtr name;

			private IntPtr guid;

			private IntPtr sockaddr;

			private IntPtr csaddr;

			private QuerySet registered;

			private bool isRegistered;

			public WinListener(IntPtr s)
			{
				this.s = s;
			}

			public void Register(string serviceName, byte[] local)
			{
				try
				{
					name = Marshal.StringToHGlobalUni(serviceName ?? LanBluetooth.ServiceName);
					guid = Marshal.AllocHGlobal(16);
					Marshal.Copy(LanBluetooth.ServiceId.ToByteArray(), 0, guid, 16);
					sockaddr = Marshal.AllocHGlobal(SockaddrSize);
					Marshal.Copy(local, 0, sockaddr, SockaddrSize);
					CsAddrInfo info = new CsAddrInfo();
					info.LocalAddr.lpSockaddr = sockaddr;
					info.LocalAddr.iSockaddrLength = SockaddrSize;
					info.RemoteAddr.lpSockaddr = sockaddr;
					info.RemoteAddr.iSockaddrLength = SockaddrSize;
					info.iSocketType = SOCK_STREAM;
					info.iProtocol = BTHPROTO_RFCOMM;
					csaddr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(CsAddrInfo)));
					Marshal.StructureToPtr(info, csaddr, false);
					registered = new QuerySet();
					registered.dwSize = Marshal.SizeOf(typeof(QuerySet));
					registered.lpszServiceInstanceName = name;
					registered.lpServiceClassId = guid;
					registered.dwNameSpace = NS_BTH;
					registered.dwNumberOfCsAddrs = 1;
					registered.lpcsaBuffer = csaddr;
					isRegistered = WSASetServiceW(ref registered, RNRSERVICE_REGISTER, 0) == 0;
				}
				catch (Exception)
				{
					isRegistered = false;
				}
			}

			public ILanBtStream Accept()
			{
				byte[] addr = new byte[SockaddrSize];
				int len = SockaddrSize;
				IntPtr client = accept(s, addr, ref len);
				if (client == InvalidSocket)
				{
					throw new IOException("Bluetooth accept failed (" + WSAGetLastError() + ")");
				}
				return new WinStream(client, LanBluetooth.FormatAddress(BitConverter.ToUInt64(addr, 2)));
			}

			public void Close()
			{
				if (Interlocked.Exchange(ref closed, 1) != 0)
				{
					return;
				}
				if (isRegistered)
				{
					try
					{
						WSASetServiceW(ref registered, RNRSERVICE_DELETE, 0);
					}
					catch (Exception)
					{
					}
				}
				shutdown(s, 2);
				closesocket(s);
				Free(ref name);
				Free(ref guid);
				Free(ref sockaddr);
				Free(ref csaddr);
			}

			private static void Free(ref IntPtr ptr)
			{
				if (ptr != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(ptr);
					ptr = IntPtr.Zero;
				}
			}
		}
	}
}
#endif
