package com.clubpenguin.lan;

import android.app.Activity;
import android.bluetooth.BluetoothAdapter;
import android.bluetooth.BluetoothDevice;
import android.bluetooth.BluetoothManager;
import android.bluetooth.BluetoothServerSocket;
import android.bluetooth.BluetoothSocket;
import android.content.BroadcastReceiver;
import android.content.Context;
import android.content.Intent;
import android.content.IntentFilter;
import android.os.Build;
import com.unity3d.player.UnityPlayer;
import java.io.IOException;
import java.io.InputStream;
import java.io.OutputStream;
import java.lang.reflect.Method;
import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.Map;
import java.util.UUID;

public final class LanBluetoothPlugin
{
	private static final LinkedHashMap<String, String> found = new LinkedHashMap<String, String>();

	private static BroadcastReceiver receiver;

	private static Context context()
	{
		Activity activity = UnityPlayer.currentActivity;
		return activity != null ? activity.getApplicationContext() : null;
	}

	private static BluetoothAdapter adapter()
	{
		Context c = context();
		if (c == null)
		{
			return null;
		}
		BluetoothManager manager = (BluetoothManager)c.getSystemService(Context.BLUETOOTH_SERVICE);
		return manager != null ? manager.getAdapter() : null;
	}

	private static String nameOf(BluetoothDevice device)
	{
		try
		{
			String name = device.getName();
			return name != null ? name : "";
		}
		catch (SecurityException e)
		{
			return "";
		}
	}

	public static boolean isSupported()
	{
		return adapter() != null;
	}

	public static boolean isEnabled()
	{
		BluetoothAdapter a = adapter();
		try
		{
			return a != null && a.isEnabled();
		}
		catch (SecurityException e)
		{
			return false;
		}
	}

	public static void requestDiscoverable(int seconds)
	{
		Activity activity = UnityPlayer.currentActivity;
		if (activity == null)
		{
			return;
		}
		try
		{
			Intent intent = new Intent(BluetoothAdapter.ACTION_REQUEST_DISCOVERABLE);
			intent.putExtra(BluetoothAdapter.EXTRA_DISCOVERABLE_DURATION, seconds);
			activity.startActivity(intent);
		}
		catch (Exception e)
		{
		}
	}

	public static String[] paired()
	{
		ArrayList<String> result = new ArrayList<String>();
		BluetoothAdapter a = adapter();
		if (a != null)
		{
			try
			{
				for (BluetoothDevice device : a.getBondedDevices())
				{
					result.add(device.getAddress() + "|" + nameOf(device));
				}
			}
			catch (SecurityException e)
			{
			}
		}
		return result.toArray(new String[0]);
	}

	public static synchronized boolean startDiscovery()
	{
		BluetoothAdapter a = adapter();
		Context c = context();
		if (a == null || c == null)
		{
			return false;
		}
		synchronized (found)
		{
			found.clear();
		}
		if (receiver == null)
		{
			receiver = new BroadcastReceiver()
			{
				@Override
				public void onReceive(Context context, Intent intent)
				{
					if (!BluetoothDevice.ACTION_FOUND.equals(intent.getAction()))
					{
						return;
					}
					BluetoothDevice device = intent.getParcelableExtra(BluetoothDevice.EXTRA_DEVICE);
					if (device == null)
					{
						return;
					}
					synchronized (found)
					{
						found.put(device.getAddress(), nameOf(device));
					}
				}
			};
			IntentFilter filter = new IntentFilter(BluetoothDevice.ACTION_FOUND);
			try
			{
				if (Build.VERSION.SDK_INT >= 33)
				{
					c.registerReceiver(receiver, filter, 2);
				}
				else
				{
					c.registerReceiver(receiver, filter);
				}
			}
			catch (Exception e)
			{
				receiver = null;
				return false;
			}
		}
		try
		{
			if (a.isDiscovering())
			{
				a.cancelDiscovery();
			}
			return a.startDiscovery();
		}
		catch (SecurityException e)
		{
			return false;
		}
	}

	public static synchronized String[] stopDiscovery()
	{
		BluetoothAdapter a = adapter();
		Context c = context();
		try
		{
			if (a != null)
			{
				a.cancelDiscovery();
			}
		}
		catch (SecurityException e)
		{
		}
		if (receiver != null && c != null)
		{
			try
			{
				c.unregisterReceiver(receiver);
			}
			catch (Exception e)
			{
			}
		}
		receiver = null;
		ArrayList<String> result = new ArrayList<String>();
		synchronized (found)
		{
			for (Map.Entry<String, String> entry : found.entrySet())
			{
				result.add(entry.getKey() + "|" + entry.getValue());
			}
		}
		return result.toArray(new String[0]);
	}

	public static BluetoothServerSocket listen(String name, String uuid) throws IOException
	{
		BluetoothAdapter a = adapter();
		if (a == null)
		{
			throw new IOException("No Bluetooth adapter");
		}
		try
		{
			return a.listenUsingInsecureRfcommWithServiceRecord(name, UUID.fromString(uuid));
		}
		catch (SecurityException e)
		{
			throw new IOException("Bluetooth permission denied");
		}
	}

	public static BluetoothSocket accept(BluetoothServerSocket server) throws IOException
	{
		return server.accept();
	}

	public static BluetoothSocket connect(String address, String uuid, int channel) throws IOException
	{
		BluetoothAdapter a = adapter();
		if (a == null)
		{
			throw new IOException("No Bluetooth adapter");
		}
		BluetoothDevice device;
		try
		{
			device = a.getRemoteDevice(address.toUpperCase());
		}
		catch (IllegalArgumentException e)
		{
			throw new IOException("Bad Bluetooth address " + address);
		}
		try
		{
			a.cancelDiscovery();
		}
		catch (SecurityException e)
		{
		}
		UUID service = UUID.fromString(uuid);
		IOException last = null;
		for (int attempt = 0; attempt < 3; attempt++)
		{
			BluetoothSocket socket = null;
			try
			{
				if (attempt == 0)
				{
					socket = device.createInsecureRfcommSocketToServiceRecord(service);
				}
				else if (attempt == 1)
				{
					Method method = device.getClass().getMethod("createInsecureRfcommSocket", int.class);
					socket = (BluetoothSocket)method.invoke(device, channel);
				}
				else
				{
					socket = device.createRfcommSocketToServiceRecord(service);
				}
				socket.connect();
				return socket;
			}
			catch (SecurityException e)
			{
				closeSocket(socket);
				throw new IOException("Bluetooth permission denied");
			}
			catch (IOException e)
			{
				closeSocket(socket);
				last = e;
			}
			catch (Exception e)
			{
				closeSocket(socket);
				last = new IOException(e.toString());
			}
		}
		throw last != null ? last : new IOException("Bluetooth connect failed");
	}

	public static byte[] read(BluetoothSocket socket, int max) throws IOException
	{
		InputStream in = socket.getInputStream();
		byte[] buffer = new byte[max];
		int n = in.read(buffer);
		if (n <= 0)
		{
			return new byte[0];
		}
		if (n == max)
		{
			return buffer;
		}
		byte[] result = new byte[n];
		System.arraycopy(buffer, 0, result, 0, n);
		return result;
	}

	public static void write(BluetoothSocket socket, byte[] data) throws IOException
	{
		OutputStream out = socket.getOutputStream();
		out.write(data);
		out.flush();
	}

	public static String remoteAddress(BluetoothSocket socket)
	{
		try
		{
			return socket.getRemoteDevice().getAddress();
		}
		catch (Exception e)
		{
			return "";
		}
	}

	public static void closeSocket(BluetoothSocket socket)
	{
		if (socket == null)
		{
			return;
		}
		try
		{
			socket.close();
		}
		catch (IOException e)
		{
		}
	}

	public static void closeServer(BluetoothServerSocket server)
	{
		if (server == null)
		{
			return;
		}
		try
		{
			server.close();
		}
		catch (IOException e)
		{
		}
	}
}
