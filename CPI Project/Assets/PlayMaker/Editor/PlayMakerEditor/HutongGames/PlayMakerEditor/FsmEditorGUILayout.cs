using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class FsmEditorGUILayout
	{
		private static readonly Color lightDividerColor = new Color(1f, 1f, 1f, 0.25f);

		private static string password;

		public static void AutoLabelWidth()
		{
			AutoLabelWidth(FsmEditor.InspectorPanelWidth);
		}

		public static void AutoLabelWidth(float panelWidth)
		{
			EditorGUIUtility.labelWidth = Mathf.Max(150f, (panelWidth - 150f) / 2f);
		}

		public static float GetLabelWidth()
		{
			return Mathf.Max(146f, (FsmEditor.InspectorPanelWidth - 150f) / 2f);
		}

		public static float GetControlWidth()
		{
			return FsmEditor.InspectorPanelWidth - GetLabelWidth();
		}

		public static Rect GetControlRect(float height)
		{
			Rect rect = GUILayoutUtility.GetRect(FsmEditor.InspectorPanelWidth - 50f, height);
			float labelWidth = GetLabelWidth();
			rect.x += labelWidth + 10f;
			rect.width -= labelWidth + 35f;
			return rect;
		}

		public static void DrawHintText(string text, string hint, float yOffset = 0f)
		{
			if (string.IsNullOrEmpty(text) && Event.current.type == EventType.Repaint)
			{
				Rect lastRect = GUILayoutUtility.GetLastRect();
				lastRect.x += 2f;
				lastRect.y += yOffset;
				EditorGUI.BeginDisabledGroup(disabled: true);
				FsmEditorStyles.HintText.Draw(lastRect, hint);
				EditorGUI.EndDisabledGroup();
			}
		}

		public static int TableRow(GUIContent[] columnText, float[] columnWidths, bool selected, bool hasError, params GUILayoutOption[] layoutOptions)
		{
			int result = -1;
			float fixedHeight = FsmEditorStyles.TableRow.fixedHeight;
			Rect rect = GUILayoutUtility.GetRect(0f, 0f, fixedHeight, fixedHeight, layoutOptions);
			if (selected)
			{
				GUI.Box(rect, "", FsmEditorStyles.TableRowSelected);
			}
			if ((Event.current.type == EventType.Repaint) & hasError)
			{
				Rect rect2 = new Rect(rect);
				rect2.width = 14f;
				rect2.height = 14f;
				Rect position = rect2;
				position.x += 2f;
				position.y += 2f;
				GUI.DrawTexture(position, FsmEditorStyles.Errors);
			}
			rect.x += 18f;
			rect.width -= 18f;
			int num = 0;
			float num2 = rect.x;
			foreach (GUIContent content in columnText)
			{
				Rect rect2 = new Rect(rect);
				rect2.x = num2;
				rect2.width = rect.width * columnWidths[num];
				Rect position2 = rect2;
				GUI.Box(position2, content, selected ? FsmEditorStyles.TableRowTextSelected : FsmEditorStyles.TableRowText);
				bool enabled = GUI.enabled;
				GUI.enabled = true;
				if (Event.current.type == EventType.MouseDown && position2.Contains(Event.current.mousePosition))
				{
					result = num;
				}
				GUI.enabled = enabled;
				num2 += position2.width;
				num++;
			}
			return result;
		}

		public static GenericMenu GenerateFsmGameObjectSelectionMenu(bool hasAddFsmOption)
		{
			FsmEditor.RebuildFsmList();
			List<GameObject> list = new List<GameObject>();
			List<Fsm> sortedFsmList = FsmEditor.SortedFsmList;
			foreach (Fsm item in sortedFsmList)
			{
				if (!list.Contains(item.GameObject))
				{
					list.Add(item.GameObject);
				}
			}
			PrefabStage currentPrefabStage = PrefabStageUtility.GetCurrentPrefabStage();
			bool flag = currentPrefabStage != null;
			Dictionary<GameObject, string> dictionary = new Dictionary<GameObject, string>();
			List<string> list2 = new List<string>();
			string seperator = ((sortedFsmList.Count > 50) ? "/" : "> ");
			foreach (GameObject item2 in list)
			{
				if (!(item2 == null) && (!flag || currentPrefabStage.IsPartOfPrefabContents(item2)))
				{
					string text = Labels.GenerateUniqueLabel(list2, FsmUtility.GetFullPath(item2, seperator));
					if (PrefabUtility.IsPartOfPrefabAsset(item2))
					{
						text = "ΩPrefabs/" + text;
					}
					list2.Add(text);
					dictionary.Add(item2, text);
				}
			}
			IOrderedEnumerable<KeyValuePair<GameObject, string>> orderedEnumerable = dictionary.OrderBy((KeyValuePair<GameObject, string> pair) =>
			{
				KeyValuePair<GameObject, string> keyValuePair = pair;
				return keyValuePair.Value;
			});
			GenericMenu genericMenu = new GenericMenu();
			foreach (KeyValuePair<GameObject, string> item3 in orderedEnumerable)
			{
				GameObject key = item3.Key;
				string text2 = item3.Value.Replace("Ω", "");
				genericMenu.AddItem(new GUIContent(text2), FsmEditor.Selection.ActiveFsmGameObject == key, SelectGameObject, key);
			}
			if (hasAddFsmOption)
			{
				genericMenu.AddSeparator(string.Empty);
				if (Selection.activeGameObject != null && !EditorUtility.IsPersistent(Selection.activeGameObject))
				{
					string text3 = string.Format(Strings.Menu_Add_FSM_to__, Selection.activeGameObject.name);
					genericMenu.AddItem(new GUIContent(text3), on: false, FsmEditor.AddFsm);
				}
				else
				{
					genericMenu.AddDisabledItem(new GUIContent(Strings.Menu_Disabled_Add_FSM_to_selected_object));
				}
			}
			return genericMenu;
		}

		private static void SelectGameObject(object userdata)
		{
			GameObject gameObject = (GameObject)userdata;
			bool lockGraphView = FsmEditorSettings.LockGraphView;
			FsmEditorSettings.LockGraphView = false;
			if (EditorUtility.IsPersistent(gameObject))
			{
				FsmEditor.SelectPrefab(gameObject);
			}
			else
			{
				Selection.activeGameObject = gameObject;
			}
			FsmEditor.Instance.OnSelectionChange();
			FsmEditorSettings.LockGraphView = lockGraphView;
		}

		public static GenericMenu GenerateFsmSelectionMenu(bool includeAssets, bool hasAddFsmOption)
		{
			GenericMenu genericMenu = new GenericMenu();
			genericMenu.AddItem(new GUIContent(Strings.Menu_None_FSM), on: false, FsmEditor.SelectFsm, null);
			List<string> list = new List<string>();
			foreach (Fsm sortedFsm in FsmEditor.SortedFsmList)
			{
				if (sortedFsm != null && (includeAssets || !FsmPrefabs.IsPersistent(sortedFsm)))
				{
					string text = Labels.GenerateUniqueLabel(list, Labels.GetFullFsmLabel(sortedFsm));
					list.Add(text);
					genericMenu.AddItem(new GUIContent(text), on: false, FsmEditor.SelectFsm, sortedFsm);
				}
			}
			if (hasAddFsmOption)
			{
				genericMenu.AddSeparator(string.Empty);
				if (Selection.activeGameObject != null)
				{
					string text2 = string.Format(Strings.Menu_Add_FSM_to__, Selection.activeGameObject.name);
					genericMenu.AddItem(new GUIContent(text2), on: false, FsmEditor.AddFsm);
				}
				else
				{
					genericMenu.AddDisabledItem(new GUIContent(Strings.Menu_Disabled_Add_FSM_to_selected_object));
				}
			}
			return genericMenu;
		}

		public static GenericMenu GenerateStateSelectionMenu(Fsm fsm, string selectedState, GenericMenu.MenuFunction2 selectFunction)
		{
			GenericMenu genericMenu = new GenericMenu();
			bool flag = string.IsNullOrEmpty(selectedState);
			genericMenu.AddItem(new GUIContent(Strings.Menu_None_State), flag, selectFunction, null);
			FsmState[] states = fsm.States;
			foreach (FsmState fsmState in states)
			{
				flag = fsmState.Name == selectedState;
				genericMenu.AddItem(new GUIContent(fsmState.Name), flag, selectFunction, fsmState.Name);
			}
			return genericMenu;
		}

		public static GenericMenu GenerateStateSelectionMenu(Fsm fsm)
		{
			GenericMenu genericMenu = new GenericMenu();
			genericMenu.AddItem(new GUIContent("Open State Browser"), on: false, FsmEditor.OpenStateSelectorWindow);
			genericMenu.AddSeparator("");
			if (fsm != null)
			{
				foreach (FsmState item in fsm.States.OrderBy((FsmState o) => o.Name).ToList())
				{
					genericMenu.AddItem(new GUIContent(item.Name), on: false, FsmEditor.SelectStateFromMenu, item.Name);
				}
			}
			return genericMenu;
		}

		public static FsmEvent EventPopup(GUIContent label, List<FsmEvent> eventList, FsmEvent selectedEvent)
		{
			GUIContent[] eventNamesFromList = Events.GetEventNamesFromList(eventList);
			string text = selectedEvent?.Name;
			int selectedIndex = -1;
			int num = 0;
			GUIContent[] array = eventNamesFromList;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].text == text)
				{
					selectedIndex = num;
					break;
				}
				num++;
			}
			int num2 = EditorGUILayout.Popup(label, selectedIndex, eventNamesFromList);
			if (num2 > 0)
			{
				string text2 = eventNamesFromList[num2].text;
				foreach (FsmEvent @event in eventList)
				{
					if (@event.Name == text2)
					{
						return @event;
					}
				}
				return null;
			}
			return null;
		}

		public static string MethodNamePopup(GameObject gameobject, MonoBehaviour behaviour, int maxParameters, bool coroutinesOnly)
		{
			int indentLevel = EditorGUI.indentLevel;
			EditorGUI.indentLevel = 0;
			List<string> list = new List<string> { Strings.Label_None };
			if (gameobject != null)
			{
				if (behaviour == null)
				{
					MonoBehaviour[] components = gameobject.GetComponents<MonoBehaviour>();
					foreach (MonoBehaviour behaviour2 in components)
					{
						list.AddRange(GetMethodNames(behaviour2, maxParameters, coroutinesOnly));
					}
				}
				else
				{
					list.AddRange(GetMethodNames(behaviour, maxParameters, coroutinesOnly));
				}
			}
			int num = EditorGUILayout.Popup(-1, list.ToArray(), GUILayout.MaxWidth(20f));
			EditorGUI.indentLevel = indentLevel;
			if (num <= 0)
			{
				return "";
			}
			return list[num];
		}

		private static IEnumerable<string> GetMethodNames(MonoBehaviour behaviour, int maxParameters, bool coroutinesOnly)
		{
			List<string> list = new List<string> { Strings.Label_None };
			if (behaviour != null)
			{
				Type type = behaviour.GetType();
				while (type != typeof(MonoBehaviour) && type != null)
				{
					MethodInfo[] methods = type.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
					foreach (MethodInfo methodInfo in methods)
					{
						if (coroutinesOnly && methodInfo.ReturnType != typeof(IEnumerator))
						{
							continue;
						}
						string name = methodInfo.Name;
						switch (name)
						{
						case "Main":
						case "Start":
						case "Awake":
							continue;
						}
						ParameterInfo[] parameters = methodInfo.GetParameters();
						if (parameters.Length > maxParameters)
						{
							continue;
						}
						if (parameters.Length != 0)
						{
							if (TypeHelpers.IsSupportedParameterType(parameters[0].ParameterType))
							{
								list.Add(name);
							}
						}
						else
						{
							list.Add(name);
						}
					}
					type = type.BaseType;
				}
			}
			return list;
		}

		[Localizable(false)]
		public static string ParameterTypePopup(string label, string selectedTypeName)
		{
			string[] array = new string[16]
			{
				"None", "bool", "int", "float", "string", "Vector2", "Vector3", "Rect", "GameObject", "Material",
				"Texture", "Color", "Quaternion", "Object", "Enum", "Array"
			};
			int num = 0;
			int selectedIndex = 0;
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				if (array2[i] == selectedTypeName)
				{
					selectedIndex = num;
				}
				num++;
			}
			selectedIndex = EditorGUILayout.Popup(label, selectedIndex, array);
			if (selectedIndex == -1)
			{
				return Strings.Label_None;
			}
			return array[selectedIndex];
		}

		public static string ComponentNamePopup(GameObject gameObject, Type componentType)
		{
			int indentLevel = EditorGUI.indentLevel;
			EditorGUI.indentLevel = 0;
			UnityEngine.Component[] array = new UnityEngine.Component[0];
			if (gameObject != null)
			{
				array = gameObject.GetComponents(componentType);
			}
			List<string> list = new List<string> { Strings.Label_None };
			UnityEngine.Component[] array2 = array;
			foreach (UnityEngine.Component component in array2)
			{
				if (component != null)
				{
					list.Add(Labels.StripUnityEngineNamespace(component.GetType().ToString()));
				}
			}
			int num = EditorGUILayout.Popup(-1, list.ToArray(), GUILayout.MaxWidth(20f));
			EditorGUI.indentLevel = indentLevel;
			if (num <= 0)
			{
				return "";
			}
			return list[num];
		}

		public static string FsmEventListPopup()
		{
			int indentLevel = EditorGUI.indentLevel;
			EditorGUI.indentLevel = 0;
			List<string> list = new List<string>();
			foreach (FsmEvent @event in FsmEvent.EventList)
			{
				list.Add(@event.Name);
			}
			int num = EditorGUILayout.Popup(-1, list.ToArray(), GUILayout.MaxWidth(20f));
			EditorGUI.indentLevel = indentLevel;
			if (num <= 0)
			{
				return "";
			}
			return list[num];
		}

		public static string FsmEventPopup(GameObject gameObject, string fsmName)
		{
			int indentLevel = EditorGUI.indentLevel;
			EditorGUI.indentLevel = 0;
			List<string> list = new List<string> { Strings.Label_None };
			foreach (Fsm fsm in FsmEditor.FsmList)
			{
				if (fsm.GameObject == gameObject && fsm.Name == fsmName)
				{
					FsmEvent[] events = fsm.Events;
					foreach (FsmEvent fsmEvent in events)
					{
						list.Add(fsmEvent.Name);
					}
				}
			}
			int num = EditorGUILayout.Popup(-1, list.ToArray(), GUILayout.MaxWidth(20f));
			EditorGUI.indentLevel = indentLevel;
			if (num <= 0)
			{
				return "";
			}
			return list[num];
		}

		public static string ScriptListPopup()
		{
			int indentLevel = EditorGUI.indentLevel;
			EditorGUI.indentLevel = 0;
			string scriptName = Files.GetScriptName(EditorGUILayout.Popup(-1, Files.ScriptPopupNames, GUILayout.MaxWidth(20f)));
			EditorGUI.indentLevel = indentLevel;
			return scriptName;
		}

		public static AnimationState AnimationStatePopup(GUIContent label, AnimationState selectedAnimationState, GameObject gameObject)
		{
			List<AnimationState> list = new List<AnimationState>();
			string text = Strings.Label_None;
			if (gameObject != null)
			{
				Animation component = gameObject.GetComponent<Animation>();
				if (component != null)
				{
					foreach (AnimationState item in component)
					{
						list.Add(item);
					}
				}
				else
				{
					text = Strings.Error_Missing_Animation_Component;
				}
			}
			else
			{
				text = Strings.Label_Select_GameObject;
			}
			GUIContent[] array = new GUIContent[list.Count + 1];
			array[0] = new GUIContent(text);
			int selectedIndex = 0;
			for (int i = 0; i < list.Count; i++)
			{
				array[i + 1] = new GUIContent(list[i].name);
				if (selectedAnimationState == list[i])
				{
					selectedIndex = i + 1;
				}
			}
			selectedIndex = EditorGUILayout.Popup(label, selectedIndex, array);
			if (selectedIndex <= 0)
			{
				return null;
			}
			return list[selectedIndex - 1];
		}

		public static Behaviour BehaviorPopup(GUIContent label, Behaviour selectedBehavior, GameObject gameObject)
		{
			Behaviour[] array = new Behaviour[0];
			string text = Strings.Label_None;
			if (gameObject != null)
			{
				array = gameObject.GetComponents<Behaviour>();
			}
			else
			{
				text = Strings.Label_Select_GameObject;
			}
			GUIContent[] array2 = new GUIContent[array.Length + 1];
			array2[0] = new GUIContent(text);
			int selectedIndex = 0;
			for (int i = 0; i < array.Length; i++)
			{
				array2[i + 1] = new GUIContent(ObjectNames.GetInspectorTitle(array[i]));
				if (selectedBehavior == array[i])
				{
					selectedIndex = i + 1;
				}
			}
			selectedIndex = EditorGUILayout.Popup(label, selectedIndex, array2);
			if (selectedIndex <= 0)
			{
				return null;
			}
			return array[selectedIndex - 1];
		}

		public static MonoBehaviour BehaviorPopup(GUIContent label, MonoBehaviour selectedBehavior, GameObject gameObject)
		{
			MonoBehaviour[] array = new MonoBehaviour[0];
			string text = Strings.Label_None;
			if (gameObject != null)
			{
				array = gameObject.GetComponents<MonoBehaviour>();
			}
			else
			{
				text = Strings.Label_Select_GameObject;
			}
			GUIContent[] array2 = new GUIContent[array.Length + 1];
			array2[0] = new GUIContent(text);
			int selectedIndex = 0;
			for (int i = 0; i < array.Length; i++)
			{
				array2[i + 1] = new GUIContent(ObjectNames.GetInspectorTitle(array[i]));
				if (selectedBehavior == array[i])
				{
					selectedIndex = i + 1;
				}
			}
			selectedIndex = EditorGUILayout.Popup(label, selectedIndex, array2);
			if (selectedIndex <= 0)
			{
				return null;
			}
			return array[selectedIndex - 1];
		}

		public static bool BrowseButton(bool enabled, string tooltip)
		{
			EditorGUI.BeginDisabledGroup(!enabled);
			GUI.backgroundColor = Color.white;
			FsmEditorContent.PopupButton.tooltip = ((!DragAndDropManager.IsDragging) ? tooltip : null);
			bool result = GUILayout.Button(FsmEditorContent.PopupButton, FsmEditorStyles.MiniToggle);
			EditorGUI.EndDisabledGroup();
			return result;
		}

		public static bool ToolbarIconToggle(bool value, GUIContent content)
		{
			if (content?.image == null)
			{
				return false;
			}
			GUIStyle toolbarImageButton = FsmEditorStyles.ToolbarImageButton;
			int num = content.image.width;
			if (EditorGUIUtility.pixelsPerPoint > 1f)
			{
				num /= 2;
				num--;
			}
			return GUILayout.Toggle(value, content, toolbarImageButton, GUILayout.Width(num + toolbarImageButton.padding.horizontal));
		}

		public static bool ToolbarIconButton(GUIContent content)
		{
			if (content?.image == null)
			{
				return false;
			}
			GUIStyle toolbarImageButton = FsmEditorStyles.ToolbarImageButton;
			int num = content.image.width;
			if (EditorGUIUtility.pixelsPerPoint > 1f)
			{
				num /= 2;
				num--;
			}
			return GUILayout.Button(content, toolbarImageButton, GUILayout.Width(num + toolbarImageButton.padding.horizontal));
		}

		public static void DelayedStringProperty(GUIContent label, SerializedProperty property, params GUILayoutOption[] options)
		{
			Rect rect = GUILayoutUtility.GetRect(GUIContent.none, EditorStyles.textField, options);
			EditorGUI.BeginProperty(rect, label, property);
			EditorGUI.BeginChangeCheck();
			string stringValue = EditorGUI.DelayedTextField(rect, label, property.stringValue, FsmEditorStyles.TextAreaWithWordWrap);
			if (EditorGUI.EndChangeCheck())
			{
				property.stringValue = stringValue;
			}
			EditorGUI.EndProperty();
		}

		public static void TextFieldWithWordWrap(GUIContent label, SerializedProperty property, params GUILayoutOption[] options)
		{
			Rect rect = GUILayoutUtility.GetRect(GUIContent.none, EditorStyles.textField, options);
			EditorGUI.BeginProperty(rect, label, property);
			EditorGUI.BeginChangeCheck();
			string stringValue = EditorGUI.TextField(rect, label, property.stringValue, FsmEditorStyles.TextAreaWithWordWrap);
			if (EditorGUI.EndChangeCheck())
			{
				property.stringValue = stringValue;
			}
			EditorGUI.EndProperty();
		}

		public static void ControlsTitle(string title)
		{
			GUILayout.Space(4f);
			GUILayout.Label(title, EditorStyles.boldLabel);
			LightDivider();
			GUILayout.Space(4f);
		}

		public static void PrefixLabel(GUIContent label)
		{
			GUIStyle followingStyle = "Button";
			PrefixLabel(label, followingStyle);
		}

		public static void PrefixLabel(string text)
		{
			PrefixLabel(FsmEditorContent.TempContent(text));
		}

		public static void PrefixLabel(GUIContent label, GUIStyle followingStyle)
		{
			if (FsmEditorStyles.UsingFlatStyle)
			{
				EditorGUIUtility.labelWidth += 2f;
			}
			EditorGUILayout.PrefixLabel(label, followingStyle);
			if (FsmEditorStyles.UsingFlatStyle)
			{
				EditorGUIUtility.labelWidth -= 2f;
			}
		}

		public static void DisabledLabel(string text)
		{
			bool enabled = GUI.enabled;
			GUI.enabled = false;
			GUILayout.Label(text);
			GUI.enabled = enabled;
		}

		public static void CenteredDisabledLabel(string text)
		{
			bool enabled = GUI.enabled;
			GUI.enabled = false;
			GUILayout.Label(text, FsmEditorStyles.CenteredLabel);
			GUI.enabled = enabled;
		}

		public static string ScrollableTextAreaWithHint(ref Vector2 scrollPos, string text, string hint, params GUILayoutOption[] layoutOptions)
		{
			scrollPos = EditorGUILayout.BeginScrollView(scrollPos, layoutOptions);
			text = TextAreaWithHint(text, hint, GUILayout.ExpandHeight(expand: true));
			EditorGUILayout.EndScrollView();
			return text;
		}

		public static string TextAreaWithHint(string text, string hint, params GUILayoutOption[] layoutOptions)
		{
			text = EditorGUILayout.TextArea(text, FsmEditorStyles.TextAreaWithWordWrap, layoutOptions);
			DrawHintText(text, hint);
			return text;
		}

		public static string TextFieldWithHint(string text, string hint, params GUILayoutOption[] layoutOptions)
		{
			text = EditorGUILayout.TextField(text, layoutOptions);
			DrawHintText(text, hint);
			return text;
		}

		public static bool TextFieldButtonWithHint(string text, string hint, params GUILayoutOption[] layoutOptions)
		{
			bool flag = false;
			if (string.IsNullOrEmpty(text))
			{
				text = hint;
				Color textColor = EditorStyles.label.normal.textColor;
				textColor.a = 0.5f;
				GUIHelpers.BeginGuiContentColor(textColor);
				flag = true;
			}
			bool result = GUILayout.Button(text, EditorStyles.textField, layoutOptions);
			if (flag)
			{
				GUIHelpers.EndGuiContentColor();
			}
			return result;
		}

		public static bool LogLineFoldout(bool state, GUIContent label, Color color, bool UnityInspectorMode = false)
		{
			Color color2 = GUI.color;
			GUI.color = Color.white;
			Rect rect = GUILayoutUtility.GetRect(GUIContent.none, FsmEditorStyles.LogLineFoldoutBackground);
			Color backgroundColor = GUI.backgroundColor;
			GUI.backgroundColor = color;
			GUI.Box(rect, GUIContent.none, FsmEditorStyles.LogLineFoldoutBackground);
			GUI.backgroundColor = backgroundColor;
			bool changed = GUI.changed;
			bool flag = state;
			if (Event.current.type == EventType.MouseDown && rect.Contains(Event.current.mousePosition))
			{
				Event.current.Use();
				flag = !state;
			}
			if (!FsmEditorStyles.UsingFlatStyle)
			{
				rect.y += 3f;
			}
			if (UnityInspectorMode)
			{
				rect.x += 12f;
				rect.width -= 12f;
			}
			EditorGUI.Foldout(rect, flag, label, FsmEditorStyles.LogLineFoldout);
			if (flag != state && Application.isPlaying)
			{
				GUI.changed = changed;
			}
			if (flag)
			{
				GUILayout.Space(2f);
			}
			GUI.color = color2;
			return flag;
		}

		public static void SectionHeader(GUIContent label, bool UnityInspectorMode = false)
		{
			Rect rect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none, GUILayout.Height(26f));
			if (UnityInspectorMode)
			{
				rect.x -= 4f;
				rect.width += 4f;
			}
			if (Event.current.type == EventType.Repaint)
			{
				GUI.Box(rect, label, FsmEditorStyles.SectionHeader);
			}
		}

		public static Rect DrawSectionHeaderBackground(bool UnityInspectorMode = false)
		{
			Rect rect = GUILayoutUtility.GetRect(GUIContent.none, GUIStyle.none, GUILayout.Height(26f));
			if (UnityInspectorMode)
			{
				rect.x -= 4f;
				rect.width += 4f;
			}
			if (Event.current.type == EventType.Repaint)
			{
				FsmEditorStyles.SectionHeader.Draw(rect);
			}
			return rect;
		}

		public static bool SectionFoldout(bool state, GUIContent label, bool UnityInspectorMode = false)
		{
			bool enabled = GUI.enabled;
			GUI.enabled = true;
			Rect rect = GUILayoutUtility.GetRect(GUIContent.none, FsmEditorStyles.SectionHeader);
			GUI.Box(rect, GUIContent.none, FsmEditorStyles.SectionHeader);
			bool changed = GUI.changed;
			bool flag = state;
			if (Event.current.type == EventType.MouseDown && rect.Contains(Event.current.mousePosition))
			{
				Event.current.Use();
				flag = !state;
			}
			if (!GUIHelpers.IsHidpi)
			{
				rect.y += 3f;
			}
			if (UnityInspectorMode)
			{
				rect.x += 12f;
				rect.width -= 12f;
			}
			EditorGUI.Foldout(rect, flag, label, FsmEditorStyles.CategoryFoldout);
			if (flag != state && Application.isPlaying)
			{
				GUI.changed = changed;
			}
			if (flag)
			{
				GUILayout.Space(2f);
			}
			GUI.enabled = enabled;
			return flag;
		}

		public static bool CategoryFoldout(bool state, GUIContent label)
		{
			bool changed = GUI.changed;
			bool flag = EditorGUILayout.Foldout(state, label, FsmEditorStyles.CategoryFoldout);
			if (flag != state)
			{
				if (!Application.isPlaying)
				{
					GUI.changed = true;
					return flag;
				}
				GUI.changed = changed;
			}
			return flag;
		}

		public static bool BoldFoldout(bool state, GUIContent content)
		{
			Divider();
			return EditorGUILayout.Foldout(state, content, FsmEditorStyles.BoldFoldout);
		}

		public static bool ActionFoldout(bool isOpen)
		{
			bool enabled = GUI.enabled;
			if (!enabled && !FsmEditor.SelectedFsmIsPrefabInstance())
			{
				GUI.enabled = true;
			}
			bool result = GUILayout.Toggle(isOpen, "", FsmEditorStyles.ActionFoldout);
			GUI.enabled = enabled;
			return result;
		}

		public static bool CategoryFoldout(bool isOpen, string label, bool isSelected)
		{
			GUIStyle style = (isSelected ? FsmEditorStyles.ActionTitleSelected : FsmEditorStyles.ActionTitle);
			GUILayout.BeginHorizontal();
			isOpen = EditorGUILayout.Foldout(isOpen, GUIContent.none);
			GUILayout.Space(-42f);
			EditorGUILayout.LabelField(label, style);
			GUILayout.FlexibleSpace();
			GUILayout.EndHorizontal();
			return isOpen;
		}

		public static bool DeleteButton()
		{
			FsmEditorContent.DeleteButton.tooltip = ((!DragAndDropManager.IsDragging) ? Strings.Command_Delete : null);
			return MiniButtonPadded(FsmEditorContent.DeleteButton);
		}

		public static bool ToolbarDeleteButton()
		{
			FsmEditorContent.DeleteButton.tooltip = ((!DragAndDropManager.IsDragging) ? Strings.Command_Delete : null);
			return GUILayout.Button(FsmEditorContent.DeleteButton, EditorStyles.toolbarButton, GUILayout.MaxWidth(24f));
		}

		public static bool ResetButton()
		{
			FsmEditorContent.ResetButton.tooltip = ((!DragAndDropManager.IsDragging) ? Strings.Command_Reset : null);
			return MiniButton(FsmEditorContent.ResetButton);
		}

		public static bool CenteredButton(string label, float width)
		{
			GUILayout.BeginHorizontal();
			GUILayout.FlexibleSpace();
			bool result = GUILayout.Button(label, GUILayout.Width(width));
			GUILayout.FlexibleSpace();
			GUILayout.EndHorizontal();
			return result;
		}

		public static bool CenteredButton(GUIContent label, float width)
		{
			GUILayout.BeginHorizontal();
			GUILayout.FlexibleSpace();
			bool result = GUILayout.Button(label, GUILayout.Width(width));
			GUILayout.FlexibleSpace();
			GUILayout.EndHorizontal();
			return result;
		}

		public static bool ButtonNoGuiChanged(GUIContent label, GUIStyle guiStyle, params GUILayoutOption[] layoutOptions)
		{
			bool changed = GUI.changed;
			bool result = GUILayout.Button(label, guiStyle, layoutOptions);
			GUI.changed = changed;
			return result;
		}

		public static bool ButtonNoGuiChanged(string label, GUIStyle guiStyle, params GUILayoutOption[] layoutOptions)
		{
			return ButtonNoGuiChanged(FsmEditorContent.TempContent(label), guiStyle, layoutOptions);
		}

		public static void DragHandle()
		{
			GUILayout.Box(GUIContent.none, FsmEditorStyles.DragHandle);
		}

		public static void SceneGizmoIcon(string tooltip = "")
		{
			FsmEditorContent.SceneGizmoIcon.tooltip = ((!DragAndDropManager.IsDragging) ? tooltip : null);
			GUILayout.Box(FsmEditorContent.SceneGizmoIcon, GUIStyle.none, GUILayout.Width(16f));
			GUILayout.Space(3f);
		}

		public static bool HelpButtonSmall(string tooltip)
		{
			FsmEditorContent.HelpButton.tooltip = ((!DragAndDropManager.IsDragging) ? tooltip : null);
			return GUILayout.Button(FsmEditorContent.HelpButton, GUIStyle.none, GUILayout.MaxWidth(18f));
		}

		public static bool HelpButton(string tooltip = "Online Help")
		{
			FsmEditorContent.HelpButton.tooltip = ((!DragAndDropManager.IsDragging) ? tooltip : null);
			bool result = GUILayout.Button(FsmEditorContent.HelpButton, GUIStyle.none, GUILayout.MaxWidth(18f));
			HighlighterHelper.FromGUILayout("Online Help");
			return result;
		}

		public static bool SettingsButton()
		{
			FsmEditorContent.SettingsButton.tooltip = ((!DragAndDropManager.IsDragging) ? Strings.SettingsButton_Tooltip : null);
			bool result = GUILayout.Button(FsmEditorContent.SettingsButton, GUIStyle.none, GUILayout.MaxWidth(20f));
			HighlighterHelper.FromGUILayout("Settings Menu");
			return result;
		}

		public static bool SettingsButtonPadded()
		{
			FsmEditorContent.SettingsButton.tooltip = ((!DragAndDropManager.IsDragging) ? Strings.SettingsButton_Tooltip : null);
			bool result = GUILayout.Button(FsmEditorContent.SettingsButton, "Label", GUILayout.MaxWidth(18f));
			HighlighterHelper.FromGUILayout("Settings Menu");
			return result;
		}

		public static bool ToolbarSettingsButton()
		{
			bool result = GUILayout.Button(FsmEditorContent.SettingsButton, FsmEditorStyles.ToolbarIconButton, GUILayout.ExpandWidth(expand: false));
			HighlighterHelper.FromGUILayout("Settings Menu");
			GUI.changed = false;
			return result;
		}

		public static bool LockButton(bool locked, string tooltip = "")
		{
			FsmEditorContent.SettingsButton.tooltip = ((!DragAndDropManager.IsDragging) ? "L" : null);
			bool result = GUILayout.Toggle(locked, GUIContent.none, FsmEditorStyles.LockButton);
			HighlighterHelper.FromGUILayout("Lock");
			GUILayout.Space(5f);
			return result;
		}

		public static GUIContent GetTooltipLabelContent(string labelText, string tooltip)
		{
			if (!DragAndDropManager.IsDragging)
			{
				return new GUIContent(labelText, tooltip);
			}
			return new GUIContent(labelText);
		}

		public static bool MiniButton(GUIContent content, params GUILayoutOption[] layoutOptions)
		{
			return GUILayout.Button(content, FsmEditorStyles.MiniButton, layoutOptions);
		}

		public static bool MiniButtonPadded(GUIContent content, params GUILayoutOption[] layoutOptions)
		{
			return GUILayout.Button(content, FsmEditorStyles.MiniButtonPadded, layoutOptions);
		}

		public static void ReadonlyTextField(string value, params GUILayoutOption[] layoutOptions)
		{
			GUIHelpers.BeginGuiBackgroundColor(Color.white);
			EditorGUI.BeginDisabledGroup(disabled: true);
			EditorGUILayout.TextField(value, layoutOptions);
			EditorGUI.EndDisabledGroup();
			GUIHelpers.EndGuiBackgroundColor();
		}

		public static void ReadonlyTextField(GUIContent label, float labelWidth, string value, params GUILayoutOption[] layoutOptions)
		{
			EditorGUILayout.BeginHorizontal();
			EditorGUILayout.LabelField(label, GUILayout.Width(labelWidth));
			ReadonlyTextField(value, layoutOptions);
			EditorGUILayout.EndHorizontal();
		}

		public static void ReadonlyTextField(GUIContent label, string value, params GUILayoutOption[] layoutOptions)
		{
			EditorGUI.BeginDisabledGroup(disabled: true);
			EditorGUILayout.TextField(label, value, layoutOptions);
			EditorGUI.EndDisabledGroup();
		}

		public static float FloatSlider(GUIContent label, float value, float minSliderValue, float maxSliderValue)
		{
			EditorGUILayout.BeginHorizontal();
			if (label != null && label != GUIContent.none)
			{
				EditorGUILayout.PrefixLabel(label);
			}
			EditorGUI.BeginChangeCheck();
			float num = GUILayout.HorizontalSlider(value, minSliderValue, maxSliderValue);
			if (EditorGUI.EndChangeCheck())
			{
				value = num;
			}
			value = EditorGUILayout.FloatField(value, GUILayout.MaxWidth(75f));
			EditorGUILayout.EndHorizontal();
			return value;
		}

		public static int IntSlider(GUIContent label, int value, int minSliderValue, int maxSliderValue)
		{
			EditorGUILayout.BeginHorizontal();
			if (label != null && label != GUIContent.none)
			{
				EditorGUILayout.PrefixLabel(label);
			}
			EditorGUI.BeginChangeCheck();
			float num = GUILayout.HorizontalSlider(value, minSliderValue, maxSliderValue);
			if (EditorGUI.EndChangeCheck())
			{
				value = (int)num;
			}
			value = EditorGUILayout.IntField(value, GUILayout.MaxWidth(75f));
			EditorGUILayout.EndHorizontal();
			return value;
		}

		public static int IntFieldWithButtons(GUIContent label, int value, int min, int max)
		{
			EditorGUILayout.BeginHorizontal();
			EditorGUILayout.PrefixLabel(label, EditorStyles.numberField);
			if (InlineButton("-"))
			{
				value--;
			}
			if (InlineButton("+"))
			{
				value++;
			}
			value = EditorGUILayout.IntField(value);
			EditorGUILayout.EndHorizontal();
			return Mathf.Clamp(value, min, max);
		}

		public static bool InlineButton(string label)
		{
			return GUILayout.Button(label, GUILayout.Width(20f), GUILayout.Height(EditorGUIUtility.singleLineHeight - 1f));
		}

		public static Quaternion QuaternionField(string label, Quaternion quaternion)
		{
			bool changed = GUI.changed;
			EditorGUI.BeginChangeCheck();
			Vector3 euler = EditorGUILayout.Vector3Field(label, quaternion.eulerAngles);
			if (EditorGUI.EndChangeCheck())
			{
				GUI.changed = true;
				return Quaternion.Euler(euler);
			}
			GUI.changed = changed;
			return quaternion;
		}

		public static bool RightAlignedToggle(GUIContent content, bool value)
		{
			EditorGUILayout.BeginHorizontal();
			GUILayout.Label(content, FsmEditorStyles.LabelWithWordWrap, GUILayout.MaxWidth(FsmEditor.InspectorPanelWidth - 30f));
			GUILayout.FlexibleSpace();
			bool result = EditorGUILayout.Toggle(value, GUILayout.MaxWidth(15f));
			EditorGUILayout.EndHorizontal();
			return result;
		}

		public static bool Toggle(bool state)
		{
			return GUILayout.Toggle(state, GUIContent.none, GUILayout.Width(14f));
		}

		public static void Divider(params GUILayoutOption[] layoutOptions)
		{
			GUILayout.Box(GUIContent.none, FsmEditorStyles.Divider, layoutOptions);
		}

		public static void PanelDivider(params GUILayoutOption[] layoutOptions)
		{
			if (!FsmEditorStyles.UsingFlatStyle)
			{
				Divider();
			}
			else
			{
				GUILayout.Space(2f);
			}
		}

		public static void LightDivider(params GUILayoutOption[] layoutOptions)
		{
			GUIHelpers.BeginGuiColor(lightDividerColor);
			GUILayout.Box(GUIContent.none, FsmEditorStyles.Divider, layoutOptions);
			GUIHelpers.EndGuiColor();
		}

		public static void LightDivider(string label, GUIStyle style = null, params GUILayoutOption[] layoutOptions)
		{
			LightDivider(layoutOptions);
			if (style != null)
			{
				GUILayout.Label(label, style);
			}
			else
			{
				GUILayout.Label(label);
			}
		}

		public static void LightDivider(GUIContent label, GUIStyle style = null, params GUILayoutOption[] layoutOptions)
		{
			LightDivider(layoutOptions);
			if (style != null)
			{
				GUILayout.Label(label, style);
			}
			else
			{
				GUILayout.Label(label);
			}
		}

		public static void SequenceDivider(params GUILayoutOption[] layoutOptions)
		{
			GUILayout.Box(GUIContent.none, FsmEditorStyles.DividerSequence, layoutOptions);
		}

		public static void UnlockFsmGUI(Fsm fsm)
		{
			if (fsm != null && fsm.Locked)
			{
				EditorGUILayout.HelpBox(Strings.Label_This_FSM_is_Locked, MessageType.Info);
				GUILayout.BeginHorizontal();
				password = EditorGUILayout.TextField(password);
				if (GUILayout.Button(Strings.Label_Unlock, GUILayout.MaxWidth(60f)))
				{
					UnlockFSM(fsm);
				}
				GUILayout.EndHorizontal();
			}
		}

		public static void LockFsmGUI(Fsm fsm)
		{
			if (!fsm.Locked)
			{
				Divider();
				GUILayout.BeginHorizontal();
				GUILayout.Label(Strings.Label_Password, GUILayout.MaxWidth(70f));
				password = EditorGUILayout.TextField(password);
				if (GUILayout.Button(FsmEditorContent.LockFsmButton, FsmEditorStyles.InlineButton, GUILayout.MaxWidth(60f)))
				{
					LockFSM(fsm);
				}
				GUILayout.EndHorizontal();
			}
		}

		public static void UnlockFSM(Fsm fsm)
		{
			fsm.Unlock(Md5Sum(password));
			if (fsm.Locked)
			{
				Dialogs.OkDialog(Strings.Dialog_UnlockFSM_Wrong_Password);
			}
			else
			{
				FsmEditor.SetFsmDirty(fsm, errorCheck: false);
			}
		}

		public static void LockFSM(Fsm fsm)
		{
			fsm.Lock(Md5Sum(password));
			password = string.Empty;
			FsmEditor.SetFsmDirty(fsm, errorCheck: false);
		}

		[Localizable(false)]
		private static string Md5Sum(string strToEncrypt)
		{
			byte[] bytes = new UTF8Encoding().GetBytes(strToEncrypt + "pudding");
			byte[] array = new MD5CryptoServiceProvider().ComputeHash(bytes);
			string text = "";
			for (int i = 0; i < array.Length; i++)
			{
				text += Convert.ToString(array[i], 16).PadLeft(2, '0');
			}
			return text.PadLeft(32, '0');
		}

		public static void ToolWindowLargeTitle(EditorWindow window, string title)
		{
			GUI.Box(new Rect(0f, 0f, window.position.width, 42f), title, FsmEditorStyles.LargeTitleWithLogo);
			GUILayoutUtility.GetRect(window.position.width, 42f);
		}

		public static void PlaymakerHeader(EditorWindow window)
		{
			GUI.Box(new Rect(0f, 0f, window.position.width, 60f), "", FsmEditorStyles.PlaymakerHeader);
			GUILayoutUtility.GetRect(window.position.width, 60f);
		}

		public static bool ToolWindowsCommonGUI(EditorWindow window)
		{
			if (FsmEditor.Instance == null)
			{
				GUILayout.Label("This tool window needs the main PlayMaker Editor...");
				return false;
			}
			if (DoToolWindowsDisabledGUI())
			{
				return false;
			}
			if (EditorApplication.isCompiling)
			{
				GUI.enabled = false;
			}
			FsmEditorStyles.Init();
			if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.F1)
			{
				EditorCommands.ToggleShowHints();
				return false;
			}
			EditorGUI.indentLevel = 0;
			return true;
		}

		private static bool DoToolWindowsDisabledGUI()
		{
			if (DoEditorDisabledGUI())
			{
				return true;
			}
			if (EditorApplication.isPlaying && FsmEditorSettings.DisableToolWindowsWhenPlaying)
			{
				GUILayout.Label(Strings.Label_Tool_Windows_disabled_when_playing);
				FsmEditorSettings.DisableToolWindowsWhenPlaying = !GUILayout.Toggle(!FsmEditorSettings.DisableToolWindowsWhenPlaying, Strings.Label_Enable_Tool_Windows_When_Playing);
				if (GUI.changed)
				{
					FsmEditorSettings.SaveSettings();
				}
				return FsmEditorSettings.DisableToolWindowsWhenPlaying;
			}
			return false;
		}

		public static bool DoEditorDisabledGUI()
		{
			if (EditorApplication.isPlaying && FsmEditorSettings.DisableEditorWhenPlaying)
			{
				GUILayout.Label(Strings.Label_Editor_disabled_when_playing);
				FsmEditorSettings.DisableEditorWhenPlaying = !GUILayout.Toggle(!FsmEditorSettings.DisableEditorWhenPlaying, Strings.Label_Enable_Editor_When_Playing);
				if (GUI.changed)
				{
					FsmEditorSettings.SaveSettings();
				}
				return FsmEditorSettings.DisableEditorWhenPlaying;
			}
			return false;
		}

		public static bool ClickableEmptySpace()
		{
			GUILayout.BeginVertical();
			GUILayout.Space(20f);
			GUILayout.FlexibleSpace();
			GUILayout.EndVertical();
			EventType type = Event.current.type;
			if (type == EventType.MouseDown || type == EventType.ContextClick)
			{
				return GUILayoutUtility.GetLastRect().Contains(Event.current.mousePosition);
			}
			return false;
		}

		public static void Spacer(int num = 1)
		{
			GUILayout.Space(5 * num);
		}
	}
}
