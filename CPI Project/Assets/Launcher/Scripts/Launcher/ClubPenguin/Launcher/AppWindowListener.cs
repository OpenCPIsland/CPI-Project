using DevonLocalization.Core;
using Disney.Kelowna.Common;
using Disney.LaunchPadFramework;
using Disney.MobileNetwork;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace ClubPenguin.Launcher
{
	[AutoStaticsCleanup]
	public partial class AppWindowListener : MonoBehaviour
	{
		public static bool QuitWithoutPrompt;

		[LocalizationToken]
		public string DefaultTitleToken;

		[LocalizationToken]
		public string DefaultToken;

		[LocalizationToken]
		public string LauncherActionsRunningTitleToken;

		[LocalizationToken]
		public string LauncherActionsRunningToken;

		private bool isShowingPrompt;

		private bool isQuitting = false;

		private void OnEnable()
		{
			Application.wantsToQuit += onApplicationWantsToQuit;
		}

		private void OnDisable()
		{
			Application.wantsToQuit -= onApplicationWantsToQuit;
		}

		private void Start()
		{
			Service.Get<EventDispatcher>().AddListener<AppWindowUtilEvents.WindowCloseClickedEvent>(onWindowCloseClicked);
		}

		private bool onWindowCloseClicked(AppWindowUtilEvents.WindowCloseClickedEvent evt)
		{
			showQuitPrompt();
			return true;
		}

		private bool onApplicationWantsToQuit()
		{
			Debug.LogWarning("AppWindowListener OnApplicationQuit()");
			return QuitWithoutPrompt || (!showQuitPrompt() && isQuitting);
		}

		private bool showQuitPrompt()
		{
			if (!isShowingPrompt)
			{
				isShowingPrompt = true;
				string titleToken;
				string bodyToken;
				if (Service.IsSet<LoadingHandler>() && Service.Get<LoadingHandler>().IsRunningLauncherActions)
				{
					titleToken = LauncherActionsRunningTitleToken;
					bodyToken = LauncherActionsRunningToken;
				}
				else
				{
					titleToken = DefaultTitleToken;
					bodyToken = DefaultToken;
				}
				Service.Get<LauncherPromptManager>().ShowPrompt(titleToken, bodyToken, ButtonFlags.No | ButtonFlags.Yes, onPromptButtonClicked);
				return true;
			}
			return false;
		}

		private void onPromptButtonClicked(ButtonFlags clickedButtonFlag)
		{
			if (clickedButtonFlag == ButtonFlags.Yes)
			{
				isQuitting = true;
				if (Service.IsSet<LoadingHandler>())
				{
					Service.Get<LoadingHandler>().InitiateApplicationQuit();
				}
				else
				{
					QuitHelper.Quit();
				}
			}
			else
			{
				isShowingPrompt = false;
			}
		}
	}
}
