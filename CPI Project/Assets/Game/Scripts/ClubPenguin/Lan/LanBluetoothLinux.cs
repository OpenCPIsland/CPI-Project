#if !UNITY_WEBGL && (UNITY_EDITOR_LINUX || (UNITY_STANDALONE_LINUX && !UNITY_EDITOR))
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;

namespace ClubPenguin.Net.Lan
{
	public sealed class LanBluetoothLinux : ILanBtPlatform
	{
		private const int AF_BLUETOOTH = 31;

		private const int SOCK_STREAM = 1;

		private const int SOCK_SEQPACKET = 5;

		private const int BTPROTO_L2CAP = 0;

		private const int BTPROTO_HCI = 1;

		private const int SOCK_RAW = 3;

		private const uint HCIGETDEVINFO = 0x800448D3u;

		private const int HciDevInfoSize = 92;

		private const int BTPROTO_RFCOMM = 3;

		private const int SOL_SOCKET = 1;

		private const int SO_RCVTIMEO = 20;

		private const int SO_SNDTIMEO = 21;

		private const int RfcommAddrSize = 10;

		private const int L2capAddrSize = 14;

		[DllImport("libc.so.6", SetLastError = true)]
		private static extern int socket(int domain, int type, int protocol);

		[DllImport("libc.so.6", SetLastError = true)]
		private static extern int bind(int fd, [In] byte[] addr, int len);

		[DllImport("libc.so.6", SetLastError = true)]
		private static extern int listen(int fd, int backlog);

		[DllImport("libc.so.6", SetLastError = true)]
		private static extern int accept(int fd, [In, Out] byte[] addr, ref int len);

		[DllImport("libc.so.6", SetLastError = true)]
		private static extern int connect(int fd, [In] byte[] addr, int len);

		[DllImport("libc.so.6", SetLastError = true)]
		private static extern IntPtr read(int fd, [In, Out] byte[] buf, IntPtr count);

		[DllImport("libc.so.6", SetLastError = true)]
		private static extern IntPtr write(int fd, [In] byte[] buf, IntPtr count);

		[DllImport("libc.so.6", SetLastError = true)]
		private static extern int close(int fd);

		[DllImport("libc.so.6", SetLastError = true)]
		private static extern int shutdown(int fd, int how);

		[DllImport("libc.so.6", SetLastError = true)]
		private static extern int ioctl(int fd, UIntPtr request, [In, Out] byte[] arg);

		[DllImport("libc.so.6", SetLastError = true)]
		private static extern int setsockopt(int fd, int level, int name, [In] byte[] value, int len);

		public string Unsupported
		{
			get
			{
				int fd;
				try
				{
					fd = socket(AF_BLUETOOTH, SOCK_STREAM, BTPROTO_RFCOMM);
				}
				catch (Exception)
				{
					return "Bluetooth isn't available (BlueZ not found)";
				}
				if (fd < 0)
				{
					return "No Bluetooth adapter found, or Bluetooth is turned off";
				}
				close(fd);
				return AdapterUp() ? null : "Bluetooth is turned off";
			}
		}

		private static bool AdapterUp()
		{
			int fd = socket(AF_BLUETOOTH, SOCK_RAW, BTPROTO_HCI);
			if (fd < 0)
			{
				return false;
			}
			try
			{
				for (int dev = 0; dev < 4; dev++)
				{
					byte[] info = new byte[HciDevInfoSize];
					info[0] = (byte)dev;
					if (ioctl(fd, new UIntPtr(HCIGETDEVINFO), info) == 0 && (BitConverter.ToUInt32(info, 16) & 1u) != 0)
					{
						return true;
					}
				}
				return false;
			}
			finally
			{
				close(fd);
			}
		}

		public void Prepare()
		{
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

		private static void PutAddress(byte[] b, int at, ulong value)
		{
			for (int i = 0; i < 6; i++)
			{
				b[at + i] = (byte)(value >> (8 * i));
			}
		}

		private static ulong GetAddress(byte[] b, int at)
		{
			ulong value = 0uL;
			for (int i = 5; i >= 0; i--)
			{
				value = (value << 8) | b[at + i];
			}
			return value;
		}

		private static byte[] RfcommAddr(ulong address, int channel)
		{
			byte[] b = new byte[RfcommAddrSize];
			b[0] = AF_BLUETOOTH;
			PutAddress(b, 2, address);
			b[8] = (byte)channel;
			return b;
		}

		private static void SetTimeout(int fd, int option, int seconds)
		{
			byte[] tv = new byte[16];
			Buffer.BlockCopy(BitConverter.GetBytes((long)seconds), 0, tv, 0, 8);
			setsockopt(fd, SOL_SOCKET, option, tv, 16);
		}

		private static string Run(string args, int timeoutMs)
		{
			try
			{
				ProcessStartInfo info = new ProcessStartInfo("bluetoothctl", args);
				info.UseShellExecute = false;
				info.RedirectStandardOutput = true;
				info.RedirectStandardError = true;
				info.CreateNoWindow = true;
				using (Process process = Process.Start(info))
				{
					string output = process.StandardOutput.ReadToEnd();
					if (!process.WaitForExit(timeoutMs))
					{
						try
						{
							process.Kill();
						}
						catch (Exception)
						{
						}
					}
					return Regex.Replace(output ?? "", "\\x1B\\[[0-9;?]*[A-Za-z]|\\x01|\\x02", "");
				}
			}
			catch (Exception)
			{
				return "";
			}
		}

		private static List<LanBtDevice> ParseCtl(string output)
		{
			List<LanBtDevice> result = new List<LanBtDevice>();
			foreach (Match m in Regex.Matches(output ?? "", "Device\\s+([0-9A-Fa-f]{2}(?::[0-9A-Fa-f]{2}){5})[ \\t]*([^\\r\\n]*)"))
			{
				LanBtDevice device = default(LanBtDevice);
				device.Address = LanBluetooth.NormalizeAddress(m.Groups[1].Value);
				device.Name = m.Groups[2].Value.Trim();
				if (!result.Exists((LanBtDevice d) => d.Address == device.Address))
				{
					result.Add(device);
				}
			}
			return result;
		}

		public List<LanBtDevice> Paired()
		{
			List<LanBtDevice> result = ParseCtl(Run("devices Paired", 10000));
			if (result.Count == 0)
			{
				result = ParseCtl(Run("paired-devices", 10000));
			}
			return result;
		}

		public List<LanBtDevice> Discover()
		{
			Run("--timeout 10 scan on", 20000);
			return ParseCtl(Run("devices", 10000));
		}

		public ILanBtStream Connect(string address)
		{
			ulong value;
			if (!LanBluetooth.TryParseAddress(address, out value))
			{
				throw new IOException("Bad Bluetooth address " + address);
			}
			List<int> channels = new List<int>();
			int found = SdpChannel(value);
			if (found > 0)
			{
				channels.Add(found);
			}
			if (!channels.Contains(LanBluetooth.Channel))
			{
				channels.Add(LanBluetooth.Channel);
			}
			int error = 0;
			foreach (int channel in channels)
			{
				int fd = socket(AF_BLUETOOTH, SOCK_STREAM, BTPROTO_RFCOMM);
				if (fd < 0)
				{
					throw new IOException("Bluetooth socket failed (" + Marshal.GetLastWin32Error() + ")");
				}
				if (connect(fd, RfcommAddr(value, channel), RfcommAddrSize) == 0)
				{
					return new LinuxStream(fd, LanBluetooth.FormatAddress(value));
				}
				error = Marshal.GetLastWin32Error();
				close(fd);
			}
			throw new IOException("Bluetooth connect failed (" + error + ")");
		}

		private static int SdpChannel(ulong address)
		{
			int fd = -1;
			try
			{
				fd = socket(AF_BLUETOOTH, SOCK_SEQPACKET, BTPROTO_L2CAP);
				if (fd < 0)
				{
					return -1;
				}
				byte[] addr = new byte[L2capAddrSize];
				addr[0] = AF_BLUETOOTH;
				addr[2] = 1;
				PutAddress(addr, 4, address);
				SetTimeout(fd, SO_RCVTIMEO, 6);
				SetTimeout(fd, SO_SNDTIMEO, 6);
				if (connect(fd, addr, L2capAddrSize) != 0)
				{
					return -1;
				}
				byte[] uuid = LanBluetooth.UuidBytes();
				List<byte> collected = new List<byte>();
				byte[] continuation = new byte[0];
				byte[] response = new byte[4096];
				for (int round = 0; round < 16; round++)
				{
					List<byte> p = new List<byte>();
					p.Add(0x35);
					p.Add(17);
					p.Add(0x1C);
					p.AddRange(uuid);
					p.Add(0x04);
					p.Add(0x00);
					p.Add(0x35);
					p.Add(0x05);
					p.Add(0x0A);
					p.Add(0x00);
					p.Add(0x04);
					p.Add(0x00);
					p.Add(0x04);
					p.Add((byte)continuation.Length);
					p.AddRange(continuation);
					List<byte> pdu = new List<byte>();
					pdu.Add(0x06);
					pdu.Add(0x00);
					pdu.Add((byte)(round + 1));
					pdu.Add((byte)(p.Count >> 8));
					pdu.Add((byte)p.Count);
					pdu.AddRange(p);
					byte[] request = pdu.ToArray();
					if ((long)write(fd, request, new IntPtr(request.Length)) != request.Length)
					{
						return -1;
					}
					int n = (int)(long)read(fd, response, new IntPtr(response.Length));
					if (n < 7 || response[0] != 0x07)
					{
						return -1;
					}
					int count = (response[5] << 8) | response[6];
					if (7 + count + 1 > n)
					{
						return -1;
					}
					for (int i = 0; i < count; i++)
					{
						collected.Add(response[7 + i]);
					}
					int contLength = response[7 + count];
					if (contLength == 0 || 8 + count + contLength > n)
					{
						break;
					}
					continuation = new byte[contLength];
					Buffer.BlockCopy(response, 8 + count, continuation, 0, contLength);
				}
				for (int i = 0; i + 4 < collected.Count; i++)
				{
					if (collected[i] == 0x19 && collected[i + 1] == 0x00 && collected[i + 2] == 0x03 && collected[i + 3] == 0x08)
					{
						return collected[i + 4];
					}
				}
				return -1;
			}
			catch (Exception)
			{
				return -1;
			}
			finally
			{
				if (fd >= 0)
				{
					close(fd);
				}
			}
		}

		public ILanBtListener Listen(string name)
		{
			int fd = socket(AF_BLUETOOTH, SOCK_STREAM, BTPROTO_RFCOMM);
			if (fd < 0)
			{
				throw new IOException("Bluetooth socket failed (" + Marshal.GetLastWin32Error() + ")");
			}
			if (bind(fd, RfcommAddr(0uL, LanBluetooth.Channel), RfcommAddrSize) != 0)
			{
				int error = Marshal.GetLastWin32Error();
				close(fd);
				throw new IOException("Bluetooth channel " + LanBluetooth.Channel + " is busy (" + error + ")");
			}
			if (listen(fd, 8) != 0)
			{
				int error = Marshal.GetLastWin32Error();
				close(fd);
				throw new IOException("Bluetooth listen failed (" + error + ")");
			}
			return new LinuxListener(fd);
		}

		public void MakeDiscoverable()
		{
			LanBluetooth.StartThread("CPI BT Discoverable", delegate
			{
				Run("pairable on", 5000);
				Run("discoverable on", 5000);
			});
		}

		private sealed class LinuxStream : ILanBtStream
		{
			private readonly int fd;

			private readonly string remote;

			private int closed;

			public string Remote
			{
				get
				{
					return remote;
				}
			}

			public LinuxStream(int fd, string remote)
			{
				this.fd = fd;
				this.remote = remote;
			}

			public int Read(byte[] buffer, int offset, int count)
			{
				if (closed != 0)
				{
					return 0;
				}
				byte[] target = (offset == 0) ? buffer : new byte[count];
				long n = (long)read(fd, target, new IntPtr(count));
				if (n <= 0)
				{
					return 0;
				}
				if (target != buffer)
				{
					Buffer.BlockCopy(target, 0, buffer, offset, (int)n);
				}
				return (int)n;
			}

			public void Write(byte[] buffer, int offset, int count)
			{
				int sent = 0;
				while (sent < count)
				{
					if (closed != 0)
					{
						throw new IOException("Bluetooth connection closed");
					}
					byte[] chunk = buffer;
					if (offset + sent != 0)
					{
						chunk = new byte[count - sent];
						Buffer.BlockCopy(buffer, offset + sent, chunk, 0, chunk.Length);
					}
					long n = (long)write(fd, chunk, new IntPtr(count - sent));
					if (n <= 0)
					{
						throw new IOException("Bluetooth send failed (" + Marshal.GetLastWin32Error() + ")");
					}
					sent += (int)n;
				}
			}

			public void Close()
			{
				if (Interlocked.Exchange(ref closed, 1) != 0)
				{
					return;
				}
				shutdown(fd, 2);
				close(fd);
			}
		}

		private sealed class LinuxListener : ILanBtListener
		{
			private readonly int fd;

			private int closed;

			public LinuxListener(int fd)
			{
				this.fd = fd;
			}

			public ILanBtStream Accept()
			{
				byte[] addr = new byte[RfcommAddrSize];
				int len = RfcommAddrSize;
				int client = accept(fd, addr, ref len);
				if (client < 0)
				{
					throw new IOException("Bluetooth accept failed (" + Marshal.GetLastWin32Error() + ")");
				}
				return new LinuxStream(client, LanBluetooth.FormatAddress(GetAddress(addr, 2)));
			}

			public void Close()
			{
				if (Interlocked.Exchange(ref closed, 1) != 0)
				{
					return;
				}
				shutdown(fd, 2);
				close(fd);
			}
		}
	}
}
#endif
