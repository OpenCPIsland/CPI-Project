using System;
using System.Collections.Generic;
using System.Linq;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public static class Menus
	{
		private static EditorWindow tempWindow;

		private static Rect tempRect;

		private static FsmTransition targetTransition;

		public static GUIContent FormatItem(string itemPath)
		{
			itemPath = itemPath.Replace(" /", "/");
			itemPath = itemPath.TrimStart('/');
			return new GUIContent(itemPath);
		}

		public static GenericMenu AddColorMenu(GenericMenu menu, string root, int selectedColorIndex, GenericMenu.MenuFunction2 function)
		{
			root = MakeMenuRoot(root);
			for (int i = 0; i < 8; i++)
			{
				string text = PlayMakerPrefs.ColorNames[i];
				menu.AddItem(new GUIContent(root + text), selectedColorIndex == i, function, i);
			}
			menu.AddSeparator(root);
			for (int j = 8; j < 24; j++)
			{
				string text2 = PlayMakerPrefs.ColorNames[j];
				if (!string.IsNullOrEmpty(text2))
				{
					menu.AddItem(new GUIContent(root + text2), selectedColorIndex == j, function, j);
				}
			}
			return menu;
		}

		public static string MakeMenuRoot(string menuItem)
		{
			if (string.IsNullOrEmpty(menuItem))
			{
				return string.Empty;
			}
			if (menuItem[menuItem.Length - 1] != '/')
			{
				menuItem += "/";
			}
			return menuItem;
		}

		public static void AddCategorizedEventMenuItem(ref GenericMenu menu, string category, FsmEvent fsmEvent)
		{
			if (category != "")
			{
				category += "/";
			}
			menu.AddItem(new GUIContent(category + fsmEvent.Name), FsmEditor.SelectedTransition.FsmEvent == fsmEvent, FsmGraphView.ContextMenuSelectGlobalEvent, fsmEvent);
		}

		public static void ShowStateSelectionContextMenu()
		{
			FsmEditorGUILayout.GenerateStateSelectionMenu(FsmEditor.SelectedFsm).ShowAsContext();
		}

		public static void ShowStateSelectionMenu(Rect position)
		{
			FsmEditorGUILayout.GenerateStateSelectionMenu(FsmEditor.SelectedFsm).DropDown(position);
		}

		public static void ShowTransitionSelectionMenu()
		{
			ShowTransitionSelectionMenu(FsmEditor.SelectedState);
		}

		public static void ShowTransitionSelectionMenu(FsmState state)
		{
			if (state != null)
			{
				GenericMenu genericMenu = new GenericMenu();
				FsmTransition[] transitions = state.Transitions;
				foreach (FsmTransition fsmTransition in transitions)
				{
					genericMenu.AddItem(new GUIContent(fsmTransition.EventName), FsmEditor.SelectedTransition == fsmTransition, EditorCommands.SelectTransition, fsmTransition);
				}
				genericMenu.ShowAsContext();
			}
		}

		public static void ShowTransitionEventSelectionMenu(EditorWindow window, Fsm fsm, FsmTransition transition, Rect position)
		{
			tempWindow = window;
			GenericMenu genericMenu = new GenericMenu();
			AddTransitionEventSelectionMenuItems(genericMenu, "", fsm, transition, position);
			genericMenu.DropDown(position);
		}

		public static void AddTransitionEventSelectionMenuItems(GenericMenu menu, string subMenu, Fsm fsm, FsmTransition transition, Rect position)
		{
			if (menu != null && fsm != null && transition != null)
			{
				subMenu = MakeMenuRoot(subMenu);
				tempRect = position;
				targetTransition = transition;
				menu.AddItem(new GUIContent(Strings.Label_None), transition.FsmEvent == null, DoClearTransitionEvent);
				AddFsmEventsMenu(menu, subMenu, fsm, transition.FsmEvent, DoSetTransitionEvent);
				menu.AddSeparator(subMenu);
				AddCustomEventsMenu(menu, subMenu, transition.FsmEvent, DoSetTransitionEvent);
				AddSystemEventsMenu(menu, subMenu, transition.FsmEvent, DoSetTransitionEvent);
				menu.AddSeparator(subMenu);
				menu.AddItem(new GUIContent(subMenu + Strings.Menu_New_Event), on: false, OpenNewEventWindow, transition);
			}
		}

		public static GenericMenu AddEventListMenu(GenericMenu menu, string subMenu, IEnumerable<FsmEvent> eventList, FsmEvent selectedEvent, GenericMenu.MenuFunction2 menuFunction)
		{
			subMenu = MakeMenuRoot(subMenu);
			string text = ((selectedEvent != null) ? selectedEvent.Name : "");
			if (eventList != null)
			{
				foreach (FsmEvent @event in eventList)
				{
					menu.AddItem(FormatItem(subMenu + @event.Name), text == @event.Name, menuFunction, @event);
				}
			}
			return menu;
		}

		public static GenericMenu AddFsmEventsMenu(GenericMenu menu, string subMenu, Fsm fsm, FsmEvent selectedEvent, GenericMenu.MenuFunction2 menuFunction)
		{
			subMenu = MakeMenuRoot(subMenu);
			menu = AddEventListMenu(menu, subMenu, new List<FsmEvent>((fsm != null) ? fsm.Events : new FsmEvent[0]), selectedEvent, menuFunction);
			return menu;
		}

		public static GenericMenu AddCustomEventsMenu(GenericMenu menu, string subMenu, FsmEvent selectedEvent, GenericMenu.MenuFunction2 menuFunction)
		{
			subMenu = MakeMenuRoot(subMenu);
			string text = ((selectedEvent != null) ? selectedEvent.Name : "");
			string text2 = MakeMenuRoot(subMenu + Strings.Menu_GraphView_CustomEvents);
			foreach (FsmEvent item in FsmEvent.EventList.OrderBy((FsmEvent o) => o.Name).ToList())
			{
				if (!item.IsSystemEvent)
				{
					menu.AddItem(FormatItem(text2 + item.Name), text == item.Name, menuFunction, item);
				}
			}
			return menu;
		}

		public static GenericMenu AddSystemEventsMenu(GenericMenu menu, string subMenu, FsmEvent selectedEvent, GenericMenu.MenuFunction2 menuFunction)
		{
			subMenu = MakeMenuRoot(subMenu);
			string text = ((selectedEvent != null) ? selectedEvent.Name : "");
			foreach (FsmEvent item in FsmEvent.EventList.OrderBy((FsmEvent o) => o.Name).ToList())
			{
				if (item.IsSystemEvent && item != FsmEvent.Finished && (FsmEditorSettings.UseLegacyNetworking || !item.IsLegacyNetworkEvent))
				{
					menu.AddItem(new GUIContent(subMenu + item.Path + item.Name), text == item.Name, menuFunction, item);
				}
			}
			return menu;
		}

		private static void OpenNewEventWindow(object userdata)
		{
			if (userdata is FsmTransition)
			{
				tempRect.x += tempWindow.position.x;
				tempRect.y += tempWindow.position.y;
				NewEventWindow newEventWindow = NewEventWindow.CreateDropdown(Strings.Menu_New_Event, tempRect, "");
				newEventWindow.EditCommited = (TextField.EditCommitedCallback)Delegate.Combine(newEventWindow.EditCommited, new TextField.EditCommitedCallback(DoSetTransitionNewEvent));
			}
		}

		private static void DoClearTransitionEvent()
		{
			EditorCommands.SetTransitionEvent(targetTransition, null);
		}

		private static void DoSetTransitionEvent(object userdata)
		{
			FsmEvent fsmEvent = userdata as FsmEvent;
			EditorCommands.SetTransitionEvent(targetTransition, fsmEvent);
		}

		private static void DoSetTransitionNewEvent(TextField textField)
		{
			if (!string.IsNullOrEmpty(textField.Text))
			{
				EditorCommands.SetTransitionNewEvent(targetTransition, textField.Text);
			}
		}

		public static GenericMenu AddVariableUsedByItems(GenericMenu menu, NamedVariable variable, string rootItem = "")
		{
			List<FsmInfo> variableUsageList = FsmSearch.GetVariableUsageList(FsmEditor.SelectedFsm, variable);
			if (variableUsageList.Count == 0)
			{
				menu.AddDisabledItem(new GUIContent(Strings.Menu_Unused_Variable));
			}
			else
			{
				foreach (FsmInfo item in variableUsageList)
				{
					if (item.IsValid())
					{
						menu.AddItem(new GUIContent(rootItem + item.AsMenuItemShort()), FsmEditor.SelectedState == item.state, FsmInfo.SelectFsmInfo, item);
					}
				}
			}
			return menu;
		}

		public static GenericMenu TemplateUsageInFsmMenu(Fsm fsm, FsmTemplate template, GenericMenu appendToMenu = null)
		{
			GenericMenu genericMenu = appendToMenu ?? new GenericMenu();
			if (fsm == null || template == null)
			{
				return genericMenu;
			}
			List<FsmInfo> templateUsageList = FsmSearch.GetSearch(fsm).GetTemplateUsageList(template);
			if (templateUsageList.Count > 0)
			{
				foreach (FsmInfo item in templateUsageList)
				{
					if (!string.IsNullOrEmpty(item.stateName))
					{
						genericMenu.AddItem(new GUIContent("Find.../" + item.AsMenuItemShort()), on: false, FsmInfo.SelectFsmInfo, item);
					}
				}
			}
			else
			{
				genericMenu.AddDisabledItem(new GUIContent(Strings.Menu_Template_not_used_in_FSM));
			}
			genericMenu.AddItem(new GUIContent(Strings.Menu_Select_Template), on: false, SelectFsm, template.fsm);
			genericMenu.AddSeparator("");
			genericMenu.AddItem(new GUIContent(Strings.Menu_Find_in_Template_Browser), on: false, FindTemplateInBrowser, template);
			return genericMenu;
		}

		public static void ShowAddFsmContextMenu()
		{
			GenericMenu genericMenu = new GenericMenu();
			AddNewFsmMenuItems(genericMenu);
			genericMenu.ShowAsContext();
		}

		public static void ShowFsmOwnerSelectionMenu()
		{
			GetFsmOwnerSelectionMenu().ShowAsContext();
		}

		public static void ShowFsmOwnerSelectionDropdownMenu(Rect buttonArea)
		{
			GetFsmOwnerSelectionMenu().DropDown(buttonArea);
		}

		private static GenericMenu GetFsmOwnerSelectionMenu()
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
			GenericMenu genericMenu = new GenericMenu();
			if (list.Count > 500)
			{
				genericMenu.AddDisabledItem(new GUIContent(Strings.Hint_Select_a_GameObject));
			}
			else
			{
				Dictionary<GameObject, string> dictionary = new Dictionary<GameObject, string>();
				List<string> list2 = new List<string>();
				string seperator = ((sortedFsmList.Count > 50) ? "/" : "> ");
				foreach (GameObject item2 in list)
				{
					if (!(item2 == null) && (!flag || currentPrefabStage.IsPartOfPrefabContents(item2)))
					{
						string text = Labels.GenerateUniqueLabel(list2, FsmUtility.GetFullPath(item2, seperator));
						if (FsmPrefabs.IsPrefab(item2))
						{
							text = "ΩPrefabs/" + text;
						}
						list2.Add(text);
						dictionary.Add(item2, text);
					}
				}
				foreach (KeyValuePair<GameObject, string> item3 in dictionary.OrderBy((KeyValuePair<GameObject, string> pair) =>
				{
					KeyValuePair<GameObject, string> keyValuePair = pair;
					return keyValuePair.Value;
				}))
				{
					GameObject key = item3.Key;
					string text2 = item3.Value.Replace("Ω", "");
					genericMenu.AddItem(new GUIContent(text2), FsmEditor.Selection.ActiveFsmGameObject == key, DoSelectGameObject, key);
				}
			}
			AddTemplateItems(genericMenu, "Templates", DoSelectTemplate);
			return genericMenu;
		}

		private static void DoSelectGameObject(object userdata)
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

		private static void DoSelectTemplate(object userdata)
		{
			FsmTemplate fsmTemplate = userdata as FsmTemplate;
			if (!(fsmTemplate == null))
			{
				FsmEditor.SelectFsm(fsmTemplate.fsm);
			}
		}

		public static void ShowGameObjectFsmSelectionMenu()
		{
			GetGameObjectFsmSelectionMenu().ShowAsContext();
		}

		public static void ShowGameObjectFsmSelectionDropdownMenu(Rect buttonArea)
		{
			GetGameObjectFsmSelectionMenu().DropDown(buttonArea);
		}

		public static GenericMenu GetGameObjectFsmSelectionMenu()
		{
			GenericMenu genericMenu = new GenericMenu();
			if (FsmEditor.Selection.ActiveFsmGameObject != null)
			{
				List<Fsm> list = new List<Fsm>();
				foreach (Fsm sortedFsm in FsmEditor.SortedFsmList)
				{
					if (sortedFsm.GameObject == FsmEditor.Selection.ActiveFsmGameObject)
					{
						list.Add(sortedFsm);
					}
				}
				if (list.Count == 0)
				{
					genericMenu.AddDisabledItem(new GUIContent(Strings.Label_None));
				}
				else
				{
					foreach (Fsm item in list)
					{
						string fsmLabel = Labels.GetFsmLabel(item);
						genericMenu.AddItem(new GUIContent(fsmLabel), FsmEditor.SelectedFsm == item, FsmEditor.SelectFsm, item);
					}
				}
				genericMenu.AddSeparator(string.Empty);
				if (FsmEditor.SelectedFsm != null)
				{
					List<FsmTemplate> usedTemplates = FsmSearch.GetSearch(FsmEditor.SelectedFsm).GetUsedTemplates();
					if (usedTemplates.Count > 0)
					{
						string text = "Templates Used in Selected FSM/";
						foreach (FsmTemplate item2 in usedTemplates)
						{
							genericMenu.AddItem(FormatItem(text + item2.Category + "/" + item2.name), on: false, FsmEditor.SelectFsm, item2.fsm);
						}
						genericMenu.AddSeparator(string.Empty);
					}
				}
			}
			if (FsmEditor.SelectedTemplate == null)
			{
				if (Selection.activeGameObject != null)
				{
					AddNewFsmMenuItems(genericMenu, "Add FSM/");
				}
				else
				{
					genericMenu.AddDisabledItem(new GUIContent("Add FSM"));
				}
			}
			else
			{
				genericMenu = TemplateUsageMenu(FsmEditor.SelectedTemplate);
			}
			return genericMenu;
		}

		public static void AddNewFsmMenuItems(GenericMenu menu, string subMenu = "")
		{
			if (!(Selection.activeGameObject == null) && !(FsmEditor.SelectedTemplate != null))
			{
				subMenu = MakeMenuRoot(subMenu);
				menu.AddItem(new GUIContent(subMenu + "New FSM"), on: false, FsmBuilder.AddFsmToSelected);
				if (FsmEditor.Clipboard.CanPaste())
				{
					menu.AddItem(new GUIContent(subMenu + "Paste FSM"), on: false, EditorCommands.PasteFsm);
				}
				else
				{
					menu.AddDisabledItem(new GUIContent(subMenu + "Paste FSM"));
				}
				AddTemplateItems(menu, subMenu + Strings.Command_Paste_Template + "/", EditorCommands.AddTemplateToSelected);
				AddTemplateItems(menu, subMenu + Strings.Label_Use_Template + "/", EditorCommands.AddFsmAndUseTemplateWithSelected);
			}
		}

		private static void SelectFsm(object userdata)
		{
			if (userdata is Fsm fsm)
			{
				if (!FsmEditor.IsOpen)
				{
					FsmEditor.Open(fsm);
				}
				else
				{
					FsmEditor.SelectFsm(fsm);
				}
			}
		}

		public static GenericMenu TemplateUsageMenu(FsmTemplate template, bool findInBrowser = true, GenericMenu appendToMenu = null)
		{
			GenericMenu genericMenu = appendToMenu ?? new GenericMenu();
			List<FsmInfo> templateAllUsageList = FsmSearch.GetTemplateAllUsageList(template);
			if (templateAllUsageList.Count > 0)
			{
				foreach (FsmInfo item in templateAllUsageList)
				{
					string text = "Used In Scene/";
					if ((bool)item.fsm.UsedInTemplate)
					{
						text = "Used In Templates/";
					}
					else if (FsmPrefabs.IsPrefab(item.fsm))
					{
						text = "Used In Prefabs/";
					}
					genericMenu.AddItem(new GUIContent(text + item.AsMenuItem(flat: true, includeField: false)), on: false, FsmInfo.SelectFsmInfo, item);
				}
			}
			else
			{
				genericMenu.AddDisabledItem(new GUIContent(Strings.Menu_Template_Not_Used));
			}
			if (findInBrowser)
			{
				genericMenu.AddSeparator("");
				genericMenu.AddItem(new GUIContent(Strings.Menu_Find_in_Template_Browser), on: false, FindTemplateInBrowser, template);
			}
			return genericMenu;
		}

		public static GenericMenu AddTemplateItems(GenericMenu menu, string subMenu, GenericMenu.MenuFunction2 function)
		{
			subMenu = MakeMenuRoot(subMenu);
			subMenu += "{0}/{1}";
			Templates.InitList();
			foreach (string category in Templates.Categories)
			{
				foreach (FsmTemplate item in Templates.GetTemplatesInCategory(category))
				{
					menu.AddItem(new GUIContent(string.Format(subMenu, category, item.name)), on: false, function, item);
				}
			}
			if (Templates.List.Count == 0)
			{
				menu.AddDisabledItem(new GUIContent(string.Format(subMenu, Strings.Menu_None, Strings.Menu_None)));
			}
			return menu;
		}

		private static void FindTemplateInBrowser(object userdata)
		{
			FsmTemplate fsmTemplate = userdata as FsmTemplate;
			if (fsmTemplate != null)
			{
				FsmEditor.OpenFsmTemplateWindow();
				FsmTemplateSelector.FindTemplateInBrowser(fsmTemplate);
			}
		}

		public static void SelectFsmInfo(object userdata)
		{
			if (userdata is FsmInfo fsmInfo)
			{
				fsmInfo.Select();
			}
		}

		public static GenericMenu GenerateEventSelectionMenu(GenericMenu.MenuFunction2 onSelect)
		{
			GenericMenu genericMenu = new GenericMenu();
			foreach (FsmEvent @event in FsmEvent.EventList)
			{
				genericMenu.AddItem(new GUIContent(@event.Name), on: false, onSelect, @event);
			}
			return genericMenu;
		}

		public static void DoEventSelectionContextMenu(GenericMenu.MenuFunction2 onSelect)
		{
			GenerateEventSelectionMenu(onSelect).ShowAsContext();
		}

		public static void DoEventUsageContextMenu(Fsm fsm, FsmEvent fsmEvent)
		{
			GenerateEventUsageContextMenu(fsm, fsmEvent).ShowAsContext();
		}

		public static GenericMenu GenerateEventUsageContextMenu(Fsm fsmOwner, FsmEvent fsmEvent)
		{
			FsmSearch.RefreshAll();
			GenericMenu genericMenu = new GenericMenu();
			if (fsmOwner == null || fsmEvent == null)
			{
				return genericMenu;
			}
			if (FsmSearch.GetEventUseCount(fsmOwner, fsmEvent.Name) == 0)
			{
				genericMenu.AddDisabledItem(new GUIContent(Strings.Menu_Unused_Event));
				return genericMenu;
			}
			List<FsmInfo> eventUsageList = FsmSearch.GetEventUsageList(fsmOwner, fsmEvent.Name);
			string text = MakeMenuRoot(Strings.Menu_Received_By);
			foreach (FsmInfo item in eventUsageList)
			{
				FsmState state = fsmOwner.GetState(item.stateName);
				if (state != null)
				{
					genericMenu.AddItem(new GUIContent(text + state.Name), FsmEditor.SelectedState == state, EditorCommands.SelectState, state);
				}
			}
			if (eventUsageList.Count == 0)
			{
				genericMenu.AddDisabledItem(new GUIContent(Strings.Menu_Received_By));
			}
			List<FsmInfo> list = new List<FsmInfo>();
			foreach (Fsm fsm in FsmEditor.FsmList)
			{
				foreach (FsmInfo eventSentBy in FsmSearch.GetSearch(fsm).GetEventSentByList(fsmEvent))
				{
					if (fsm == FsmEditor.SelectedFsm)
					{
						list.Add(eventSentBy);
					}
					else if (eventSentBy.eventTarget != null && eventSentBy.eventTarget.target != FsmEventTarget.EventTarget.Self)
					{
						list.Add(eventSentBy);
					}
				}
			}
			if (list.Count == 0)
			{
				genericMenu.AddDisabledItem(new GUIContent(Strings.Menu_Sent_By));
			}
			else
			{
				string text2 = MakeMenuRoot(Strings.Menu_GraphView_Sent_By);
				foreach (FsmInfo item2 in list)
				{
					if (item2.fsm == FsmEditor.SelectedFsm)
					{
						Labels.UpdateAutoName(item2.action);
						genericMenu.AddItem(new GUIContent(text2 + item2.state.Name + " : " + Labels.GetActionLabel(item2.action)), on: false, FsmInfo.SelectFsmInfo, item2);
					}
				}
				List<string> list2 = new List<string>();
				foreach (FsmInfo item3 in list)
				{
					if (item3.fsm != FsmEditor.SelectedFsm)
					{
						string label = text2 + Labels.GetFullStateLabel(item3.state) + " : " + Labels.GetActionLabel(item3.action);
						label = Labels.GenerateUniqueLabel(list2, label);
						list2.Add(label);
					}
					foreach (string item4 in list2)
					{
						genericMenu.AddItem(new GUIContent(item4), on: false, FsmInfo.SelectFsmInfo, item3);
					}
				}
			}
			return genericMenu;
		}
	}
}
