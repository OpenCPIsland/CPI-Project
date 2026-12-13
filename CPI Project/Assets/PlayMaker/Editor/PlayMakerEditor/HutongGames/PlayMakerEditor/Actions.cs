using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public static class Actions
	{

		private static readonly List<Type> actionsList = new List<Type>(1200);

		private static readonly List<Type> visibleActions = new List<Type>(1200);

		private static readonly List<string> actionCategoryLookup = new List<string>(1200);

		private static readonly List<string> actionCategoryList = new List<string>(100);

		private static readonly Dictionary<Type, string> tooltipLookup = new Dictionary<Type, string>();

		private static readonly Dictionary<Type, List<string>> actionCategories = new Dictionary<Type, List<string>>(1200);

		private static readonly Dictionary<string, List<Type>> actionsInCategory = new Dictionary<string, List<Type>>(100);

		private static readonly Dictionary<string, int> numActionsUsedInCategory = new Dictionary<string, int>(100);

		private static Dictionary<string, List<Type>> actionsInCategoryFiltered;

		private static readonly List<int> filteredCategoryIDs = new List<int>();

		private static readonly List<string> filteredCategories = new List<string>();

		private static readonly Dictionary<string, Texture> categoryIcons = new Dictionary<string, Texture>(100);

		private static readonly Dictionary<Type, bool> actionHasSceneGUI = new Dictionary<Type, bool>(1200);

		public static Dictionary<string, string> categoryDescriptions = new Dictionary<string, string>();

		private static bool initialized;

		private static bool usingProSkin;

		private static Type comment;

		private static Type runFSM;

		public static List<Type> List
		{
			get
			{
				BuildListIfNeeded();
				return actionsList;
			}
		}

		public static List<string> CategoryLookup
		{
			get
			{
				BuildListIfNeeded();
				return actionCategoryLookup;
			}
		}

		public static List<string> Categories
		{
			get
			{
				BuildListIfNeeded();
				return actionCategoryList;
			}
		}

		public static List<int> FilteredCategoryIDs
		{
			get
			{
				BuildListIfNeeded();
				return filteredCategoryIDs;
			}
		}

		public static List<string> FilteredCategories
		{
			get
			{
				BuildListIfNeeded();
				return filteredCategories;
			}
		}

		public static bool UpdatingActionUsage { get; private set; }

		public static float UpdatingActionUsageProgress { get; private set; }

		public static List<FsmInfo> GetUsage(Type actionType)
		{
			return FsmSearch.GetUsage(actionType);
		}

		public static int GetUsageCount(Type actionType)
		{
			return FsmSearch.GetUsageCount(actionType);
		}

		public static int GetNumActionUsedInCategory(string category)
		{
			numActionsUsedInCategory.TryGetValue(category, out var value);
			return value;
		}

		public static void BuildListIfNeeded()
		{
			if (actionsList == null || actionsList.Count == 0)
			{
				BuildList();
			}
		}

		public static void Init()
		{
		}

		public static void BuildList()
		{
			actionsList.Clear();
			foreach (Type type in TypeCache.GetTypesDerivedFrom<IFsmStateAction>())
			{
				if (type.IsClass && !type.IsAbstract && type.IsVisible)
				{
					actionsList.Add(type);
				}
			}
			BuildCategoryList();
			InitCategories();
			FilterActions();
		}

		private static bool ShouldShow(Type actionType)
		{
			if (FsmSearch.GetUsageCount(actionType) > 0)
			{
				return true;
			}
			if (FsmEditorSettings.ShowUsedActionsOnly)
			{
				return false;
			}
			if (FsmEditorSettings.HideObsoleteActions && CustomAttributeHelpers.IsObsolete(actionType))
			{
				return false;
			}
			return true;
		}

		public static bool IsVisible(Type actionType)
		{
			return visibleActions.Contains(actionType);
		}

		private static void BuildCategoryList()
		{
			actionCategoryLookup.Clear();
			actionCategories.Clear();
			foreach (Type actions in actionsList)
			{
				string actionCategory = GetActionCategory(actions);
				actionCategoryLookup.Add(actionCategory);
				actionCategories.Add(actions, new List<string> { actionCategory });
			}
		}

		public static void InitCategories()
		{
			LoadCategory("Recent");
			LoadCategory("Favorites");
			for (int i = 0; i < actionsList.Count; i++)
			{
				Type item = actionsList[i];
				string key = CategoryLookup[i];
				if (!actionsInCategory.TryGetValue(key, out var value))
				{
					actionsInCategory.Add(key, new List<Type> { item });
				}
				else if (!value.Contains(item))
				{
					value.Add(item);
				}
			}
			actionCategoryList.Clear();
			actionCategoryList.AddRange(actionsInCategory.Keys);
			actionCategoryList.Sort();
			actionCategoryList.Remove("Favorites");
			actionCategoryList.Insert(0, "Favorites");
			actionCategoryList.Remove("Recent");
			actionCategoryList.Insert(0, "Recent");
			actionCategoryList.Remove(ActionCategory.PlayMakerInternal.ToString());
			categoryDescriptions = new Dictionary<string, string>
			{
				["AnimateVariables"] = "Actions to animate variables over time. These actions include some more complex techniques (e.g., animating color channels separately). For simpler animations use Ease Actions or Tween Actions.",
				["Animation"] = "Animation component actions. Note: Animation components are considered a legacy system, replaced with the newer Animator/Mecanim system. But they can still be useful for quick one-off animations.",
				["Animator"] = "Animator component actions. Part of the Mecanim system that uses state machines to control animations and transitions."
			};
		}

		public static string GetCategoryDescription(string category)
		{
			if (!categoryDescriptions.TryGetValue(category, out var value))
			{
				UnityEngine.Debug.LogWarning("Missing category description: " + category);
			}
			return value;
		}

		[Localizable(false)]
		private static void InitDefaultCategoryIcons()
		{
			FsmEditorStyles.Init();
			usingProSkin = EditorGUIUtility.isProSkin;
			initialized = true;
			AddCategoryIcon("AnimateVariables", FsmEditorStyles.AnimateVariableIcon);
			AddCategoryIcon("Animation", FsmEditorStyles.AnimationIcon);
			AddCategoryIcon("Animator", FsmEditorStyles.AnimatorIcon);
			AddCategoryIcon("Application", FsmEditorStyles.ApplicationIcon);
			AddCategoryIcon("Array", FsmEditorStyles.ArrayIcon);
			AddCategoryIcon("Audio", FsmEditorStyles.AudioIcon);
			AddCategoryIcon("Camera", FsmEditorStyles.CameraIcon);
			AddCategoryIcon("Character", FsmEditorStyles.ControllerIcon);
			AddCategoryIcon("Convert", FsmEditorStyles.ConvertIcon);
			AddCategoryIcon("Color", FsmEditorStyles.ColorIcon);
			AddCategoryIcon("Debug", FsmEditorStyles.DebugIcon);
			AddCategoryIcon("Device", FsmEditorStyles.DeviceIcon);
			AddCategoryIcon("Effects", FsmEditorStyles.EffectsIcon);
			AddCategoryIcon("Enum", FsmEditorStyles.EnumIcon);
			AddCategoryIcon("Favorites", FsmEditorStyles.FavoritesIcon);
			AddCategoryIcon("GameObject", FsmEditorStyles.GameObjectIcon);
			AddCategoryIcon("GUI", FsmEditorStyles.GuiIcon);
			AddCategoryIcon("GUIElement", FsmEditorStyles.GuiElementIcon);
			AddCategoryIcon("GUILayout", FsmEditorStyles.GuiLayoutIcon);
			AddCategoryIcon("Input", FsmEditorStyles.InputIcon);
			AddCategoryIcon("Level", FsmEditorStyles.SceneIcon);
			AddCategoryIcon("Lights", FsmEditorStyles.LightIcon);
			AddCategoryIcon("Logic", FsmEditorStyles.LogicIcon);
			AddCategoryIcon("Material", FsmEditorStyles.MaterialIcon);
			AddCategoryIcon("Substance", FsmEditorStyles.SubstanceIcon);
			AddCategoryIcon("Mesh", FsmEditorStyles.MeshIcon);
			AddCategoryIcon("Math", FsmEditorStyles.MathIcon);
			AddCategoryIcon("Movie", FsmEditorStyles.MovieCamIcon);
			AddCategoryIcon("Profiler", FsmEditorStyles.StopwatchIcon);
			AddCategoryIcon("Physics", FsmEditorStyles.SphereColliderIcon);
			AddCategoryIcon("Physics2D", FsmEditorStyles.CircleColliderIcon);
			AddCategoryIcon("Quaternion", FsmEditorStyles.QuaternionIcon);
			AddCategoryIcon("Rect", FsmEditorStyles.RectIcon);
			AddCategoryIcon("PlayerPrefs", FsmEditorStyles.SaveIcon);
			AddCategoryIcon("RectTransform", FsmEditorStyles.RectTransformIcon);
			AddCategoryIcon("Recent", FsmEditorStyles.RecentIcon);
			AddCategoryIcon("RenderSettings", FsmEditorStyles.RenderIcon);
			AddCategoryIcon("Scene", FsmEditorStyles.SceneIcon);
			AddCategoryIcon("ScriptControl", "cs Script Icon");
			AddCategoryIcon("StateMachine", FsmEditorStyles.StateMachineIcon);
			AddCategoryIcon("String", FsmEditorStyles.StringIcon);
			AddCategoryIcon("Tests", FsmEditorStyles.TestsIcon);
			AddCategoryIcon("Time", FsmEditorStyles.TimeIcon);
			AddCategoryIcon("Transform", FsmEditorStyles.TransformIcon);
			AddCategoryIcon("Vector2", FsmEditorStyles.Vector2Icon);
			AddCategoryIcon("Vector3", FsmEditorStyles.Vector3Icon);
			AddCategoryIcon("UnityObject", FsmEditorStyles.UnityObjectIcon);
			AddCategoryIcon("Video", FsmEditorStyles.MovieCamIcon);
			AddCategoryIcon("Tween", FsmEditorStyles.TweenIcon);
			AddCategoryIcon("iTween", FsmEditorStyles.TweenIcon);
			AddCategoryIcon("WWW", FsmEditorStyles.WwwIcon);
			AddCategoryIcon("Trigonometry", FsmEditorStyles.TrigIcon);
			AddCategoryIcon("Pool", FsmEditorStyles.PoolIcon);
			AddCategoryIcon("SpriteRenderer", FsmEditorStyles.SpriteIcon);
			AddCategoryIcon("UI", FsmEditorStyles.CanvasIcon);
			AddCategoryIcon("PlayerInput", EditorHacks.GetScriptTypeIcon("PlayerInput"));
			AddCategoryIcon("Gamepad", FsmEditorStyles.GamepadIcon);
		}

		public static void AddCategoryIcon(string categoryName, Type objType)
		{
			categoryIcons.Remove(categoryName);
			GUIContent gUIContent = EditorGUIUtility.ObjectContent(null, objType);
			if (gUIContent != null)
			{
				categoryIcons.Add(categoryName, gUIContent.image);
			}
			else
			{
				UnityEngine.Debug.LogError("Could not find icon for: " + objType.FullName);
			}
		}

		public static void AddCategoryIcon(string categoryName, string builtinIcon)
		{
			GUIContent gUIContent = EditorGUIUtility.IconContent(builtinIcon);
			if (gUIContent != null)
			{
				categoryIcons.Remove(categoryName);
				categoryIcons.Add(categoryName, gUIContent.image);
			}
			else
			{
				UnityEngine.Debug.LogError("Could not find built-in icon: " + builtinIcon);
			}
		}

		public static void AddCategoryIcon(string categoryName, Texture iconTexture)
		{
			categoryIcons.Remove(categoryName);
			categoryIcons.Add(categoryName, iconTexture);
		}

		public static Texture GetCategoryIcon(string categoryName)
		{
			if (!initialized || EditorGUIUtility.isProSkin != usingProSkin)
			{
				InitDefaultCategoryIcons();
			}
			if (!categoryIcons.TryGetValue(categoryName, out var value))
			{
				return null;
			}
			return value;
		}

		public static Texture GetCategoryIcon(Type actionType)
		{
			return GetCategoryIcon(GetCategory(actionType));
		}

		public static List<Type> GetActionsInCategory(string categoryName)
		{
			if (!actionsInCategory.TryGetValue(categoryName, out var value))
			{
				return new List<Type>();
			}
			return value;
		}

		public static List<Type> GetActionsInCategoryFiltered(string categoryName)
		{
			if (!actionsInCategoryFiltered.TryGetValue(categoryName, out var value))
			{
				return null;
			}
			return value;
		}

		public static void InsertActionAtTopOfCategory(string categoryName, Type actionType)
		{
			AddActionToCategory(categoryName, actionType, 0);
		}

		public static void AddActionToCategory(string categoryName, Type actionType, int atIndex = -1)
		{
			if (actionType == null)
			{
				return;
			}
			BuildListIfNeeded();
			if (!actionsInCategory.TryGetValue(categoryName, out var value))
			{
				actionsInCategory.Add(categoryName, new List<Type> { actionType });
			}
			else if (atIndex == -1)
			{
				if (!value.Contains(actionType))
				{
					value.Add(actionType);
				}
			}
			else
			{
				value.Remove(actionType);
				value.Insert(atIndex, actionType);
			}
			actionCategories[actionType].Add(categoryName);
			SaveCategory(categoryName);
		}

		public static void RemoveActionFromCategory(string categoryName, Type actionType)
		{
			if (!(actionType == null))
			{
				BuildListIfNeeded();
				if (actionsInCategory.TryGetValue(categoryName, out var value))
				{
					value?.Remove(actionType);
				}
				actionCategories[actionType].Remove(categoryName);
				SaveCategory(categoryName);
			}
		}

		public static bool CategoryContainsAction(string categoryName, Type actionType)
		{
			if (string.IsNullOrEmpty(categoryName) || actionType == null)
			{
				return false;
			}
			if (!actionsInCategory.TryGetValue(categoryName, out var value))
			{
				return false;
			}
			return value?.Contains(actionType) ?? false;
		}

		public static void SaveCategories()
		{
			SaveCategory("Favorites");
			SaveCategory("Recent");
		}

		private static void LoadCategory(string categoryName)
		{
			List<Type> list = new List<Type>();
			string[] array = EditorPrefs.GetString("PlayMaker.ActionCategory." + categoryName, "").Split('\n');
			for (int i = 0; i < array.Length; i++)
			{
				Type type = FindByName(array[i]);
				if (type != null && !list.Contains(type))
				{
					list.Add(type);
					actionCategories[type].Add(categoryName);
				}
			}
			actionsInCategory.Remove(categoryName);
			actionsInCategory.Add(categoryName, list);
		}

		private static void SaveCategory(string categoryName)
		{
			if (!actionsInCategory.TryGetValue(categoryName, out var value))
			{
				UnityEngine.Debug.Log(Strings.Error_Could_not_save_action_category + categoryName);
				return;
			}
			string text = "";
			foreach (Type item in value)
			{
				if (!(item == null))
				{
					text = text + item.FullName + "\n";
				}
			}
			EditorPrefs.SetString("PlayMaker.ActionCategory." + categoryName, text);
		}

		public static bool ActionHasSceneGUI(Type actionType)
		{
			if (!actionHasSceneGUI.TryGetValue(actionType, out var value))
			{
				Type customEditor = CustomActionEditors.GetCustomEditor(actionType);
				value = customEditor != null && customEditor.ImplementsMethod("OnSceneGUI");
				actionHasSceneGUI.Add(actionType, value);
			}
			return value;
		}

		public static void UpdateUsage()
		{
			FsmSearch.UpdateAllIfNeeded();
			UpdateNumActionsUsedInCategory();
		}

		public static void UpdateNumActionsUsedInCategory()
		{
			numActionsUsedInCategory.Clear();
			foreach (string actionCategory in actionCategoryList)
			{
				int num = 0;
				foreach (Type item in GetActionsInCategory(actionCategory))
				{
					num += FsmSearch.GetUsageCount(item);
				}
				numActionsUsedInCategory.Add(actionCategory, num);
			}
		}

		public static Type FindByName(string actionName)
		{
			if (string.IsNullOrEmpty(actionName))
			{
				return null;
			}
			BuildListIfNeeded();
			if (!actionName.Contains("."))
			{
				actionName = "HutongGames.PlayMaker.Actions." + actionName;
			}
			foreach (Type actions in actionsList)
			{
				if (actions.FullName != null && actions.FullName == actionName)
				{
					return actions;
				}
			}
			return null;
		}

		public static string GetCategory(Type actionType)
		{
			BuildListIfNeeded();
			return actionCategories[actionType][0];
		}

		public static string FindFirstCategory(Type actionType)
		{
			foreach (string category in Categories)
			{
				if (GetActionsInCategory(category).Contains(actionType))
				{
					return category;
				}
			}
			return null;
		}

		public static int GetCategoryIndex(string categoryName)
		{
			return Categories.FindIndex((string x) => x == categoryName);
		}

		public static List<string> GetCategories(Type actionType)
		{
			return actionCategories[actionType];
		}

		public static int GetActionIndex(FsmState state, FsmStateAction action)
		{
			int num = 0;
			FsmStateAction[] actions = state.Actions;
			for (int i = 0; i < actions.Length; i++)
			{
				if (actions[i] == action)
				{
					return num;
				}
				num++;
			}
			return -1;
		}

		public static int GetLowestActionIndex(FsmState state, IEnumerable<FsmStateAction> actions)
		{
			int num = int.MaxValue;
			List<FsmStateAction> list = actions as List<FsmStateAction>;
			if (state == null || list == null)
			{
				return num;
			}
			for (int i = 0; i < state.Actions.Length; i++)
			{
				FsmStateAction item = state.Actions[i];
				if (list.Contains(item) && i < num)
				{
					num = i;
				}
			}
			return num;
		}

		public static int GetHighestActionIndex(FsmState state, IEnumerable<FsmStateAction> actions)
		{
			int num = 0;
			List<FsmStateAction> list = actions as List<FsmStateAction>;
			if (state == null || list == null)
			{
				return num;
			}
			for (int i = 0; i < state.Actions.Length; i++)
			{
				FsmStateAction item = state.Actions[i];
				if (list.Contains(item) && i > num)
				{
					num = i;
				}
			}
			return num;
		}

		public static string GetTooltip(FsmStateAction action)
		{
			if (action == null)
			{
				return "";
			}
			if (tooltipLookup.TryGetValue(action.GetType(), out var value))
			{
				return value;
			}
			return UpdateTooltip(action);
		}

		public static string UpdateTooltip(FsmStateAction action)
		{
			if (action == null)
			{
				return "";
			}
			Type type = action.GetType();
			tooltipLookup.Remove(type);
			string tooltip = GetTooltip(type);
			tooltip = $"{Labels.NicifyVariableName(Labels.StripNamespace(type.ToString()))}\n\n{tooltip}";
			tooltipLookup.Add(type, tooltip);
			return tooltip;
		}

		public static string GetTooltipCodedText(Type objType)
		{
			if (objType == null)
			{
				return null;
			}
			return CustomAttributeHelpers.GetAttribute<HutongGames.PlayMaker.TooltipAttribute>(objType)?.CodedText;
		}

		public static string GetTooltipCodedText(FieldInfo field)
		{
			if (field == null)
			{
				return null;
			}
			return CustomAttributeHelpers.GetAttribute<HutongGames.PlayMaker.TooltipAttribute>(field)?.CodedText;
		}

		public static string GetTooltip(object instance)
		{
			if (instance == null)
			{
				return null;
			}
			return GetTooltip(instance.GetType());
		}

		public static string GetTooltip(Type objType)
		{
			if (objType == null)
			{
				return null;
			}
			return GetTooltip(CustomAttributeHelpers.GetCustomAttributes(objType));
		}

		public static string GetTooltip(FieldInfo field)
		{
			if (field == null)
			{
				return null;
			}
			return GetTooltip(CustomAttributeHelpers.GetCustomAttributes(field));
		}

		public static string GetTooltip(object[] attributes)
		{
			for (int i = 0; i < attributes.Length; i++)
			{
				if (attributes[i] is HutongGames.PlayMaker.TooltipAttribute tooltipAttribute)
				{
					return tooltipAttribute.Text;
				}
			}
			return string.Empty;
		}

		public static string GetActionCategory(Type objType)
		{
			if (objType == null)
			{
				return null;
			}
			return GetActionCategory(CustomAttributeHelpers.GetCustomAttributes(objType));
		}

		public static string GetActionCategory(object[] attributes)
		{
			for (int i = 0; i < attributes.Length; i++)
			{
				if (attributes[i] is ActionCategoryAttribute actionCategoryAttribute)
				{
					return actionCategoryAttribute.Category;
				}
			}
			return Strings.Label_Misc;
		}

		public static void FilterActions()
		{
			FilterActions("", 0);
		}

		public static void FilterActions(string searchString, int searchMode)
		{
			string[] filter = searchString.ToUpper().Split(' ');
			visibleActions.Clear();
			actionsInCategoryFiltered = actionsInCategory.ToDictionary((KeyValuePair<string, List<Type>> x) => x.Key, (KeyValuePair<string, List<Type>> x) => new List<Type>(x.Value));
			foreach (Type actions in actionsList)
			{
				if (!((!string.IsNullOrEmpty(searchString)) ? (!ActionMatchesFilter(actions, filter, searchMode)) : (!ShouldShow(actions))))
				{
					visibleActions.Add(actions);
					continue;
				}
				foreach (string category in GetCategories(actions))
				{
					actionsInCategoryFiltered[category].Remove(actions);
				}
			}
			filteredCategoryIDs.Clear();
			filteredCategories.Clear();
			for (int num = 0; num < actionCategoryList.Count; num++)
			{
				string text = actionCategoryList[num];
				if (actionsInCategoryFiltered[text].Count > 0)
				{
					filteredCategoryIDs.Add(num);
					filteredCategories.Add(text);
				}
			}
		}

		public static List<Type> GetUsedActions()
		{
			List<Type> list = new List<Type>();
			foreach (Type actions in actionsList)
			{
				if (FsmSearch.GetUsageCount(actions) > 0)
				{
					list.Add(actions);
				}
			}
			return list;
		}

		public static List<Type> GetFilteredActions()
		{
			List<Type> list = new List<Type>();
			foreach (int filteredCategoryID in filteredCategoryIDs)
			{
				foreach (Type item in GetActionsInCategoryFiltered(actionCategoryList[filteredCategoryID]))
				{
					list.Add(item);
				}
			}
			return list;
		}

		private static bool ActionMatchesFilter(Type actionType, IEnumerable<string> filter, int searchMode)
		{
			filter = filter as string[];
			if (filter == null)
			{
				return true;
			}
			if (!ShouldShow(actionType))
			{
				return false;
			}
			bool flag = ActionNameMatchesFilter(actionType, filter);
			if (flag || searchMode == 0)
			{
				return flag;
			}
			return ActionDescriptionMatchesFilter(actionType, filter);
		}

		private static bool ActionNameMatchesFilter(Type actionType, IEnumerable<string> filter)
		{
			string text = Labels.GetActionLabel(actionType).ToUpper().Replace(" ", "");
			foreach (string item in filter)
			{
				if (!text.Contains(item))
				{
					return false;
				}
			}
			return true;
		}

		private static bool ActionDescriptionMatchesFilter(Type actionType, IEnumerable<string> filter)
		{
			string text = GetTooltip(actionType).ToUpper();
			foreach (string item in filter)
			{
				if (!text.Contains(item))
				{
					return false;
				}
			}
			return true;
		}

		public static Type GetCommentAction()
		{
			if (comment == null)
			{
				comment = ReflectionUtils.GetGlobalType("HutongGames.PlayMaker.Actions.Comment");
			}
			return comment ?? (comment = typeof(MissingAction));
		}

		public static void SetComment(FsmStateAction action, string text)
		{
			FieldInfo field = action.GetType().GetField("comment", BindingFlags.Instance | BindingFlags.Public);
			if (!(field == null))
			{
				field.SetValue(action, text);
			}
		}

		public static string GetComment(FsmStateAction action)
		{
			FieldInfo field = action.GetType().GetField("comment", BindingFlags.Instance | BindingFlags.Public);
			if (field == null)
			{
				return "";
			}
			return field.GetValue(action) as string;
		}

		public static Type GetRunFsmAction()
		{
			if (runFSM == null)
			{
				runFSM = ReflectionUtils.GetGlobalType("HutongGames.PlayMaker.Actions.RunFSM");
			}
			return runFSM ?? (runFSM = typeof(MissingAction));
		}

		public static void SetRunFsmActionTemplate(FsmStateAction action, FsmTemplate template)
		{
			if (!(action is MissingAction))
			{
				FieldInfo field = runFSM.GetField("fsmTemplateControl");
				if (!(field == null) && field.GetValue(action) is FsmTemplateControl fsmTemplateControl)
				{
					fsmTemplateControl.fsmTemplate = template;
					field.SetValue(action, fsmTemplateControl);
				}
			}
		}
	}
}
