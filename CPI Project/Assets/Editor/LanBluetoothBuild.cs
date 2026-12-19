using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

#if UNITY_ANDROID
public class LanBluetoothAndroidManifest : UnityEditor.Android.IPostGenerateGradleAndroidProject
{
	private static readonly string[][] Permissions = new string[][]
	{
		new string[2] { "android.permission.BLUETOOTH", "<uses-permission android:name=\"android.permission.BLUETOOTH\" android:maxSdkVersion=\"30\" />" },
		new string[2] { "android.permission.BLUETOOTH_ADMIN", "<uses-permission android:name=\"android.permission.BLUETOOTH_ADMIN\" android:maxSdkVersion=\"30\" />" },
		new string[2] { "android.permission.BLUETOOTH_CONNECT", "<uses-permission android:name=\"android.permission.BLUETOOTH_CONNECT\" />" },
		new string[2] { "android.permission.BLUETOOTH_SCAN", "<uses-permission android:name=\"android.permission.BLUETOOTH_SCAN\" android:usesPermissionFlags=\"neverForLocation\" />" },
		new string[2] { "android.permission.BLUETOOTH_ADVERTISE", "<uses-permission android:name=\"android.permission.BLUETOOTH_ADVERTISE\" />" },
		new string[2] { "android.permission.ACCESS_FINE_LOCATION", "<uses-permission android:name=\"android.permission.ACCESS_FINE_LOCATION\" android:maxSdkVersion=\"30\" />" },
		new string[2] { "android.hardware.bluetooth", "<uses-feature android:name=\"android.hardware.bluetooth\" android:required=\"false\" />" }
	};

	public int callbackOrder
	{
		get
		{
			return 1;
		}
	}

	public void OnPostGenerateGradleAndroidProject(string path)
	{
		string manifest = Path.Combine(path, "src", "main", "AndroidManifest.xml");
		if (!File.Exists(manifest))
		{
			return;
		}
		string text = File.ReadAllText(manifest);
		string original = text;
		foreach (string[] entry in Permissions)
		{
			if (text.Contains("\"" + entry[0] + "\""))
			{
				continue;
			}
			int at = text.IndexOf("<application");
			if (at < 0)
			{
				at = text.LastIndexOf("</manifest>");
			}
			if (at < 0)
			{
				return;
			}
			text = text.Insert(at, entry[1] + "\n  ");
		}
		if (text != original)
		{
			File.WriteAllText(manifest, text);
		}
	}
}
#endif

public class LanBluetoothMacPlist : IPostprocessBuildWithReport
{
	private const string Key = "NSBluetoothAlwaysUsageDescription";

	private const string Entry = "\t<key>NSBluetoothAlwaysUsageDescription</key>\n\t<string>Bluetooth is used to play LAN games with nearby devices.</string>\n";

	public int callbackOrder
	{
		get
		{
			return 1;
		}
	}

	public void OnPostprocessBuild(BuildReport report)
	{
		if (report.summary.platform != BuildTarget.StandaloneOSX)
		{
			return;
		}
		string output = report.summary.outputPath;
		string plist = Path.Combine(output, "Contents", "Info.plist");
		if (!File.Exists(plist) && Directory.Exists(output))
		{
			string[] found = Directory.GetFiles(output, "Info.plist", SearchOption.AllDirectories);
			plist = (found.Length > 0) ? found[0] : null;
		}
		if (plist == null || !File.Exists(plist))
		{
			return;
		}
		string text = File.ReadAllText(plist);
		if (text.Contains(Key))
		{
			return;
		}
		int end = text.LastIndexOf("</dict>");
		if (end < 0)
		{
			return;
		}
		File.WriteAllText(plist, text.Insert(end, Entry));
	}
}
