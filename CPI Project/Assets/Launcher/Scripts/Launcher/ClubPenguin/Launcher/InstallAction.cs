using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using ClubPenguin.Analytics;
using DevonLocalization.Core;
using Disney.Kelowna.Common;
using Disney.LaunchPadFramework;
using Disney.MobileNetwork;
using UnityEngine;

namespace ClubPenguin.Launcher
{
	public class InstallAction : LauncherAction
	{
		[LocalizationToken]
		public string ErrorPromptTitleToken;

		[LocalizationToken]
		public string ErrorPromptBodyToken;

		private string setupLogPath = null;

		private bool canFinish = true;

		private LauncherStatus launcherStatus = LauncherStatus.Unchanged;

		[DllImport("shell32.dll", EntryPoint = "SHChangeNotify")]
		private static extern bool __SHChangeNotify(long wEventId, uint uFlags, IntPtr dwItem1, IntPtr dwItem2);

		// Unity's IL2CPP Process.Start icall fails with Win32Exception
		// 0x80004005 ("Success", native error lost) when launching the client
		// installer, via both ShellExecuteEx and CreateProcess, and never
		// triggers a UAC prompt. Call ShellExecuteEx directly instead.
		private const uint SEE_MASK_NOCLOSEPROCESS = 0x00000040;

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		private struct SHELLEXECUTEINFO
		{
			public int cbSize;
			public uint fMask;
			public IntPtr hwnd;
			// String fields marshal as LPWStr via CharSet.Unicode on the struct.
			public string lpVerb;
			public string lpFile;
			public string lpParameters;
			public string lpDirectory;
			public int nShow;
			public IntPtr hinstApp;
			public IntPtr lpIDList;
			public string lpClass;
			public IntPtr hProcess;
			public uint dwHotKey;
			public IntPtr hIconOrMonitor;
			public IntPtr lpData;
			// NOTE: do not add a dwProcessId field here. The struct must marshal
			// to the classic 112-byte SHELLEXECUTEINFO; a 120-byte struct makes
			// ShellExecuteEx fail with ERROR_ACCESS_DENIED on current Windows.
		}

		[DllImport("shell32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		private static extern bool ShellExecuteEx(ref SHELLEXECUTEINFO lpExecInfo);

		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern uint GetProcessId(IntPtr hProcess);

		/// <summary>
		/// Launches a process via ShellExecuteEx with the "runas" verb, returning
		/// a Process handle for the launched process if one can be obtained.
		/// The served client installer was built per-user (asInvoker manifest),
		/// so it must be launched elevated explicitly for Inno to be able to
		/// write to the /DIR target under Program Files. A UAC consent prompt
		/// is expected. (Earlier ACCESS_DENIED failures with "runas" were caused
		/// by a 120-byte SHELLEXECUTEINFO, not by the verb.)
		/// </summary>
		public static Process LaunchInstallerElevated(string fileName, string arguments, string workingDirectory, bool elevate = true)
		{
			SHELLEXECUTEINFO execInfo = new SHELLEXECUTEINFO();
			execInfo.cbSize = Marshal.SizeOf(typeof(SHELLEXECUTEINFO));
			execInfo.fMask = SEE_MASK_NOCLOSEPROCESS;
			execInfo.lpVerb = elevate ? "runas" : null;
			execInfo.lpFile = Path.GetFullPath(fileName);
			execInfo.lpParameters = arguments;
			execInfo.lpDirectory = workingDirectory;
			// Installers launch hidden (they are /VERYSILENT anyway); the game
			// must launch visible or it runs in the background with no window.
			execInfo.nShow = elevate ? 0 : 5; // SW_HIDE : SW_SHOW

			if (!ShellExecuteEx(ref execInfo))
			{
				int error = Marshal.GetLastWin32Error();
				throw new Win32Exception(error, "ShellExecuteEx failed for '" + execInfo.lpFile + "' (native error " + error + ")");
			}

			int processId = 0;
			if (execInfo.hProcess != IntPtr.Zero)
			{
				processId = (int)GetProcessId(execInfo.hProcess);
				CloseHandle(execInfo.hProcess);
			}
			if (processId != 0)
			{
				try
				{
					return Process.GetProcessById(processId);
				}
				catch (Exception)
				{
					return null;
				}
			}

			// No process handle was returned (can happen depending on integrity
			// level). Find the just-launched setup process by name instead.
			string processName = Path.GetFileNameWithoutExtension(fileName);
			for (int attempt = 0; attempt < 20; attempt++)
			{
				try
				{
					Process[] candidates = Process.GetProcessesByName(processName);
					if (candidates.Length > 0)
					{
						Process found = candidates[0];
						for (int i = 1; i < candidates.Length; i++)
						{
							candidates[i].Dispose();
						}
						return found;
					}
				}
				catch (Exception)
				{
					return null;
				}
				System.Threading.Thread.Sleep(50);
			}
			return null;
		}

		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern bool CloseHandle(IntPtr hObject);

		private static bool IsSetupLogFinished(string logPath)
		{
			try
			{
				using (FileStream stream = new FileStream(logPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
				{
					long start = Math.Max(0L, stream.Length - 8192L);
					stream.Seek(start, SeekOrigin.Begin);
					byte[] buffer = new byte[stream.Length - start];
					int read = stream.Read(buffer, 0, buffer.Length);
					string tail = System.Text.Encoding.ASCII.GetString(buffer, 0, read);
					return tail.Contains("Installation process succeeded")
						|| tail.Contains("Installation process failed")
						|| tail.Contains("Log closed");
				}
			}
			catch (Exception)
			{
				return false;
			}
		}

		public override IEnumerator Run()
		{
			Service.Get<ICPSwrveService>().StartTimer("start_installing", "start_installing");
			Process process = null;
			try
			{
				process = startWindowsClientInstallProcess();
			}
			catch (Exception ex)
			{
				Log.LogException(this, ex);
			}
			while (process != null)
			{
				bool exited;
				try
				{
					exited = process.HasExited;
				}
				catch (Exception)
				{
					// The child may be elevated, in which case querying it can
					// fail with access denied. Treat that as exited.
					exited = true;
				}
				if (exited)
				{
					break;
				}
				yield return null;
			}
			// The elevated Inno Setup copy outlives the stub process we waited
			// on (it restarts itself elevated and the stub exits immediately).
			// Wait for Inno's log completion marker so the launcher does not
			// report "installed" (and offer Play) while files are still copying.
			if (!string.IsNullOrEmpty(setupLogPath))
			{
				int frame = 0;
				bool finished = IsSetupLogFinished(setupLogPath);
				while (!finished && frame < 18000)
				{
					if (frame % 30 == 0)
					{
						finished = IsSetupLogFinished(setupLogPath);
					}
					// Launch simply failed (e.g. UAC declined): no log is ever
					// created. Give it a grace period to appear, then stop waiting.
					if (process == null && frame > 600 && !File.Exists(setupLogPath))
					{
						break;
					}
					frame++;
					yield return null;
				}
			}
			if (process != null)
			{
				if (process.StartInfo.RedirectStandardOutput)
				{
					string value = process.StandardOutput.ReadToEnd();
					if (string.IsNullOrEmpty(value))
					{
					}
				}
				if (process.StartInfo.RedirectStandardError)
				{
					string text = process.StandardError.ReadToEnd();
					if (!string.IsNullOrEmpty(text))
					{
						Log.LogErrorFormatted(this, "Error installing client: {0}", text);
					}
				}
				yield return new WaitForSeconds(1f);
				__SHChangeNotify(134217728L, 0u, IntPtr.Zero, IntPtr.Zero);
				if (File.Exists(setupLogPath))
				{
				}
				if (canFinish)
				{
					launcherStatus = LauncherStatus.ClientInstalled;
				}
				process.Dispose();
			}
			while (!canFinish)
			{
				yield return null;
			}
			Service.Get<ICPSwrveService>().EndTimer("start_installing");
		}

		public override float GetProgress()
		{
			return 1f;
		}

		public override LauncherStatus GetLauncherStatus()
		{
			return launcherStatus;
		}

		private Process startWindowsClientInstallProcess()
		{
			string clientDownloadLocation = LauncherPaths.GetClientDownloadLocation();
			string expectedHash = Service.Get<LoadingHandler>().ClientManifestEntry.ContentHash;
			if (string.IsNullOrEmpty(expectedHash) || !File.Exists(clientDownloadLocation) || !string.Equals(ContentHash.CalculateHashForFile(false, clientDownloadLocation), expectedHash, StringComparison.Ordinal))
			{
				showError("Client installer '" + clientDownloadLocation + "' failed its hash check, not running it.");
				return null;
			}
			setupLogPath = Path.Combine(Application.temporaryCachePath, "setup.log");
			// Remove any stale log from a previous install: IsSetupLogFinished
			// polls for the completion marker, and the old log's marker would
			// make it pass instantly (the elevated copy may not have opened
			// the new log yet when the stub process exits).
			try
			{
				if (File.Exists(setupLogPath))
				{
					File.Delete(setupLogPath);
				}
			}
			catch (Exception)
			{
			}
			// Inno Setup silent-install switches. (The old InstallShield-style
			// /s /f1... /f2... /v/qn arguments are ignored by Inno, so the wizard
			// was shown. Inno has no response-file concept; the .iss response
			// file download above is therefore unused for the Windows installer.)
			// The served setup was compiled per-user (PrivilegesRequired=lowest),
			// so {autopf} would resolve to %LOCALAPPDATA%\Programs. Force the
			// install into Program Files with /DIR instead of recompiling the
			// setup; LaunchInstallerElevated runs it elevated so the target
			// directory is writable. Registration stays per-user (HKCU).
			string installDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Club Penguin Island\\Client");
			string arguments = string.Format("/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /DIR=\"{0}\" /LOG=\"{1}\"", installDir, setupLogPath);
			Process process = null;
			try
			{
				UnityEngine.Debug.LogWarning("InstallAction: launching client installer '" + clientDownloadLocation + "' with arguments: " + arguments);
				process = LaunchInstallerElevated(clientDownloadLocation, arguments, Path.GetDirectoryName(clientDownloadLocation));
			}
			catch (Win32Exception ex)
			{
				showExceptionError(ex);
				if (process != null)
				{
					process.Dispose();
					process = null;
				}
			}
			return process;
		}

		private Process startMacClientInstallProcess()
		{
			string clientDownloadLocation = LauncherPaths.GetClientDownloadLocation();
			string arguments = "\"" + LauncherPaths.GetClientUpdaterScript() + "\"";
			ProcessStartInfo processStartInfo = new ProcessStartInfo();
			processStartInfo.FileName = "bash";
			processStartInfo.Arguments = arguments;
			processStartInfo.UseShellExecute = false;
			processStartInfo.CreateNoWindow = true;
			processStartInfo.WindowStyle = ProcessWindowStyle.Hidden;
			processStartInfo.RedirectStandardInput = false;
			processStartInfo.RedirectStandardOutput = false;
			processStartInfo.RedirectStandardError = false;
			LauncherPaths.SetBashEnvironmentVariables(processStartInfo.EnvironmentVariables);
			processStartInfo.EnvironmentVariables["CPI_CREATE_SYM_LINKS"] = "false";
			Process process = new Process();
			process.StartInfo = processStartInfo;
			process.EnableRaisingEvents = true;
			try
			{
				process.Start();
			}
			catch (Win32Exception ex)
			{
				process.Close();
				showExceptionError(ex);
				return null;
			}
			return process;
		}

		private void showExceptionError(Exception ex)
		{
			Log.LogException(this, ex);
			showError(null);
		}

		private void showError(string error)
		{
			if (!string.IsNullOrEmpty(error))
			{
				Log.LogErrorFormatted(this, "Error installing client: {0}", error);
			}
			canRunNextStep = false;
			canFinish = false;
			Service.Get<ICPSwrveService>().Action("error_prompt", "error_installing_client");
			Service.Get<LauncherPromptManager>().ShowError(ErrorPromptTitleToken, ErrorPromptBodyToken, ButtonFlags.Cancel | ButtonFlags.Retry, onPromptButtonClicked);
		}

		private void onPromptButtonClicked(ButtonFlags clickedButtonFlag)
		{
			canFinish = true;
			if (clickedButtonFlag == ButtonFlags.Retry)
			{
				LoadingHandler loadingHandler = Service.Get<LoadingHandler>();
				if (loadingHandler.CurrentStepAttemptNumber >= 3)
				{
					loadingHandler.RetryAllLauncherActions();
				}
				else
				{
					loadingHandler.RetryCurrentLauncherAction();
				}
			}
		}
	}
}
