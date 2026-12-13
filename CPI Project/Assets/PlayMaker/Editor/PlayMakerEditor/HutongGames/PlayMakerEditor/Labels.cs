using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	[Localizable(false)]
	public static class Labels
	{
		private static readonly Dictionary<string, string> niceVariableNames = new Dictionary<string, string>();

		private static readonly Dictionary<Type, string> shortTypeNames = new Dictionary<Type, string>();

		private static readonly Dictionary<Type, string> actionNames = new Dictionary<Type, string>();

		private static readonly Dictionary<Type, string> typeTooltips = new Dictionary<Type, string>();

		private static readonly Dictionary<Fsm, string> fsmName = new Dictionary<Fsm, string>();

		private static readonly Dictionary<Fsm, string> fsmFullName = new Dictionary<Fsm, string>();

		private static readonly List<string> existingLabels = new List<string>();

		public static void Update(Fsm fsm)
		{
			if (fsm != null)
			{
				fsmName.Remove(fsm);
				fsmFullName.Remove(fsm);
			}
		}

		public static string EnforceNamingConvention(string s)
		{
			return StringHelper.EnforceNamingConvention(s, FsmEditorSettings.VariableNamingConvention);
		}

		public static string NicifyVariableName(string name)
		{
			if (niceVariableNames.TryGetValue(name, out var value))
			{
				return value;
			}
			value = ObjectNames.NicifyVariableName(name);
			value = value.Replace("Vector 2", "Vector2");
			value = value.Replace("Vector 3", "Vector3");
			value = value.Replace("Vector2XY", "Vector2 XY");
			value = value.Replace("Vector3XYZ", "Vector3 XYZ");
			value = value.Replace("I Tween", "iTween");
			value = value.Replace("I Phone", "iPhone");
			value = value.Replace("i Phone", "iPhone");
			value = value.Replace("Player Prefs", "PlayerPrefs");
			value = value.Replace("Network View ", "NetworkView ");
			value = value.Replace("Master Server ", "MasterServer ");
			value = value.Replace("Rpc ", "RPC ");
			value = value.Replace("Collision 2d", "Collision2D");
			value = value.Replace("Trigger 2d", "Trigger2D");
			value = value.Replace(" Ui ", " UI ");
			value = ReplaceStart(value, "Ui ", "UI ");
			value = value.Replace("A Cosine", "ACosine");
			value = value.Replace("A Sine", "ASine");
			value = value.Replace("Atan 2", "Atan2");
			niceVariableNames.Add(name, value);
			return value;
		}

		private static string ReplaceStart(string text, string oldValue, string newValue)
		{
			if (!text.StartsWith(oldValue))
			{
				return text;
			}
			return text.Replace(oldValue, newValue);
		}

		public static string StripNamespace(string name)
		{
			return name?.Substring(name.LastIndexOf(".", StringComparison.Ordinal) + 1);
		}

		public static string StripUnityEngineNamespace(string name)
		{
			if (name == null)
			{
				return null;
			}
			if (name.IndexOf("UnityEngine.", StringComparison.Ordinal) != 0)
			{
				return name;
			}
			return name.Replace("UnityEngine.", "");
		}

		public static string FormatTime(float time)
		{
			return new DateTime(Convert.ToInt64(Mathf.Max(time, 0f) * 10000000f), DateTimeKind.Unspecified).ToString("mm:ss:ff");
		}

		public static string GenerateUniqueLabelWithNumber(List<string> labels, string label)
		{
			int num = 2;
			string text = label;
			while (labels.Contains(label))
			{
				label = text + " (" + num++ + ")";
			}
			return label;
		}

		public static void StartUniqueLabels()
		{
			existingLabels.Clear();
		}

		public static string GetUniqueLabel(string label)
		{
			return GenerateUniqueLabel(existingLabels, label);
		}

		public static string GenerateUniqueLabel(List<string> labels, string label)
		{
			while (labels.Contains(label))
			{
				label += "\u00a0";
			}
			return label;
		}

		public static string NicifyParameterName(string name)
		{
			return NicifyVariableName(StripNamespace(name));
		}

		public static string GetStateLabel(string stateName)
		{
			if (!string.IsNullOrEmpty(stateName))
			{
				return stateName;
			}
			return "None (State)";
		}

		public static GUIContent GetEventLabel(FsmTransition transition)
		{
			FsmEditorContent.EventLabel.text = "...";
			FsmEditorContent.EventLabel.tooltip = "";
			if (!FsmEvent.IsNullOrEmpty(transition.FsmEvent))
			{
				FsmEditorContent.EventLabel.text = transition.FsmEvent.Name;
			}
			return FsmEditorContent.EventLabel;
		}

		public static string GetCurrentStateLabel(Fsm fsm)
		{
			if (EditorApplication.isPlaying)
			{
				if (fsm.ActiveState != null)
				{
					return fsm.ActiveState.Name;
				}
				return "No Active State";
			}
			FsmState state = fsm.GetState(fsm.StartState);
			if (state != null)
			{
				return state.Name;
			}
			return "No Start State";
		}

		public static string GetFsmLabel(Fsm fsm)
		{
			if (fsm == null)
			{
				return "None (Fsm)";
			}
			if (fsmName.TryGetValue(fsm, out var value))
			{
				return value;
			}
			value = (fsm.IsSubFsm ? (fsm.Host.Name + " : " + fsm.Name) : fsm.Name);
			int fsmNameIndex = GetFsmNameIndex(fsm);
			if (fsmNameIndex > 0)
			{
				value = value + " (" + (fsmNameIndex + 1) + ")";
			}
			fsmName.Add(fsm, value);
			return value;
		}

		public static string GetFullFsmLabel(PlayMakerFSM fsmComponent)
		{
			if (!(fsmComponent == null))
			{
				return GetFullFsmLabel(fsmComponent.Fsm);
			}
			return "None (PlayMakerFSM)";
		}

		public static string GetFullFsmLabel(Fsm fsm)
		{
			if (fsm == null)
			{
				return "None (FSM)";
			}
			if (fsm.OwnerObject == null)
			{
				return "Missing Owner";
			}
			if (fsmFullName.TryGetValue(fsm, out var value))
			{
				return value;
			}
			if (fsm.UsedInTemplate != null)
			{
				value = "Template: " + fsm.UsedInTemplate.name;
			}
			else
			{
				value = fsm.OwnerName + " : " + GetFsmLabel(fsm);
				if (FsmEditorSettings.AddPrefabLabel && FsmPrefabs.IsPrefab(fsm))
				{
					value += " (Prefab)";
				}
			}
			fsmFullName.Add(fsm, value);
			return value;
		}

		public static string GetRuntimeFsmLabel(Fsm fsm)
		{
			if (fsm == null)
			{
				return "None (FSM)";
			}
			if (fsm.Owner == null)
			{
				return fsm.Name;
			}
			return fsm.OwnerName + " : " + fsm.Name;
		}

		public static string GetFullFsmLabelWithInstanceID(Fsm fsm)
		{
			string text = string.Empty;
			if (fsm != null && fsm.OwnerObject != null)
			{
				text = " [" + GetDebugID(fsm.OwnerObject) + "]";
			}
			return GetFullFsmLabel(fsm) + text;
		}

		private static string GetDebugID(UnityEngine.Object obj)
		{
			return obj.GetEntityId().ToString();
		}

		public static string GetFullFsmLabelWithInstanceID(PlayMakerFSM fsm)
		{
			string text = string.Empty;
			if (fsm != null)
			{
				text = " [" + GetDebugID(fsm) + "]";
			}
			return GetFullFsmLabel(fsm) + text;
		}

		public static GUIContent GetRuntimeFsmLabelToFit(Fsm fsm, float width, GUIStyle style)
		{
			string runtimeFsmLabel = GetRuntimeFsmLabel(fsm);
			if (style.CalcSize(new GUIContent(runtimeFsmLabel)).x < width)
			{
				return new GUIContent(runtimeFsmLabel, runtimeFsmLabel);
			}
			return new GUIContent(fsm.Name, runtimeFsmLabel);
		}

		public static string GetFullStateLabel(FsmState state)
		{
			if (state == null)
			{
				return "None (State)";
			}
			return GetFullFsmLabel(state.Fsm) + " : " + state.Name;
		}

		public static string GetUniqueFsmName(GameObject go)
		{
			PlayMakerFSM[] components = go.GetComponents<PlayMakerFSM>();
			string text = Strings.FSM;
			int num = 1;
			while (FsmNameExists(components, text))
			{
				num++;
				text = "FSM " + num;
			}
			return text;
		}

		private static bool FsmNameExists(IEnumerable<PlayMakerFSM> fsmComponents, string name)
		{
			foreach (PlayMakerFSM fsmComponent in fsmComponents)
			{
				if (fsmComponent.Fsm.Name == name)
				{
					return true;
				}
			}
			return false;
		}

		public static string GetShortTypeName(Type type)
		{
			if (type == null)
			{
				return "";
			}
			if (shortTypeNames.TryGetValue(type, out var value))
			{
				return value;
			}
			value = StripNamespace(type.FullName);
			shortTypeNames.Add(type, value);
			return value;
		}

		public static string GetActionLabel(Type actionType)
		{
			if (actionType == null)
			{
				return "";
			}
			if (!actionNames.TryGetValue(actionType, out var value))
			{
				value = NicifyVariableName(StripNamespace(actionType.ToString()));
				actionNames.Add(actionType, value);
			}
			return value;
		}

		public static string GetActionLabel(FsmStateAction action)
		{
			if (action == null)
			{
				return Strings.Label_None_Action;
			}
			if (!string.IsNullOrEmpty(action.Name))
			{
				return action.Name;
			}
			if (!string.IsNullOrEmpty(action.DisplayName))
			{
				return action.DisplayName;
			}
			return GetActionLabel(action.GetType());
		}

		public static void UpdateAutoName(FsmStateAction action)
		{
			if (action != null && string.IsNullOrEmpty(action.Name))
			{
				action.DisplayName = action.AutoName();
			}
		}

		public static string GetTypeTooltip(Type type)
		{
			if (type == null)
			{
				return "";
			}
			if (typeTooltips.TryGetValue(type, out var value))
			{
				return value;
			}
			value = "Type: ";
			if (type == typeof(FsmOwnerDefault))
			{
				value += "GameObject";
			}
			else if (type == typeof(FsmEvent))
			{
				value += "FsmEvent";
			}
			else if (type == typeof(FsmVar))
			{
				value += "FsmVar";
			}
			else if (type == typeof(FsmArray))
			{
				value += "Array";
			}
			else if (!type.IsSubclassOf(typeof(NamedVariable)))
			{
				value = ((!type.IsArray) ? (value + TypeHelpers.GetFriendlyName(type)) : (GetTypeTooltip(type.GetElementType()) + " Array"));
			}
			else
			{
				PropertyInfo property = type.GetProperty("Value", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
				value = ((!(property != null)) ? (value + "Unknown") : (value + StripUnityEngineNamespace(TypeHelpers.GetFriendlyName(property.PropertyType))));
			}
			typeTooltips.Add(type, NicifyTypeTooltip(value));
			return value;
		}

		private static string NicifyTypeTooltip(string tooltip)
		{
			if (!(tooltip == "Single"))
			{
				if (tooltip == "FsmOwnerDefault")
				{
					return Strings.Label_GameObject;
				}
				return tooltip;
			}
			return Strings.Label_Float;
		}

		public static int GetFsmIndex(Fsm fsm)
		{
			if (fsm == null || fsm.Owner == null || fsm.GameObject == null)
			{
				return -1;
			}
			int num = 0;
			PlayMakerFSM[] components = fsm.GameObject.GetComponents<PlayMakerFSM>();
			for (int i = 0; i < components.Length; i++)
			{
				if (components[i].Fsm == fsm)
				{
					return num;
				}
				num++;
			}
			return -1;
		}

		public static int GetFsmNameIndex(Fsm fsm)
		{
			if (fsm == null || fsm.Owner == null || fsm.GameObject == null)
			{
				return 0;
			}
			int num = 0;
			PlayMakerFSM[] components = fsm.GameObject.GetComponents<PlayMakerFSM>();
			foreach (PlayMakerFSM playMakerFSM in components)
			{
				if (playMakerFSM.Fsm == fsm)
				{
					return num;
				}
				if (playMakerFSM.Fsm.Name == fsm.Name)
				{
					num++;
				}
			}
			return 0;
		}

		public static string GetUniqueVariableName(FsmVariables variables, string name)
		{
			int num = 2;
			string text = name;
			while (variables.Contains(name))
			{
				name = text + " " + num;
				num++;
			}
			return name;
		}

		public static string GetUniqueVariableName(FsmVariables variables, UnityEngine.Object obj)
		{
			return GetUniqueVariableName(variables, obj.GetType().Name);
		}
	}
}
