using System;
using HutongGames.Editor;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	[Serializable]
	public class InspectorPanel
	{
		private PixelCache _pixelCache;

		private static string[] _inspectorModeLabels;

		private static bool expandPrefabInfo = true;

		private Rect errorBox = new Rect(90f, 0f, 20f, 20f);

		private static readonly Rect prefabInfoFoldout = new Rect(4f, 24f, 20f, 20f);

		private static readonly Rect prefabInfoFoldoutOpen = new Rect(6f, 21f, 20f, 20f);

		private static readonly float prefabFoldoutSpacer = 18f;

		private int mouseOverTab = -1;

		private double mouseOverStartTime;

		private static bool disableEditing;

		private static Vector2 prefabIconSize = new Vector2(64f, 64f);

		private PixelCache pixelCache => _pixelCache ?? (_pixelCache = new PixelCache(FsmEditor.Window));

		public Rect View { get; private set; }

		public InspectorMode Mode { get; private set; }

		private static string[] inspectorModeLabels
		{
			get
			{
				if (_inspectorModeLabels == null)
				{
					InitLabels();
				}
				return _inspectorModeLabels;
			}
		}

		public static void InitLabels()
		{
			_inspectorModeLabels = new string[4]
			{
				Strings.FSM,
				Strings.Label_State,
				Strings.Label_Events,
				Strings.Label_Variables
			};
		}

		public void Init()
		{
			InitLabels();
			RestoreSettings();
		}

		public void RestoreSettings()
		{
			InspectorMode inspectorMode = (InspectorMode)EditorPrefs.GetInt(EditorPrefStrings.InspectorMode, 0);
			SetMode((inspectorMode == InspectorMode.Watermarks) ? InspectorMode.StateInspector : inspectorMode);
			expandPrefabInfo = EditorPrefs.GetBool("PlayMaker.ExpandPrefabInfo", defaultValue: true);
		}

		public void ResetView()
		{
			if (FsmEditorSettings.UsePixelCaching)
			{
				InvalidatePixelCache();
			}
			switch (Mode)
			{
			case InspectorMode.FsmInspector:
				FsmEditor.FsmInspector.Reset();
				FsmEditor.UpdateFsmInfo();
				break;
			case InspectorMode.StateInspector:
				FsmEditor.StateInspector.Reset();
				break;
			case InspectorMode.EventManager:
				FsmEditor.EventsManager.Reset();
				break;
			case InspectorMode.VariableManager:
				FsmEditor.VariablesManager.Reset();
				FsmEditor.UpdateFsmInfo();
				break;
			case InspectorMode.Watermarks:
				WatermarkSelector.ResetSelection();
				break;
			case InspectorMode.Preferences:
				break;
			}
		}

		public void SetMode(InspectorMode mode)
		{
			if (Mode != mode)
			{
				FsmEditor.DoDirtyFsmPrefab();
				EditorPrefs.SetInt(EditorPrefStrings.InspectorMode, (int)mode);
				Keyboard.ResetFocus();
				EndMode(Mode);
				Mode = mode;
				ResetView();
				switch (Mode)
				{
				case InspectorMode.StateInspector:
					StateInspector.Init();
					break;
				case InspectorMode.Watermarks:
					WatermarkSelector.Init();
					break;
				case InspectorMode.Preferences:
					FsmEditorSettings.LoadCategory();
					break;
				}
				FsmEditor.InvalidatePixelCache();
				FsmEditor.Repaint(instant: true);
			}
		}

		private void EndMode(InspectorMode mode)
		{
			if (mode == InspectorMode.StateInspector)
			{
				StateInspector.Close();
			}
		}

		public void OnGUI(Rect area)
		{
			View = area;
			if (!FsmEditorSettings.UsePixelCaching || !pixelCache.Draw(area))
			{
				EditorGUI.indentLevel = 0;
				FsmEditorGUILayout.AutoLabelWidth();
				HighlighterHelper.BeginArea(area);
				if (EditorApplication.isPlaying && FsmEditorSettings.DisableInspectorWhenPlaying)
				{
					DoDisabledAtRuntimeGUI();
				}
				else
				{
					DoInspectorPanelGUI(area);
				}
				HighlighterHelper.EndArea();
				if (FsmEditorSettings.UsePixelCaching && Event.current.type == EventType.Repaint)
				{
					bool canCapture = (!Application.isPlaying && FsmEditor.GraphView.IsDragging) || !FsmEditor.MouseOverInspector;
					pixelCache.OnRepaint(area, canCapture);
				}
			}
		}

		public static bool DoUsesTemplateUI()
		{
			if (Application.isPlaying || !FsmEditor.SelectedFsmUsesTemplate)
			{
				return false;
			}
			bool enabled = GUI.enabled;
			GUI.enabled = true;
			if (GUILayout.Button("Uses Template. Click to Edit Template.", FsmEditorStyles.HintBox))
			{
				FsmEditor.SelectFsm(FsmEditor.SelectedFsmComponent.FsmTemplate);
			}
			GUI.enabled = enabled;
			return true;
		}

		public void Update()
		{
			if (FsmEditor.Instance != null && (!EditorApplication.isPlaying || !FsmEditorSettings.DisableInspectorWhenPlaying))
			{
				if (Mode == InspectorMode.Watermarks && FsmEditor.SelectedFsm == null)
				{
					SetMode(InspectorMode.FsmInspector);
				}
				if (Mode == InspectorMode.StateInspector)
				{
					FsmEditor.StateInspector.Update();
				}
			}
		}

		public void InvalidatePixelCache()
		{
			if (pixelCache != null)
			{
				pixelCache.Invalidate();
			}
		}

		private void DoModeSelector()
		{
			errorBox.Set(FsmEditor.InspectorPanelWidth * 0.25f, 1f, 20f, 20f);
			if (FsmEditorStyles.UsingFlatStyle)
			{
				GUILayout.BeginHorizontal(FsmEditorStyles.Toolbar);
			}
			InspectorMode inspectorMode = (InspectorMode)GUILayout.Toolbar((int)Mode, inspectorModeLabels, FsmEditorStyles.ToolbarTab);
			if (inspectorMode != Mode)
			{
				SetMode(inspectorMode);
			}
			if (FsmErrorChecker.StateHasActionErrors(FsmEditor.SelectedState))
			{
				FsmEditorContent.ErrorIcon.tooltip = FsmErrorChecker.GetStateErrors(FsmEditor.SelectedState);
				GUI.Box(errorBox, FsmEditorContent.ErrorIcon, FsmEditorStyles.InlineErrorIcon);
			}
			else
			{
				GUI.Box(errorBox, GUIContent.none, GUIStyle.none);
			}
			if (FsmEditorStyles.UsingFlatStyle)
			{
				GUILayout.EndHorizontal();
			}
			GUILayout.Space(1f);
			if (Event.current.type != EventType.DragUpdated)
			{
				return;
			}
			Vector2 mousePosition = Event.current.mousePosition;
			if (mousePosition.x > 0f && mousePosition.y > 0f && mousePosition.y < EditorStyles.toolbar.fixedHeight)
			{
				int num = Mathf.FloorToInt(4f * mousePosition.x / FsmEditor.InspectorPanelWidth);
				if (mouseOverTab != num)
				{
					mouseOverStartTime = EditorApplication.timeSinceStartup;
					mouseOverTab = num;
				}
				if (EditorApplication.timeSinceStartup - mouseOverStartTime > 0.5)
				{
					mouseOverStartTime = EditorApplication.timeSinceStartup;
					switch (num)
					{
					case 0:
						SetMode(InspectorMode.FsmInspector);
						GUIUtility.ExitGUI();
						break;
					case 1:
						SetMode(InspectorMode.StateInspector);
						GUIUtility.ExitGUI();
						break;
					case 2:
						SetMode(InspectorMode.EventManager);
						GUIUtility.ExitGUI();
						break;
					case 3:
						SetMode(InspectorMode.VariableManager);
						GUIUtility.ExitGUI();
						break;
					}
				}
			}
			else
			{
				mouseOverTab = -1;
			}
		}

		private void DoInspectorPanelGUI(Rect area)
		{
			DoModeSelector();
			if (Mode != InspectorMode.Preferences)
			{
				FsmEditorGUILayout.UnlockFsmGUI(FsmEditor.SelectedFsm);
				EditorGUI.BeginDisabledGroup(FsmEditor.SelectedFsm != null && FsmEditor.SelectedFsm.Locked);
			}
			switch (Mode)
			{
			case InspectorMode.StateInspector:
				if (!FsmEditor.SelectedFsmIsLocked)
				{
					BeginPrefabInstanceCheck();
					FsmEditor.StateInspector.OnGUI();
					EndPrefabInstanceCheck();
				}
				else
				{
					GUILayout.FlexibleSpace();
				}
				break;
			case InspectorMode.EventManager:
				if (!FsmEditor.SelectedFsmIsLocked)
				{
					BeginPrefabInstanceCheck();
					FsmEditor.EventsManager.OnGUI();
					EndPrefabInstanceCheck();
				}
				else
				{
					GUILayout.FlexibleSpace();
				}
				break;
			case InspectorMode.VariableManager:
				if (!FsmEditor.SelectedFsmIsLocked)
				{
					BeginPrefabInstanceCheck();
					FsmEditor.VariablesManager.OnGUI();
					EndPrefabInstanceCheck();
				}
				else
				{
					GUILayout.FlexibleSpace();
				}
				break;
			case InspectorMode.Preferences:
				FsmEditorSettings.OnGUI(area);
				break;
			case InspectorMode.Watermarks:
				WatermarkSelector.OnGUI();
				break;
			case InspectorMode.FsmInspector:
				BeginPrefabInstanceCheck();
				FsmEditor.FsmInspector.OnGUI(FsmEditor.SelectedFsm);
				EndPrefabInstanceCheck();
				break;
			}
			if (Mode != InspectorMode.Preferences)
			{
				EditorGUI.EndDisabledGroup();
			}
			DoBottomToolbar();
		}

		private static void DoDisabledAtRuntimeGUI()
		{
			GUILayout.BeginHorizontal(EditorStyles.toolbar);
			GUILayout.FlexibleSpace();
			GUILayout.EndHorizontal();
			GUILayout.Label(Strings.Hint_Inspector_disabled_when_playing);
			FsmEditorSettings.DisableInspectorWhenPlaying = !GUILayout.Toggle(!FsmEditorSettings.DisableInspectorWhenPlaying, Strings.Hint_Enable_inspector_when_playing);
			FsmEditorSettings.SaveSettingsIfGuiChanged();
		}

		private void DoBottomToolbar()
		{
			GUILayout.BeginHorizontal(FsmEditorStyles.ToolbarBottom);
			GUILayout.Space(2f);
			bool flag = GUILayout.Toggle(FsmEditorSettings.ShowHints, Strings.Command_Toggle_Hints, EditorStyles.toolbarButton, GUILayout.MaxWidth(100f));
			if (flag != FsmEditorSettings.ShowHints)
			{
				FsmEditorSettings.ShowHints = flag;
				FsmEditorSettings.SaveSettings();
				FsmEditor.RepaintAll();
			}
			if (GUILayout.Button(Strings.Command_Preferences, EditorStyles.toolbarButton, GUILayout.MinWidth(150f)))
			{
				SetMode(InspectorMode.Preferences);
			}
			GUILayout.EndHorizontal();
		}

		private static void DoApplyRevertControls()
		{
			BeginPrefabControls();
			DoPrefabSelectionControls();
			EditorGUI.BeginDisabledGroup(!FsmEditor.SelectedFsmIsModifiedPrefabInstance);
			if (GUILayout.Button("Overrides", EditorStyles.miniPullDown))
			{
				GenericMenu genericMenu = new GenericMenu();
				genericMenu.AddItem(new GUIContent("Revert All"), on: false, FsmPrefabs.Revert);
				genericMenu.AddItem(new GUIContent("Apply All"), on: false, FsmPrefabs.Apply);
				genericMenu.ShowAsContext();
			}
			EditorGUI.EndDisabledGroup();
			EndPrefabControls();
		}

		private static void DoApplyRevertAddedComponentControls()
		{
			BeginPrefabControls();
			GUILayout.Label("Prefab Override", GUILayout.Width(100f));
			if (GUILayout.Button(Strings.Label_Revert, EditorStyles.miniButton))
			{
				FsmPrefabs.RevertAddedComponent();
				GUIUtility.ExitGUI();
			}
			if (GUILayout.Button(Strings.Label_Apply, EditorStyles.miniButton))
			{
				FsmPrefabs.ApplyAddedComponent();
			}
			EndPrefabControls();
		}

		private static void BeginPrefabInstanceCheck()
		{
			if (!FsmEditorSettings.ConfirmEditingPrefabInstances || EditorApplication.isPlaying || FsmEditor.SelectedFsm == null)
			{
				EditorGUI.BeginDisabledGroup(disabled: false);
				return;
			}
			GUILayout.BeginVertical(FsmEditorStyles.TopBarBG);
			if (FsmEditor.SelectedFsmIsModifiedPrefabInstance)
			{
				PrefabInfoBox(FsmEditorContent.ModifiedPrefabLabel, FsmEditorStyles.InfoBox);
				EditorGUI.BeginDisabledGroup(disabled: false);
				DoApplyRevertControls();
				EndPrefabBox();
				return;
			}
			if (FsmEditor.SelectedFsmGameObject != null && PrefabUtility.IsPrefabAssetMissing(FsmEditor.SelectedFsmGameObject))
			{
				PrefabInfoBox(FsmEditorContent.PrefabWarning, FsmEditorStyles.InfoBox);
				EditorGUI.BeginDisabledGroup(disabled: false);
				DoPrefabMissingControls();
				EndPrefabBox();
				return;
			}
			if (FsmEditor.SelectedFsmIsAddedComponentOverride())
			{
				PrefabInfoBox(FsmEditorContent.AddedComponentOverrideLabel, FsmEditorStyles.InfoBox);
				EditorGUI.BeginDisabledGroup(disabled: false);
				DoApplyRevertAddedComponentControls();
				EndPrefabBox();
				return;
			}
			if (FsmEditor.EditingPrefabInstance())
			{
				PrefabInfoBox(FsmEditorContent.PrefabWarning, FsmEditorStyles.InfoBox);
				DoApplyRevertControls();
				EndPrefabBox();
				EditorGUI.BeginDisabledGroup(disabled: false);
				return;
			}
			disableEditing = FsmPrefabs.IsPrefabInstance(FsmEditor.SelectedFsm);
			if (disableEditing)
			{
				PrefabInfoBox(FsmEditorContent.PrefabWarning, FsmEditorStyles.InfoBox);
				BeginPrefabControls();
				DoPrefabSelectionControls();
				if (GUILayout.Button(Strings.Label_Edit_Instance, EditorStyles.miniButton))
				{
					FsmEditor.StartEditingPrefabInstance();
				}
				EndPrefabControls();
				EndPrefabBox();
				FsmEditor.GraphView.DisableEditing(Strings.Label_Editing_of_Prefab_Instance_is_disabled);
				EditorGUI.BeginDisabledGroup(disabled: true);
			}
			else
			{
				EditorGUI.BeginDisabledGroup(disableEditing);
				GUILayout.EndVertical();
			}
		}

		private static void BeginPrefabControls()
		{
			GUILayout.BeginHorizontal();
			if (!expandPrefabInfo)
			{
				GUILayout.Space(prefabFoldoutSpacer);
			}
		}

		private static void EndPrefabControls()
		{
			GUILayout.EndHorizontal();
		}

		private static void DoPrefabSelectionControls()
		{
			GUILayout.Label(Strings.Label_Prefab, GUILayout.Width(50f));
			if (GUILayout.Button("Open", EditorStyles.miniButton))
			{
				FsmEditor.OpenPrefabParent();
			}
			if (GUILayout.Button("Select", EditorStyles.miniButton))
			{
				FsmEditor.SelectPrefabParent();
			}
			GUILayout.Space(10f);
		}

		private static void DoPrefabMissingControls()
		{
			BeginPrefabControls();
			GUILayout.Label("Prefab", GUILayout.Width(50f));
			GUILayout.Label("Missing");
			GUILayout.Space(40f);
			if (GUILayout.Button("Unpack Prefab", EditorStyles.miniButton))
			{
				PrefabUtility.UnpackPrefabInstance(FsmEditor.SelectedFsmGameObject, PrefabUnpackMode.OutermostRoot, InteractionMode.UserAction);
			}
			EndPrefabControls();
		}

		private static void PrefabInfoBox(GUIContent content, GUIStyle style, string altText = "")
		{
			Vector2 iconSize = EditorGUIUtility.GetIconSize();
			EditorGUIUtility.SetIconSize(prefabIconSize);
			EditorGUI.BeginChangeCheck();
			expandPrefabInfo = EditorGUI.Toggle(expandPrefabInfo ? prefabInfoFoldoutOpen : prefabInfoFoldout, expandPrefabInfo, EditorStyles.foldout);
			if (EditorGUI.EndChangeCheck())
			{
				EditorPrefs.SetBool("PlayMaker.ExpandPrefabInfo", expandPrefabInfo);
				GUIUtility.ExitGUI();
			}
			if (expandPrefabInfo)
			{
				GUI.Box(GUILayoutUtility.GetRect(100f, 1000f, 70f, 70f, style), content, style);
			}
			else
			{
				GUILayout.Space(4f);
			}
			if (altText != "")
			{
				GUILayout.BeginHorizontal();
				GUILayout.Space(prefabFoldoutSpacer);
				GUILayout.Label(altText);
				GUILayout.EndHorizontal();
			}
			EditorGUIUtility.SetIconSize(iconSize);
		}

		private static void EndPrefabBox()
		{
			GUILayout.Space(3f);
			GUILayout.EndVertical();
			GUILayout.Space(1f);
		}

		private static void EndPrefabInstanceCheck()
		{
			EditorGUI.EndDisabledGroup();
		}
	}
}
