using System.ComponentModel;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	[Localizable(false)]
	public class FsmDebugger
	{
		public enum FsmStepMode
		{
			StepFrame,
			StepToStateChange,
			StepToAnyStateChange
		}

		private static FsmDebugger instance;

		public static FsmDebugger Instance => instance ?? (instance = new FsmDebugger());

		public FsmStepMode StepMode { get; set; }

		public FsmDebugger()
		{
			Application.logMessageReceived -= HandleLog;
			Application.logMessageReceived += HandleLog;
		}

		~FsmDebugger()
		{
			Application.logMessageReceived -= HandleLog;
			instance = null;
		}

		public void HandleLog(string logEntry, string stackTrace, LogType type)
		{
			if (type == LogType.Error && FsmExecutionStack.ExecutingFsm != null && GameStateTracker.CurrentState != GameState.Stopped && stackTrace.Contains("HutongGames.PlayMaker") && !stackTrace.Contains("HutongGames.PlayMaker.Fsm:LogError(String)"))
			{
				FsmExecutionStack.ExecutingFsm.DoBreakError(logEntry);
				DoBreak();
			}
		}

		public void Update()
		{
			if (GameStateTracker.CurrentState == GameState.Stopped)
			{
				return;
			}
			foreach (PlayMakerFSM fsm2 in PlayMakerFSM.FsmList)
			{
				if (fsm2 != null)
				{
					Watch(fsm2.Fsm);
					for (int i = 0; i < fsm2.Fsm.SubFsmList.Count; i++)
					{
						Fsm fsm = fsm2.Fsm.SubFsmList[i];
						Watch(fsm);
					}
				}
			}
			if (Fsm.HitBreakpoint)
			{
				DoBreak();
			}
		}

		public void Watch(Fsm fsm)
		{
			if (fsm.SwitchedState)
			{
				FsmEditor.RepaintAll();
				if (FsmEditorSettings.SelectStateOnActivated && FsmEditor.Instance != null && FsmEditor.SelectedFsm == fsm)
				{
					FsmEditor.SelectState(fsm.ActiveState, frameState: false);
				}
				fsm.SwitchedState = false;
			}
		}

		private static void DoBreak()
		{
			if (Fsm.IsErrorBreak)
			{
				FsmErrorChecker.AddRuntimeError(Fsm.LastError);
			}
			if (FsmEditorSettings.JumpToBreakpoint && FsmEditor.Instance != null)
			{
				FsmEditor.GotoBreakpoint();
			}
			Fsm.HitBreakpoint = false;
			EditorApplication.isPaused = true;
		}

		public void Step()
		{
			switch (StepMode)
			{
			case FsmStepMode.StepFrame:
				EditorApplication.isPaused = false;
				EditorApplication.Step();
				Fsm.StepToStateChange = false;
				break;
			case FsmStepMode.StepToStateChange:
				EditorApplication.isPaused = false;
				Fsm.StepToStateChange = true;
				Fsm.StepFsm = FsmEditor.SelectedFsm;
				break;
			case FsmStepMode.StepToAnyStateChange:
				EditorApplication.isPaused = false;
				Fsm.StepToStateChange = true;
				Fsm.StepFsm = null;
				break;
			}
			DebugFlow.UpdateTime();
		}

		public void ResetStep()
		{
			Fsm.StepToStateChange = false;
		}
	}
}
