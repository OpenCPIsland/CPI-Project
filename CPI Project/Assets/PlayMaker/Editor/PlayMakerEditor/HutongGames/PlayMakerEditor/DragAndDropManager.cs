using System;
using System.ComponentModel;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	[Localizable(false)]
	public static class DragAndDropManager
	{
		public enum DragMode
		{
			None,
			AddAction,
			MoveActions,
			AddTemplate,
			MoveProperty,
			Splitter
		}

		public static DragMode mode;

		private static int dragCount;

		public static Type AddAction { get; private set; }

		public static FsmTemplate AddTemplate { get; private set; }

		public static StateInspector.DraggingActions MoveActions { get; private set; }

		public static UnityEngine.Object DraggedObject
		{
			get
			{
				if (!IsDraggingObject)
				{
					return null;
				}
				return DragAndDrop.objectReferences[0];
			}
		}

		public static bool DragStarted => dragCount > 0;

		public static bool Active
		{
			get
			{
				if (!IsDragging)
				{
					return IsDraggingObject;
				}
				return true;
			}
		}

		public static bool IsDragging => mode != DragMode.None;

		public static bool IsDraggingSplitter => mode == DragMode.Splitter;

		public static bool IsDraggingObject => DragAndDrop.objectReferences.Length != 0;

		private static void SetMode(DragMode newMode)
		{
			mode = newMode;
		}

		public static bool StartMoveActions(StateInspector.DraggingActions actions)
		{
			bool result = StartDrag(DragMode.MoveActions, actions);
			MoveActions = actions;
			return result;
		}

		public static void StartAddAction(Type actionType)
		{
			StartDrag(DragMode.AddAction, actionType);
			AddAction = actionType;
		}

		public static void StartAddTemplate(FsmTemplate template)
		{
			StartDrag(DragMode.AddTemplate, template);
			AddTemplate = template;
		}

		public static void DraggingSplitter(bool state)
		{
			SetMode(state ? DragMode.Splitter : DragMode.None);
		}

		private static bool StartDrag(DragMode dragMode, object dragObject)
		{
			if (dragMode == mode)
			{
				return false;
			}
			if (dragCount++ < 3)
			{
				return false;
			}
			SetMode(dragMode);
			DragAndDrop.PrepareStartDrag();
			if (dragObject != null)
			{
				UnityEngine.Object obj = dragObject as UnityEngine.Object;
				if (obj != null)
				{
					DragAndDrop.objectReferences = new UnityEngine.Object[1] { obj };
				}
				else
				{
					DragAndDrop.objectReferences = new UnityEngine.Object[0];
					DragAndDrop.SetGenericData(dragMode.ToString(), dragObject);
				}
			}
			DragAndDrop.StartDrag(ObjectNames.NicifyVariableName(dragMode.ToString()));
			Event.current.Use();
			return true;
		}

		public static void Update()
		{
			if (Event.current != null && IsDragging)
			{
				if (Event.current.rawType == EventType.MouseUp || (Event.current.isKey && Event.current.keyCode == KeyCode.Escape))
				{
					Reset();
				}
				CheckForCancelled();
			}
		}

		public static void SetStandardVisualMode()
		{
			DragAndDrop.visualMode = (Event.current.shift ? DragAndDropVisualMode.Copy : DragAndDropVisualMode.Move);
		}

		public static void Reset()
		{
			SetMode(DragMode.None);
			AddAction = null;
			MoveActions = null;
			AddTemplate = null;
			dragCount = 0;
		}

		public static bool CheckForCancelled()
		{
			if (Event.current == null)
			{
				return false;
			}
			if (IsDragging && Event.current.isMouse && Event.current.type == EventType.MouseMove && DragAndDrop.visualMode == DragAndDropVisualMode.None)
			{
				UnityEngine.Debug.Log("DragAndDrop was canceled!");
				Reset();
				FsmEditor.Repaint(instant: true);
				return true;
			}
			return false;
		}
	}
}
