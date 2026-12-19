#if !UNITY_WEBGL && (UNITY_EDITOR_OSX || (UNITY_STANDALONE_OSX && !UNITY_EDITOR))
using AOT;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace ClubPenguin.Net.Lan
{
	public sealed class LanBluetoothMac : ILanBtPlatform
	{
		private const string Objc = "/usr/lib/libobjc.A.dylib";

		private const string LibSystem = "/usr/lib/libSystem.dylib";

		private const string Framework = "/System/Library/Frameworks/IOBluetooth.framework/IOBluetooth";

		private const string DelegateClassName = "CPILanBluetoothDelegate";

		private const int MainTimeoutMs = 10000;

		private const int OpenTimeoutMs = 20000;

		private const int SdpTimeoutMs = 10000;

		private const int DiscoverSeconds = 10;

		[DllImport(LibSystem)]
		private static extern IntPtr dlopen(string path, int mode);

		[DllImport(Objc)]
		private static extern IntPtr objc_getClass(string name);

		[DllImport(Objc)]
		private static extern IntPtr sel_registerName(string name);

		[DllImport(Objc)]
		private static extern IntPtr objc_allocateClassPair(IntPtr superclass, string name, IntPtr extraBytes);

		[DllImport(Objc)]
		private static extern void objc_registerClassPair(IntPtr cls);

		[DllImport(Objc)]
		private static extern IntPtr class_replaceMethod(IntPtr cls, IntPtr sel, IntPtr imp, string types);

		[DllImport(Objc)]
		private static extern IntPtr objc_autoreleasePoolPush();

		[DllImport(Objc)]
		private static extern void objc_autoreleasePoolPop(IntPtr pool);

		[DllImport(Objc, EntryPoint = "objc_msgSend")]
		private static extern IntPtr Msg(IntPtr receiver, IntPtr selector);

		[DllImport(Objc, EntryPoint = "objc_msgSend")]
		private static extern IntPtr Msg(IntPtr receiver, IntPtr selector, IntPtr a);

		[DllImport(Objc, EntryPoint = "objc_msgSend")]
		private static extern IntPtr Msg(IntPtr receiver, IntPtr selector, IntPtr a, IntPtr b);

		[DllImport(Objc, EntryPoint = "objc_msgSend")]
		private static extern IntPtr MsgIndex(IntPtr receiver, IntPtr selector, ulong index);

		[DllImport(Objc, EntryPoint = "objc_msgSend")]
		private static extern IntPtr MsgInt(IntPtr receiver, IntPtr selector, int value);

		[DllImport(Objc, EntryPoint = "objc_msgSend")]
		private static extern IntPtr MsgString(IntPtr receiver, IntPtr selector, [In] byte[] utf8);

		[DllImport(Objc, EntryPoint = "objc_msgSend")]
		private static extern IntPtr MsgData(IntPtr receiver, IntPtr selector, [In] byte[] bytes, ulong length);

		[DllImport(Objc, EntryPoint = "objc_msgSend")]
		private static extern IntPtr MsgUuid(IntPtr receiver, IntPtr selector, [In] byte[] bytes, uint length);

		[DllImport(Objc, EntryPoint = "objc_msgSend")]
		private static extern ulong MsgCount(IntPtr receiver, IntPtr selector);

		[DllImport(Objc, EntryPoint = "objc_msgSend")]
		private static extern int MsgStatus(IntPtr receiver, IntPtr selector);

		[DllImport(Objc, EntryPoint = "objc_msgSend")]
		private static extern int MsgStatus(IntPtr receiver, IntPtr selector, IntPtr a);

		[DllImport(Objc, EntryPoint = "objc_msgSend")]
		private static extern ushort MsgShort(IntPtr receiver, IntPtr selector);

		[DllImport(Objc, EntryPoint = "objc_msgSend")]
		private static extern int MsgChannelId(IntPtr receiver, IntPtr selector, out byte channel);

		[DllImport(Objc, EntryPoint = "objc_msgSend")]
		private static extern int MsgOpen(IntPtr receiver, IntPtr selector, out IntPtr channel, byte channelId, IntPtr target);

		[DllImport(Objc, EntryPoint = "objc_msgSend")]
		private static extern int MsgWrite(IntPtr receiver, IntPtr selector, [In] byte[] data, ushort length);

		[DllImport(Objc, EntryPoint = "objc_msgSend")]
		private static extern IntPtr MsgRegister(IntPtr receiver, IntPtr selector, IntPtr observer, IntPtr callback, byte channelId, int direction);

		[DllImport(Objc, EntryPoint = "objc_msgSend")]
		private static extern void MsgByte(IntPtr receiver, IntPtr selector, byte value);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate void DataCallback(IntPtr self, IntPtr cmd, IntPtr channel, IntPtr data, UIntPtr length);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate void ChannelCallback(IntPtr self, IntPtr cmd, IntPtr channel);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate void OpenCallback(IntPtr self, IntPtr cmd, IntPtr channel, int status);

		[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
		private delegate void NoteCallback(IntPtr self, IntPtr cmd, IntPtr notification, IntPtr channel);

		private static readonly DataCallback dataCallback = OnData;

		private static readonly ChannelCallback closedCallback = OnClosed;

		private static readonly OpenCallback openCallback = OnOpenComplete;

		private static readonly NoteCallback noteCallback = OnNewChannel;

		private static readonly Dictionary<IntPtr, MacStream> streams = new Dictionary<IntPtr, MacStream>();

		private static readonly object gate = new object();

		private static MacListener activeListener;

		private static IntPtr delegateObject;

		private static bool loaded;

		private static bool available;

		private static IntPtr Sel(string name)
		{
			return sel_registerName(name);
		}

		private static IntPtr Cls(string name)
		{
			return objc_getClass(name);
		}

		private static IntPtr NSString(string text)
		{
			byte[] utf8 = Encoding.UTF8.GetBytes((text ?? "") + "\0");
			return MsgString(Cls("NSString"), Sel("stringWithUTF8String:"), utf8);
		}

		private static string FromNSString(IntPtr str)
		{
			if (str == IntPtr.Zero)
			{
				return "";
			}
			IntPtr p = Msg(str, Sel("UTF8String"));
			if (p == IntPtr.Zero)
			{
				return "";
			}
			List<byte> bytes = new List<byte>();
			for (int i = 0; ; i++)
			{
				byte b = Marshal.ReadByte(p, i);
				if (b == 0)
				{
					break;
				}
				bytes.Add(b);
			}
			return Encoding.UTF8.GetString(bytes.ToArray());
		}

		private static IntPtr NSData(byte[] bytes)
		{
			return MsgData(Cls("NSData"), Sel("dataWithBytes:length:"), bytes, (ulong)bytes.Length);
		}

		private static IntPtr NSNumber(int value)
		{
			return MsgInt(Cls("NSNumber"), Sel("numberWithInt:"), value);
		}

		private static IntPtr NewArray(params IntPtr[] items)
		{
			IntPtr array = Msg(Cls("NSMutableArray"), Sel("array"));
			foreach (IntPtr item in items)
			{
				Msg(array, Sel("addObject:"), item);
			}
			return array;
		}

		private static void Set(IntPtr dict, string key, IntPtr value)
		{
			Msg(dict, Sel("setObject:forKey:"), value, NSString(key));
		}

		private static T OnMain<T>(Func<T> func)
		{
			return LanBtMainThread.Invoke(delegate
			{
				IntPtr pool = objc_autoreleasePoolPush();
				try
				{
					return func();
				}
				finally
				{
					objc_autoreleasePoolPop(pool);
				}
			}, MainTimeoutMs);
		}

		private static void Load()
		{
			if (loaded)
			{
				return;
			}
			loaded = true;
			try
			{
				dlopen(Framework, 2);
				available = Cls("IOBluetoothDevice") != IntPtr.Zero;
				if (!available)
				{
					return;
				}
				IntPtr cls = Cls(DelegateClassName);
				if (cls == IntPtr.Zero)
				{
					cls = objc_allocateClassPair(Cls("NSObject"), DelegateClassName, IntPtr.Zero);
					objc_registerClassPair(cls);
				}
				class_replaceMethod(cls, Sel("rfcommChannelData:data:length:"), Marshal.GetFunctionPointerForDelegate(dataCallback), "v@:@^vQ");
				class_replaceMethod(cls, Sel("rfcommChannelClosed:"), Marshal.GetFunctionPointerForDelegate(closedCallback), "v@:@");
				class_replaceMethod(cls, Sel("rfcommChannelOpenComplete:status:"), Marshal.GetFunctionPointerForDelegate(openCallback), "v@:@i");
				class_replaceMethod(cls, Sel("cpiNewChannel:channel:"), Marshal.GetFunctionPointerForDelegate(noteCallback), "v@:@@");
				delegateObject = Msg(Msg(cls, Sel("alloc")), Sel("init"));
				LanBtMainThread.AddPump(Pump);
			}
			catch (Exception)
			{
				available = false;
			}
		}

		public string Unsupported
		{
			get
			{
				LanBtMainThread.Ensure();
				Load();
				if (!available)
				{
					return "Bluetooth isn't available on this Mac";
				}
				int power = OnMain(delegate
				{
					IntPtr controller = Msg(Cls("IOBluetoothHostController"), Sel("defaultController"));
					return (controller == IntPtr.Zero) ? -1 : MsgStatus(controller, Sel("powerState"));
				});
				if (power < 0)
				{
					return "No Bluetooth adapter found";
				}
				if (power == 0)
				{
					return "Bluetooth is turned off";
				}
				return null;
			}
		}

		public void Prepare()
		{
			LanBtMainThread.Ensure();
			Load();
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

		private static List<LanBtDevice> Devices(IntPtr array)
		{
			List<LanBtDevice> result = new List<LanBtDevice>();
			if (array == IntPtr.Zero)
			{
				return result;
			}
			ulong count = MsgCount(array, Sel("count"));
			for (ulong i = 0uL; i < count; i++)
			{
				IntPtr device = MsgIndex(array, Sel("objectAtIndex:"), i);
				LanBtDevice entry = default(LanBtDevice);
				entry.Address = LanBluetooth.NormalizeAddress(FromNSString(Msg(device, Sel("addressString"))));
				entry.Name = FromNSString(Msg(device, Sel("nameOrAddress")));
				result.Add(entry);
			}
			return result;
		}

		public List<LanBtDevice> Paired()
		{
			Load();
			return OnMain(() => Devices(Msg(Cls("IOBluetoothDevice"), Sel("pairedDevices"))));
		}

		public List<LanBtDevice> Discover()
		{
			Load();
			IntPtr inquiry = OnMain(delegate
			{
				IntPtr created = Msg(Cls("IOBluetoothDeviceInquiry"), Sel("inquiryWithDelegate:"), IntPtr.Zero);
				if (created == IntPtr.Zero)
				{
					return IntPtr.Zero;
				}
				Msg(created, Sel("retain"));
				MsgByte(created, Sel("setInquiryLength:"), (byte)DiscoverSeconds);
				MsgByte(created, Sel("setUpdateNewDeviceNames:"), 1);
				MsgStatus(created, Sel("start"));
				return created;
			});
			if (inquiry == IntPtr.Zero)
			{
				return new List<LanBtDevice>();
			}
			Thread.Sleep((DiscoverSeconds + 2) * 1000);
			return OnMain(delegate
			{
				List<LanBtDevice> found = Devices(Msg(inquiry, Sel("foundDevices")));
				MsgStatus(inquiry, Sel("stop"));
				Msg(inquiry, Sel("release"));
				return found;
			});
		}

		private static string MacAddress(string address)
		{
			return LanBluetooth.NormalizeAddress(address).Replace(':', '-').ToLowerInvariant();
		}

		private static int FindChannel(IntPtr device)
		{
			IntPtr uuid = MsgUuid(Cls("IOBluetoothSDPUUID"), Sel("uuidWithBytes:length:"), LanBluetooth.UuidBytes(), 16u);
			IntPtr record = Msg(device, Sel("getServiceRecordForUUID:"), uuid);
			if (record == IntPtr.Zero)
			{
				return -1;
			}
			byte channel;
			return (MsgChannelId(record, Sel("getRFCOMMChannelID:"), out channel) == 0) ? channel : -1;
		}

		public ILanBtStream Connect(string address)
		{
			Load();
			IntPtr device = OnMain(delegate
			{
				IntPtr found = Msg(Cls("IOBluetoothDevice"), Sel("deviceWithAddressString:"), NSString(MacAddress(address)));
				if (found != IntPtr.Zero)
				{
					Msg(found, Sel("retain"));
				}
				return found;
			});
			if (device == IntPtr.Zero)
			{
				throw new IOException("Bad Bluetooth address " + address);
			}
			try
			{
				int channel = OnMain(() => FindChannel(device));
				if (channel < 0)
				{
					OnMain(() => MsgStatus(device, Sel("performSDPQuery:"), IntPtr.Zero));
					for (int waited = 0; waited < SdpTimeoutMs && channel < 0; waited += 500)
					{
						Thread.Sleep(500);
						channel = OnMain(() => FindChannel(device));
					}
				}
				List<int> channels = new List<int>();
				if (channel > 0)
				{
					channels.Add(channel);
				}
				if (!channels.Contains(LanBluetooth.Channel))
				{
					channels.Add(LanBluetooth.Channel);
				}
				foreach (int id in channels)
				{
					MacStream stream = Open(device, id, address);
					if (stream != null)
					{
						return stream;
					}
				}
				throw new IOException("Bluetooth connect failed");
			}
			finally
			{
				OnMain(() => Msg(device, Sel("release")));
			}
		}

		private static MacStream Open(IntPtr device, int channelId, string address)
		{
			MacStream stream = new MacStream(LanBluetooth.NormalizeAddress(address));
			int status = OnMain(delegate
			{
				IntPtr channel;
				int result = MsgOpen(device, Sel("openRFCOMMChannelAsync:withChannelID:delegate:"), out channel, (byte)channelId, delegateObject);
				if (result == 0 && channel != IntPtr.Zero)
				{
					Msg(channel, Sel("retain"));
					stream.Attach(channel);
				}
				return result;
			});
			if (status != 0 || !stream.WaitOpen(OpenTimeoutMs))
			{
				stream.Close();
				return null;
			}
			return stream;
		}

		public ILanBtListener Listen(string name)
		{
			Load();
			MacListener listener = new MacListener();
			OnMain(delegate
			{
				IntPtr dict = Msg(Cls("NSMutableDictionary"), Sel("dictionary"));
				Set(dict, "0001 - ServiceClassIDList", NewArray(NSData(LanBluetooth.UuidBytes())));
				IntPtr channelValue = Msg(Cls("NSMutableDictionary"), Sel("dictionary"));
				Set(channelValue, "DataElementType", NSNumber(1));
				Set(channelValue, "DataElementSize", NSNumber(1));
				Set(channelValue, "DataElementValue", NSNumber(LanBluetooth.Channel));
				IntPtr l2cap = NewArray(NSData(new byte[2]
				{
					0x01,
					0x00
				}));
				IntPtr rfcomm = NewArray(NSData(new byte[2]
				{
					0x00,
					0x03
				}), channelValue);
				Set(dict, "0004 - ProtocolDescriptorList", NewArray(l2cap, rfcomm));
				Set(dict, "0005 - BrowseGroupList*", NewArray(NSData(new byte[2]
				{
					0x10,
					0x02
				})));
				Set(dict, "0100 - ServiceName*", NSString(name ?? LanBluetooth.ServiceName));
				IntPtr record = Msg(Cls("IOBluetoothSDPServiceRecord"), Sel("publishedServiceRecordWithDictionary:"), dict);
				if (record == IntPtr.Zero)
				{
					throw new IOException("Couldn't publish the Bluetooth service");
				}
				Msg(record, Sel("retain"));
				byte channel;
				if (MsgChannelId(record, Sel("getRFCOMMChannelID:"), out channel) != 0)
				{
					MsgStatus(record, Sel("removeServiceRecord"));
					Msg(record, Sel("release"));
					throw new IOException("Couldn't get a Bluetooth channel");
				}
				IntPtr note = MsgRegister(Cls("IOBluetoothRFCOMMChannel"), Sel("registerForChannelOpenNotifications:selector:withChannelID:direction:"), delegateObject, Sel("cpiNewChannel:channel:"), channel, 1);
				if (note != IntPtr.Zero)
				{
					Msg(note, Sel("retain"));
				}
				listener.Record = record;
				listener.Notification = note;
				lock (gate)
				{
					if (activeListener != null)
					{
						activeListener.Close();
					}
					activeListener = listener;
				}
				return 0;
			});
			return listener;
		}

		public void MakeDiscoverable()
		{
			UnityEngine.Application.OpenURL("x-apple.systempreferences:com.apple.BluetoothSettings");
		}

		private static void Pump()
		{
			MacStream[] open;
			lock (gate)
			{
				open = new MacStream[streams.Count];
				streams.Values.CopyTo(open, 0);
			}
			foreach (MacStream stream in open)
			{
				stream.Flush();
			}
		}

		private static MacStream Lookup(IntPtr channel)
		{
			lock (gate)
			{
				MacStream stream;
				return streams.TryGetValue(channel, out stream) ? stream : null;
			}
		}

		[MonoPInvokeCallback(typeof(DataCallback))]
		private static void OnData(IntPtr self, IntPtr cmd, IntPtr channel, IntPtr data, UIntPtr length)
		{
			try
			{
				MacStream stream = Lookup(channel);
				int count = (int)(ulong)length;
				if (stream == null || data == IntPtr.Zero || count <= 0)
				{
					return;
				}
				byte[] copy = new byte[count];
				Marshal.Copy(data, copy, 0, count);
				stream.Deliver(copy);
			}
			catch (Exception)
			{
			}
		}

		[MonoPInvokeCallback(typeof(ChannelCallback))]
		private static void OnClosed(IntPtr self, IntPtr cmd, IntPtr channel)
		{
			try
			{
				MacStream stream = Lookup(channel);
				if (stream != null)
				{
					stream.RemoteClosed();
				}
			}
			catch (Exception)
			{
			}
		}

		[MonoPInvokeCallback(typeof(OpenCallback))]
		private static void OnOpenComplete(IntPtr self, IntPtr cmd, IntPtr channel, int status)
		{
			try
			{
				MacStream stream = Lookup(channel);
				if (stream != null)
				{
					stream.Opened(status == 0);
				}
			}
			catch (Exception)
			{
			}
		}

		[MonoPInvokeCallback(typeof(NoteCallback))]
		private static void OnNewChannel(IntPtr self, IntPtr cmd, IntPtr notification, IntPtr channel)
		{
			try
			{
				MacListener listener;
				lock (gate)
				{
					listener = activeListener;
				}
				if (listener == null || channel == IntPtr.Zero)
				{
					return;
				}
				string remote = "";
				IntPtr device = Msg(channel, Sel("getDevice"));
				if (device != IntPtr.Zero)
				{
					remote = FromNSString(Msg(device, Sel("addressString")));
				}
				MacStream stream = new MacStream(LanBluetooth.NormalizeAddress(remote));
				Msg(channel, Sel("retain"));
				stream.Attach(channel);
				MsgStatus(channel, Sel("setDelegate:"), delegateObject);
				stream.Opened(true);
				listener.Offer(stream);
			}
			catch (Exception)
			{
			}
		}

		private sealed class MacStream : ILanBtStream
		{
			private readonly BlockingCollection<byte[]> incoming = new BlockingCollection<byte[]>();

			private readonly ConcurrentQueue<byte[]> outgoing = new ConcurrentQueue<byte[]>();

			private readonly ManualResetEventSlim openEvent = new ManualResetEventSlim(false);

			private readonly string remote;

			private IntPtr channel;

			private byte[] pending;

			private int pendingOffset;

			private volatile bool opened;

			private int closed;

			public string Remote
			{
				get
				{
					return remote;
				}
			}

			public MacStream(string remote)
			{
				this.remote = remote;
			}

			public void Attach(IntPtr channel)
			{
				this.channel = channel;
				lock (gate)
				{
					streams[channel] = this;
				}
			}

			public void Opened(bool success)
			{
				opened = success;
				openEvent.Set();
				if (!success)
				{
					Close();
				}
			}

			public bool WaitOpen(int timeoutMs)
			{
				return openEvent.Wait(timeoutMs) && opened && closed == 0;
			}

			public void Deliver(byte[] data)
			{
				if (closed != 0)
				{
					return;
				}
				try
				{
					incoming.Add(data);
				}
				catch (InvalidOperationException)
				{
				}
			}

			public void RemoteClosed()
			{
				openEvent.Set();
				Close();
			}

			public int Read(byte[] buffer, int offset, int count)
			{
				if (pending == null)
				{
					byte[] next;
					try
					{
						if (!incoming.TryTake(out next, Timeout.Infinite))
						{
							return 0;
						}
					}
					catch (Exception)
					{
						return 0;
					}
					pending = next;
					pendingOffset = 0;
				}
				int n = Math.Min(count, pending.Length - pendingOffset);
				Buffer.BlockCopy(pending, pendingOffset, buffer, offset, n);
				pendingOffset += n;
				if (pendingOffset >= pending.Length)
				{
					pending = null;
				}
				return n;
			}

			public void Write(byte[] buffer, int offset, int count)
			{
				if (closed != 0)
				{
					throw new IOException("Bluetooth connection closed");
				}
				byte[] copy = new byte[count];
				Buffer.BlockCopy(buffer, offset, copy, 0, count);
				outgoing.Enqueue(copy);
			}

			public void Flush()
			{
				if (closed != 0 || !opened || channel == IntPtr.Zero)
				{
					return;
				}
				int mtu = MsgShort(channel, Sel("getMTU"));
				if (mtu <= 0)
				{
					mtu = 127;
				}
				byte[] data;
				while (outgoing.TryDequeue(out data))
				{
					for (int at = 0; at < data.Length; at += mtu)
					{
						int n = Math.Min(mtu, data.Length - at);
						byte[] chunk = data;
						if (at != 0 || n != data.Length)
						{
							chunk = new byte[n];
							Buffer.BlockCopy(data, at, chunk, 0, n);
						}
						if (MsgWrite(channel, Sel("writeSync:length:"), chunk, (ushort)n) != 0)
						{
							Close();
							return;
						}
					}
				}
			}

			public void Close()
			{
				if (Interlocked.Exchange(ref closed, 1) != 0)
				{
					return;
				}
				incoming.CompleteAdding();
				openEvent.Set();
				IntPtr closing = channel;
				if (closing == IntPtr.Zero)
				{
					return;
				}
				LanBtMainThread.Post(delegate
				{
					lock (gate)
					{
						streams.Remove(closing);
					}
					try
					{
						MsgStatus(closing, Sel("setDelegate:"), IntPtr.Zero);
						MsgStatus(closing, Sel("closeChannel"));
						Msg(closing, Sel("release"));
					}
					catch (Exception)
					{
					}
				});
			}
		}

		private sealed class MacListener : ILanBtListener
		{
			private readonly BlockingCollection<MacStream> queue = new BlockingCollection<MacStream>();

			private int closed;

			public IntPtr Record;

			public IntPtr Notification;

			public void Offer(MacStream stream)
			{
				if (closed != 0)
				{
					stream.Close();
					return;
				}
				try
				{
					queue.Add(stream);
				}
				catch (InvalidOperationException)
				{
					stream.Close();
				}
			}

			public ILanBtStream Accept()
			{
				MacStream stream;
				try
				{
					if (queue.TryTake(out stream, Timeout.Infinite))
					{
						return stream;
					}
				}
				catch (Exception)
				{
				}
				throw new IOException("Bluetooth listener closed");
			}

			public void Close()
			{
				if (Interlocked.Exchange(ref closed, 1) != 0)
				{
					return;
				}
				queue.CompleteAdding();
				lock (gate)
				{
					if (activeListener == this)
					{
						activeListener = null;
					}
				}
				IntPtr record = Record;
				IntPtr note = Notification;
				LanBtMainThread.Post(delegate
				{
					try
					{
						if (note != IntPtr.Zero)
						{
							Msg(note, Sel("unregister"));
							Msg(note, Sel("release"));
						}
						if (record != IntPtr.Zero)
						{
							MsgStatus(record, Sel("removeServiceRecord"));
							Msg(record, Sel("release"));
						}
					}
					catch (Exception)
					{
					}
				});
			}
		}
	}
}
#endif
