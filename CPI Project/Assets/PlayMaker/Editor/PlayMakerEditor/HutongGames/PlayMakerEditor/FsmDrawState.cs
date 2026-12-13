using HutongGames.PlayMaker;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	internal static class FsmDrawState
	{
		public static DrawState GetDrawState(Fsm fsm)
		{
			if (fsm == null || !fsm.Active || fsm.Finished)
			{
				return DrawState.Normal;
			}
			return GetDrawState(fsm, selected: false, fsm.Active, Fsm.BreakAtFsm == fsm, invalid: false);
		}

		public static DrawState GetDrawState(Fsm fsm, FsmState state, FsmStateAction action)
		{
			if (!Application.isPlaying)
			{
				return DrawState.Normal;
			}
			if (fsm == null)
			{
				return DrawState.Normal;
			}
			if (!state.Active || !action.Active)
			{
				return DrawState.Normal;
			}
			if (DebugFlow.ActiveAndScrubbing)
			{
				return DrawState.Normal;
			}
			if (GameStateTracker.CurrentState == GameState.Break)
			{
				return DrawState.Normal;
			}
			if (GameStateTracker.CurrentState == GameState.Paused)
			{
				return DrawState.Paused;
			}
			if (GameStateTracker.CurrentState == GameState.Running)
			{
				return DrawState.Active;
			}
			if (GameStateTracker.CurrentState == GameState.Error)
			{
				return DrawState.Error;
			}
			return DrawState.Normal;
		}

		public static DrawState GetFsmStateDrawState(Fsm fsm, FsmState state, bool selected)
		{
			bool active = fsm.ActiveState == state && fsm.Active;
			bool isBreakpoint = Fsm.BreakAtState == state;
			return GetDrawState(fsm, selected, active, isBreakpoint, invalid: false);
		}

		public static DrawState GetFsmTransitionDrawState(Fsm fsm, FsmTransition transition, bool selected)
		{
			bool active = false;
			if (fsm.SwitchedState || Fsm.BreakAtFsm == fsm)
			{
				active = fsm.LastTransition == transition && fsm.Active;
			}
			return GetDrawState(fsm, selected, active, isBreakpoint: false, invalid: false);
		}

		private static DrawState GetDrawState(Fsm fsm, bool selected, bool active, bool isBreakpoint, bool invalid)
		{
			if (invalid)
			{
				return DrawState.Error;
			}
			switch (GameStateTracker.CurrentState)
			{
			case GameState.Running:
				if (active)
				{
					return DrawState.Active;
				}
				break;
			case GameState.Break:
				if (Fsm.BreakAtFsm == fsm && isBreakpoint)
				{
					return DrawState.Breakpoint;
				}
				if (active)
				{
					return DrawState.Paused;
				}
				break;
			case GameState.Paused:
				if (active)
				{
					return DrawState.Paused;
				}
				break;
			case GameState.Error:
				if (Fsm.BreakAtFsm == fsm && isBreakpoint)
				{
					return DrawState.Error;
				}
				if (active)
				{
					return DrawState.Paused;
				}
				break;
			}
			if (!selected)
			{
				return DrawState.Normal;
			}
			return DrawState.Selected;
		}
	}
}
