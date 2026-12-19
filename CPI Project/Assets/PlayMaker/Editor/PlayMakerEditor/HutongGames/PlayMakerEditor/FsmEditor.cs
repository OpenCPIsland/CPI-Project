using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEditor.Presets;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HutongGames.PlayMakerEditor
{
	[Serializable]
	[Localizable(false)]
	public class FsmEditor
	{
		public static float InspectorPanelWidth = 350f;

		public static bool IgnoreHierarchyChange;

		public static bool IgnoreOnValidate;

		public bool Initialized;

		private EditorWindow window;

		private static Fsm dirtyFsmPrefab;

		private static List<PlayMakerFSM> fsmComponentList;

		private static List<Fsm> fsmList;

		private static string sendWindowCommandEvent;

		[SerializeField]
		private FsmSelection fsmSelection;

		[SerializeField]
		private FsmSelectionHistory selectionHistory;

		public readonly FsmBuilder builder;

		public readonly FsmClipboard clipboard;

		public readonly MainToolbar toolbar;

		public readonly FsmGraphView graphView;

		public readonly InspectorPanel inspector;

		public readonly StateInspector stateInspector;

		public readonly ActionEditor actionEditor;

		public readonly FsmEventManager eventsManager;

		public readonly VariableManager variablesManager;

		public readonly FsmInspector fsmInspector;

		public static Action OnUpdate;

		public static Action OnRepaint;

		private bool openReport;

		private bool repaint;

		private bool repaintAll;

		private bool mouseUp;

		private bool mouseDown;

		private static bool updateIsModifiedPrefabInstance;

		private static bool warnedAboutEditingWhileRunning;

		private Rect toolbarRect;

		private Rect inspectorPanelRect;

		private Rect graphViewRect;

		private Rect debugToolbarRect;

		private Rect splitterRect;

		private bool draggingSplitter;

		private PrefabAssetType prefabTypeLastUpdate;

		private static Fsm editingPrefabInstance;

		public static Action<Fsm> OnFsmChanged;

		public static Action<Fsm> OnFsmControlsChanged;

		private static bool breakPrefabAlreadyConfirmedThisUpdate;

		private static bool breakPrefabChoice;

		private static int updateCount;

		public static FsmEditor Instance { get; private set; }

		public static List<PlayMakerFSM> FsmComponentList
		{
			get
			{
				if (fsmComponentList == null)
				{
					RebuildFsmList();
				}
				return fsmComponentList;
			}
		}

		public static List<Fsm> FsmList
		{
			get
			{
				if (fsmList == null)
				{
					RebuildFsmList();
				}
				return fsmList;
			}
		}

		public static List<Fsm> SortedFsmList
		{
			get
			{
				List<Fsm> list = new List<Fsm>(FsmList);
				list.Sort();
				return list;
			}
		}

		public static bool NeedRepaint
		{
			get
			{
				if (Instance != null)
				{
					if (!Instance.repaint)
					{
						return Instance.repaintAll;
					}
					return true;
				}
				return false;
			}
		}

		public static bool MouseOverInspector { get; private set; }

		public static bool InspectorHasFocus { get; set; }

		public static FsmSearch Search => FsmSearch.GetSearch(SelectedFsm);

		public static FsmSelectionHistory SelectionHistory
		{
			get
			{
				if (Instance == null)
				{
					return null;
				}
				return Instance.selectionHistory ?? (Instance.selectionHistory = new FsmSelectionHistory());
			}
		}

		public static UnityEngine.Object SelectedFsmOwner
		{
			get
			{
				if (Instance == null)
				{
					return null;
				}
				if (Instance.fsmSelection.ActiveFsmComponent != null)
				{
					return Instance.fsmSelection.ActiveFsmComponent;
				}
				if (Instance.fsmSelection.ActiveFsmTemplate != null)
				{
					return Instance.fsmSelection.ActiveFsmTemplate;
				}
				return null;
			}
		}

		public static PlayMakerFSM SelectedFsmComponent
		{
			get
			{
				if (Instance != null)
				{
					return Instance.fsmSelection.ActiveFsmComponent;
				}
				return null;
			}
		}

		public static bool SelectedFsmUsesTemplate
		{
			get
			{
				if (SelectedFsmComponent != null)
				{
					return SelectedFsmComponent.UsesTemplate;
				}
				return false;
			}
		}

		public static Fsm SelectedFsm
		{
			get
			{
				if (Instance != null)
				{
					return Instance.fsmSelection.ActiveFsm;
				}
				return null;
			}
		}

		public static bool SelectedFsmIsLocked
		{
			get
			{
				if (SelectedFsm != null)
				{
					return SelectedFsm.Locked;
				}
				return false;
			}
		}

		public static bool SelectedFsmDebugFlowEnabled
		{
			get
			{
				if (SelectedFsm != null)
				{
					return SelectedFsm.EnableDebugFlow;
				}
				return false;
			}
		}

		public static FsmTemplate SelectedTemplate
		{
			get
			{
				if (Instance != null)
				{
					return Selection.ActiveFsmTemplate;
				}
				return null;
			}
		}

		public static FsmState SelectedState
		{
			get
			{
				if (Instance != null)
				{
					return Instance.fsmSelection.ActiveState;
				}
				return null;
			}
		}

		public static string SelectedStateName
		{
			get
			{
				if (SelectedState != null)
				{
					return SelectedState.Name;
				}
				return "";
			}
		}

		public static List<FsmState> SelectedStates
		{
			get
			{
				if (Instance != null)
				{
					return Selection.States;
				}
				return null;
			}
		}

		public static FsmTransition SelectedTransition
		{
			get
			{
				if (Instance != null)
				{
					return Selection.ActiveTransition;
				}
				return null;
			}
		}

		public static int SelectedTransitionIndex
		{
			get
			{
				if (Instance == null || SelectedState == null || SelectedTransition == null)
				{
					return -1;
				}
				return SelectedState.GetTransitionIndex(Selection.ActiveTransition);
			}
		}

		public static List<FsmStateAction> SelectedActions
		{
			get
			{
				if (Instance != null)
				{
					return StateInspector.SelectedActions;
				}
				return null;
			}
		}

		public static GameObject SelectedFsmGameObject
		{
			get
			{
				if (Instance != null)
				{
					return Selection.ActiveFsmGameObject;
				}
				return null;
			}
		}

		public static string SelectedFsmGameObjectName
		{
			get
			{
				if (Instance != null)
				{
					return Selection.ActiveFsmGameObjectName;
				}
				return null;
			}
		}

		public static EditorWindow Window
		{
			get
			{
				if (Instance != null)
				{
					return Instance.window;
				}
				return null;
			}
		}

		public static FsmBuilder Builder
		{
			get
			{
				if (Instance != null)
				{
					return Instance.builder;
				}
				return null;
			}
		}

		public static FsmClipboard Clipboard
		{
			get
			{
				if (Instance != null)
				{
					return Instance.clipboard;
				}
				return null;
			}
		}

		public static bool MouseDown => Instance.mouseDown;

		public static bool MouseUp => Instance.mouseUp;

		public static InspectorPanel Inspector => Instance.inspector;

		public static ActionEditor ActionEditor => Instance.actionEditor;

		public static FsmSelection Selection
		{
			get
			{
				if (Instance == null)
				{
					return null;
				}
				return Instance.fsmSelection ?? new FsmSelection(null);
			}
		}

		public static FsmGraphView GraphView
		{
			get
			{
				if (Instance == null)
				{
					return null;
				}
				return Instance.graphView;
			}
		}

		public static StateInspector StateInspector => Instance.stateInspector;

		public static FsmEventManager EventsManager => Instance.eventsManager;

		public static VariableManager VariablesManager => Instance.variablesManager;

		public static FsmInspector FsmInspector => Instance.fsmInspector;

		public static bool IsOpen => Instance != null;

		public static bool SelectedFsmIsModifiedPrefabInstance
		{
			get
			{
				if (SelectedFsm != null)
				{
					return SelectedFsm.IsModifiedPrefabInstance;
				}
				return false;
			}
		}

		public static string GetDebugId(UnityEngine.Object obj)
		{
			return obj.GetEntityId().ToString();
		}

		[InitializeOnEnterPlayMode]
		private static void OnEnterPlaymodeInEditor(EnterPlayModeOptions options)
		{
			if ((options & EnterPlayModeOptions.DisableDomainReload) == EnterPlayModeOptions.DisableDomainReload)
			{
				PlayMakerFSM.ApplicationIsQuitting = false;
				PlayMakerFSM.FsmList.Clear();
				Fsm.EventData = new FsmEventData();
				FsmExecutionStack.Reset();
				PlayMakerGlobals.ResetInstance();
			}
		}

		public static void Open()
		{
			if (!IsOpen)
			{
				EditorApplication.ExecuteMenuItem("PlayMaker/PlayMaker Editor");
			}
		}

		public static void Open(Fsm fsm)
		{
			Open();
			SelectFsm(fsm);
		}

		public static void Open(PlayMakerFSM fsmComponent)
		{
			Open();
			SelectFsm(fsmComponent);
		}

		public static void Open(FsmState state)
		{
			Open();
			SelectFsm(state.Fsm);
			EditorApplication.delayCall = (EditorApplication.CallbackFunction)Delegate.Combine(EditorApplication.delayCall, (EditorApplication.CallbackFunction)(() =>
			{
				SelectState(state, frameState: true);
			}));
		}

		public static void Open(FsmInfo selectionInfo)
		{
			Open();
			EditorApplication.delayCall = (EditorApplication.CallbackFunction)Delegate.Combine(EditorApplication.delayCall, new EditorApplication.CallbackFunction(selectionInfo.Select));
		}

		public static void InvalidatePixelCache()
		{
			if (Instance != null && FsmEditorSettings.UsePixelCaching)
			{
				Instance.inspector.InvalidatePixelCache();
			}
		}

		public FsmEditor()
		{
			if (Instance == null)
			{
				Instance = this;
			}
			fsmInspector = new FsmInspector();
			builder = new FsmBuilder();
			clipboard = new FsmClipboard();
			actionEditor = new ActionEditor();
			stateInspector = new StateInspector();
			eventsManager = new FsmEventManager();
			variablesManager = new VariableManager();
			graphView = new FsmGraphView();
			inspector = new InspectorPanel();
			toolbar = new MainToolbar();
			selectionHistory = new FsmSelectionHistory();
			fsmSelection = FsmSelection.None;
			DragAndDropManager.Reset();
		}

		public void InitWindow(EditorWindow fsmEditorWindow)
		{
			window = fsmEditorWindow;
			window.minSize = new Vector2(800f, 200f);
			window.wantsMouseMove = true;
			Initialized = true;
			if (Instance == null)
			{
				Instance = this;
			}
		}

		public void OnEnable()
		{
			if (Instance == null)
			{
				Instance = this;
			}
			EditorApplication.delayCall = (EditorApplication.CallbackFunction)Delegate.Combine(EditorApplication.delayCall, new EditorApplication.CallbackFunction(FirstUpdate));
			fsmSelection.ClearCaches();
			Fsm lastSelectedFSM = SelectionHistory.GetLastSelectedFSM();
			if (lastSelectedFSM != null && lastSelectedFSM.OwnerObject == UnityEditor.Selection.activeObject)
			{
				SelectNone();
				SelectFsm(lastSelectedFSM);
			}
			Init();
			AddDelegates();
		}

		private void Init()
		{
			RebuildFsmList();
			if (!Application.isPlaying && SelectedFsm != null)
			{
				SelectedFsm.Reload();
			}
			GameStateTracker.Init();
			CustomActionEditors.Init();
			FsmErrorChecker.Init();
			Actions.Init();
			Templates.Init();
			ObjectPropertyDrawers.Init();
			PropertyDrawers.Init();
			graphView.Init();
			inspector.Init();
			eventsManager.Init();
			if (SelectedFsm == null)
			{
				OnSelectionChange();
			}
			DoDirtyFsmPrefab();
			SanityCheckSelection();
			AddDelegatesToSelectedFsm();
			UpdateFsmInfo();
		}

		private void AddDelegates()
		{
			RemoveDelegates();
			Undo.undoRedoPerformed = (Undo.UndoRedoCallback)Delegate.Combine(Undo.undoRedoPerformed, new Undo.UndoRedoCallback(UndoRedoPerformed));
			EditorSceneManager.sceneOpened += OnSceneOpened;
			EditorSceneManager.sceneClosed += OnSceneClosed;
			EditorApplication.playModeStateChanged += OnPlayModeChanged;
			EditorApplication.pauseStateChanged += OnPlayerPauseChanged;
			PrefabUtility.prefabInstanceUpdated = (PrefabUtility.PrefabInstanceUpdated)Delegate.Combine(PrefabUtility.prefabInstanceUpdated, new PrefabUtility.PrefabInstanceUpdated(PrefabInstanceUpdated));
			SceneView.duringSceneGui += OnSceneGUICallback;
			ObjectFactory.componentWasAdded += ComponentWasAdded;
			PrefabStage.prefabStageOpened += OnPrefabStageOpened;
		}

		private void RemoveDelegates()
		{
			Undo.undoRedoPerformed = (Undo.UndoRedoCallback)Delegate.Remove(Undo.undoRedoPerformed, new Undo.UndoRedoCallback(UndoRedoPerformed));
			EditorSceneManager.sceneOpened -= OnSceneOpened;
			EditorSceneManager.sceneClosed -= OnSceneClosed;
			EditorApplication.playModeStateChanged -= OnPlayModeChanged;
			EditorApplication.pauseStateChanged -= OnPlayerPauseChanged;
			PrefabUtility.prefabInstanceUpdated = (PrefabUtility.PrefabInstanceUpdated)Delegate.Remove(PrefabUtility.prefabInstanceUpdated, new PrefabUtility.PrefabInstanceUpdated(PrefabInstanceUpdated));
			SceneView.duringSceneGui -= OnSceneGUICallback;
			ObjectFactory.componentWasAdded -= ComponentWasAdded;
			PrefabStage.prefabStageOpened -= OnPrefabStageOpened;
		}

		private static void OnPrefabStageOpened(PrefabStage prefabStage)
		{
			RebuildFsmList();
		}

		private void UpdateHighlightIdentifiers()
		{
			float fixedHeight = EditorStyles.toolbar.fixedHeight;
			Rect position = window.position;
			float inspectorPanelWidth = InspectorPanelWidth;
			float num = position.width - inspectorPanelWidth;
			HighlighterHelper.FromPosition(0f, fixedHeight, num - 0f, position.height - fixedHeight * 2f, "Graph View");
			HighlighterHelper.FromPosition(0f, position.height - fixedHeight, num, fixedHeight, "Debug Toolbar");
			HighlighterHelper.FromPosition(position.width - inspectorPanelWidth, position.height - fixedHeight, inspectorPanelWidth, fixedHeight, "Preferences Toolbar");
			HighlighterHelper.FromPosition(position.width - inspectorPanelWidth, position.height - fixedHeight, 120f, fixedHeight, "Hints");
			HighlighterHelper.FromPosition(position.width - inspectorPanelWidth + 120f, position.height - fixedHeight, inspectorPanelWidth - 120f, fixedHeight, "Open Preferences");
			HighlighterHelper.FromPosition(position.width - inspectorPanelWidth, 0f, inspectorPanelWidth, position.height - fixedHeight, "Inspector Panel");
			float num2 = inspectorPanelWidth * 0.25f;
			HighlighterHelper.FromPosition(num, 0f, num2, fixedHeight, "FSM Inspector");
			HighlighterHelper.FromPosition(num + num2, 0f, num2, fixedHeight, "State Inspector");
			HighlighterHelper.FromPosition(num + num2 * 2f, 0f, num2, fixedHeight, "Event Manager");
			HighlighterHelper.FromPosition(num + num2 * 3f, 0f, num2, fixedHeight, "Variable Manager");
		}

		public void OnGUI()
		{
			if (window == null)
			{
				GUILayout.Label("Could not open main editor. Please try again...");
				return;
			}
			EditorGUIUtility.wideMode = FsmEditorSettings.InspectorWideMode;
			if (Event.current.type == EventType.Repaint)
			{
				if (HighlighterHelper.Enabled)
				{
					UpdateHighlightIdentifiers();
				}
				if (OnRepaint != null)
				{
					OnRepaint();
				}
			}
			Builder.SetTarget(SelectedFsm);
			if (SelectedState != null)
			{
				SelectedState.Fsm = SelectedFsm;
			}
			graphView.EnableEditing();
			if (!FsmEditorGUILayout.DoEditorDisabledGUI())
			{
				EditorGUI.BeginDisabledGroup(EditorApplication.isCompiling);
				if (repaint || FsmStateAction.Repaint)
				{
					DoRepaint();
				}
				FsmEditorStyles.Init();
				DoSplitter();
				HandleMouseInput();
				float x = (FsmEditorSettings.InspectorOnLeft ? InspectorPanelWidth : 0f);
				float x2 = (FsmEditorSettings.InspectorOnLeft ? 0f : (window.position.width - InspectorPanelWidth));
				toolbarRect.Set(x, 0f, Window.position.width - InspectorPanelWidth, EditorStyles.toolbar.fixedHeight);
				inspectorPanelRect.Set(x2, 0f, InspectorPanelWidth, window.position.height);
				graphViewRect.Set(x, toolbarRect.height, toolbarRect.width, window.position.height - toolbarRect.height * 2f);
				debugToolbarRect.Set(x, window.position.height - EditorStyles.toolbar.fixedHeight, window.position.width - InspectorPanelWidth, EditorStyles.toolbar.fixedHeight);
				toolbar.OnGUI(toolbarRect);
				inspector.OnGUI(inspectorPanelRect);
				GUIHelpers.BeginGuiColor(new Color(1f, 1f, 1f, 2f));
				graphView.OnGUI(graphViewRect);
				GUIHelpers.EndGuiColor();
				DebugToolbar.OnGUI(debugToolbarRect);
				HandleKeyboardInput();
				DragAndDropManager.Update();
				EditorGUI.EndDisabledGroup();
			}
		}

		private void DoSplitter()
		{
			if (draggingSplitter)
			{
				splitterRect.Set(0f, 0f, window.position.width, window.position.height);
			}
			else
			{
				float num = (FsmEditorSettings.InspectorOnLeft ? inspectorPanelRect.xMax : inspectorPanelRect.x);
				splitterRect.Set(num - 2f, 0f, 6f, window.position.height);
			}
			EditorGUIUtility.AddCursorRect(splitterRect, MouseCursor.ResizeHorizontal);
			if (splitterRect.Contains(Event.current.mousePosition) && Event.current.type == EventType.MouseDown)
			{
				draggingSplitter = true;
				Event.current.Use();
			}
			if (!draggingSplitter)
			{
				return;
			}
			if (Event.current.type == EventType.MouseDrag)
			{
				float x = Event.current.mousePosition.x;
				float width = window.position.width;
				float num2 = (FsmEditorSettings.InspectorOnLeft ? 350f : (width - 700f));
				float num3 = (FsmEditorSettings.InspectorOnLeft ? 700f : (width - 350f));
				int num4 = (FsmEditorSettings.InspectorOnLeft ? 1 : (-1));
				if (x < num3 && x > num2)
				{
					InspectorPanelWidth += Event.current.delta.x * (float)num4;
					InspectorPanelWidth = Mathf.Clamp(InspectorPanelWidth, 350f, 700f);
				}
				EditorPrefs.SetFloat("PlayMaker.InspectorPanelWidth", InspectorPanelWidth);
				Event.current.Use();
			}
			if (Event.current.rawType == EventType.MouseUp)
			{
				draggingSplitter = false;
			}
			Repaint();
		}

		private void DoRepaint()
		{
			window.Repaint();
			HandleUtility.Repaint();
			SceneView.RepaintAll();
			repaint = false;
			FsmStateAction.Repaint = false;
		}

		public void OnSceneGUICallback(SceneView scnView)
		{
			OnSceneGUI();
		}

		public static void OnSceneGUI()
		{
			if (SelectedState == null || ActionEditor.PreviewMode || !SelectedState.IsInitialized || Inspector.Mode != InspectorMode.StateInspector)
			{
				return;
			}
			FsmStateAction[] actions = SelectedState.Actions;
			foreach (FsmStateAction fsmStateAction in actions)
			{
				if (!fsmStateAction.Enabled || !fsmStateAction.IsOpen || !CustomActionEditors.HasCustomEditor(fsmStateAction.GetType()))
				{
					continue;
				}
				fsmStateAction.Fsm = SelectedFsm;
				CustomActionEditor customEditor = CustomActionEditors.GetCustomEditor(fsmStateAction);
				if (customEditor != null)
				{
					customEditor.OnSceneGUI();
					if (GUI.changed)
					{
						RecordUndo("Edit State");
						EditingActions();
						Repaint(instant: true);
					}
				}
			}
		}

		private void HandleMouseInput()
		{
			Event current = Event.current;
			EventType type = current.type;
			if (current.isMouse || type == EventType.DragUpdated || type == EventType.DragPerform)
			{
				Vector2 mousePosition = current.mousePosition;
				MouseOverInspector = mousePosition.x > window.position.width - InspectorPanelWidth && mousePosition.y > 0f && mousePosition.y < window.position.height;
			}
			if (current.rawType == EventType.MouseUp)
			{
				mouseUp = true;
			}
			if (type == EventType.MouseDown)
			{
				mouseDown = true;
				InspectorHasFocus = MouseOverInspector;
			}
			if (MouseOverInspector)
			{
				InvalidatePixelCache();
			}
		}

		public static void MouseUpHandled()
		{
			if (Instance != null)
			{
				Instance.mouseUp = false;
			}
		}

		private static void HandleKeyboardInput()
		{
			Keyboard.Update();
			if (!Keyboard.IsGuiEventKeyboardShortcut())
			{
				return;
			}
			KeyCode keyCode = Event.current.keyCode;
			if (keyCode == KeyCode.Backspace || keyCode == KeyCode.Delete)
			{
				if (InspectorHasFocus && Inspector.Mode == InspectorMode.StateInspector)
				{
					StateInspector.DeleteSelectedActions();
				}
				else
				{
					EditorCommands.DeleteMultiSelection();
				}
			}
		}

		public void OnInspectorUpdate()
		{
			if (updateIsModifiedPrefabInstance)
			{
				updateIsModifiedPrefabInstance = false;
				EditorApplication.update = (EditorApplication.CallbackFunction)Delegate.Remove(EditorApplication.update, new EditorApplication.CallbackFunction(CheckFsmPrefabInstance));
				EditorApplication.update = (EditorApplication.CallbackFunction)Delegate.Combine(EditorApplication.update, new EditorApplication.CallbackFunction(CheckFsmPrefabInstance));
			}
			if (Application.isPlaying && ((FsmEditorSettings.DebugActionParameters && Inspector.Mode == InspectorMode.StateInspector) || (FsmEditorSettings.DebugVariables && Inspector.Mode == InspectorMode.VariableManager)))
			{
				Repaint(instant: true);
			}
		}

		private void FirstUpdate()
		{
			if (!Application.isPlaying)
			{
				if (FsmEditorSettings.DisconnectModifiedInstancesInScene)
				{
					CheckAllFsmPrefabInstances();
				}
				if (FsmEditorSettings.LoadAllTemplates)
				{
					Templates.LoadAll();
				}
				RepaintAll();
			}
		}

		private void PrefabInstanceUpdated(GameObject go)
		{
			PlayMakerFSM[] componentsInChildren = go.GetComponentsInChildren<PlayMakerFSM>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].Fsm.Reload();
			}
			if (go == SelectedFsmGameObject)
			{
				ReselectFsm();
				GraphView.UpdateGraphBounds();
			}
		}

		[Localizable(false)]
		public void Update()
		{
			breakPrefabAlreadyConfirmedThisUpdate = false;
			if (SelectedFsmOwner != null)
			{
				PrefabAssetType prefabAssetType = PrefabUtility.GetPrefabAssetType(SelectedFsmOwner);
				if (prefabAssetType != prefabTypeLastUpdate)
				{
					ReselectFsm();
					prefabTypeLastUpdate = prefabAssetType;
				}
			}
			if (window == null)
			{
				return;
			}
			if (OnUpdate != null)
			{
				OnUpdate();
			}
			FsmTime.Update();
			if (Application.isPlaying && FsmEditorSettings.DisableEditorWhenPlaying)
			{
				return;
			}
			if (!string.IsNullOrEmpty(sendWindowCommandEvent))
			{
				window.SendEvent(EditorGUIUtility.CommandEvent(sendWindowCommandEvent));
				sendWindowCommandEvent = "";
			}
			if (openReport)
			{
				DoOpenReport();
			}
			if (FsmEditorSettings.SelectFSMInGameView)
			{
				if ((!FsmEditorSettings.LockGraphView || SelectedFsm == null) && Fsm.LastClickedObject != null && SelectedFsmGameObject != Fsm.LastClickedObject)
				{
					UnityEditor.Selection.activeGameObject = Fsm.LastClickedObject;
					EditorGUIUtility.PingObject(SelectedFsmGameObject);
				}
				Fsm.LastClickedObject = null;
			}
			if (repaintAll)
			{
				RepaintAllWindows();
				repaintAll = false;
				repaint = false;
			}
			graphView.Update();
			inspector.Update();
			FsmDebugger.Instance.Update();
			mouseUp = false;
			mouseDown = false;
			FsmErrorChecker.Update();
			DrawState drawState = FsmDrawState.GetDrawState(SelectedFsm);
			FsmStateAction.ActiveHighlightColor = FsmEditorStyles.ActionColors[(int)drawState];
		}

		public void RepaintAllWindows()
		{
			BaseEditorWindow[] array = Resources.FindObjectsOfTypeAll<BaseEditorWindow>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Repaint();
			}
		}

		public void OnSelectionChange()
		{
			Repaint(instant: true);
			if (FsmEditorSettings.LockGraphView && SelectedFsm != null)
			{
				return;
			}
			UnityEngine.Object activeObject = UnityEditor.Selection.activeObject;
			GameObject gameObject = activeObject as GameObject;
			if (gameObject != null)
			{
				if (!PrefabUtility.IsPartOfPrefabAsset(gameObject))
				{
					SelectFsm(UnityEditor.Selection.activeGameObject);
				}
				else
				{
					SelectNone();
				}
				return;
			}
			FsmTemplate fsmTemplate = activeObject as FsmTemplate;
			if (fsmTemplate != null)
			{
				SelectFsm(fsmTemplate.fsm);
				return;
			}
			_ = activeObject as Preset != null;
			SelectNone();
		}

		public void OnHierarchyChange()
		{
			if (IgnoreHierarchyChange)
			{
				IgnoreHierarchyChange = false;
				return;
			}
			RebuildFsmList();
			UpdateLabels(SelectedFsm);
			if (graphView.IsDragging)
			{
				return;
			}
			if (SelectedFsmComponent != null && SelectedFsm != null && !SelectedFsm.IsSubFsm)
			{
				SelectFsm(SelectedFsmComponent.Fsm);
			}
			SanityCheckSelection();
			OnSelectionChange();
			if (!Application.isPlaying)
			{
				if (FsmEditorSettings.EnableRealtimeErrorChecker)
				{
					FsmErrorChecker.CheckForErrors();
				}
				GlobalEventsWindow.ResetView();
			}
			GlobalVariablesWindow.ResetView();
			FsmPrefabs.UpdateIsModifiedPrefabInstance(SelectedFsm);
		}

		public void OnFocus()
		{
			if (Selection != null)
			{
				Selection.SanityCheck();
			}
			if (GraphView != null)
			{
				GraphView.UpdateVisibility();
			}
		}

		public void OnProjectChange()
		{
			Init();
		}

		public void OnDisable()
		{
			if (Instance == this)
			{
				DoDirtyFsmPrefab();
				DebugFlow.Cleanup();
				CustomActionEditors.ClearCache();
				HighlighterHelper.ClearActiveHighlight();
				fsmComponentList = null;
				fsmList = null;
				OnUpdate = null;
				OnRepaint = null;
				RemoveDelegates();
				Initialized = false;
				Instance = null;
			}
		}

		private void OnSceneOpened(Scene scene, OpenSceneMode mode)
		{
			if (FsmEditorSettings.AutoLoadPrefabs)
			{
				FsmPrefabs.LoadUsedPrefabs();
			}
			MarkFsmListDirty();
			if (FsmEditorSettings.DisconnectModifiedInstancesInScene)
			{
				CheckAllFsmPrefabInstances();
			}
			SanityCheckSelection();
		}

		private void OnSceneClosed(Scene scene)
		{
			if (!PlayMakerFSM.ApplicationIsQuitting)
			{
				MarkFsmListDirty();
				SanityCheckSelection();
			}
		}

		private void OnPlayModeChanged(PlayModeStateChange playMode)
		{
			PlayMakerGlobals.InitApplicationFlags();
			GameStateTracker.Update();
			switch (playMode)
			{
			case PlayModeStateChange.EnteredEditMode:
				PlayMakerFSM.ApplicationIsQuitting = false;
				Init();
				Window.RemoveNotification();
				DebugFlow.Stop();
				ResetViews();
				break;
			case PlayModeStateChange.ExitingEditMode:
				FsmLog.LoggingEnabled = FsmEditorSettings.EnableLogging;
				FsmLog.MirrorDebugLog = FsmEditorSettings.MirrorDebugLog;
				FsmLog.EnableDebugFlow = FsmEditorSettings.EnableDebugFlow;
				break;
			case PlayModeStateChange.EnteredPlayMode:
				ReselectFsm();
				break;
			}
		}

		private void OnPlayerPauseChanged(PauseState pauseState)
		{
			GameStateTracker.Update();
			if (FsmEditorSettings.EnableDebugFlow)
			{
				if (EditorApplication.isPaused)
				{
					DebugFlow.Start(SelectedFsm);
				}
				else
				{
					DebugFlow.Stop();
				}
			}
			Repaint(instant: true);
			RepaintAll();
		}

		public static void ToggleLockSelection()
		{
			FsmEditorSettings.LockGraphView = !FsmEditorSettings.LockGraphView;
			FsmEditorSettings.SaveSettings();
			UpdateLockSelection();
			RepaintAll();
		}

		public static void UpdateLockSelection()
		{
			if (Instance != null && Instance != null && !FsmEditorSettings.LockGraphView)
			{
				Instance.OnSelectionChange();
			}
		}

		public static void ReselectFsm()
		{
			Fsm selectedFsm = SelectedFsm;
			SelectNone();
			SelectFsm(selectedFsm);
		}

		public static void SelectFsm(GameObject gameObject)
		{
			SelectFsm(SelectionHistory.GetFsmSelection(gameObject));
		}

		public static void SelectFsm(PlayMakerFSM fsmComponent)
		{
			if (fsmComponent != null)
			{
				SelectFsm(fsmComponent.Fsm);
			}
			else
			{
				SelectNone();
			}
		}

		public static void SelectFsm(FsmTemplate fsmTemplate)
		{
			if (!(fsmTemplate == null))
			{
				SelectFsm(fsmTemplate.fsm);
			}
		}

		public static void SelectNone()
		{
			StopEditingPrefabInstance();
			if (SelectedFsm != null)
			{
				DoDirtyFsmPrefab();
				if (SelectedFsm != null)
				{
					SelectedFsm.EditState = null;
				}
				if (Instance != null)
				{
					Instance.fsmSelection = FsmSelection.None;
					Instance.ResetViews();
				}
				CustomActionEditors.ClearCache();
				FsmTemplateControlEditor.ClearCache();
			}
		}

		public static void SelectFsm(Fsm fsm)
		{
			if (Instance == null)
			{
				SelectFsmDelayed(fsm);
				return;
			}
			if (FsmPrefabs.IsPrefab(fsm))
			{
				OpenPrefab(fsm);
				return;
			}
			if (fsm != null)
			{
				fsm.InitData();
				Labels.Update(fsm);
				Instance.RemoveDelegatesFromSelectedFsm();
				Instance.LoadEditorOnlyData(fsm);
			}
			if (fsm == SelectedFsm)
			{
				Instance.AddDelegatesToSelectedFsm();
				return;
			}
			SelectNone();
			Keyboard.ResetFocus();
			DragAndDropManager.Reset();
			Instance.fsmSelection = Instance.selectionHistory.SelectFsm(fsm);
			PlayMakerGUI.SelectedFSM = SelectedFsm;
			Builder.SetTarget(SelectedFsm);
			FsmInspector.SetTarget(SelectedFsm);
			if (SelectedFsm != null)
			{
				updateIsModifiedPrefabInstance = true;
				GraphView.FsmSelected();
				if (SelectedTemplate == null)
				{
					AutoAddPlayMakerGUI();
				}
				if (SelectedState != null)
				{
					SelectedFsm.EditState = SelectedState;
				}
				if (!SelectedFsm.Initialized)
				{
					SelectedFsm.Init(SelectedFsmComponent);
				}
				SanityCheckFsm(SelectedFsm);
				FsmErrorChecker.CheckFsmForErrors(SelectedFsm);
			}
			if (!FsmEditorSettings.LockGraphView && FsmEditorSettings.AutoSelectGameObject)
			{
				Selection.SelectActiveFsmGameObject();
			}
			if (Application.isPlaying && FsmEditorSettings.SelectStateOnActivated && SelectedFsm != null)
			{
				SelectState(SelectedFsm.ActiveState, frameState: true);
			}
			DebugFlow.SyncFsmLog(SelectedFsm);
			Fsm.StepToStateChange = false;
			Instance.AddDelegatesToSelectedFsm();
			Instance.ResetViews();
			Repaint(instant: true);
			RepaintAll();
		}

		private void LoadEditorOnlyData(Fsm fsm)
		{
			fsm?.InitEditorData();
		}

		public static void RefreshInspector()
		{
			if (Instance != null)
			{
				Inspector.ResetView();
			}
		}

		public static void MarkFsmListDirty()
		{
			fsmComponentList = null;
			fsmList = null;
		}

		public static void RebuildFsmList()
		{
			List<Fsm> list = ((fsmComponentList != null) ? new List<Fsm>(fsmList) : new List<Fsm>());
			fsmList = new List<Fsm>();
			fsmComponentList = new List<PlayMakerFSM>();
			fsmComponentList.AddRange(new List<PlayMakerFSM>((PlayMakerFSM[])Resources.FindObjectsOfTypeAll(typeof(PlayMakerFSM))));
			foreach (PlayMakerFSM fsmComponent in fsmComponentList)
			{
				if (fsmComponent.Fsm != null)
				{
					fsmList.Add(fsmComponent.Fsm);
				}
			}
			if (!Application.isPlaying)
			{
				Templates.InitList();
				foreach (FsmTemplate item in Templates.List)
				{
					if (item.fsm != null && AssetDatabase.Contains(item))
					{
						fsmList.Add(item.fsm);
					}
				}
			}
			foreach (Fsm fsm in fsmList)
			{
				if (!Application.isPlaying)
				{
					fsm.CheckIfDirty();
				}
				FsmState[] states = fsm.States;
				for (int i = 0; i < states.Length; i++)
				{
					states[i].Fsm = fsm;
				}
			}
			if (!FsmList.Contains(SelectedFsm))
			{
				SelectNone();
			}
			if (list.Count != fsmList.Count || !list.SequenceEqual(fsmList))
			{
				FsmSearch.Invalidate();
				FsmPrefabs.BuildAssetsWithPlayMakerFSMsList();
				EditorApplication.RepaintHierarchyWindow();
				EditorApplication.RepaintProjectWindow();
			}
		}

		public static void AddToFsmList(PlayMakerFSM fsmComponent)
		{
			if (!(fsmComponent == null))
			{
				FsmComponentList.Add(fsmComponent);
				FsmList.Add(fsmComponent.Fsm);
				EditorApplication.RepaintHierarchyWindow();
			}
		}

		public static void RemoveFromList(PlayMakerFSM fsmComponent)
		{
			if (!(fsmComponent == null))
			{
				fsmComponentList.Remove(fsmComponent);
				fsmList.Remove(fsmComponent.Fsm);
			}
		}

		public static void RemoveFromList(Fsm fsm)
		{
			if (fsm != null)
			{
				fsmList.Remove(fsm);
				if (fsm.FsmComponent != null)
				{
					fsmComponentList.Remove(fsm.FsmComponent);
				}
			}
		}

		public static FsmState SelectState(FsmState state, bool frameState)
		{
			if (Instance == null || SelectedFsmIsLocked)
			{
				return null;
			}
			Instance.graphView.UpdateVisibility();
			if (SelectedFsm != null)
			{
				SelectedFsm.EditState = state;
			}
			if (state != null && SelectedFsm != state.Fsm)
			{
				SelectFsm(state.Fsm);
			}
			if (state != SelectedState)
			{
				state = Selection.SelectState(state);
				GraphView.CancelDraggingStates();
				InvalidatePixelCache();
			}
			if ((FsmEditorSettings.FrameSelectedState | frameState) && GraphView.IsStateOffscreen(state))
			{
				GraphView.FrameState(state, smooth: true);
			}
			if (!Application.isPlaying)
			{
				Inspector.SetMode(InspectorMode.StateInspector);
			}
			Repaint(instant: true);
			RepaintAll();
			return state;
		}

		public static FsmStateAction SelectAction(FsmStateAction action, bool autoScroll = true)
		{
			if (Instance == null)
			{
				return null;
			}
			Instance.stateInspector.SelectAction(action, autoScroll);
			return action;
		}

		public static FsmStateAction SelectAction(FsmState state, int actionIndex, bool autoScroll = true)
		{
			if (state == null || actionIndex < 0 || actionIndex >= state.Actions.Length)
			{
				return null;
			}
			return SelectAction(state.Actions[actionIndex], autoScroll);
		}

		public static void SelectTemplateDelayed(FsmTemplate template)
		{
			EditorApplication.delayCall = (EditorApplication.CallbackFunction)Delegate.Combine(EditorApplication.delayCall, (EditorApplication.CallbackFunction)(() =>
			{
				SelectFsm(template);
			}));
		}

		public static void SelectFsmDelayed(Fsm fsm)
		{
			EditorApplication.delayCall = (EditorApplication.CallbackFunction)Delegate.Combine(EditorApplication.delayCall, (EditorApplication.CallbackFunction)(() =>
			{
				SelectFsm(fsm);
			}));
		}

		public static void AddFsmComponent()
		{
			FsmBuilder.AddFsmToSelected();
		}

		public static void GotoBreakpoint()
		{
			if (Fsm.BreakAtFsm != null)
			{
				SelectFsm(Fsm.BreakAtFsm);
				SelectState(Fsm.BreakAtState, frameState: true);
			}
		}

		public static void SelectFsm(object userdata)
		{
			SelectFsm(userdata as Fsm);
		}

		public static void AddFsm()
		{
			AddFsmComponent();
		}

		public static void SelectStateFromMenu(object userdata)
		{
			SelectStateByName(userdata as string);
			GraphView.FrameState(Selection.ActiveState);
		}

		public static FsmState SelectStateByName(string stateName, bool frameState = true)
		{
			return SelectState(SelectedFsm.GetState(stateName), frameState);
		}

		public static bool EditingPrefabInstance()
		{
			if (editingPrefabInstance != null)
			{
				return editingPrefabInstance == SelectedFsm;
			}
			return false;
		}

		public static void StartEditingPrefabInstance()
		{
			editingPrefabInstance = SelectedFsm;
		}

		public static void StopEditingPrefabInstance()
		{
			editingPrefabInstance = null;
		}

		public static void ApplyPrefabInstanceChanges()
		{
			FsmPrefabs.Apply(SelectedFsmComponent);
			StopEditingPrefabInstance();
		}

		public static void RevertPrefabInstanceChanges()
		{
			FsmPrefabs.Revert(SelectedFsmGameObject, SelectedFsmOwner);
			StopEditingPrefabInstance();
		}

		public static bool SelectedFsmIsPrefab()
		{
			return FsmPrefabs.IsPrefab(SelectedFsm);
		}

		public static bool SelectedFsmIsAddedComponentOverride()
		{
			return FsmPrefabs.IsAddedComponentOverride(SelectedFsm);
		}

		public static bool SelectedFsmIsPrefabInstance()
		{
			return FsmPrefabs.IsPrefabInstance(SelectedFsm);
		}

		public static bool SelectedFsmIsPrefabOrInstance()
		{
			if (!FsmPrefabs.IsPrefab(SelectedFsm))
			{
				return FsmPrefabs.IsPrefabInstance(SelectedFsm);
			}
			return true;
		}

		public static bool SelectedFsmIsPersistent()
		{
			if (!(SelectedTemplate != null))
			{
				return FsmPrefabs.IsPrefab(SelectedFsm);
			}
			return true;
		}

		public static void SelectFsmGameObject()
		{
			if (!(SelectedFsmGameObject == null))
			{
				UnityEditor.Selection.activeGameObject = SelectedFsmGameObject;
				EditorGUIUtility.PingObject(SelectedFsmGameObject);
			}
		}

		public static void InstantiatePrefab()
		{
			if (!(SelectedFsmGameObject == null))
			{
				GameObject gameObject = (GameObject)PrefabUtility.InstantiatePrefab(SelectedFsmGameObject);
				Undo.RegisterCreatedObjectUndo(gameObject, Strings.Command_Add_Template_to_Selected);
				UnityEditor.Selection.activeGameObject = gameObject;
			}
		}

		public static void OpenPrefabParent()
		{
			OpenPrefabParent(SelectedFsm);
		}

		public static void OpenPrefabParent(Fsm fsm)
		{
			if (fsm == null || fsm.FsmComponent == null || !(PrefabUtility.GetCorrespondingObjectFromSource(fsm.FsmComponent) != null))
			{
				return;
			}
			string prefabAssetPathOfNearestInstanceRoot = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(fsm.FsmComponent);
			if (string.IsNullOrEmpty(prefabAssetPathOfNearestInstanceRoot))
			{
				return;
			}
			int prefabComponentIndex = FsmPrefabs.GetPrefabComponentIndex(fsm.FsmComponent);
			if (EditorHacks.OpenPrefab(prefabAssetPathOfNearestInstanceRoot, fsm.FsmComponent.gameObject))
			{
				PlayMakerFSM[] components = UnityEditor.Selection.activeGameObject.GetComponents<PlayMakerFSM>();
				if (components.Length > prefabComponentIndex)
				{
					SelectFsm(components[prefabComponentIndex]);
				}
			}
		}

		public static void OpenPrefab(Fsm fsm)
		{
			if (fsm == null || fsm.FsmComponent == null)
			{
				return;
			}
			string prefabAssetPathOfNearestInstanceRoot = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(fsm.FsmComponent);
			if (string.IsNullOrEmpty(prefabAssetPathOfNearestInstanceRoot))
			{
				return;
			}
			AssetDatabase.OpenAsset(AssetDatabase.LoadMainAssetAtPath(prefabAssetPathOfNearestInstanceRoot));
			PrefabStage currentPrefabStage = PrefabStageUtility.GetCurrentPrefabStage();
			if (currentPrefabStage == null)
			{
				return;
			}
			string fullPath = FsmUtility.GetFullPath(fsm);
			PlayMakerFSM[] componentsInChildren = currentPrefabStage.prefabContentsRoot.GetComponentsInChildren<PlayMakerFSM>();
			foreach (PlayMakerFSM playMakerFSM in componentsInChildren)
			{
				if (FsmUtility.GetFullPath(playMakerFSM.Fsm) == fullPath)
				{
					SelectFsm(playMakerFSM);
					break;
				}
			}
		}

		public static void SelectPrefabParent()
		{
			GameObject outermostPrefabInstanceRoot = PrefabUtility.GetOutermostPrefabInstanceRoot(SelectedFsmComponent);
			if (!(outermostPrefabInstanceRoot == null))
			{
				GameObject correspondingObjectFromSource = PrefabUtility.GetCorrespondingObjectFromSource(outermostPrefabInstanceRoot);
				if (!(correspondingObjectFromSource == null))
				{
					UnityEditor.Selection.activeGameObject = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(correspondingObjectFromSource));
					SelectNone();
				}
			}
		}

		public static void SelectPrefab(GameObject go)
		{
			Fsm fsm = SelectionHistory.GetFsmSelection(go);
			if (fsm != null)
			{
				SelectPrefab(fsm.FsmComponent);
			}
		}

		public static void SelectPrefab(PlayMakerFSM fsmComponent)
		{
			if (!(fsmComponent == null))
			{
				OpenPrefab(fsmComponent.Fsm);
			}
		}

		public static void ResetToPrefabState()
		{
			if (SelectedFsmGameObject != null)
			{
				PrefabUtility.RevertObjectOverride(SelectedFsm.Owner, InteractionMode.UserAction);
				Inspector.ResetView();
				RepaintAll();
			}
		}

		public static void ReloadFSM()
		{
			if (!EditorApplication.isPlayingOrWillChangePlaymode && SelectedFsm != null)
			{
				SelectedFsm.Reload();
				GraphView.UpdateVisibility();
				CheckFsmForErrors();
			}
		}

		public static void SaveActions(bool undo = true)
		{
			SaveActions(SelectedFsm, undo);
		}

		public static void SaveActions(Fsm fsm, bool undo = true)
		{
			if (fsm == null)
			{
				UnityEngine.Debug.LogWarning("fsm == null!");
				return;
			}
			if (undo)
			{
				UndoUtility.RecordObject(fsm.OwnerObject, "Edit Action");
			}
			FsmState[] states = fsm.States;
			for (int i = 0; i < states.Length; i++)
			{
				states[i].SaveActions();
			}
			FsmErrorChecker.CheckFsmForErrors(fsm);
		}

		public static void SaveActions(FsmState state, bool errorCheck = true, bool undo = true)
		{
			if (state != null)
			{
				if (undo && state.Fsm != null)
				{
					UndoUtility.RecordObject(state.Fsm.OwnerObject, "Edit Action");
				}
				if (errorCheck)
				{
					FsmErrorChecker.CheckFsmForErrors(state.Fsm);
				}
				state.SaveActions();
				Undo.FlushUndoRecordObjects();
			}
		}

		public static void EditingActions()
		{
			if (Instance != null)
			{
				StateInspector.EditingActions();
			}
		}

		public static void CheckFsmForErrors()
		{
			FsmErrorChecker.CheckFsmForErrors(SelectedFsm);
		}

		public static void SetFsmDirty()
		{
			SetFsmDirty(errorCheck: false);
		}

		public static void SetFsmDirty(bool errorCheck, bool checkAll = false)
		{
			if (SelectedFsm != null)
			{
				InvalidatePixelCache();
				SetFsmDirty(SelectedFsm, errorCheck, checkAll);
			}
		}

		public static void OnChanged(Fsm fsm = null)
		{
			if (fsm == null)
			{
				fsm = SelectedFsm;
			}
			if (fsm != null && OnFsmChanged != null)
			{
				OnFsmChanged(fsm);
			}
		}

		public static void OnControlsChanged(Fsm fsm = null)
		{
			if (fsm == null)
			{
				fsm = SelectedFsm;
			}
			if (fsm != null && OnFsmControlsChanged != null)
			{
				OnFsmControlsChanged(fsm);
			}
		}

		public static void SetFsmDirty(Fsm fsm, bool errorCheck, bool checkAll = false, bool modifiedWarning = true)
		{
			if (fsm == null)
			{
				return;
			}
			FsmSearch.Invalidate(fsm);
			UpdateLabels(fsm);
			updateIsModifiedPrefabInstance = true;
			if (!EditorApplication.isPlayingOrWillChangePlaymode)
			{
				fsm.ForcePreprocess();
			}
			if (fsm.UsedInTemplate != null)
			{
				EditorUtility.SetDirty(fsm.UsedInTemplate);
			}
			else if (fsm.Owner != null)
			{
				FsmPrefabs.DisconnectIfModifiedInstance(fsm);
				EditorUtility.SetDirty(fsm.Owner);
			}
			else
			{
				UnityEngine.Debug.LogWarning("PlayMaker: Unhandled SetDirty: " + Labels.GetFullFsmLabel(fsm));
			}
			if (Instance != null)
			{
				if (errorCheck && FsmEditorSettings.EnableRealtimeErrorChecker)
				{
					if (checkAll)
					{
						FsmErrorChecker.CheckForErrors();
					}
					else
					{
						FsmErrorChecker.CheckFsmForErrors(fsm);
					}
				}
				Instance.graphView.UpdateVisibility();
				RepaintAll();
				if ((Application.isPlaying & modifiedWarning) && !warnedAboutEditingWhileRunning && FsmEditorSettings.ShowEditWhileRunningWarning)
				{
					Window.ShowNotification(FsmPrefabs.IsPersistent(SelectedFsm) ? new GUIContent(Strings.Dialog_Editing_Prefab_while_game_is_running) : new GUIContent(Strings.Dialog_Editing_FSM_while_game_is_running));
					warnedAboutEditingWhileRunning = true;
				}
			}
			IgnoreHierarchyChange = true;
			IgnoreOnValidate = true;
			OnChanged(fsm);
		}

		public static void UpdateViews()
		{
			if (Instance != null)
			{
				Instance.ResetViews();
			}
		}

		public static void UpdateLabels(Fsm fsm = null)
		{
			if (fsm == null)
			{
				fsm = SelectedFsm;
			}
			if (fsm != null)
			{
				Labels.Update(fsm);
				if (GraphView != null)
				{
					GraphView.UpdateGraphLabel();
				}
				RepaintAll();
			}
		}

		public static void UpdateEditors(Fsm fsm = null)
		{
			if (fsm == null)
			{
				fsm = SelectedFsm;
			}
			if (fsm != null)
			{
				Labels.Update(fsm);
				CustomActionEditors.ClearCache();
				if (Instance != null)
				{
					Instance.ResetViews();
				}
				RepaintAll();
			}
		}

		public static bool CreateAsset(UnityEngine.Object asset, ref string path)
		{
			path = path.Replace("//", "/");
			if (asset == null)
			{
				UnityEngine.Debug.LogError("Can't save null asset!");
				return false;
			}
			AssetDatabase.CreateAsset(asset, path);
			AssetDatabase.Refresh();
			return true;
		}

		public static void SaveGlobals()
		{
			SaveGlobals(PlayMakerGlobals.Instance);
		}

		public static void SaveGlobals(PlayMakerGlobals globals)
		{
			if (!Application.isPlaying)
			{
				if (!AssetDatabase.Contains(globals))
				{
					string path = Path.Combine(PlayMakerPaths.ResourcesPath, "PlayMakerGlobals.asset");
					CreateAsset(globals, ref path);
					EditorUtility.DisplayDialog(Strings.ProductName, string.Format(Strings.Dialog_SaveGlobals_Created, path), Strings.OK);
				}
				EditorUtility.SetDirty(globals);
			}
		}

		public static void Repaint(bool instant = false)
		{
			if (Instance == null)
			{
				return;
			}
			if (instant)
			{
				if (Window != null)
				{
					Window.Repaint();
				}
			}
			else
			{
				Instance.repaint = true;
			}
		}

		public static void RepaintAll()
		{
			if (Instance != null)
			{
				Instance.repaintAll = true;
			}
			SceneView.RepaintAll();
		}

		public static void UpdateActionUsage()
		{
			if (!EditorApplication.isPlayingOrWillChangePlaymode && FsmEditorSettings.AutoRefreshActionUsage)
			{
				FsmSearch.Update(SelectedFsm);
				ActionSelector.UpdateActionUsage();
			}
		}

		public static void UpdateFsmInfo()
		{
			if (SelectedFsm != null)
			{
				UpdateFsmInfo(SelectedFsm);
			}
		}

		public static void UpdateFsmInfo(Fsm fsm)
		{
			FsmSearch.Invalidate(fsm);
		}

		public static void Cut()
		{
			if (InspectorHasFocus && Inspector.Mode == InspectorMode.StateInspector)
			{
				StateInspector.CutSelectedActions();
			}
			else
			{
				EditorCommands.CutStateSelection();
			}
		}

		public static void Copy()
		{
			if (InspectorHasFocus && Inspector.Mode == InspectorMode.StateInspector)
			{
				StateInspector.CopySelectedActions();
			}
			else
			{
				EditorCommands.CopyStateSelection();
			}
		}

		public static void Paste()
		{
			if (GUIUtility.keyboardControl == 0 && Clipboard.CanPaste())
			{
				if (InspectorHasFocus && Inspector.Mode == InspectorMode.StateInspector)
				{
					StateInspector.PasteActionsAfterSelected(undo: true);
				}
				else
				{
					EditorCommands.PasteStates();
				}
			}
		}

		public static void SelectAll()
		{
			if (InspectorHasFocus && Inspector.Mode == InspectorMode.StateInspector)
			{
				StateInspector.SelectAllActions();
			}
			else
			{
				EditorCommands.SelectAllStates();
			}
		}

		public static void SanityCheckSelection()
		{
			Selection.Update();
			SelectionHistory.SanityCheck();
			StateInspector.SanityCheckActionSelection();
		}

		public static bool FsmListContainsFsm(Fsm fsm)
		{
			if (fsm != null)
			{
				return FsmList.Contains(fsm);
			}
			return false;
		}

		public static bool FsmContainsState(Fsm fsm, FsmState state)
		{
			if (fsm == null || state == null)
			{
				return false;
			}
			FsmState[] states = fsm.States;
			for (int i = 0; i < states.Length; i++)
			{
				if (states[i] == state)
				{
					return true;
				}
			}
			return false;
		}

		public static bool StateContainsTransition(FsmState state, FsmTransition transition)
		{
			if (state == null || transition == null)
			{
				return false;
			}
			FsmTransition[] transitions = state.Transitions;
			for (int i = 0; i < transitions.Length; i++)
			{
				if (transitions[i] == transition)
				{
					return true;
				}
			}
			return false;
		}

		public static void UndoRedoPerformed()
		{
			if (!DragAndDropManager.IsDragging && !DragAndDropManager.IsDraggingObject)
			{
				RebuildFsmList();
				SanityCheckSelection();
				PlayMakerGlobals[] array = Resources.FindObjectsOfTypeAll<PlayMakerGlobals>();
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Variables.Init();
				}
				GlobalVariablesWindow.ResetView();
				if (SelectedFsm != null)
				{
					VariablesManager.Reset();
					SelectedFsm.Reload();
				}
				if (FsmEditorSettings.EnableRealtimeErrorChecker)
				{
					FsmErrorChecker.CheckForErrors();
				}
				Instance.ResetViews();
				Keyboard.ResetFocus(immediate: true);
				SetFsmDirty(errorCheck: true);
				OnControlsChanged();
				EventsManager.AfterUndo();
				UpdateActionUsage();
			}
		}

		internal static void RecordUndo(string name)
		{
			UndoUtility.RecordObject(SelectedFsmOwner, name ?? "");
		}

		internal static void RecordUndo(Fsm fsm, string name)
		{
			if (fsm != null && fsm.OwnerObject != null)
			{
				UndoUtility.RecordObject(fsm.OwnerObject, name ?? "");
			}
		}

		internal static void RecordGlobalsUndo(string name)
		{
			UndoUtility.RecordObject(PlayMakerGlobals.Instance, name ?? "");
		}

		public static void ChangeLanguage()
		{
			sendWindowCommandEvent = "ChangeLanguage";
		}

		public static void OpenWelcomeWindow()
		{
			sendWindowCommandEvent = CommandEvents.OpenWelcomeWindow;
		}

		public static void OpenFsmSelectorWindow()
		{
			sendWindowCommandEvent = CommandEvents.OpenFsmSelectorWindow;
		}

		public static void OpenFsmTemplateWindow()
		{
			sendWindowCommandEvent = CommandEvents.OpenFsmTemplateWindow;
		}

		public static void OpenStateSelectorWindow()
		{
			sendWindowCommandEvent = CommandEvents.OpenStateSelectorWindow;
		}

		public static void OpenActionWindow()
		{
			sendWindowCommandEvent = CommandEvents.OpenActionWindow;
		}

		public static void OpenGlobalVariablesWindow()
		{
			sendWindowCommandEvent = CommandEvents.OpenGlobalVariablesWindow;
		}

		public static void OpenGlobalEventsWindow()
		{
			sendWindowCommandEvent = CommandEvents.OpenGlobalEventsWindow;
		}

		public static void OpenErrorWindow()
		{
			sendWindowCommandEvent = CommandEvents.OpenErrorWindow;
		}

		public static void OpenToolWindow()
		{
			sendWindowCommandEvent = CommandEvents.OpenToolWindow;
		}

		public static void OpenFsmControlsWindow()
		{
			sendWindowCommandEvent = "OpenFsmControlsWindow";
		}

		public static void OpenTimelineWindow()
		{
			sendWindowCommandEvent = "OpenTimelineWindow";
		}

		public static void OpenFsmLogWindow()
		{
			sendWindowCommandEvent = CommandEvents.OpenFsmLogWindow;
		}

		public static void OpenAboutWindow()
		{
			sendWindowCommandEvent = CommandEvents.OpenAboutWindow;
		}

		public static void OpenReportWindow()
		{
			sendWindowCommandEvent = CommandEvents.OpenReportWindow;
		}

		public static void OpenEventManager()
		{
			Inspector.SetMode(InspectorMode.EventManager);
		}

		public static void OpenSearchWindow()
		{
			EditorWindow.GetWindow<SearchWindow>();
		}

		public static void DoDirtyFsmPrefab()
		{
			if (dirtyFsmPrefab != null)
			{
				SetFsmDirty(dirtyFsmPrefab, errorCheck: false);
				dirtyFsmPrefab = null;
				RepaintAll();
			}
		}

		private void AddDelegatesToSelectedFsm()
		{
			if (!(SelectedFsmComponent == null))
			{
				RemoveDelegatesFromSelectedFsm();
				PlayMakerFSM selectedFsmComponent = SelectedFsmComponent;
				selectedFsmComponent.OnReset = (Action)Delegate.Combine(selectedFsmComponent.OnReset, new Action(OnResetFsm));
				PlayMakerFSM selectedFsmComponent2 = SelectedFsmComponent;
				selectedFsmComponent2.OnValidated = (Action)Delegate.Combine(selectedFsmComponent2.OnValidated, new Action(OnValidateFsm));
			}
		}

		private void RemoveDelegatesFromSelectedFsm()
		{
			if (!(SelectedFsmComponent == null))
			{
				PlayMakerFSM selectedFsmComponent = SelectedFsmComponent;
				selectedFsmComponent.OnReset = (Action)Delegate.Remove(selectedFsmComponent.OnReset, new Action(OnResetFsm));
				PlayMakerFSM selectedFsmComponent2 = SelectedFsmComponent;
				selectedFsmComponent2.OnValidated = (Action)Delegate.Remove(selectedFsmComponent2.OnValidated, new Action(OnValidateFsm));
			}
		}

		private void OnEditorDataChanged()
		{
			LoadEditorOnlyData(SelectedFsm);
			UpdateViews();
		}

		private void OnResetFsm()
		{
			UpdateViews();
			OnControlsChanged();
		}

		private static void OnValidateFsm()
		{
			if (IgnoreOnValidate)
			{
				IgnoreOnValidate = false;
			}
			else
			{
				UpdateViews();
			}
		}

		private static void AutoAddPlayMakerGUI()
		{
			if (FsmEditorSettings.AutoAddPlayMakerGUI)
			{
				AddPlayMakerGUI();
			}
		}

		private static void AddPlayMakerGUI()
		{
			if (!Application.isPlaying && Resources.FindObjectsOfTypeAll<PlayMakerGUI>().Length == 0)
			{
				PlayMakerGUI.Instance.enabled = true;
				UnityEngine.Debug.Log(Strings.LOG_Auto_Added_Playmaker_GUI);
			}
		}

		private void DoOpenReport()
		{
			OpenReportWindow();
			openReport = false;
		}

		public void ResetViews()
		{
			InvalidatePixelCache();
			FsmSelector.RefreshView();
			graphView.RefreshView();
			inspector.ResetView();
			GlobalEventsWindow.ResetView();
			FsmLogger.ResetView();
			RepaintAll();
		}

		private void ComponentWasAdded(UnityEngine.Component component)
		{
			ResetViews();
		}

		private static void SanityCheckFsm(Fsm fsm)
		{
			string text = "";
			text += fsm.SanityCheckStatePositions();
			text += fsm.SanityCheckExposedEvents();
			text += fsm.SanityCheckStartState();
			text += fsm.SanityCheckOutputIndices();
			if (!FsmPrefabs.IsPrefabOrPreview(fsm.OwnerObject) && !FsmPrefabs.IsPrefabInstance(fsm))
			{
				if (fsm.Variables.DeleteEmptyVariables())
				{
					text += "\nDeleted empty variable";
				}
			}
			else
			{
				fsm.Variables.CleanEmptyVariables();
			}
			if (!string.IsNullOrEmpty(text) && !EditorApplication.isPlayingOrWillChangePlaymode)
			{
				SetFsmDirty(fsm, errorCheck: true);
				GraphView.UpdateGraphBounds();
				UpdateViews();
				OnControlsChanged(fsm);
			}
		}

		private static void CheckAllFsmPrefabInstances()
		{
			string text = "Some Prefab Instances were disconnected from their Prefab Parents because their FSMs were modified:\n\n";
			string text2 = "PlayMaker Update: " + text;
			int num = 0;
			foreach (Fsm fsm in FsmList)
			{
				if (fsm.Owner != null && FsmPrefabs.DisconnectIfModifiedInstance(fsm))
				{
					num++;
					text2 = text2 + FsmUtility.GetFullFsmLabel(fsm) + "\n";
					if (num < 5)
					{
						text = text + FsmUtility.GetFullFsmLabel(fsm) + "\n";
					}
					else if (num == 5)
					{
						text += "...\n\nCheck Console for full list.";
					}
				}
			}
			if (num > 0)
			{
				Dialogs.OkDialog("Prefab Instance Check", text + "\n\nDisable this update in:\nPlayMaker > Preferences > Prefabs");
				UnityEngine.Debug.Log(text2 + "\n\nDisable this update in:\nPlayMaker > Preferences > Prefabs");
			}
			RepaintAll();
		}

		public static bool DisconnectCheck(Fsm fsm = null)
		{
			if (!FsmEditorSettings.DisconnectModifiedInstances)
			{
				return true;
			}
			if (breakPrefabAlreadyConfirmedThisUpdate)
			{
				return breakPrefabChoice;
			}
			if (fsm == null)
			{
				fsm = SelectedFsm;
			}
			if (!FsmPrefabs.IsPrefabInstance(fsm))
			{
				return true;
			}
			breakPrefabAlreadyConfirmedThisUpdate = true;
			breakPrefabChoice = Dialogs.BreakPrefabInstance();
			if (!breakPrefabChoice)
			{
				Keyboard.ResetFocus();
				return false;
			}
			DisconnectPrefabInstance();
			return true;
		}

		public static void DisconnectPrefabInstance()
		{
			FsmPrefabs.DisconnectPrefabInstance(SelectedFsm);
			StopEditingPrefabInstance();
			RepaintAll();
		}

		private static void CheckFsmPrefabInstance()
		{
			if (updateCount >= 4)
			{
				updateCount = 0;
				EditorApplication.update = (EditorApplication.CallbackFunction)Delegate.Remove(EditorApplication.update, new EditorApplication.CallbackFunction(CheckFsmPrefabInstance));
				FsmPrefabs.DisconnectIfModifiedInstance(SelectedFsm);
				FsmPrefabs.UpdateIsModifiedPrefabInstance(SelectedFsm);
				Repaint();
			}
			updateCount++;
		}
	}
}
