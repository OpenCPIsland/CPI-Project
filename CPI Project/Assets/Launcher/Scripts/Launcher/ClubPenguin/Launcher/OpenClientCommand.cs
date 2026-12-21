using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text;
using ClubPenguin.Analytics;
using DevonLocalization.Core;
using Disney.Kelowna.Common;
using Disney.LaunchPadFramework;
using Disney.MobileNetwork;

namespace ClubPenguin.Launcher
{
	public class OpenClientCommand
	{
		private Process process;

		public bool IsClientRunning
		{
			get
			{
				return process != null && !process.HasExited;
			}
		}

		public void Execute()
		{
			string clientCurrentlyInstalledLocation = LauncherPaths.GetClientCurrentlyInstalledLocation();
			string text = null;
			SettingsDataService settingsDataService = Service.Get<SettingsDataService>();
			if (settingsDataService.HasChanges)
			{
				LaunchData launchData = new LaunchData();
				launchData.MusicVolume = settingsDataService.MusicVolume;
				launchData.SFXVolume = settingsDataService.SFXVolume;
				// Resolution is not the launcher's business: leave the game's
				// own settings/display defaults in charge (0 = unset).
				launchData.ScreenWidth = 0;
				launchData.ScreenHeight = 0;
				launchData.Language = ((settingsDataService.Language == Language.none) ? null : settingsDataService.Language.ToString());
				text = LaunchDataHelper.GetLaunchDataWritePath();
				JsonPersistenceUtility.WriteJsonData(text, launchData);
			}
			process = new Process();
			process.EnableRaisingEvents = true;
			StringBuilder stringBuilder = new StringBuilder();
			// No screen-fullscreen/screen-width/screen-height arguments: the
			// launcher must not override the game's resolution/display mode.
			if (!string.IsNullOrEmpty(text))
			{
				CommandLineArgsUtils.AppendArg(stringBuilder, "launchDataPath", text);
			}
			try
			{
				// Launch via InstallAction's direct ShellExecuteEx helper instead
				// of Process.Start: Unity's IL2CPP Process icall fails the same
				// way it did for the installer. The game itself must not elevate.
				string exePath = Path.Combine(clientCurrentlyInstalledLocation, "CP Island.exe").Replace('/', '\\');
				process = InstallAction.LaunchInstallerElevated(exePath, stringBuilder.ToString(), clientCurrentlyInstalledLocation.Replace('/', '\\'), false);
				if (process == null)
				{
					// ShellExecuteEx succeeded (no exception) but no process
					// handle could be obtained; the client may still have launched.
					UnityEngine.Debug.LogWarning("OpenClientCommand: launched '" + exePath + "' but no process handle was returned by ShellExecuteEx.");
				}
				Service.Get<ICPSwrveService>().Action("launch_cpi");
			}
			catch (Win32Exception ex)
			{
				Log.LogError(this, "Error starting client. Please see the exception below.");
				Log.LogException(this, ex);
			}
		}

		private void setupMacProcess(string installLocation, StringBuilder args)
		{
			string value = string.Format("'{0}' '{1}' ", LauncherPaths.GetRunAppInFrontScript(), installLocation);
			args.Insert(0, value);
			process.StartInfo.FileName = "bash";
			process.StartInfo.Arguments = args.ToString();
		}
	}
}
