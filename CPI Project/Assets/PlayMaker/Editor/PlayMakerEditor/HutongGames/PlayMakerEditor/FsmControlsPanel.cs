using System;
using System.Collections.Generic;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class FsmControlsPanel
	{
		private readonly List<FsmControls> controls;

		public GameObject targetGameObject { get; private set; }

		public int fsmCount => controls.Count;

		public int controlsCount { get; private set; }

		public FsmControlsPanel(GameObject target, bool unityInspectorMode)
		{
			targetGameObject = target;
			controls = new List<FsmControls>();
			PlayMakerFSM[] components = target.GetComponents<PlayMakerFSM>();
			for (int i = 0; i < components.Length; i++)
			{
				FsmControls fsmControls = new FsmControls(components[i].Fsm)
				{
					UnityInspectorMode = unityInspectorMode
				};
				fsmControls.OnReset = (Action)Delegate.Combine(fsmControls.OnReset, new Action(UpdateCount));
				controls.Add(fsmControls);
			}
			UpdateCount();
		}

		~FsmControlsPanel()
		{
			foreach (FsmControls control in controls)
			{
				control.OnReset = (Action)Delegate.Remove(control.OnReset, new Action(UpdateCount));
			}
		}

		private void UpdateCount()
		{
			controlsCount = 0;
			foreach (FsmControls control in controls)
			{
				controlsCount += control.controlsCount;
			}
		}

		public void OnGUI()
		{
			FsmEditorStyles.Init();
			foreach (FsmControls control in controls)
			{
				control.OnGUI();
			}
			if (FsmEditorSettings.ShowHints || controlsCount == 0)
			{
				DoHintBox();
			}
		}

		private void DoHintBox()
		{
			GUILayout.Box("This view collects the exposed controls from all PlayMakerFSM components on this GameObject so you can see them in one place.\n\nUse the Variables panel in the Playmaker Editor to expose Variables as controls. Select a variable, then select 'Input'.", FsmEditorStyles.HintBox);
		}
	}
}
