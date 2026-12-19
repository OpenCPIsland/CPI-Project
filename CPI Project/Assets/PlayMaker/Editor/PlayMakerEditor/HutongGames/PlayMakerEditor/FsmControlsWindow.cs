using JetBrains.Annotations;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class FsmControlsWindow : BaseEditorWindow
	{
		private GameObject gameObject;

		private FsmControlsPanel controlsPanel;

		private Vector2 scrollPosition;

		private bool showEnableCheckBoxes;

		private bool showEmptyFSMs;

		private readonly GUIContent showInInspector = new GUIContent("Add To Inspector", "Add a PlayMakerControls component to the GameObject.");

		public override void Initialize()
		{
			isToolWindow = true;
			minSize = new Vector2(200f, 50f);
			LoadSettings();
			OnSelectionChange();
		}

		private void LoadSettings()
		{
			showEnableCheckBoxes = FsmEditorSettings.FsmControlsShowEnabledCheckboxes;
			showEmptyFSMs = FsmEditorSettings.FsmControlsShowEmptyFSMs;
		}

		private void SaveSettings()
		{
			FsmEditorSettings.FsmControlsShowEnabledCheckboxes = showEnableCheckBoxes;
			FsmEditorSettings.FsmControlsShowEmptyFSMs = showEmptyFSMs;
			FsmEditorSettings.SaveSettings();
		}

		[UsedImplicitly]
		private void OnDisable()
		{
			SaveSettings();
		}

		public override void InitWindowTitle()
		{
			SetTitle("Controls");
		}

		private void InitTarget(GameObject target)
		{
			if (target == null)
			{
				controlsPanel = null;
				return;
			}
			if (controlsPanel == null || controlsPanel.targetGameObject != target)
			{
				controlsPanel = new FsmControlsPanel(target, unityInspectorMode: false);
			}
			gameObject = target;
			Repaint();
		}

		private void Reset()
		{
			controlsPanel = null;
			InitTarget(gameObject);
		}

		private void OnSelectionChange()
		{
			InitTarget(Selection.activeGameObject);
		}

		[UsedImplicitly]
		private void OnHierarchyChange()
		{
			Reset();
		}

		public override void DoGUI()
		{
			if (FsmEditorSettings.ShowHints)
			{
				GUILayout.Box("Shows all FSM controls on the selected GameObject", FsmEditorStyles.HintBox);
			}
			if (controlsPanel == null || controlsPanel.fsmCount == 0)
			{
				EditorGUILayout.HelpBox("Select a GameObject with one or more PlayMakerFSM components.", MessageType.Info);
				return;
			}
			GUILayout.Label(gameObject.name, EditorStyles.boldLabel);
			scrollPosition = GUILayout.BeginScrollView(scrollPosition);
			controlsPanel.OnGUI();
			GUILayout.FlexibleSpace();
			GUILayout.EndScrollView();
			FsmEditorGUILayout.Divider();
			if (FsmEditorGUILayout.CenteredButton(showInInspector, 180f) && gameObject.GetComponent<PlayMakerControls>() == null)
			{
				gameObject.AddComponent<PlayMakerControls>();
			}
			GUILayout.Space(4f);
		}

		public override void AddItemsToMenu(GenericMenu menu)
		{
			base.AddItemsToMenu(menu);
			FsmControls.AddSettingsMenuItems(menu);
		}
	}
}
