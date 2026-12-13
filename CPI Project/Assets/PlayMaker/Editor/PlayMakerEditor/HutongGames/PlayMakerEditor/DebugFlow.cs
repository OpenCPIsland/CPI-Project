using System.Collections.Generic;
using System.ComponentModel;
using HutongGames.PlayMaker;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	[Localizable(false)]
	public static class DebugFlow
	{
		public delegate void LogEntrySelectedHandler(FsmLogEntry logEntry);

		public static LogEntrySelectedHandler LogEntrySelected;

		private static FsmLogEntry lastEnter;

		private static int lastEnterIndex;

		private static Dictionary<Fsm, FsmVariables> variablesCache = new Dictionary<Fsm, FsmVariables>();

		private static FsmVariables globalVariablesCache;

		public static bool Active { get; private set; }

		public static FsmLog SelectedLog { get; private set; }

		public static FsmLogEntry SelectedLogEntry { get; private set; }

		public static int SelectedLogEntryIndex { get; private set; }

		public static float CurrentDebugTime { get; private set; }

		public static FsmState DebugState { get; private set; }

		private static int CurrentDebugFrame { get; set; }

		public static bool ActiveAndScrubbing
		{
			get
			{
				if (Active)
				{
					return SelectedLogEntryIndex < lastEnterIndex;
				}
				return false;
			}
		}

		public static void Start(Fsm fsm)
		{
			UpdateTime();
			Active = true;
			SyncFsmLog(fsm);
			variablesCache = new Dictionary<Fsm, FsmVariables>();
			foreach (Fsm fsm2 in FsmEditor.FsmList)
			{
				if (fsm2.EnableDebugFlow)
				{
					variablesCache.Add(fsm2, new FsmVariables(fsm2.Variables));
				}
			}
			globalVariablesCache = new FsmVariables(FsmVariables.GlobalVariables);
		}

		public static void SyncFsmLog(Fsm fsm)
		{
			if (fsm == null)
			{
				SelectedLog = null;
				return;
			}
			SelectedLog = fsm.MyLog;
			if (Active && SelectedLog != null && SelectedLog.Entries != null)
			{
				SelectMostRecentLogEntry(CurrentDebugFrame);
				lastEnter = SelectedLogEntry;
				lastEnterIndex = SelectedLog.Entries.IndexOf(lastEnter);
			}
		}

		public static void Stop()
		{
			if (!Active)
			{
				return;
			}
			Active = false;
			if (!Application.isPlaying)
			{
				return;
			}
			SelectedLogEntry = null;
			Active = false;
			foreach (Fsm item in new List<Fsm>(FsmEditor.FsmList))
			{
				if (item != null && item.EnableDebugFlow && variablesCache != null)
				{
					variablesCache.TryGetValue(item, out var value);
					if (value != null)
					{
						item.Variables.ApplyVariableValues(value);
					}
					else
					{
						UnityEngine.Debug.LogWarning("DebugFlow: Missing Cached Variables...");
					}
				}
			}
			FsmVariables.GlobalVariables.ApplyVariableValues(globalVariablesCache);
			variablesCache.Clear();
			globalVariablesCache = null;
		}

		public static void Cleanup()
		{
			variablesCache = null;
			globalVariablesCache = null;
			SelectedLog = null;
			SelectedLogEntry = null;
			DebugState = null;
			lastEnter = null;
		}

		public static void UpdateTime()
		{
			CurrentDebugTime = FsmTime.RealtimeSinceStartup;
			CurrentDebugFrame = Time.frameCount;
		}

		public static void Refresh()
		{
			SetDebugTime(CurrentDebugTime);
		}

		public static void SetDebugTime(float time)
		{
			CurrentDebugTime = time;
			foreach (Fsm fsm in FsmEditor.FsmList)
			{
				if (fsm != null)
				{
					FsmLogEntry logEntry = FindClosestLogEntry(fsm.MyLog, time);
					if (FsmEditor.SelectedFsm == fsm)
					{
						SelectLogEntry(logEntry, updateTime: false);
					}
					else
					{
						RestoreNearestVariables(logEntry);
					}
				}
			}
			FsmLogger.SetDebugFlowTime(time);
		}

		public static void SelectLogEntry(FsmLogEntry logEntry, bool updateTime = true)
		{
			if (logEntry != null)
			{
				SelectedLog = logEntry.Log;
				SelectedLogEntry = logEntry;
				DebugState = logEntry.State;
				SelectedLogEntryIndex = logEntry.GetIndex();
				if (updateTime)
				{
					CurrentDebugTime = logEntry.Time;
					CurrentDebugFrame = logEntry.FrameCount;
				}
				FsmEditor.SelectState(logEntry.State, frameState: true);
				if (logEntry.Action != null)
				{
					FsmEditor.SelectAction(logEntry.Action);
				}
				if (FsmEditorSettings.EnableDebugFlow && SelectedLog.Fsm.EnableDebugFlow && SelectedLogEntryIndex < lastEnterIndex)
				{
					RestoreNearestVariables(logEntry);
				}
				if (LogEntrySelected != null)
				{
					LogEntrySelected(logEntry);
				}
				FsmEditor.Repaint(instant: true);
			}
		}

		private static void RestoreNearestVariables(FsmLogEntry logEntry)
		{
			if (logEntry == null)
			{
				return;
			}
			if (logEntry.LogType == FsmLogType.EnterState || logEntry.LogType == FsmLogType.ExitState)
			{
				RestoreVariables(logEntry);
			}
			else if (logEntry.Event == FsmEvent.Finished)
			{
				FsmLogEntry fsmLogEntry = FindNextLogEntry(logEntry, FsmLogType.ExitState);
				if (fsmLogEntry != null)
				{
					RestoreVariables(fsmLogEntry);
				}
			}
			else if (SelectedLogEntryIndex == 0)
			{
				FsmLogEntry fsmLogEntry2 = FindNextLogEntry(logEntry, FsmLogType.EnterState);
				if (fsmLogEntry2 != null)
				{
					RestoreVariables(fsmLogEntry2);
				}
			}
			else
			{
				FsmLogEntry fsmLogEntry3 = FindPrevLogEntry(logEntry);
				if (fsmLogEntry3 != null)
				{
					RestoreVariables(fsmLogEntry3);
				}
			}
		}

		private static void RestoreVariables(FsmLogEntry logEntry)
		{
			if (logEntry == null)
			{
				UnityEngine.Debug.Log("Bad Log Entry!");
				return;
			}
			Fsm fsm = logEntry.Fsm;
			if (!fsm.EnableDebugFlow)
			{
				return;
			}
			if (fsm == null)
			{
				UnityEngine.Debug.Log("Fsm == null!!");
				return;
			}
			if (logEntry.FsmVariablesCopy != null)
			{
				fsm.Variables.ApplyVariableValues(logEntry.FsmVariablesCopy);
			}
			else
			{
				UnityEngine.Debug.LogError("Missing Local Variables Cache!");
			}
			if (logEntry.GlobalVariablesCopy != null)
			{
				FsmVariables.GlobalVariables.ApplyVariableValues(logEntry.GlobalVariablesCopy);
			}
			else
			{
				UnityEngine.Debug.LogError("Missing global Variables Cache!");
			}
			if (FsmEditor.SelectedFsm == fsm)
			{
				FsmEditor.VariablesManager.UpdateView();
				GlobalVariablesWindow.UpdateView();
				FsmEditor.Repaint();
			}
		}

		private static void SelectMostRecentLogEntry(int fromFrame)
		{
			SelectLogEntry(FindMostRecentLogEntry(fromFrame), updateTime: false);
		}

		public static void SelectPrevTransition()
		{
			SelectLogEntry(FindPrevLogEntry(SelectedLogEntry));
		}

		public static void SelectNextTransition()
		{
			SelectLogEntry(FindNextLogEntry(SelectedLogEntry, FsmLogType.EnterState, FsmLogType.Break));
		}

		private static FsmLogEntry FindClosestLogEntry(FsmLog fsmLog, float time)
		{
			FsmLogEntry result = null;
			foreach (FsmLogEntry entry in fsmLog.Entries)
			{
				if (entry.Time > time)
				{
					break;
				}
				if (entry.LogType == FsmLogType.EnterState)
				{
					result = entry;
				}
			}
			return result;
		}

		private static FsmLogEntry FindMostRecentLogEntry(int fromFrame)
		{
			return FindMostRecentLogEntry(SelectedLog, fromFrame);
		}

		private static FsmLogEntry FindMostRecentLogEntry(FsmLog fsmLog, int fromFrame)
		{
			if (fsmLog == null || fsmLog.Entries == null)
			{
				return null;
			}
			FsmLogEntry result = null;
			foreach (FsmLogEntry entry in fsmLog.Entries)
			{
				if (entry.LogType == FsmLogType.EnterState || entry.LogType == FsmLogType.SendEvent || entry.LogType == FsmLogType.Break)
				{
					result = entry;
				}
			}
			return result;
		}

		private static FsmLogEntry FindPrevLogEntry(FsmLogEntry fromEntry, FsmLogType logType = FsmLogType.EnterState)
		{
			if (fromEntry == null)
			{
				return null;
			}
			FsmLog log = fromEntry.Log;
			if (log == null || log.Entries == null)
			{
				return null;
			}
			FsmLogEntry result = null;
			foreach (FsmLogEntry entry in log.Entries)
			{
				if (entry == fromEntry)
				{
					break;
				}
				if (entry.LogType == logType)
				{
					result = entry;
				}
			}
			return result;
		}

		private static FsmLogEntry FindNextLogEntry(FsmLogEntry fromEntry, params FsmLogType[] logTypes)
		{
			FsmLog log = fromEntry.Log;
			if (log == null)
			{
				return null;
			}
			for (int i = SelectedLog.Entries.IndexOf(fromEntry) + 1; i < log.Entries.Count; i++)
			{
				FsmLogEntry fsmLogEntry = log.Entries[i];
				foreach (FsmLogType fsmLogType in logTypes)
				{
					if (fsmLogEntry.LogType == fsmLogType)
					{
						return fsmLogEntry;
					}
				}
			}
			return null;
		}

		public static FsmLogEntry GetLastTransition()
		{
			return FindPrevLogEntry(SelectedLogEntry, FsmLogType.Transition);
		}
	}
}
