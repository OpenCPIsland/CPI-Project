using Disney.Kelowna.Common;
using UnityEngine;

namespace ClubPenguin.Launcher
{
	public class LauncherStartStateSetter : MonoBehaviour
	{
		private void Awake()
		{
			Application.runInBackground = true;
			// The launcher window itself is 1024x768. This is safe for the game
			// because launcher builds use a different product name (see
			// LauncherBuilder), so these Screenmanager prefs go to the
			// launcher's own registry key instead of the game's.
			Screen.SetResolution(1024, 768, false);
			AppWindowUtil.StartCustomWindowManager();
		}
	}
}
