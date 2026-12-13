using System;
using System.Collections.Generic;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public static class ActionScripts
	{
		private static readonly Dictionary<Type, UnityEngine.Object> actionScriptLookup = new Dictionary<Type, UnityEngine.Object>();

		public static Dictionary<Type, UnityEngine.Object> ActionScriptLookup => actionScriptLookup;

		private static UnityEngine.Object FindActionScript(Type actionType)
		{
			MonoScript monoScript = EditorHacks.FindScript(actionType.Name, actionType);
			if (monoScript != null)
			{
				return monoScript;
			}
			string value = "class " + actionType.Name;
			string[] array = AssetDatabase.FindAssets("t:MonoScript");
			for (int i = 0; i < array.Length; i++)
			{
				string text = AssetDatabase.GUIDToAssetPath(array[i]);
				if (!text.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				try
				{
					if (System.IO.File.ReadAllText(text).Contains(value))
					{
						MonoScript monoScript2 = AssetDatabase.LoadAssetAtPath<MonoScript>(text);
						if (monoScript2 != null)
						{
							return monoScript2;
						}
					}
				}
				catch (Exception)
				{
				}
			}
			return null;
		}

		public static string GetScriptPath(Type actionType)
		{
			UnityEngine.Object asset = GetAsset(actionType);
			if (!(asset != null))
			{
				return "";
			}
			return AssetDatabase.GetAssetPath(asset);
		}

		public static void PingAsset(object userdata)
		{
			FsmStateAction fsmStateAction = (FsmStateAction)userdata;
			UnityEngine.Object asset = GetAsset(fsmStateAction);
			if (asset != null)
			{
				EditorGUIUtility.PingObject(asset);
			}
			else
			{
				Debug.LogError(string.Format(Strings.Error_Missing_Script, fsmStateAction.Name));
			}
		}

		public static void Edit(Type actionType)
		{
			UnityEngine.Object asset = GetAsset(actionType);
			if (asset != null)
			{
				AssetDatabase.OpenAsset(asset);
			}
			else
			{
				Debug.LogError(string.Format(Strings.Error_Missing_Script, Labels.GetActionLabel(actionType)));
			}
		}

		public static void EditAsset(object userdata)
		{
			FsmStateAction fsmStateAction = (FsmStateAction)userdata;
			UnityEngine.Object asset = GetAsset(fsmStateAction);
			if (asset != null)
			{
				AssetDatabase.OpenAsset(asset);
			}
			else
			{
				Debug.LogError(string.Format(Strings.Error_Missing_Script, fsmStateAction.Name));
			}
		}

		public static void PingAssetByType(object userdata)
		{
			Type type = (Type)userdata;
			UnityEngine.Object asset = GetAsset(type);
			if (asset != null)
			{
				EditorGUIUtility.PingObject(asset);
			}
			else
			{
				Debug.LogError(string.Format(Strings.Error_Missing_Script, type));
			}
		}

		public static void SelectUsedActions()
		{
			List<Type> usedActions = Actions.GetUsedActions();
			List<UnityEngine.Object> list = new List<UnityEngine.Object>();
			foreach (Type item in usedActions)
			{
				UnityEngine.Object asset = GetAsset(item);
				if (asset != null)
				{
					list.Add(asset);
				}
				else
				{
					Debug.LogWarning($"Could not find action type: {item.FullName}");
				}
			}
			Selection.objects = list.ToArray();
		}

		public static void SelectFilteredActions()
		{
			List<Type> filteredActions = Actions.GetFilteredActions();
			List<UnityEngine.Object> list = new List<UnityEngine.Object>();
			foreach (Type item in filteredActions)
			{
				UnityEngine.Object asset = GetAsset(item);
				if (asset != null)
				{
					list.Add(asset);
				}
				else
				{
					Debug.LogWarning($"Could not find action type: {item.FullName}");
				}
			}
			Selection.objects = list.ToArray();
		}

		public static void SelectAssetByType(object userdata)
		{
			Type type = (Type)userdata;
			UnityEngine.Object asset = GetAsset(type);
			if (asset != null)
			{
				EditorGUIUtility.PingObject(asset);
				Selection.activeObject = asset;
			}
			else
			{
				Debug.LogError(string.Format(Strings.Error_Missing_Script, type));
			}
		}

		public static void EditAssetByType(object userdata)
		{
			Type type = (Type)userdata;
			UnityEngine.Object asset = GetAsset(type);
			if (asset != null)
			{
				AssetDatabase.OpenAsset(asset);
			}
			else
			{
				Debug.LogError(string.Format(Strings.Error_Missing_Script, type));
			}
		}

		public static UnityEngine.Object GetAsset(FsmStateAction action)
		{
			if (action != null)
			{
				return GetAsset(action.GetType());
			}
			return null;
		}

		public static UnityEngine.Object GetAsset(Type actionType)
		{
			if ((object)actionType == null)
			{
				return null;
			}
			if (!actionScriptLookup.TryGetValue(actionType, out var value))
			{
				value = FindActionScript(actionType);
				actionScriptLookup[actionType] = value;
			}
			return value;
		}
	}
}
