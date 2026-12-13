#if !UNITY_WEBGL
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace ClubPenguin.Net.Lan
{
	public sealed class LanBtLink
	{
		public const byte HelloFrame = 1;

		public const byte OpenFrame = 2;

		public const byte DataFrame = 3;

		public const byte CloseFrame = 4;

		public const byte PingFrame = 5;

		private const string Magic = "CPI-BT|1|";

		private const int HeaderSize = 9;

		private const int MaxPayload = 262144;

		private const int HandshakeTimeoutMs = 15000;

		private const int PingIntervalMs = 5000;

		private const int TimeoutMs = 25000;

		private readonly ILanBtStream stream;

		private readonly object writeLock = new object();

		private readonly Stopwatch clock = Stopwatch.StartNew();

		private long lastInbound;

		private int closed;

		public Action<byte, int, byte[]> Received;

		public Action Closed;

		public string Remote
		{
			get
			{
				return stream.Remote;
			}
		}

		public bool IsClosed
		{
			get
			{
				return closed != 0;
			}
		}

		public LanBtLink(ILanBtStream stream)
		{
			this.stream = stream;
		}

		public string Handshake(string localName, bool initiator)
		{
			Timer timer = new Timer(delegate
			{
				Close();
			}, null, HandshakeTimeoutMs, Timeout.Infinite);
			try
			{
				if (initiator)
				{
					SendHello(localName);
				}
				byte type;
				int id;
				byte[] payload;
				if (!ReadFrame(out type, out id, out payload) || type != HelloFrame)
				{
					return null;
				}
				string text = Encoding.UTF8.GetString(payload);
				if (!text.StartsWith(Magic, StringComparison.Ordinal))
				{
					return null;
				}
				if (!initiator)
				{
					SendHello(localName);
				}
				if (IsClosed)
				{
					return null;
				}
				string name = text.Substring(Magic.Length).Trim();
				return (name.Length > 0) ? name : stream.Remote;
			}
			catch (Exception)
			{
				return null;
			}
			finally
			{
				timer.Dispose();
			}
		}

		private void SendHello(string localName)
		{
			byte[] hello = Encoding.UTF8.GetBytes(Magic + (localName ?? ""));
			Send(HelloFrame, 0, hello, 0, hello.Length);
		}

		public void Start()
		{
			lastInbound = clock.ElapsedMilliseconds;
			LanBluetooth.StartThread("CPI BT Link Read", ReadLoop);
			LanBluetooth.StartThread("CPI BT Link Ping", PingLoop);
		}

		private void ReadLoop()
		{
			try
			{
				while (!IsClosed)
				{
					byte type;
					int id;
					byte[] payload;
					if (!ReadFrame(out type, out id, out payload))
					{
						break;
					}
					Interlocked.Exchange(ref lastInbound, clock.ElapsedMilliseconds);
					if (type == PingFrame || type == HelloFrame)
					{
						continue;
					}
					Action<byte, int, byte[]> handler = Received;
					if (handler != null)
					{
						handler(type, id, payload);
					}
				}
			}
			catch (Exception)
			{
			}
			Close();
		}

		private void PingLoop()
		{
			long lastPing = 0L;
			while (!IsClosed)
			{
				Thread.Sleep(1000);
				long now = clock.ElapsedMilliseconds;
				if (now - Interlocked.Read(ref lastInbound) > TimeoutMs)
				{
					Close();
					return;
				}
				if (now - lastPing >= PingIntervalMs)
				{
					lastPing = now;
					Send(PingFrame, 0, null, 0, 0);
				}
			}
		}

		private bool ReadFrame(out byte type, out int id, out byte[] payload)
		{
			type = 0;
			id = 0;
			payload = null;
			byte[] header = new byte[HeaderSize];
			if (!ReadFully(header, HeaderSize))
			{
				return false;
			}
			type = header[0];
			id = (header[1] << 24) | (header[2] << 16) | (header[3] << 8) | header[4];
			int length = (header[5] << 24) | (header[6] << 16) | (header[7] << 8) | header[8];
			if (length < 0 || length > MaxPayload)
			{
				return false;
			}
			payload = new byte[length];
			return length == 0 || ReadFully(payload, length);
		}

		private bool ReadFully(byte[] buffer, int count)
		{
			int read = 0;
			while (read < count)
			{
				int n = stream.Read(buffer, read, count - read);
				if (n <= 0)
				{
					return false;
				}
				read += n;
			}
			return true;
		}

		public bool Send(byte type, int id, byte[] payload, int offset, int count)
		{
			if (IsClosed)
			{
				return false;
			}
			byte[] frame = new byte[HeaderSize + count];
			frame[0] = type;
			frame[1] = (byte)(id >> 24);
			frame[2] = (byte)(id >> 16);
			frame[3] = (byte)(id >> 8);
			frame[4] = (byte)id;
			frame[5] = (byte)(count >> 24);
			frame[6] = (byte)(count >> 16);
			frame[7] = (byte)(count >> 8);
			frame[8] = (byte)count;
			if (count > 0)
			{
				Buffer.BlockCopy(payload, offset, frame, HeaderSize, count);
			}
			try
			{
				lock (writeLock)
				{
					stream.Write(frame, 0, frame.Length);
				}
				return true;
			}
			catch (Exception)
			{
				Close();
				return false;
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
				stream.Close();
			}
			catch (Exception)
			{
			}
			Action handler = Closed;
			if (handler != null)
			{
				try
				{
					handler();
				}
				catch (Exception)
				{
				}
			}
		}
	}

	public class LanBtMux
	{
		private sealed class Channel
		{
			public Socket Socket;

			public int LocalPort;
		}

		private const int ChunkSize = 16384;

		public readonly LanBtLink Link;

		private readonly Dictionary<int, Channel> channels = new Dictionary<int, Channel>();

		private readonly HashSet<int> allowedPorts;

		private readonly bool accepting;

		private readonly string remoteId;

		private int nextId;

		public int ChannelCount
		{
			get
			{
				lock (channels)
				{
					return channels.Count;
				}
			}
		}

		public LanBtMux(LanBtLink link, bool accepting)
		{
			Link = link;
			this.accepting = accepting;
			remoteId = "bt:" + LanBluetooth.NormalizeAddress(link.Remote);
			allowedPorts = new HashSet<int>(LanServer.Ports);
			allowedPorts.Add(LanServices.Port);
			link.Received = OnFrame;
			link.Closed = OnClosed;
		}

		public static int[] Ports
		{
			get
			{
				List<int> ports = new List<int>(LanServer.Ports);
				ports.Add(LanServices.Port);
				return ports.ToArray();
			}
		}

		public void OpenLocal(Socket socket, int port)
		{
			int id = Interlocked.Increment(ref nextId);
			socket.NoDelay = true;
			Channel channel = new Channel
			{
				Socket = socket
			};
			lock (channels)
			{
				channels[id] = channel;
			}
			byte[] payload = new byte[2]
			{
				(byte)(port >> 8),
				(byte)port
			};
			if (!Link.Send(LanBtLink.OpenFrame, id, payload, 0, 2))
			{
				Finish(id, false);
				return;
			}
			StartPump(id, channel);
		}

		private void OnFrame(byte type, int id, byte[] payload)
		{
			switch (type)
			{
			case LanBtLink.OpenFrame:
				OnOpen(id, payload);
				break;
			case LanBtLink.DataFrame:
			{
				Channel channel;
				lock (channels)
				{
					channels.TryGetValue(id, out channel);
				}
				if (channel == null)
				{
					break;
				}
				try
				{
					int sent = 0;
					while (sent < payload.Length)
					{
						sent += channel.Socket.Send(payload, sent, payload.Length - sent, SocketFlags.None);
					}
				}
				catch (Exception)
				{
					Finish(id, true);
				}
				break;
			}
			case LanBtLink.CloseFrame:
				Finish(id, false);
				break;
			}
		}

		private void OnOpen(int id, byte[] payload)
		{
			if (!accepting || payload.Length < 2)
			{
				Link.Send(LanBtLink.CloseFrame, id, null, 0, 0);
				return;
			}
			int port = (payload[0] << 8) | payload[1];
			lock (channels)
			{
				if (channels.ContainsKey(id))
				{
					return;
				}
			}
			if (!allowedPorts.Contains(port))
			{
				Link.Send(LanBtLink.CloseFrame, id, null, 0, 0);
				return;
			}
			Socket socket = null;
			int localPort = 0;
			try
			{
				socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
				socket.NoDelay = true;
				socket.Bind(new IPEndPoint(IPAddress.Loopback, 0));
				localPort = ((IPEndPoint)socket.LocalEndPoint).Port;
				LanBluetooth.Register(localPort, remoteId);
				socket.Connect(new IPEndPoint(IPAddress.Loopback, port));
			}
			catch (Exception)
			{
				if (localPort != 0)
				{
					LanBluetooth.Unregister(localPort);
				}
				if (socket != null)
				{
					try
					{
						socket.Close();
					}
					catch (Exception)
					{
					}
				}
				Link.Send(LanBtLink.CloseFrame, id, null, 0, 0);
				return;
			}
			Channel channel = new Channel
			{
				Socket = socket,
				LocalPort = localPort
			};
			lock (channels)
			{
				channels[id] = channel;
			}
			if (Link.IsClosed)
			{
				Finish(id, false);
				return;
			}
			StartPump(id, channel);
		}

		private void StartPump(int id, Channel channel)
		{
			LanBluetooth.StartThread("CPI BT Pump", delegate
			{
				byte[] buffer = new byte[ChunkSize];
				try
				{
					while (true)
					{
						int n = channel.Socket.Receive(buffer);
						if (n <= 0 || !Link.Send(LanBtLink.DataFrame, id, buffer, 0, n))
						{
							break;
						}
					}
				}
				catch (Exception)
				{
				}
				Finish(id, true);
			});
		}

		private void Finish(int id, bool notify)
		{
			Channel channel;
			lock (channels)
			{
				if (!channels.TryGetValue(id, out channel))
				{
					return;
				}
				channels.Remove(id);
			}
			try
			{
				channel.Socket.Shutdown(SocketShutdown.Both);
			}
			catch (Exception)
			{
			}
			try
			{
				channel.Socket.Close();
			}
			catch (Exception)
			{
			}
			if (channel.LocalPort != 0)
			{
				LanBluetooth.Unregister(channel.LocalPort);
			}
			if (notify)
			{
				Link.Send(LanBtLink.CloseFrame, id, null, 0, 0);
			}
		}

		private void OnClosed()
		{
			List<int> ids;
			lock (channels)
			{
				ids = channels.Keys.ToList();
			}
			foreach (int id in ids)
			{
				Finish(id, false);
			}
		}

		public void Close()
		{
			Link.Close();
		}
	}

	public sealed class LanBtHost
	{
		private readonly ILanBtListener listener;

		private readonly string name;

		private readonly List<LanBtMux> sessions = new List<LanBtMux>();

		private volatile bool running;

		public int LinkCount
		{
			get
			{
				lock (sessions)
				{
					sessions.RemoveAll((LanBtMux x) => x.Link.IsClosed);
					return sessions.Count;
				}
			}
		}

		private LanBtHost(ILanBtListener listener, string name)
		{
			this.listener = listener;
			this.name = name;
		}

		public static LanBtHost Start(string name, out string error)
		{
			error = null;
			ILanBtPlatform platform = LanBluetooth.Platform;
			if (platform == null)
			{
				error = LanBluetooth.UnsupportedReason;
				return null;
			}
			ILanBtListener listener;
			try
			{
				listener = platform.Listen(name);
			}
			catch (Exception ex)
			{
				error = "Couldn't start Bluetooth hosting (" + ex.Message + ")";
				return null;
			}
			if (listener == null)
			{
				error = "Couldn't start Bluetooth hosting";
				return null;
			}
			LanBtHost host = new LanBtHost(listener, name);
			host.running = true;
			LanBluetooth.StartThread("CPI BT Accept", host.AcceptLoop);
			return host;
		}

		private void AcceptLoop()
		{
			int failures = 0;
			while (running)
			{
				ILanBtStream stream;
				try
				{
					stream = listener.Accept();
				}
				catch (Exception)
				{
					if (!running || ++failures > 20)
					{
						return;
					}
					Thread.Sleep(500);
					continue;
				}
				if (stream == null)
				{
					continue;
				}
				failures = 0;
				if (!running)
				{
					stream.Close();
					return;
				}
				ILanBtStream accepted = stream;
				LanBluetooth.StartThread("CPI BT Session", delegate
				{
					LanBtLink link = new LanBtLink(accepted);
					if (link.Handshake(name, false) == null)
					{
						link.Close();
						return;
					}
					LanBtMux mux = new LanBtMux(link, true);
					lock (sessions)
					{
						if (!running)
						{
							link.Close();
							return;
						}
						sessions.Add(mux);
					}
					link.Start();
				});
			}
		}

		public void Stop()
		{
			running = false;
			try
			{
				listener.Close();
			}
			catch (Exception)
			{
			}
			List<LanBtMux> open;
			lock (sessions)
			{
				open = sessions.ToList();
				sessions.Clear();
			}
			foreach (LanBtMux mux in open)
			{
				mux.Close();
			}
		}
	}

	public sealed class LanBtJoin
	{
		private readonly LanBtMux mux;

		private readonly List<TcpListener> listeners = new List<TcpListener>();

		private volatile bool running;

		public readonly string HostName;

		public readonly string Address;

		public bool IsClosed
		{
			get
			{
				return mux.Link.IsClosed;
			}
		}

		private LanBtJoin(LanBtMux mux, string hostName, string address)
		{
			this.mux = mux;
			HostName = hostName;
			Address = address;
		}

		public static LanBtJoin Create(ILanBtStream stream, string address, string localName, out string error)
		{
			error = null;
			LanBtLink link = new LanBtLink(stream);
			string hostName = link.Handshake(localName, true);
			if (hostName == null)
			{
				link.Close();
				return null;
			}
			LanBtJoin join = new LanBtJoin(new LanBtMux(link, false), hostName, LanBluetooth.NormalizeAddress(address));
			foreach (int port in LanBtMux.Ports)
			{
				try
				{
					TcpListener v4 = new TcpListener(IPAddress.Loopback, port);
					v4.Start();
					join.listeners.Add(v4);
				}
				catch (Exception)
				{
					error = "Port " + port + " is already in use on this device";
					join.Close();
					return null;
				}
				try
				{
					TcpListener v6 = new TcpListener(IPAddress.IPv6Loopback, port);
					v6.Start();
					join.listeners.Add(v6);
				}
				catch (Exception)
				{
				}
			}
			join.running = true;
			link.Start();
			foreach (TcpListener listener in join.listeners)
			{
				TcpListener captured = listener;
				int port = ((IPEndPoint)captured.LocalEndpoint).Port;
				LanBluetooth.StartThread("CPI BT Local " + port, delegate
				{
					join.AcceptLoop(captured, port);
				});
			}
			return join;
		}

		private void AcceptLoop(TcpListener listener, int port)
		{
			while (running && !mux.Link.IsClosed)
			{
				Socket socket;
				try
				{
					socket = listener.AcceptSocket();
				}
				catch (Exception)
				{
					return;
				}
				if (!running || mux.Link.IsClosed)
				{
					try
					{
						socket.Close();
					}
					catch (Exception)
					{
					}
					return;
				}
				mux.OpenLocal(socket, port);
			}
		}

		public void Close()
		{
			running = false;
			foreach (TcpListener listener in listeners)
			{
				try
				{
					listener.Stop();
				}
				catch (Exception)
				{
				}
			}
			mux.Close();
		}
	}

	public sealed class LanBtSearch
	{
		private readonly ILanBtPlatform platform;

		private readonly string preferred;

		private readonly string localName;

		private volatile bool cancelled;

		private volatile bool done;

		private volatile string state;

		private volatile string error;

		private LanBtJoin result;

		public bool Done
		{
			get
			{
				return done;
			}
		}

		public string State
		{
			get
			{
				return state;
			}
		}

		public string Error
		{
			get
			{
				return error;
			}
		}

		public LanBtJoin Result
		{
			get
			{
				return result;
			}
		}

		public LanBtSearch(ILanBtPlatform platform, string preferred, string localName)
		{
			this.platform = platform;
			this.preferred = LanBluetooth.NormalizeAddress(preferred);
			this.localName = localName;
		}

		public void Start()
		{
			LanBluetooth.StartThread("CPI BT Search", Run);
		}

		public void Cancel()
		{
			cancelled = true;
		}

		private void Run()
		{
			try
			{
				HashSet<string> tried = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				state = "Checking paired Bluetooth devices";
				List<LanBtDevice> paired = SafeList(platform.Paired);
				paired = paired.OrderBy((LanBtDevice d) => (d.Address == preferred) ? 0 : 1).ToList();
				if (TryAll(paired, tried) || cancelled || error != null)
				{
					return;
				}
				state = "Searching for nearby Bluetooth devices";
				List<LanBtDevice> nearby = SafeList(platform.Discover);
				TryAll(nearby, tried);
			}
			catch (Exception ex)
			{
				error = ex.Message;
			}
			finally
			{
				if (cancelled && result != null)
				{
					result.Close();
					result = null;
				}
				done = true;
			}
		}

		private static List<LanBtDevice> SafeList(Func<List<LanBtDevice>> source)
		{
			try
			{
				return source() ?? new List<LanBtDevice>();
			}
			catch (Exception)
			{
				return new List<LanBtDevice>();
			}
		}

		private bool TryAll(List<LanBtDevice> devices, HashSet<string> tried)
		{
			foreach (LanBtDevice device in devices)
			{
				if (cancelled || error != null)
				{
					return false;
				}
				if (string.IsNullOrEmpty(device.Address) || !tried.Add(device.Address))
				{
					continue;
				}
				state = "Trying " + (string.IsNullOrEmpty(device.Name) ? device.Address : device.Name);
				ILanBtStream stream;
				try
				{
					stream = platform.Connect(device.Address);
				}
				catch (Exception)
				{
					continue;
				}
				if (stream == null)
				{
					continue;
				}
				if (cancelled)
				{
					stream.Close();
					return false;
				}
				string failure;
				LanBtJoin join = LanBtJoin.Create(stream, device.Address, localName, out failure);
				if (join != null)
				{
					result = join;
					return true;
				}
				if (failure != null)
				{
					error = failure;
					return false;
				}
			}
			return false;
		}
	}
}
#endif
