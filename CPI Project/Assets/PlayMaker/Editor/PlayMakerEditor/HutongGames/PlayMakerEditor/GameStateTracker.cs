using HutongGames.PlayMaker;
using UnityEditor;

namespace HutongGames.PlayMakerEditor
{
	internal static class GameStateTracker
	{
		public static GameState CurrentState { get; private set; }

		public static GameState PreviousState { get; private set; }

		public static bool StateChanged => CurrentState != PreviousState;

		public static void Init()
		{
			Update();
		}

		public static void Update()
		{
			PreviousState = CurrentState;
			CurrentState = GetCurrentState();
		}

		private static GameState GetCurrentState()
		{
			if (!EditorApplication.isPaused)
			{
				if (!EditorApplication.isPlaying)
				{
					return GameState.Stopped;
				}
				return GameState.Running;
			}
			if (Fsm.IsErrorBreak)
			{
				return GameState.Error;
			}
			if (Fsm.IsBreak)
			{
				return GameState.Break;
			}
			return GameState.Paused;
		}
	}
}
