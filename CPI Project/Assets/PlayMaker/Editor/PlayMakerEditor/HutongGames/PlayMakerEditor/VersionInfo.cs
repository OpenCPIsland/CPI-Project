using System;
using System.ComponentModel;
using System.Reflection;

namespace HutongGames.PlayMakerEditor
{
	public class VersionInfo
	{
		public static string VersionOverride;

		[Localizable(false)]
		public static string AssemblyVersion
		{
			get
			{
				return GetAssemblyInformationalVersion();
			}
		}

		public static string PlayMakerVersionLabel
		{
			get
			{
				string versionLabel = PlayMakerFSM.VersionLabel;
				if (!string.IsNullOrEmpty(versionLabel))
				{
					return versionLabel;
				}
				return "";
			}
		}

		public static string PlayMakerVersionInfo
		{
			get
			{
				string versionNotes = PlayMakerFSM.VersionNotes;
				if (!string.IsNullOrEmpty(versionNotes))
				{
					return versionNotes;
				}
				return "";
			}
		}

		[Localizable(false)]
		public static string GetAssemblyInformationalVersion()
		{
			string text = VersionOverride;
			try
			{
				if (string.IsNullOrEmpty(text))
				{
					text = GetInformationalVersion(Assembly.GetExecutingAssembly());
				}
			}
			catch (Exception)
			{
				UnityEngine.Debug.LogWarning("Couldn't get Playmaker Version Info!");
				text = "unknown";
			}
			return text + ((PlayMakerVersionLabel != "") ? (" - " + PlayMakerVersionLabel) : "");
		}

		public static string GetInformationalVersion(Assembly assembly)
		{
			AssemblyInformationalVersionAttribute customAttribute = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>();
			if (customAttribute == null)
			{
				return assembly.GetName().Version.ToString();
			}
			return customAttribute.InformationalVersion;
		}
	}
}
