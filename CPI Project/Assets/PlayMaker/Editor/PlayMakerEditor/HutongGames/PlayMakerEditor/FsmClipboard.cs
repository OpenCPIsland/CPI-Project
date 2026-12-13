using System.Collections.Generic;
using System.Linq;
using HutongGames.PlayMaker;
using HutongGames.Utility;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class FsmClipboard
	{
		private FsmTemplate _buffer;

		private FsmTemplate buffer
		{
			get
			{
				if (_buffer == null)
				{
					_buffer = (FsmTemplate)ScriptableObject.CreateInstance(typeof(FsmTemplate));
					_buffer.Hide();
				}
				return _buffer;
			}
		}

		public bool IsEmpty => buffer.fsm == null;

		public int NumStatesCopied
		{
			get
			{
				if (!IsEmpty)
				{
					return buffer.fsm.States.Length;
				}
				return 0;
			}
		}

		public bool HasVariables
		{
			get
			{
				if (buffer.fsm != null)
				{
					return buffer.fsm.Variables.GetAllNamedVariables().Length != 0;
				}
				return false;
			}
		}

		public Fsm Fsm => buffer.fsm;

		public FsmVariables Variables
		{
			get
			{
				if (buffer.fsm == null)
				{
					return new FsmVariables();
				}
				return buffer.fsm.Variables;
			}
		}

		public void Empty()
		{
			buffer.fsm = null;
		}

		public bool CanPaste()
		{
			if (buffer == null || buffer.fsm == null)
			{
				return false;
			}
			return buffer.fsm.States.Length != 0;
		}

		public bool CanPasteActions()
		{
			if (!CanPaste())
			{
				return false;
			}
			if (buffer.fsm.States.Length > 1)
			{
				return false;
			}
			return buffer.fsm.States[0].Actions.Length != 0;
		}

		public List<string> FindVariableNameConflicts(Fsm target)
		{
			return buffer.fsm.Variables.FindOverlappingVariables(target.Variables);
		}

		public void CopyFsm(Fsm fsm)
		{
			buffer.fsm = new Fsm(fsm);
		}

		public void CopyStates(Fsm fromFsm, List<FsmState> states)
		{
			if (fromFsm != null && states != null && states.Count != 0)
			{
				Fsm fsm = new Fsm
				{
					DataVersion = fromFsm.DataVersion,
					States = CopyStates(states),
					Events = GetEventsUsedByStates(fromFsm, states),
					GlobalTransitions = GetGlobalTransitionsUsedByStates(fromFsm, states)
				};
				CopyVariablesUsedByStates(fromFsm, states, fsm);
				if (states.Find((FsmState x) => x.Name == fromFsm.StartState) != null)
				{
					fsm.StartState = fromFsm.StartState;
				}
				Vector2 vector = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
				FsmState[] states2 = fsm.States;
				foreach (FsmState fsmState in states2)
				{
					vector.x = Mathf.Min(fsmState.Position.x, vector.x);
					vector.y = Mathf.Min(fsmState.Position.y, vector.y);
				}
				states2 = fsm.States;
				foreach (FsmState fsmState2 in states2)
				{
					fsmState2.Position = new Rect(fsmState2.Position.x - vector.x, fsmState2.Position.y - vector.y, fsmState2.Position.width, fsmState2.Position.height);
				}
				buffer.fsm = fsm;
			}
		}

		public void CopyActions(FsmState state, List<FsmStateAction> actions)
		{
			Fsm fsm = state.Fsm;
			if (fsm == null)
			{
				UnityEngine.Debug.LogError("CopyActions: state.Fsm = null!");
				return;
			}
			buffer.fsm = Fsm.NewTempFsm();
			buffer.fsm.States = CopyStates(new List<FsmState> { state });
			buffer.fsm.DataVersion = fsm.DataVersion;
			FsmState obj = buffer.fsm.States[0];
			obj.Name = "State";
			obj.Transitions = new FsmTransition[0];
			obj.SetColorIndex(0);
			buffer.fsm.UpdateStateSizes();
			buffer.fsm.Variables = new FsmVariables(fsm.Variables);
			buffer.fsm.Init(null);
			FsmState fsmState = buffer.fsm.States[0];
			fsmState.Position = new Rect(0f, 0f, fsmState.Position.width, fsmState.Position.height);
			fsmState.Transitions = new FsmTransition[0];
			fsmState.Description = "";
			List<FsmStateAction> list = new List<FsmStateAction>(state.Actions);
			list.RemoveAll((FsmStateAction x) => !actions.Contains(x));
			fsmState.Actions = list.ToArray();
			buffer.fsm.Variables = new FsmVariables
			{
				Categories = ArrayUtility.Copy(fsm.Variables.Categories)
			};
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			FsmSearch.Update(fsm);
			foreach (string item in FsmSearch.FindVariablesUsedByActions(fsm, actions))
			{
				NamedVariable namedVariable = fsm.Variables.FindVariable(item);
				buffer.fsm.AddVariable(namedVariable.Clone());
				string category = fsm.Variables.GetCategory(namedVariable);
				if (!string.IsNullOrEmpty(category))
				{
					dictionary.Add(namedVariable.Name, category);
				}
			}
			buffer.fsm.Variables.RebuildCategoryIDs(dictionary);
			fsmState.SaveActions();
		}

		public Fsm PasteFsmToSelected(bool confirmMultiple = true)
		{
			if (!CanPaste())
			{
				return null;
			}
			GameObject[] gameObjects = Selection.gameObjects;
			if (gameObjects.Length == 0)
			{
				return null;
			}
			if (confirmMultiple && gameObjects.Length > 1 && !Dialogs.AreYouSure(Strings.Command_Paste_FSM, Strings.Dialog_Paste_FSM_to_multiple_objects))
			{
				return null;
			}
			Fsm result = null;
			GameObject[] gameObjects2 = Selection.gameObjects;
			foreach (GameObject go in gameObjects2)
			{
				result = PasteFsm(go);
			}
			return result;
		}

		public Fsm PasteFsm(GameObject go)
		{
			PlayMakerFSM playMakerFSM = Undo.AddComponent<PlayMakerFSM>(go);
			FsmEditor.AddToFsmList(playMakerFSM);
			playMakerFSM.Fsm = new Fsm(buffer.fsm);
			playMakerFSM.Fsm.CheckStartState();
			FsmGraphView.MoveAllStatesToOrigin(playMakerFSM.Fsm);
			return playMakerFSM.Fsm;
		}

		public List<FsmState> PasteStates(Fsm toFsm)
		{
			Vector2 position = default;
			if (FsmEditor.SelectedFsm == toFsm)
			{
				position = FsmGraphView.GetViewCenter();
			}
			return PasteStates(toFsm, position);
		}

		public List<FsmState> PasteStates(Fsm toFsm, Vector2 position, bool checkStartState = false)
		{
			if (buffer.fsm.States.Length == 0)
			{
				return new List<FsmState>();
			}
			if (toFsm.DataVersion != buffer.fsm.DataVersion)
			{
				buffer.fsm.DataVersion = toFsm.DataVersion;
				buffer.fsm.SaveActions();
			}
			FsmTemplate fsmTemplate = buffer.Copy();
			toFsm.AddStates(fsmTemplate.fsm.States);
			FsmState[] states = fsmTemplate.fsm.States;
			foreach (FsmState fsmState in states)
			{
				fsmState.Fsm = toFsm;
				string text = GenerateCopyName(fsmState);
				if (checkStartState && fsmTemplate.fsm.StartState == fsmState.Name && Dialogs.YesNoDialog(Strings.Dialog_Replace_Start_State, Strings.Dialog_Replace_Start_State_Description))
				{
					toFsm.StartState = text;
				}
				FsmState[] states2 = fsmTemplate.fsm.States;
				FsmTransition[] transitions;
				for (int j = 0; j < states2.Length; j++)
				{
					transitions = states2[j].Transitions;
					foreach (FsmTransition fsmTransition in transitions)
					{
						if (!fsmTemplate.fsm.HasState(fsmTransition.ToState))
						{
							fsmTransition.ToState = "";
							fsmTransition.ToFsmState = null;
						}
						if (fsmTransition.ToState == fsmState.Name)
						{
							fsmTransition.ToState = text;
						}
					}
				}
				transitions = fsmTemplate.fsm.GlobalTransitions;
				foreach (FsmTransition fsmTransition2 in transitions)
				{
					if (fsmTransition2.ToState == fsmState.Name)
					{
						fsmTransition2.ToState = text;
					}
				}
				fsmState.Name = text;
				FsmGraphView.TranslateState(fsmState, position);
			}
			toFsm.AddGlobalTransitions(fsmTemplate.fsm.GlobalTransitions);
			toFsm.UpdateStateSizes();
			PasteVariables(toFsm);
			toFsm.Reload();
			FsmEditor.SetFsmDirty(toFsm, errorCheck: true);
			FsmEditor.UpdateActionUsage();
			FsmEditor.UpdateFsmInfo();
			Keyboard.ResetFocus();
			return new List<FsmState>(fsmTemplate.fsm.States);
		}

		public void PasteVariables(Fsm toFsm, bool overwriteValues = true)
		{
			List<FsmVariable> fsmVariableList = FsmVariable.GetFsmVariableList(buffer);
			List<FsmVariable> fsmVariableList2 = FsmVariable.GetFsmVariableList(toFsm.OwnerObject);
			List<FsmVariable> list = new List<FsmVariable>(fsmVariableList2);
			foreach (FsmVariable sourceVariable in fsmVariableList)
			{
				if (!FsmVariable.VariableNameUsed(fsmVariableList2, sourceVariable.Name))
				{
					list.Add(sourceVariable);
					continue;
				}
				FsmVariable fsmVariable = list.Find((FsmVariable x) => x.Name == sourceVariable.Name);
				if (fsmVariable.Type != sourceVariable.Type)
				{
					UnityEngine.Debug.LogError(string.Format(Strings.Error_Variable_name_already_exists_and_is_of_different_type, sourceVariable.Name));
				}
				else if (overwriteValues)
				{
					fsmVariable.NamedVar.RawValue = sourceVariable.NamedVar.RawValue;
				}
			}
			FsmVariable.ReplaceFsmVariables(toFsm, list);
			FsmEditor.OnControlsChanged(toFsm);
		}

		public List<FsmStateAction> PasteActions(FsmState toState, int atIndex, bool undo = true)
		{
			if (toState == null || toState.Fsm == null || atIndex == -1 || buffer.fsm == null || buffer.fsm.States.Length == 0 || buffer.fsm.States[0].Actions.Length == 0)
			{
				return null;
			}
			if (undo)
			{
				FsmEditor.RecordUndo(Strings.Menu_Paste_Actions);
			}
			FsmState fsmState = new FsmState(buffer.fsm.States[0])
			{
				Fsm = buffer.fsm
			};
			fsmState.LoadActions();
			fsmState.LoadActionData();
			List<FsmStateAction> list = new List<FsmStateAction>();
			int actionCount = fsmState.ActionData.ActionCount;
			for (int i = 0; i < actionCount; i++)
			{
				FsmStateAction fsmStateAction = fsmState.ActionData.CreateAction(fsmState, i);
				if (i < fsmState.Actions.Length)
				{
					fsmStateAction.IsOpen = fsmState.Actions[i].IsOpen;
					fsmStateAction.Name = fsmState.Actions[i].Name;
				}
				list.Add(fsmStateAction);
			}
			List<FsmStateAction> list2 = new List<FsmStateAction>(toState.Actions);
			list2.InsertRange(atIndex, list);
			toState.Actions = list2.ToArray();
			FsmEditor.SaveActions(toState);
			PasteVariables(toState.Fsm);
			toState.Fsm.Reload();
			FsmEditor.SetFsmDirty(toState.Fsm, errorCheck: true);
			FsmEditor.UpdateActionUsage();
			FsmEditor.UpdateFsmInfo();
			list = new List<FsmStateAction>();
			for (int j = atIndex; j < atIndex + actionCount; j++)
			{
				list.Add(toState.Actions[j]);
			}
			return list;
		}

		public static List<FsmState> PasteTemplate(Fsm toFsm, FsmTemplate template, Vector2 position, bool checkStartState = false)
		{
			if (template == null)
			{
				return new List<FsmState>();
			}
			return new FsmClipboard
			{
				_buffer = template
			}.PasteStates(toFsm, position, checkStartState);
		}

		private static string GenerateCopyName(FsmState state)
		{
			if (state == null)
			{
				return "";
			}
			if (state.Fsm == null)
			{
				return state.Name;
			}
			FsmState[] states = state.Fsm.States;
			foreach (FsmState fsmState in states)
			{
				if (fsmState != state && fsmState.Name == state.Name)
				{
					string text = StringUtils.IncrementStringCounter(state.Name);
					while (state.Fsm.HasState(text))
					{
						text = StringUtils.IncrementStringCounter(text);
					}
					return text;
				}
			}
			return state.Name;
		}

		private static void CopyVariablesUsedByStates(Fsm fromFsm, IEnumerable<FsmState> states, Fsm toFsm)
		{
			if (toFsm == null)
			{
				return;
			}
			FsmVariables fsmVariables = (toFsm.Variables = new FsmVariables());
			if (fromFsm == null || states == null)
			{
				return;
			}
			List<string> list = new List<string> { "" };
			List<string> list2 = FsmSearch.FindVariablesUsedByStates(fromFsm, states);
			if (list2.Count == 0)
			{
				return;
			}
			List<FsmVariable> fsmVariableList = FsmVariable.GetFsmVariableList(fromFsm.OwnerObject);
			foreach (FsmVariable item in fsmVariableList)
			{
				if (list2.Contains(item.Name))
				{
					toFsm.AddVariable(item.NamedVar.Clone());
					if (!string.IsNullOrEmpty(item.Category))
					{
						list.Add(item.Category);
					}
				}
			}
			fsmVariables.Categories = list.ToArray();
			Dictionary<string, FsmVariable> dictionary = new Dictionary<string, FsmVariable>();
			foreach (FsmVariable item2 in fsmVariableList)
			{
				dictionary.Add(item2.Name, item2);
			}
			List<string> list3 = new List<string>();
			NamedVariable[] allNamedVariables = fsmVariables.GetAllNamedVariables();
			for (int i = 0; i < allNamedVariables.Length; i++)
			{
				NamedVariable namedVariable = allNamedVariables[i];
				if (dictionary.TryGetValue(namedVariable.Name, out var value))
				{
					fsmVariables.CategoryIDs[i] = fsmVariables.GetCategoryIndex(value.Category);
					if (value.IsOutput)
					{
						list3.Add(namedVariable.Name);
					}
				}
			}
			toFsm.SetOutputVariables(list3.ToArray());
		}

		private static FsmEvent[] GetEventsUsedByStates(Fsm fsm, IEnumerable<FsmState> states)
		{
			List<FsmEvent> list = new List<FsmEvent>();
			FsmTransition[] transitions;
			foreach (FsmState state in states)
			{
				transitions = state.Transitions;
				foreach (FsmTransition fsmTransition in transitions)
				{
					if (!string.IsNullOrEmpty(fsmTransition.EventName))
					{
						FsmEvent fsmEvent = FsmEvent.GetFsmEvent(fsmTransition.EventName);
						if (!list.Contains(fsmEvent))
						{
							list.Add(fsmEvent);
						}
					}
				}
			}
			transitions = fsm.GlobalTransitions;
			foreach (FsmTransition fsmTransition2 in transitions)
			{
				if (!string.IsNullOrEmpty(fsmTransition2.EventName))
				{
					FsmEvent fsmEvent2 = FsmEvent.GetFsmEvent(fsmTransition2.EventName);
					if (!list.Contains(fsmEvent2))
					{
						list.Add(fsmEvent2);
					}
				}
			}
			return list.ToArray();
		}

		private static FsmTransition[] GetGlobalTransitionsUsedByStates(Fsm fsm, IEnumerable<FsmState> states)
		{
			List<FsmTransition> list = new List<FsmTransition>();
			foreach (FsmState state in states)
			{
				FsmTransition[] globalTransitions = state.Fsm.GlobalTransitions;
				foreach (FsmTransition fsmTransition in globalTransitions)
				{
					if (fsmTransition.ToState == state.Name)
					{
						list.Add(new FsmTransition(fsmTransition));
					}
				}
			}
			return list.ToArray();
		}

		private static FsmState[] CopyStates(IEnumerable<FsmState> states)
		{
			List<FsmState> list = new List<FsmState>();
			foreach (FsmState state in states)
			{
				list.Add(new FsmState(state));
			}
			return list.ToArray();
		}

		public string GetDebugString()
		{
			if (_buffer == null)
			{
				return "_buffer = null";
			}
			Fsm fsm = _buffer.fsm;
			if (fsm == null)
			{
				return "fsm = null";
			}
			string text = "Data Version" + fsm.DataVersion;
			text += "\n\nStates:";
			FsmState[] states = fsm.States;
			foreach (FsmState fsmState in states)
			{
				text = text + "\n" + fsmState.Name + " Actions: " + fsmState.Actions.Length;
			}
			text += "\n\nVariables:";
			NamedVariable[] allNamedVariables = fsm.Variables.GetAllNamedVariables();
			foreach (NamedVariable namedVariable in allNamedVariables)
			{
				text = text + "\n" + namedVariable.Name;
			}
			text = text + "\n\nCategories (" + fsm.Variables.Categories.Length + "):\n" + string.Join("\n", fsm.Variables.Categories);
			return text + "\n\nCategoryIDs (" + fsm.Variables.CategoryIDs.Length + "):\n" + string.Join("\n", fsm.Variables.CategoryIDs.Select((int num) => num.ToString()).ToArray());
		}
	}
}
