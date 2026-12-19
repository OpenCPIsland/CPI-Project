using System;
using System.Collections.Generic;
using System.ComponentModel;
using HutongGames.Editor;
using HutongGames.Extensions;
using HutongGames.PlayMaker;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	[Localizable(false)]
	public class FsmGraphView
	{
		private enum DraggingMode
		{
			None,
			State,
			Transition,
			ResizeNode,
			Selection,
			Minimap
		}

		private enum DragConstraint
		{
			None,
			X,
			Y
		}

		private static bool editingDisabled;

		private static string editingDisabledReason;

		private static bool updateVisibility;

		private static readonly List<FsmState> visibleStates = new List<FsmState>();

		private static readonly List<Link> visibleLinks = new List<Link>();

		private static readonly List<FsmEvent> outputEvents = new List<FsmEvent>();

		private static readonly List<FsmTransition> highlightedTransitions = new List<FsmTransition>();

		private static readonly List<FsmState> highlightedStates = new List<FsmState>();

		private readonly CanvasView canvasView;

		private Vector2 graphSize;

		private Rect view;

		private float zoom = 1f;

		private string graphLabel;

		private Event currentEvent;

		private EventType eventType;

		private bool isRepaint;

		private Vector2 currentMousePos;

		private Vector2 contextMenuPos;

		internal bool mouseOverGraphView;

		private bool mouseOverMinimap;

		private FsmState mouseOverState;

		private FsmTransition mouseOverTransition;

		private FsmTransition mouseOverGlobalTransition;

		private bool mouseOverStartBox;

		private Rect startBox;

		private static FsmTransition selectedGlobalTransition;

		private double mouseOverStateStartTime;

		private DraggingMode draggingMode;

		private readonly FsmState dummyDraggingState;

		private Vector2 dragStartPos;

		private List<FsmState> dragStates;

		private List<Vector2> dragStateStartPositions;

		private List<Vector2> allStateStartPositions;

		private bool dragStarted;

		private bool frameState;

		private bool graphExpanded;

		private DragConstraint dragConstraint;

		private FsmState firstStateLastUpdate;

		private GenericMenu delayedContextMenu;

		private bool forceContextMenu;

		private static Rect tempRect = default;

		private Rect minimapRect;

		private Rect minimapLocalRect;

		private float minimapScale;

		private float scaleToMinimap;

		private float minimapOffset;

		public static bool EditingDisable => editingDisabled;

		public bool IsDragging
		{
			get
			{
				if (draggingMode == DraggingMode.None)
				{
					return canvasView.MouseDown;
				}
				return true;
			}
		}

		public FsmGraphView()
		{
			dummyDraggingState = new FsmState((Fsm)null);
			canvasView = new CanvasView
			{
				ContentMargin = 300f
			};
		}

		public void Init()
		{
			canvasView.Init(FsmEditor.Window);
			ApplySettings();
			RefreshView();
		}

		public void RefreshView()
		{
			UpdateGraphSize();
			InitGraphLabel();
			zoom = canvasView.SetZoom(FsmEditor.Selection.Zoom);
			InitScale(zoom);
			canvasView.SetContentScrollPosition(FsmEditor.Selection.ScrollPosition);
			UpdateVisibility();
			FsmEditor.Repaint(instant: true);
		}

		public void FsmSelected()
		{
			UpdateGraphSize();
			SanityCheckGraphBounds();
			UpdateVisibility();
		}

		public void UpdateGraphLabel()
		{
			InitGraphLabel();
		}

		private void InitGraphLabel()
		{
			graphLabel = "";
			if (!FsmEditorSettings.ShowSelectedGameObjectLabel && !FsmEditorSettings.ShowSelectedFsmLabel)
			{
				return;
			}
			if (FsmEditor.SelectedTemplate != null)
			{
				if (FsmEditorSettings.ShowSelectedFsmLabel)
				{
					graphLabel = string.Format(Strings.Label_Selected_Template, FsmEditor.SelectedTemplate.name);
				}
				return;
			}
			if (FsmEditorSettings.ShowSelectedGameObjectLabel)
			{
				graphLabel = FsmEditor.SelectedFsmGameObjectName;
				if (FsmEditorSettings.ShowSelectedFsmLabel)
				{
					graphLabel += " : ";
				}
			}
			if (FsmEditorSettings.ShowSelectedFsmLabel)
			{
				graphLabel += Labels.GetFsmLabel(FsmEditor.SelectedFsm);
			}
		}

		[Localizable(false)]
		public void TakeScreenshot()
		{
			string fsmSavePath = Files.GetFsmSavePath(FsmEditor.SelectedFsm);
			canvasView.TakeScreenshot("../" + FsmEditorSettings.ScreenshotsPath + "/" + fsmSavePath);
		}

		public bool IsStateOffscreen(FsmState state)
		{
			if (state == null)
			{
				return false;
			}
			if (view.width == 0f || view.height == 0f)
			{
				return false;
			}
			if (state.Position.x < FsmEditor.Selection.ScrollPosition.x + 0f)
			{
				return true;
			}
			if (state.Position.y < FsmEditor.Selection.ScrollPosition.y + 0f)
			{
				return true;
			}
			if (state.Position.x + state.Position.width + 0f > FsmEditor.Selection.ScrollPosition.x + view.width)
			{
				return true;
			}
			if (state.Position.y + state.Position.height + 0f > FsmEditor.Selection.ScrollPosition.y + view.height)
			{
				return true;
			}
			return false;
		}

		public void SanityCheckGraphBounds()
		{
			bool flag = false;
			if (graphExpanded || graphSize.x > 100000f || graphSize.x < 1f)
			{
				flag = true;
			}
			else if (FsmEditor.SelectedFsm != null)
			{
				FsmState[] states = FsmEditor.SelectedFsm.States;
				for (int i = 0; i < states.Length; i++)
				{
					if (states[i].Position.x < 0f)
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				UnityEngine.Debug.Log(Strings.Fixed_Graph_View_Bounds);
				UpdateGraphBounds();
			}
		}

		public void UpdateGraphBounds(bool keepViewPosition = false)
		{
			Vector2 vector = MoveAllStatesToOrigin(FsmEditor.SelectedFsm);
			if (keepViewPosition)
			{
				canvasView.Pan(-vector);
			}
			UpdateGraphSize();
			FsmEditor.Repaint(instant: true);
		}

		public void UpdateGraphSize()
		{
			if (FsmEditor.SelectedFsm != null && !graphExpanded)
			{
				graphSize = default;
				FsmState[] states = FsmEditor.SelectedFsm.States;
				foreach (FsmState fsmState in states)
				{
					graphSize.x = Mathf.Max(graphSize.x, fsmState.Position.xMax);
					graphSize.y = Mathf.Max(graphSize.y, fsmState.Position.yMax);
				}
				graphSize.x = Mathf.Min(graphSize.x + 100f, 200000f);
				graphSize.y = Mathf.Min(graphSize.y + 200f, 200000f);
				canvasView.ContentSize = graphSize;
				UpdateVisibility();
			}
		}

		private void UpdateGraphBounds(Vector2 viewPos)
		{
			if (FsmEditor.SelectedFsm != null)
			{
				Vector2 vector = canvasView.ContentToViewCoordinates(viewPos);
				Vector2 vector2 = canvasView.LocalToWorldCoordinates(viewPos + canvasView.ContentOrigin);
				FsmState state = FsmEditor.SelectedFsm.GetState(FsmEditor.SelectedFsm.StartState);
				Vector2 localPos = new Vector2(state.Position.x, state.Position.y) * zoom;
				Vector2 vector3 = vector2 - canvasView.LocalToWorldCoordinates(localPos);
				UpdateGraphBounds();
				localPos = new Vector2(state.Position.x, state.Position.y) * zoom;
				vector2 = canvasView.LocalToWorldCoordinates(localPos) + vector3;
				canvasView.SetScrollPosition(canvasView.WorldToLocalCoordinates(vector2 - vector / zoom));
				graphExpanded = false;
				UpdateGraphSize();
			}
		}

		private void ExpandGraphBounds()
		{
			if (!graphExpanded)
			{
				Vector2 vector = new Vector2(100000f, 100000f);
				graphSize += vector * 2f;
				canvasView.ContentSize = graphSize;
				canvasView.SetScrollPosition(canvasView.ScrollPosition + vector * zoom);
				MoveAllStates(FsmEditor.SelectedFsm, vector);
				currentMousePos += vector * zoom;
				dragStartPos += vector * zoom;
				for (int i = 0; i < dragStateStartPositions.Count; i++)
				{
					dragStateStartPositions[i] += vector;
				}
				graphExpanded = true;
			}
		}

		[Localizable(false)]
		public void OnGUI(Rect area)
		{
			if (FsmEditor.SelectedFsmIsLocked)
			{
				GUILayout.Label("LOCKED");
			}
			EditorGUI.BeginDisabledGroup(FsmEditor.SelectedFsmIsLocked);
			view = area;
			currentEvent = Event.current;
			eventType = currentEvent.type;
			isRepaint = eventType == EventType.Repaint;
			DoBackground();
			DoCanvasView();
			DoGameStateIcon();
			if (isRepaint)
			{
				DrawMinimap();
				DrawFrame();
				DrawHintBox();
			}
			EditorGUI.EndDisabledGroup();
		}

		private void DoCanvasView()
		{
			if (updateVisibility && eventType == EventType.Layout)
			{
				DoUpdateVisibility();
			}
			mouseOverGraphView = canvasView.ActiveView.Contains(currentEvent.mousePosition);
			HandleMinimapInput();
			FsmEditor.Selection.ScrollPosition = canvasView.BeginGUILayout(view, FsmEditorSettings.ShowScrollBars);
			HandleMouseEvents();
			HandleKeyEvents();
			DoFsmGraph(canvasView.ContentArea);
			HandleDragAndDropObjects();
			DoContextMenu();
			canvasView.EndGUILayout();
			SetScale(canvasView.Scale);
			if (canvasView.ViewChanged)
			{
				UpdateVisibility();
				canvasView.ViewChanged = false;
			}
		}

		public void Update()
		{
			canvasView.Update();
			if (FsmEditor.SelectedFsm != null && FsmEditor.SelectedFsm.States[0] != firstStateLastUpdate)
			{
				updateVisibility = true;
				firstStateLastUpdate = FsmEditor.SelectedFsm.States[0];
				FsmEditor.SanityCheckSelection();
			}
			if (updateVisibility)
			{
				DoUpdateVisibility();
			}
		}

		public void FrameState(FsmState state)
		{
			FrameState(state, smooth: true);
		}

		public void FrameState(FsmState state, bool smooth)
		{
			if (state == null)
			{
				return;
			}
			Vector2 vector = new Vector2
			{
				x = state.Position.x + state.Position.width * 0.5f,
				y = state.Position.y + state.Position.height
			};
			if (smooth)
			{
				if (draggingMode == DraggingMode.None)
				{
					canvasView.StartPanToPosition(vector);
				}
			}
			else
			{
				canvasView.CancelAutoPan();
				canvasView.SetContentScrollPosition(vector);
			}
		}

		private bool IsMouseEvent()
		{
			if (!currentEvent.isMouse && !canvasView.IsEdgeScrolling)
			{
				return eventType == EventType.DragUpdated;
			}
			return true;
		}

		private void HandleMouseEvents()
		{
			if (FsmEditor.MouseUp)
			{
				HandleMouseUp();
			}
			else
			{
				if (!mouseOverGraphView)
				{
					return;
				}
				if (IsMouseEvent())
				{
					currentMousePos = currentEvent.mousePosition - canvasView.ContentOrigin;
				}
				UpdateMouseOverInfo(currentMousePos);
				if (FsmEditor.SelectedFsm != null)
				{
					switch (currentEvent.type)
					{
					case EventType.MouseDown:
						HandleMouseDown();
						break;
					case EventType.MouseDrag:
						HandleMouseDrag();
						break;
					}
					if (dragStarted && (draggingMode == DraggingMode.State || draggingMode == DraggingMode.Transition))
					{
						HandleMouseDrag();
					}
				}
				else if (eventType == EventType.MouseDown && EditorGUI.actionKey)
				{
					FsmBuilder.AddFsmToSelected();
					GUIUtility.ExitGUI();
				}
			}
		}

		private void HandleKeyEvents()
		{
			if (FsmEditor.InspectorHasFocus)
			{
				return;
			}
			if ((eventType == EventType.KeyUp && currentEvent.keyCode == KeyCode.BackQuote && GUIUtility.keyboardControl == 0) || (currentEvent.keyCode == KeyCode.BackQuote && Keyboard.Control()))
			{
				FsmEditor.OpenActionWindow();
			}
			else
			{
				if (eventType != EventType.KeyDown)
				{
					return;
				}
				KeyCode keyCode = currentEvent.keyCode;
				if (keyCode == KeyCode.F1)
				{
					EditorCommands.ToggleShowHints();
				}
				if (keyCode == KeyCode.F11 && FsmEditor.SelectedFsm != null)
				{
					TakeScreenshot();
				}
				if (GUIUtility.hotControl != 0)
				{
					return;
				}
				switch (keyCode)
				{
				case KeyCode.Return:
				{
					if (FsmEditor.SelectedState == null)
					{
						break;
					}
					if (FsmEditor.SelectedTransition == null)
					{
						SelectTransition(0);
						break;
					}
					FsmState toFsmState = FsmEditor.SelectedTransition.ToFsmState;
					if (toFsmState != null)
					{
						FsmEditor.SelectState(toFsmState, frameState: true);
					}
					break;
				}
				case KeyCode.Escape:
					if (FsmEditor.SelectedTransition != null)
					{
						SelectTransition(null);
					}
					break;
				case KeyCode.F:
					if (Application.isPlaying && FsmEditor.SelectedFsm != null && FsmEditor.SelectedFsm.ActiveState != null)
					{
						FsmEditor.SelectState(FsmEditor.SelectedFsm.ActiveState, frameState: true);
					}
					else
					{
						FrameState(FsmEditor.SelectedState);
					}
					break;
				case KeyCode.Home:
					if (FsmEditor.SelectedFsm != null)
					{
						FrameState(FsmEditor.SelectStateByName(FsmEditor.SelectedFsm.StartState));
					}
					break;
				case KeyCode.UpArrow:
					SelectUp();
					break;
				case KeyCode.DownArrow:
					SelectDown();
					break;
				case KeyCode.LeftArrow:
					SelectLeft();
					break;
				case KeyCode.RightArrow:
					SelectRight();
					break;
				}
				if (!EditorGUI.actionKey)
				{
					return;
				}
				if (Event.current.alt)
				{
					switch (keyCode)
					{
					case KeyCode.DownArrow:
						SetLinkConstraint(FsmEditor.SelectedTransition, FsmTransition.CustomLinkConstraint.None);
						break;
					case KeyCode.UpArrow:
						ToggleLinkStyle(FsmEditor.SelectedTransition);
						break;
					}
					return;
				}
				switch (keyCode)
				{
				case KeyCode.LeftArrow:
					SetLinkConstraint(FsmEditor.SelectedTransition, FsmTransition.CustomLinkConstraint.LockLeft);
					break;
				case KeyCode.RightArrow:
					SetLinkConstraint(FsmEditor.SelectedTransition, FsmTransition.CustomLinkConstraint.LockRight);
					break;
				case KeyCode.DownArrow:
					EditorCommands.MoveTransitionDown(FsmEditor.SelectedTransition);
					break;
				case KeyCode.UpArrow:
					EditorCommands.MoveTransitionUp(FsmEditor.SelectedTransition);
					break;
				}
			}
		}

		private void SelectTransition(int index)
		{
			if (FsmEditor.SelectedState != null && index > -1 && index < FsmEditor.SelectedState.Transitions.Length)
			{
				SelectTransition(FsmEditor.SelectedState.Transitions[index]);
			}
		}

		private void SelectTransition(FsmTransition transition)
		{
			EditorCommands.SelectTransition(transition);
		}

		private void SelectUp()
		{
			if (EditorGUI.actionKey)
			{
				return;
			}
			if (FsmEditor.SelectedTransition != null)
			{
				int selectedTransitionIndex = FsmEditor.SelectedTransitionIndex;
				if (selectedTransitionIndex > 0)
				{
					SelectTransition(selectedTransitionIndex - 1);
				}
			}
			else if (FsmEditor.SelectedState != null)
			{
				FsmState fsmState = FindAbove(FsmEditor.SelectedFsm, FsmEditor.SelectedState);
				if (fsmState != null)
				{
					FsmEditor.SelectState(fsmState, frameState: true);
				}
			}
		}

		private void SelectDown()
		{
			if (EditorGUI.actionKey)
			{
				return;
			}
			if (FsmEditor.SelectedTransition != null)
			{
				int selectedTransitionIndex = FsmEditor.SelectedTransitionIndex;
				if (selectedTransitionIndex < FsmEditor.SelectedState.Transitions.Length - 1)
				{
					SelectTransition(selectedTransitionIndex + 1);
				}
			}
			else if (FsmEditor.SelectedState != null)
			{
				FsmState fsmState = FindBelow(FsmEditor.SelectedFsm, FsmEditor.SelectedState);
				if (fsmState != null)
				{
					FsmEditor.SelectState(fsmState, frameState: true);
				}
			}
		}

		private void SelectLeft()
		{
			if (EditorGUI.actionKey)
			{
				return;
			}
			if (FsmEditor.SelectedTransition != null)
			{
				if (!string.IsNullOrEmpty(FsmEditor.SelectedTransition.ToState))
				{
					FsmEditor.SelectStateByName(FsmEditor.SelectedTransition.ToState);
				}
			}
			else if (FsmEditor.SelectedState != null)
			{
				FsmState fsmState = FindLeft(FsmEditor.SelectedFsm, FsmEditor.SelectedState);
				if (fsmState != null)
				{
					FsmEditor.SelectState(fsmState, frameState: true);
				}
			}
		}

		private void SelectRight()
		{
			if (EditorGUI.actionKey)
			{
				return;
			}
			if (FsmEditor.SelectedTransition != null)
			{
				if (!string.IsNullOrEmpty(FsmEditor.SelectedTransition.ToState))
				{
					FsmEditor.SelectStateByName(FsmEditor.SelectedTransition.ToState);
				}
			}
			else if (FsmEditor.SelectedState != null)
			{
				FsmState fsmState = FindRight(FsmEditor.SelectedFsm, FsmEditor.SelectedState);
				if (fsmState != null)
				{
					FsmEditor.SelectState(fsmState, frameState: true);
				}
			}
		}

		private static FsmState FindAbove(Fsm fsm, FsmState state)
		{
			Vector2 vector = new Vector2(state.Position.x + state.Position.width / 2f, state.Position.y);
			float num = float.MaxValue;
			FsmState result = null;
			FsmState[] states = fsm.States;
			foreach (FsmState fsmState in states)
			{
				if (fsmState != state && !(fsmState.Position.y > vector.y))
				{
					Vector2 vector2 = new Vector2(fsmState.Position.x + fsmState.Position.width / 2f, fsmState.Position.y);
					float num2 = Math.Abs(vector.x - vector2.x) * 2f + vector.y - vector2.y;
					if (num2 < num)
					{
						num = num2;
						result = fsmState;
					}
				}
			}
			return result;
		}

		private static FsmState FindBelow(Fsm fsm, FsmState state)
		{
			Vector2 vector = new Vector2(state.Position.x + state.Position.width / 2f, state.Position.yMax);
			float num = float.MaxValue;
			FsmState result = null;
			FsmState[] states = fsm.States;
			foreach (FsmState fsmState in states)
			{
				if (fsmState != state && !(fsmState.Position.y < vector.y))
				{
					Vector2 vector2 = new Vector2(fsmState.Position.x + fsmState.Position.width / 2f, fsmState.Position.y);
					float num2 = Mathf.Abs(vector.x - vector2.x) * 2f + vector2.y - vector.y;
					if (num2 < num)
					{
						num = num2;
						result = fsmState;
					}
				}
			}
			return result;
		}

		private static FsmState FindLeft(Fsm fsm, FsmState state)
		{
			Vector2 vector = new Vector2(state.Position.x, state.Position.y + state.Position.height / 2f);
			float num = float.MaxValue;
			FsmState result = null;
			FsmState[] states = fsm.States;
			foreach (FsmState fsmState in states)
			{
				if (fsmState != state && !(fsmState.Position.xMax > vector.x))
				{
					Vector2 vector2 = new Vector2(fsmState.Position.xMax, fsmState.Position.y + fsmState.Position.height / 2f);
					float num2 = vector.x - vector2.x + Mathf.Abs(vector.y - vector2.y) * 2f;
					if (num2 < num)
					{
						num = num2;
						result = fsmState;
					}
				}
			}
			return result;
		}

		private static FsmState FindRight(Fsm fsm, FsmState state)
		{
			Vector2 center = state.Position.center;
			float num = float.MaxValue;
			FsmState result = null;
			FsmState[] states = fsm.States;
			foreach (FsmState fsmState in states)
			{
				if (fsmState != state && !(fsmState.Position.x < center.x))
				{
					Vector2 vector = new Vector2(fsmState.Position.x, fsmState.Position.y + fsmState.Position.height / 2f);
					float num2 = vector.x - center.x + Mathf.Abs(center.y - vector.y) * 2f;
					if (num2 < num)
					{
						num = num2;
						result = fsmState;
					}
				}
			}
			return result;
		}

		private void UpdateMouseOverInfo(Vector2 mousePos)
		{
			FsmState fsmState = mouseOverState;
			mouseOverState = null;
			mouseOverTransition = null;
			mouseOverGlobalTransition = null;
			mouseOverStartBox = false;
			if (FsmEditor.SelectedFsm == null)
			{
				return;
			}
			mouseOverStartBox = startBox.Contains(mousePos);
			foreach (FsmState visibleState in visibleStates)
			{
				Rect source = ScaleRect(visibleState.Position);
				if (source.Contains(mousePos))
				{
					mouseOverState = visibleState;
					if (mouseOverState != fsmState)
					{
						mouseOverStateStartTime = EditorApplication.timeSinceStartup;
					}
					int num = (int)Mathf.Floor((mousePos.y - source.y) / FsmEditorStyles.StateRowHeight);
					if (num > 0 && num <= visibleState.Transitions.Length)
					{
						mouseOverTransition = visibleState.Transitions[num - 1];
					}
					continue;
				}
				List<FsmTransition> globalTransitionsToState = FsmEditor.SelectedFsm.GetGlobalTransitionsToState(visibleState);
				if (globalTransitionsToState.Count != 0)
				{
					Rect rect = new Rect(source);
					rect.height = (float)globalTransitionsToState.Count * FsmEditorStyles.StateRowHeight;
					Rect rect2 = rect;
					rect2.y -= rect2.height + 32f * zoom;
					if (rect2.Contains(mousePos))
					{
						int index = (int)Mathf.Floor((mousePos.y - rect2.y) / FsmEditorStyles.StateRowHeight);
						mouseOverGlobalTransition = globalTransitionsToState[index];
					}
				}
			}
		}

		private void HandleMouseDown()
		{
			int button = currentEvent.button;
			if ((uint)button <= 1u)
			{
				if (mouseOverStartBox)
				{
					FsmState state = FsmEditor.SelectedFsm.GetState(FsmEditor.SelectedFsm.StartState);
					FsmEditor.Selection.SelectState(state, currentEvent.shift);
				}
				else if (mouseOverGlobalTransition != null)
				{
					if (currentEvent.clickCount > 1)
					{
						FsmEditor.Inspector.SetMode(InspectorMode.EventManager);
					}
					FsmEditor.EventsManager.SelectEvent(mouseOverGlobalTransition.FsmEvent);
					FsmState state2 = FsmEditor.SelectedFsm.GetState(mouseOverGlobalTransition.ToState);
					FsmEditor.Selection.SelectState(state2, currentEvent.shift);
					if (currentEvent.alt && Application.isPlaying)
					{
						FsmEditor.SelectedFsm.Event(mouseOverGlobalTransition.FsmEvent);
					}
				}
				else if (mouseOverTransition != null)
				{
					if (currentEvent.alt)
					{
						FsmEditor.SelectState(FsmEditor.SelectStateByName(mouseOverTransition.ToState), frameState: true);
						FsmEditor.Inspector.SetMode(InspectorMode.StateInspector);
					}
					else
					{
						FsmEditor.Selection.SelectState(mouseOverState, currentEvent.shift);
					}
					if (FsmEditor.SelectedState == mouseOverState)
					{
						FsmEditor.Selection.SelectTransition(mouseOverTransition);
						if (currentEvent.clickCount > 1)
						{
							FsmEditor.Inspector.SetMode(InspectorMode.EventManager);
						}
						FsmEditor.EventsManager.SelectEvent(mouseOverTransition.FsmEvent);
					}
					if (currentEvent.button == 0)
					{
						if (draggingMode != DraggingMode.Transition)
						{
							MouseDragStart();
						}
						draggingMode = DraggingMode.Transition;
						if (currentEvent.alt && Application.isPlaying)
						{
							FsmEditor.SelectedFsm.Event(mouseOverTransition.FsmEvent);
						}
					}
				}
				else if (mouseOverState != null)
				{
					FsmEditor.Selection.SelectState(mouseOverState, currentEvent.shift, currentEvent.alt);
					FsmEditor.Inspector.SetMode(InspectorMode.StateInspector);
					frameState = true;
					if (currentEvent.button == 0)
					{
						if (draggingMode != DraggingMode.State)
						{
							MouseDragStart();
						}
						draggingMode = DraggingMode.State;
						if (currentEvent.alt && Application.isPlaying)
						{
							FsmTransition fsmTransition = FsmEditor.SelectedFsm.FindTransitionToStateFromActiveState(mouseOverState);
							if (fsmTransition != null)
							{
								FsmEditor.SelectedFsm.Event(fsmTransition.FsmEvent);
								FsmEditor.Selection.SelectTransition(null);
							}
							else if (EditorGUI.actionKey)
							{
								FsmEditor.SelectedFsm.SetState(mouseOverState.Name);
							}
							else
							{
								UnityEngine.Debug.Log(string.Format(Strings.Log_No_Transition_To_State, mouseOverState.Name));
								EditorApplication.Beep();
							}
						}
					}
				}
				else
				{
					FsmEditor.Selection.SelectState(null, currentEvent.shift, currentEvent.alt);
					if (currentEvent.button == 0 && !Keyboard.Alt())
					{
						if (draggingMode != DraggingMode.Selection)
						{
							MouseDragStart();
						}
						draggingMode = DraggingMode.Selection;
						Event.current.Use();
					}
				}
			}
			UpdateVisibility();
			FsmEditor.Repaint();
			ToolWindow.UpdateView();
		}

		private void MouseDragStart()
		{
			dragStartPos = currentMousePos;
			dragStarted = false;
			dragStates = new List<FsmState>(FsmEditor.Selection.States);
			dragStateStartPositions = new List<Vector2>();
			foreach (FsmState dragState in dragStates)
			{
				dragStateStartPositions.Add(new Vector2(dragState.Position.x, dragState.Position.y));
			}
			allStateStartPositions = new List<Vector2>();
			FsmState[] states = FsmEditor.SelectedFsm.States;
			foreach (FsmState fsmState in states)
			{
				allStateStartPositions.Add(new Vector2(fsmState.Position.x, fsmState.Position.y));
			}
		}

		private bool OverDragThreshold()
		{
			return (currentMousePos - dragStartPos).magnitude > 3f;
		}

		private void HandleMouseDrag()
		{
			FsmEditor.Repaint();
			switch (draggingMode)
			{
			case DraggingMode.State:
				if (!dragStarted)
				{
					dragStarted = OverDragThreshold();
					if (!editingDisabled && dragStarted)
					{
						ExpandGraphBounds();
					}
				}
				else if (!editingDisabled)
				{
					DoDragStates();
				}
				break;
			case DraggingMode.Transition:
				if (dragStarted)
				{
					canvasView.DoEdgeScroll();
				}
				else if (mouseOverState != FsmEditor.SelectedState)
				{
					dragStarted = true;
					ExpandGraphBounds();
				}
				break;
			case DraggingMode.Selection:
				if (!dragStarted)
				{
					dragStarted = OverDragThreshold();
				}
				break;
			case DraggingMode.ResizeNode:
				break;
			}
		}

		private void DoDragStates()
		{
			Vector2 vector = canvasView.DoEdgeScroll();
			int num = 0;
			Vector2 vector2 = currentMousePos - dragStartPos + vector;
			foreach (FsmState dragState in dragStates)
			{
				UpdateStatePosition(dragState, dragStateStartPositions[num] + vector2 / zoom);
				if (currentEvent.shift)
				{
					ConstrainDragToAxis();
				}
				else
				{
					dragConstraint = DragConstraint.None;
				}
				num++;
			}
			if ((!FsmEditorSettings.SnapToGrid && EditorGUI.actionKey) || (FsmEditorSettings.SnapToGrid && !EditorGUI.actionKey))
			{
				SnapDraggedStatesToGrid();
			}
		}

		private void ConstrainDragToAxis()
		{
			if (dragConstraint == DragConstraint.None)
			{
				float num = currentMousePos.x - dragStartPos.x;
				float f = currentMousePos.y - dragStartPos.y;
				if (!(Math.Abs(num) < 3f) || !(Math.Abs(num) < 3f))
				{
					dragConstraint = ((Mathf.Abs(num) > Mathf.Abs(f)) ? DragConstraint.X : DragConstraint.Y);
				}
				return;
			}
			if (dragConstraint == DragConstraint.X)
			{
				int num2 = 0;
				{
					foreach (FsmState selectedState in FsmEditor.SelectedStates)
					{
						selectedState.Position = new Rect(selectedState.Position.x, dragStateStartPositions[num2].y, selectedState.Position.width, selectedState.Position.height);
						num2++;
					}
					return;
				}
			}
			int num3 = 0;
			foreach (FsmState selectedState2 in FsmEditor.SelectedStates)
			{
				selectedState2.Position = new Rect(dragStateStartPositions[num3].x, selectedState2.Position.y, selectedState2.Position.width, selectedState2.Position.height);
				num3++;
			}
		}

		private void SnapStateToGrid(FsmState state)
		{
			if (state != null)
			{
				Vector2 vector = new Vector2(state.Position.x, state.Position.y);
				int snapGridSize = FsmEditorSettings.SnapGridSize;
				Vector2 offset = new Vector2(SnapFloatToGrid(vector.x, snapGridSize), SnapFloatToGrid(vector.y, snapGridSize)) - vector;
				TranslateState(state, offset);
			}
		}

		private void SnapDraggedStatesToGrid()
		{
			if (FsmEditor.SelectedState == null)
			{
				return;
			}
			Vector2 vector = default;
			if (FsmEditor.SelectedState != null)
			{
				vector = new Vector2(FsmEditor.SelectedState.Position.x, FsmEditor.SelectedState.Position.y);
			}
			int snapGridSize = FsmEditorSettings.SnapGridSize;
			Vector2 offset = new Vector2(SnapFloatToGrid(vector.x, snapGridSize), SnapFloatToGrid(vector.y, snapGridSize)) - vector;
			foreach (FsmState dragState in dragStates)
			{
				TranslateState(dragState, offset);
			}
		}

		private static float SnapFloatToGrid(float x, float gridSize)
		{
			return Mathf.Floor(x / gridSize) * gridSize;
		}

		public void CancelDraggingStates()
		{
			if (draggingMode == DraggingMode.State)
			{
				draggingMode = DraggingMode.None;
				UpdateGraphBounds(currentMousePos);
			}
		}

		private void HandleMouseUp()
		{
			FsmEditor.MouseUpHandled();
			FsmEditor.Repaint();
			switch (draggingMode)
			{
			case DraggingMode.State:
				if (editingDisabled)
				{
					DisplayEditingDisabledNotification();
				}
				else if (dragStarted)
				{
					UpdateGraphBounds(currentMousePos);
					List<Vector2> list2 = new List<Vector2>();
					for (int j = 0; j < FsmEditor.SelectedFsm.States.Length; j++)
					{
						FsmState fsmState3 = FsmEditor.SelectedFsm.States[j];
						list2.Add(new Vector2(fsmState3.Position.x, fsmState3.Position.y));
						UpdateStatePosition(fsmState3, allStateStartPositions[j]);
					}
					FsmEditor.RecordUndo(Strings.Command_Move_State);
					for (int k = 0; k < FsmEditor.SelectedFsm.States.Length; k++)
					{
						UpdateStatePosition(FsmEditor.SelectedFsm.States[k], list2[k]);
					}
					FsmEditor.SetFsmDirty(errorCheck: false);
				}
				else
				{
					if (FsmEditor.SelectedState == null || !EditorGUI.actionKey || currentEvent.alt)
					{
						break;
					}
					if (currentEvent.shift)
					{
						EditorCommands.DeleteSelectedState();
					}
					else if (EditorCommands.AddTransitionToSelectedState())
					{
						if (!FsmEditor.SelectedState.HasFinishedTransition())
						{
							ContextMenuSelectEvent(FsmEvent.Finished);
						}
						else
						{
							GenerateEventSelectionsMenu().ShowAsContext();
						}
						UpdateGraphBounds(currentMousePos);
					}
				}
				break;
			case DraggingMode.Transition:
				if (editingDisabled)
				{
					DisplayEditingDisabledNotification();
				}
				else if (dragStarted)
				{
					UpdateGraphBounds(currentMousePos);
					if (FsmEditor.SelectedTransition != null)
					{
						if (mouseOverState != null)
						{
							SetSelectedTransitionTarget(mouseOverState);
						}
						else if (EditorGUI.actionKey)
						{
							FsmTransition selectedTransition = FsmEditor.SelectedTransition;
							FsmState fsmState2 = AddState(new Vector2(dummyDraggingState.Position.x - 100000f, dummyDraggingState.Position.y - 100000f));
							EditorCommands.SetTransitionTarget(selectedTransition, fsmState2.Name);
						}
					}
				}
				else if (EditorGUI.actionKey && currentEvent.shift)
				{
					EditorCommands.DeleteSelectedTransition();
				}
				break;
			case DraggingMode.Selection:
				if (dragStarted)
				{
					FsmEditor.Repaint(instant: true);
					float width = Mathf.Abs(currentMousePos.x - dragStartPos.x);
					float height = Mathf.Abs(currentMousePos.y - dragStartPos.y);
					Rect rect = new Rect(Mathf.Min(dragStartPos.x, currentMousePos.x), Mathf.Min(dragStartPos.y, currentMousePos.y), width, height);
					if (FsmEditor.SelectedFsm == null)
					{
						break;
					}
					bool flag = dragStartPos.x > currentMousePos.x;
					List<FsmState> list = new List<FsmState>();
					FsmState[] states = FsmEditor.SelectedFsm.States;
					foreach (FsmState fsmState in states)
					{
						Rect rect2 = ScaleRect(fsmState.Position);
						if (flag)
						{
							if (rect.IntersectsWith(rect2))
							{
								list.Add(fsmState);
							}
						}
						else if (rect.Contains(rect2))
						{
							list.Add(fsmState);
						}
					}
					FsmEditor.Selection.SelectStates(list, currentEvent.shift, currentEvent.alt);
				}
				else if (EditorGUI.actionKey && !currentEvent.shift)
				{
					AddState(currentMousePos / zoom);
				}
				break;
			}
			draggingMode = DraggingMode.None;
			if (frameState && currentEvent.button == 0 && FsmEditorSettings.FrameSelectedState && !dragStarted && FsmEditor.GraphView.IsStateOffscreen(FsmEditor.SelectedState))
			{
				FsmEditor.GraphView.FrameState(FsmEditor.SelectedState);
				frameState = false;
			}
			FsmEditor.Repaint();
		}

		public void EnableEditing()
		{
			editingDisabled = false;
		}

		public void DisableEditing(string reason)
		{
			editingDisabled = true;
			editingDisabledReason = reason;
		}

		private void DisplayEditingDisabledNotification()
		{
			FsmEditor.Window.ShowNotification(new GUIContent(editingDisabledReason));
		}

		private void DoContextMenu()
		{
			if (eventType == EventType.Repaint && delayedContextMenu != null)
			{
				if (forceContextMenu)
				{
					forceContextMenu = false;
					delayedContextMenu = null;
					FsmEditor.Window.SendEvent(new Event
					{
						type = EventType.MouseUp
					});
					GUIHelpers.SafeExitGUI();
				}
				else
				{
					delayedContextMenu.ShowAsContext();
					FsmEditor.Repaint(instant: true);
					forceContextMenu = true;
				}
			}
			if (eventType != EventType.ContextClick || !mouseOverGraphView)
			{
				return;
			}
			contextMenuPos = currentMousePos;
			if (editingDisabled)
			{
				DisplayEditingDisabledNotification();
			}
			else
			{
				contextMenuPos = currentMousePos;
				if (FsmEditor.SelectedFsm == null)
				{
					if (Selection.activeGameObject != null && !EditorUtility.IsPersistent(Selection.activeGameObject))
					{
						GenerateAddFsmContextMenu().ShowAsContext();
					}
				}
				else
				{
					delayedContextMenu = GenerateContextMenu();
					FsmEditor.Repaint(instant: true);
				}
			}
			currentEvent.Use();
		}

		private static GenericMenu GenerateAddFsmContextMenu()
		{
			GenericMenu genericMenu = new GenericMenu();
			genericMenu.AddItem(new GUIContent(Strings.Menu_Add_FSM), on: false, FsmBuilder.AddFsmToSelected);
			if (FsmEditor.Clipboard.CanPaste())
			{
				genericMenu.AddItem(new GUIContent(Strings.Menu_Paste_FSM), on: false, EditorCommands.PasteFsm);
			}
			else
			{
				genericMenu.AddDisabledItem(new GUIContent(Strings.Menu_Paste_FSM));
			}
			Menus.AddTemplateItems(genericMenu, Strings.Command_Paste_Template, EditorCommands.AddTemplateToSelected);
			Menus.AddTemplateItems(genericMenu, Strings.Label_Use_Template, EditorCommands.AddFsmAndUseTemplateWithSelected);
			return genericMenu;
		}

		[Localizable(false)]
		private GenericMenu GenerateContextMenu()
		{
			GenericMenu genericMenu = new GenericMenu();
			string text = Menus.MakeMenuRoot(Strings.Menu_Transition_Event);
			if (mouseOverGlobalTransition != null)
			{
				FsmEditor.SelectStateByName(mouseOverGlobalTransition.ToState, frameState: false);
				selectedGlobalTransition = mouseOverGlobalTransition;
				List<FsmInfo> list = new List<FsmInfo>();
				foreach (FsmInfo eventSentBy in FsmSearch.GetSearch(FsmEditor.SelectedFsm).GetEventSentByList(selectedGlobalTransition.EventName))
				{
					if (FsmInfo.DoesActionEventTargetGlobalTransition(eventSentBy, FsmEditor.SelectedFsm))
					{
						list.Add(eventSentBy);
					}
				}
				if (list.Count == 0)
				{
					genericMenu.AddDisabledItem(new GUIContent(Strings.Menu_Sent_By));
				}
				else
				{
					foreach (FsmInfo item in list)
					{
						if (item.fsm == FsmEditor.SelectedFsm)
						{
							genericMenu.AddItem(new GUIContent($"{Strings.Menu_Sent_By}/{item.state.Name} : {Labels.GetActionLabel(item.action)}"), on: false, FsmInfo.SelectFsmInfo, item);
						}
					}
					foreach (FsmInfo item2 in list)
					{
						if (item2.fsm != FsmEditor.SelectedFsm)
						{
							string fullStateLabel = Labels.GetFullStateLabel(item2.state);
							genericMenu.AddItem(new GUIContent($"{Strings.Menu_Sent_By}/{fullStateLabel} : {Labels.GetActionLabel(item2.action)}"), on: false, FsmInfo.SelectFsmInfo, item2);
						}
					}
				}
				genericMenu.AddSeparator("");
				FsmEvent[] events = FsmEditor.SelectedFsm.Events;
				foreach (FsmEvent fsmEvent in events)
				{
					genericMenu.AddItem(Menus.FormatItem(text + fsmEvent.Name), fsmEvent == selectedGlobalTransition.FsmEvent, ContextMenuSelectGlobalEvent, fsmEvent);
				}
				FsmEvent fsmEvent2 = FsmEvent.GetFsmEvent("FINISHED");
				genericMenu.AddItem(new GUIContent(text + "FINISHED"), selectedGlobalTransition.FsmEvent == fsmEvent2, ContextMenuSelectGlobalEvent, fsmEvent2);
				genericMenu = ActionEditor.AddCommonEventMenus(genericMenu, text, selectedGlobalTransition.FsmEvent, ContextMenuSelectGlobalEvent);
				genericMenu.AddSeparator("");
				genericMenu.AddItem(new GUIContent(Strings.Menu_Clear_Transition_Event), on: false, ContextMenuSelectGlobalEvent, null);
				genericMenu.AddItem(new GUIContent(Strings.Menu_Delete_Transition), on: false, DeleteGlobalTransition, mouseOverGlobalTransition);
			}
			else if (FsmEditor.SelectedTransition != null)
			{
				List<FsmInfo> list2 = new List<FsmInfo>();
				foreach (FsmInfo eventSentBy2 in FsmSearch.GetSearch(FsmEditor.SelectedFsm).GetEventSentByList(FsmEditor.SelectedTransition.EventName))
				{
					if (FsmInfo.DoesActionEventTargetLocalTransition(eventSentBy2, FsmEditor.SelectedState))
					{
						list2.Add(eventSentBy2);
					}
				}
				if (list2.Count == 0)
				{
					genericMenu.AddDisabledItem(new GUIContent(Strings.Menu_Sent_By));
				}
				else
				{
					string text2 = Menus.MakeMenuRoot(Strings.Menu_GraphView_Sent_By);
					foreach (FsmInfo item3 in list2)
					{
						if (item3.fsm == FsmEditor.SelectedFsm)
						{
							genericMenu.AddItem(new GUIContent(text2 + item3.state.Name + " : " + Labels.GetActionLabel(item3.action)), on: false, FsmInfo.SelectFsmInfo, item3);
						}
					}
					foreach (FsmInfo item4 in list2)
					{
						if (item4.fsm != FsmEditor.SelectedFsm)
						{
							string fullStateLabel2 = Labels.GetFullStateLabel(item4.state);
							genericMenu.AddItem(new GUIContent(text2 + fullStateLabel2 + " : " + Labels.GetActionLabel(item4.action)), on: false, FsmInfo.SelectFsmInfo, item4);
						}
					}
				}
				genericMenu.AddSeparator("");
				FsmEvent fsmEvent3 = FsmEditor.SelectedTransition.FsmEvent;
				FsmEvent[] events = FsmEditor.SelectedFsm.Events;
				foreach (FsmEvent fsmEvent4 in events)
				{
					genericMenu.AddItem(Menus.FormatItem(text + fsmEvent4.Name), fsmEvent4 == fsmEvent3, ContextMenuSelectEvent, fsmEvent4);
				}
				FsmEvent fsmEvent5 = FsmEvent.GetFsmEvent("FINISHED");
				genericMenu.AddItem(new GUIContent(text + "FINISHED"), fsmEvent3 == fsmEvent5, ContextMenuSelectEvent, fsmEvent5);
				genericMenu = ActionEditor.AddCommonEventMenus(genericMenu, text, FsmEditor.SelectedTransition.FsmEvent, ContextMenuSelectEvent);
				string toState = FsmEditor.SelectedTransition.ToState;
				string text3 = Menus.MakeMenuRoot(Strings.Menu_GraphView_Transition_Target);
				FsmState[] states = FsmEditor.SelectedFsm.States;
				foreach (FsmState fsmState in states)
				{
					genericMenu.AddItem(new GUIContent(text3 + fsmState.Name), toState == fsmState.Name, ContextMenuSelectTransitionTarget, fsmState.Name);
				}
				genericMenu.AddSeparator("");
				genericMenu.AddItem(new GUIContent(Strings.Menu_GraphView_Link_Style_Default), FsmEditor.SelectedTransition.LinkStyle == FsmTransition.CustomLinkStyle.Default, EditorCommands.SetTransitionLinkStyle, FsmTransition.CustomLinkStyle.Default);
				genericMenu.AddItem(new GUIContent(Strings.Menu_GraphView_Link_Style_Bezier), FsmEditor.SelectedTransition.LinkStyle == FsmTransition.CustomLinkStyle.Bezier, EditorCommands.SetTransitionLinkStyle, FsmTransition.CustomLinkStyle.Bezier);
				genericMenu.AddItem(new GUIContent(Strings.Menu_GraphView_Link_Style_Circuit), FsmEditor.SelectedTransition.LinkStyle == FsmTransition.CustomLinkStyle.Circuit, EditorCommands.SetTransitionLinkStyle, FsmTransition.CustomLinkStyle.Circuit);
				genericMenu.AddItem(new GUIContent(Strings.Menu_GraphView_Link_Style_Direct), FsmEditor.SelectedTransition.LinkStyle == FsmTransition.CustomLinkStyle.Direct, EditorCommands.SetTransitionLinkStyle, FsmTransition.CustomLinkStyle.Direct);
				genericMenu.AddItem(new GUIContent("Link Start/Auto"), FsmEditor.SelectedTransition.LinkConstraint == FsmTransition.CustomLinkConstraint.None, EditorCommands.SetTransitionLinkConstraint, FsmTransition.CustomLinkConstraint.None);
				genericMenu.AddItem(new GUIContent("Link Start/Lock To Left"), FsmEditor.SelectedTransition.LinkConstraint == FsmTransition.CustomLinkConstraint.LockLeft, EditorCommands.SetTransitionLinkConstraint, FsmTransition.CustomLinkConstraint.LockLeft);
				genericMenu.AddItem(new GUIContent("Link Start/Lock To Right"), FsmEditor.SelectedTransition.LinkConstraint == FsmTransition.CustomLinkConstraint.LockRight, EditorCommands.SetTransitionLinkConstraint, FsmTransition.CustomLinkConstraint.LockRight);
				genericMenu.AddItem(new GUIContent("Link End/Auto"), FsmEditor.SelectedTransition.LinkTarget == FsmTransition.CustomLinkTarget.None, EditorCommands.SetTransitionLinkTarget, FsmTransition.CustomLinkTarget.None);
				genericMenu.AddItem(new GUIContent("Link End/Lock To Left"), FsmEditor.SelectedTransition.LinkTarget == FsmTransition.CustomLinkTarget.LockLeft, EditorCommands.SetTransitionLinkTarget, FsmTransition.CustomLinkTarget.LockLeft);
				genericMenu.AddItem(new GUIContent("Link End/Lock To Right"), FsmEditor.SelectedTransition.LinkTarget == FsmTransition.CustomLinkTarget.LockRight, EditorCommands.SetTransitionLinkTarget, FsmTransition.CustomLinkTarget.LockRight);
				genericMenu = Menus.AddColorMenu(genericMenu, Strings.Menu_GraphView_Link_Color, FsmEditor.SelectedTransition.ColorIndex, EditorCommands.SetTransitionColorIndex);
				genericMenu.AddSeparator("");
				genericMenu.AddItem(new GUIContent(Strings.Menu_Move_Transition_Up), on: false, EditorCommands.MoveTransitionUp, FsmEditor.SelectedTransition);
				genericMenu.AddItem(new GUIContent(Strings.Menu_Move_Transition_Down), on: false, EditorCommands.MoveTransitionDown, FsmEditor.SelectedTransition);
				genericMenu.AddSeparator("");
				genericMenu.AddItem(new GUIContent(Strings.Menu_Clear_Transition_Event), on: false, ContextMenuSelectEvent, null);
				genericMenu.AddItem(new GUIContent(Strings.Menu_Clear_Transition_Target), on: false, ContextMenuSelectTransitionTarget, string.Empty);
				genericMenu.AddItem(new GUIContent(Strings.Menu_Delete_Transition), on: false, EditorCommands.DeleteSelectedTransition);
			}
			else if (FsmEditor.SelectedState != null)
			{
				text = Menus.MakeMenuRoot(Strings.Menu_GraphView_Add_Transition);
				FsmEvent[] events = FsmEditor.SelectedFsm.Events;
				foreach (FsmEvent fsmEvent6 in events)
				{
					genericMenu.AddItem(Menus.FormatItem(text + fsmEvent6.Name), on: false, ContextMenuAddTransition, fsmEvent6);
				}
				FsmEvent fsmEvent7 = FsmEvent.GetFsmEvent("FINISHED");
				genericMenu.AddItem(new GUIContent(text + "FINISHED"), on: false, ContextMenuAddTransition, fsmEvent7);
				genericMenu = ActionEditor.AddCommonEventMenus(genericMenu, text, null, ContextMenuAddTransition);
				text = Menus.MakeMenuRoot(Strings.Menu_GraphView_Add_Global_Transition);
				events = FsmEditor.SelectedFsm.Events;
				foreach (FsmEvent fsmEvent8 in events)
				{
					genericMenu.AddItem(Menus.FormatItem(text + fsmEvent8.Name), on: false, ContextMenuAddGlobalTransition, fsmEvent8);
				}
				genericMenu.AddItem(new GUIContent(text + "FINISHED"), on: false, ContextMenuAddGlobalTransition, fsmEvent7);
				genericMenu = ActionEditor.AddCommonEventMenus(genericMenu, text, null, ContextMenuAddGlobalTransition);
				genericMenu.AddSeparator("");
				if (FsmEditor.SelectedState.IsStartState())
				{
					genericMenu.AddDisabledItem(new GUIContent(Strings.Menu_GraphView_Set_Start_State));
				}
				else
				{
					genericMenu.AddItem(new GUIContent(Strings.Menu_GraphView_Set_Start_State), on: false, EditorCommands.SetSelectedStateAsStartState);
				}
				genericMenu = Menus.AddColorMenu(genericMenu, Strings.Menu_GraphView_Set_Color, FsmEditor.SelectedState.ColorIndex, EditorCommands.SetSelectedStatesColorIndex);
				genericMenu.AddSeparator("");
				if (FsmEditor.SelectedStates.Count > 0)
				{
					genericMenu.AddItem(FsmEditorContent.MenuGraphViewCopyStates, on: false, EditorCommands.CopyStateSelection);
				}
				else
				{
					genericMenu.AddDisabledItem(FsmEditorContent.MenuGraphViewCopyStates);
				}
				genericMenu.AddItem(new GUIContent(Strings.Menu_GraphView_Save_Template), on: false, EditorCommands.SaveSelectionAsTemplate);
				genericMenu.AddItem(new GUIContent(Strings.Menu_GraphView_Delete_States), on: false, EditorCommands.DeleteMultiSelection);
				genericMenu.AddSeparator("");
				genericMenu.AddItem(new GUIContent(Strings.Menu_GraphView_Toggle_Breakpoint), on: false, EditorCommands.ToggleBreakpointOnSelectedState);
			}
			else
			{
				genericMenu.AddItem(new GUIContent(Strings.Menu_GraphView_Add_State), on: false, AddState);
				if (FsmEditor.Clipboard.CanPaste())
				{
					genericMenu.AddItem(FsmEditorContent.MenuGraphViewPasteStates, on: false, PasteStates);
				}
				else
				{
					genericMenu.AddDisabledItem(FsmEditorContent.MenuGraphViewPasteStates);
				}
				Templates.InitList();
				foreach (string category in Templates.Categories)
				{
					foreach (FsmTemplate item5 in Templates.GetTemplatesInCategory(category))
					{
						genericMenu.AddItem(new GUIContent(string.Format(Strings.Menu_Paste_Template, category, item5.name)), on: false, PasteTemplate, item5);
					}
				}
				if (Templates.List.Count == 0)
				{
					genericMenu.AddDisabledItem(new GUIContent(Strings.Menu_GraphView_Paste_Template_None));
				}
				text = Menus.MakeMenuRoot(Strings.Menu_GraphView_Add_Global_Transition);
				FsmEvent[] events = FsmEditor.SelectedFsm.Events;
				foreach (FsmEvent fsmEvent9 in events)
				{
					genericMenu.AddItem(Menus.FormatItem(text + fsmEvent9.Name), on: false, ContextMenuAddGlobalTransition, fsmEvent9);
				}
				genericMenu.AddItem(new GUIContent(text + "FINISHED"), on: false, ContextMenuAddGlobalTransition, FsmEvent.Finished);
				genericMenu = ActionEditor.AddCommonEventMenus(genericMenu, text, null, ContextMenuAddGlobalTransition);
				genericMenu.AddSeparator("");
				genericMenu.AddItem(new GUIContent(Strings.Menu_GraphView_Copy_FSM), on: false, EditorCommands.CopyFsm);
				genericMenu.AddItem(new GUIContent(Strings.Menu_GraphView_Save_Template), on: false, EditorCommands.SaveFsmAsTemplate);
				genericMenu.AddSeparator("");
				genericMenu.AddItem(new GUIContent(Strings.Menu_GraphView_Set_Watermark), on: false, EditorCommands.ChooseWatermark);
				genericMenu.AddItem(new GUIContent(Strings.Menu_GraphView_Save_Screenshot), on: false, TakeScreenshot);
				genericMenu.AddSeparator("");
				if (Selection.activeGameObject != null)
				{
					if (FsmEditor.SelectedTemplate == null)
					{
						genericMenu.AddItem(new GUIContent(Strings.Menu_GraphView_Add_FSM_Component_New_FSM), on: false, FsmBuilder.AddFsmToSelected);
						if (FsmEditor.Clipboard.CanPaste())
						{
							genericMenu.AddItem(new GUIContent(Strings.Menu_GraphView_Add_FSM_Component_Paste_FSM), on: false, EditorCommands.PasteFsm);
						}
						else
						{
							genericMenu.AddDisabledItem(new GUIContent(Strings.Menu_GraphView_Add_FSM_Component_Paste_FSM));
						}
						Templates.InitList();
						foreach (string category2 in Templates.Categories)
						{
							foreach (FsmTemplate item6 in Templates.GetTemplatesInCategory(category2))
							{
								genericMenu.AddItem(new GUIContent(string.Format(Strings.Menu_GraphView_Add_FSM_Component_Use_Template, category2, item6.name)), on: false, EditorCommands.AddTemplate, item6);
							}
						}
						if (Templates.List.Count == 0)
						{
							genericMenu.AddDisabledItem(new GUIContent(Strings.Menu_GraphView_Add_FSM_Component_Add_Template));
						}
					}
					else
					{
						genericMenu.AddItem(new GUIContent(Strings.Menu_GraphView_Add_To_Selected), on: false, EditorCommands.AddTemplateToSelected, FsmEditor.SelectedTemplate);
					}
				}
				else
				{
					genericMenu.AddDisabledItem((FsmEditor.SelectedTemplate == null) ? new GUIContent(Strings.Menu_GraphView_Add_FSM_Component) : new GUIContent(Strings.Menu_GraphView_Add_To_Selected));
				}
				if (FsmEditor.SelectedTemplate == null)
				{
					genericMenu.AddItem(new GUIContent(Strings.Menu_GraphView_Remove_FSM_Component), on: false, EditorCommands.RemoveFsmComponent);
				}
				else
				{
					genericMenu.AddItem(new GUIContent(Strings.Menu_GraphView_Delete_Template), on: false, EditorCommands.DeleteTemplate);
				}
				genericMenu.AddSeparator("");
				genericMenu.AddItem(new GUIContent("Graph View Preferences"), on: false, EditorCommands.OpenPreferences, FsmEditorSettings.Categories.GraphView);
			}
			return genericMenu;
		}

		private static GenericMenu GenerateEventSelectionsMenu()
		{
			GenericMenu genericMenu = new GenericMenu();
			FsmEvent fsmEvent = FsmEditor.SelectedTransition.FsmEvent;
			FsmEvent[] events = FsmEditor.SelectedFsm.Events;
			foreach (FsmEvent fsmEvent2 in events)
			{
				genericMenu.AddItem(Menus.FormatItem(fsmEvent2.Name), fsmEvent2 == fsmEvent, ContextMenuSelectEvent, fsmEvent2);
			}
			return ActionEditor.AddCommonEventMenus(genericMenu, "", FsmEditor.SelectedTransition.FsmEvent, ContextMenuSelectEvent);
		}

		private static void ContextMenuAddTransition(object userdata)
		{
			EditorCommands.AddTransitionToSelectedState();
			ContextMenuSelectEvent(userdata);
		}

		private void ContextMenuAddGlobalTransition(object userdata)
		{
			if (FsmEditor.SelectedState == null)
			{
				AddState();
			}
			selectedGlobalTransition = EditorCommands.AddGlobalTransitionToSelectedState();
			if (selectedGlobalTransition != null)
			{
				ContextMenuSelectGlobalEvent(userdata);
			}
		}

		private static void ContextMenuSelectEvent(object userdata)
		{
			FsmEvent fsmEvent = (FsmEvent)userdata;
			FsmEditor.SelectedFsm.AddEvent(fsmEvent);
			EditorCommands.SetTransitionEvent(FsmEditor.SelectedTransition, fsmEvent);
			FsmEditor.EventsManager.Reset();
			FsmEditor.EventsManager.SelectEvent(fsmEvent);
			selectedGlobalTransition = null;
		}

		public static void ContextMenuSelectGlobalEvent(object userdata)
		{
			FsmEvent fsmEvent = (FsmEvent)userdata;
			FsmEditor.SelectedFsm.AddEvent(fsmEvent);
			EditorCommands.SetTransitionEvent(selectedGlobalTransition, fsmEvent);
			FsmEditor.EventsManager.Reset();
			FsmEditor.EventsManager.SelectEvent(fsmEvent);
			selectedGlobalTransition = null;
		}

		private static void ContextMenuSelectTransitionTarget(object userdata)
		{
			string toState = userdata as string;
			EditorCommands.SetTransitionTarget(FsmEditor.SelectedTransition, toState);
		}

		private void HandleDragAndDropObjects()
		{
			if (mouseOverGraphView && (eventType == EventType.DragUpdated || eventType == EventType.DragPerform))
			{
				if (DragAndDropManager.AddAction != null || DragAndDropManager.MoveActions != null)
				{
					UpdateDraggingActions();
				}
				else if (DragAndDropManager.AddTemplate != null)
				{
					UpdateDraggingTemplate();
				}
				else
				{
					UpdateGenericDrag();
				}
			}
		}

		private void UpdateGenericDrag()
		{
			UnityEngine.Object[] objectReferences = DragAndDrop.objectReferences;
			if (objectReferences == null || objectReferences.Length == 0)
			{
				return;
			}
			UnityEngine.Object obj = objectReferences[0];
			if (obj == null || ((FsmEditor.SelectedFsm != null || !(obj is GameObject)) && !(obj is AnimationClip) && !(obj is Animation)))
			{
				return;
			}
			DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
			if (eventType == EventType.DragPerform)
			{
				if (editingDisabled)
				{
					DisplayEditingDisabledNotification();
				}
				else
				{
					FsmEditorMacros.DropObjectOnGraphView(FsmEditor.SelectedFsm, obj, currentMousePos);
				}
			}
		}

		private void DoAutoSelectStateWhileDragging()
		{
			if (eventType == EventType.DragUpdated && mouseOverState != null && EditorApplication.timeSinceStartup - mouseOverStateStartTime > 0.5)
			{
				FsmEditor.SelectState(mouseOverState, frameState: false);
			}
		}

		private void UpdateDraggingTemplate()
		{
			DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
			DoAutoSelectStateWhileDragging();
			if (eventType == EventType.DragPerform)
			{
				if (editingDisabled)
				{
					DisplayEditingDisabledNotification();
				}
				else
				{
					HandleDropTemplate(DragAndDropManager.AddTemplate);
					DragAndDrop.AcceptDrag();
				}
			}
			currentEvent.Use();
		}

		private void HandleDropTemplate(FsmTemplate template)
		{
			if (FsmEditor.DisconnectCheck())
			{
				if (FsmEditor.SelectedFsm == null && Selection.activeGameObject != null)
				{
					DoAddTemplateToGameObjectMenu();
				}
				else if (mouseOverState != null)
				{
					EditorCommands.AddRunFsmActionToState(mouseOverState, template);
				}
				else
				{
					DoAddTemplateToFsmMenu();
				}
				FsmEditor.SetFsmDirty(errorCheck: true);
			}
		}

		private void DoAddTemplateToGameObjectMenu()
		{
			GenericMenu genericMenu = new GenericMenu();
			genericMenu.AddItem(new GUIContent("Paste Template"), on: false, EditorCommands.AddTemplateToSelected, DragAndDropManager.AddTemplate);
			genericMenu.AddItem(new GUIContent("Use Template"), on: false, EditorCommands.AddFsmAndUseTemplateWithSelected, DragAndDropManager.AddTemplate);
			genericMenu.ShowAsContext();
		}

		private void DoAddTemplateToFsmMenu()
		{
			GenericMenu genericMenu = new GenericMenu();
			genericMenu.AddItem(new GUIContent("Paste Template"), on: false, PasteTemplate, DragAndDropManager.AddTemplate);
			genericMenu.AddItem(new GUIContent("New State"), on: false, () =>
			{
				AddTemplateAsNewState(DragAndDropManager.AddTemplate);
			});
			genericMenu.ShowAsContext();
		}

		private void AddTemplateAsNewState(FsmTemplate template)
		{
			EditorCommands.AddRunFsmActionToState(AddState(currentMousePos, ObjectNames.NicifyVariableName(template.name)), template);
		}

		private void UpdateDraggingActions()
		{
			if (Selection.activeObject == null)
			{
				return;
			}
			if (DragAndDropManager.MoveActions != null && Event.current.shift)
			{
				DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
			}
			else
			{
				DragAndDrop.visualMode = DragAndDropVisualMode.Move;
			}
			DoAutoSelectStateWhileDragging();
			if (eventType == EventType.DragPerform)
			{
				if (editingDisabled)
				{
					DisplayEditingDisabledNotification();
				}
				else
				{
					DragAndDrop.AcceptDrag();
					if (DragAndDropManager.AddAction != null)
					{
						DropNewAction(DragAndDropManager.AddAction);
					}
					else if (DragAndDropManager.MoveActions != null)
					{
						DropActions();
					}
				}
			}
			currentEvent.Use();
		}

		private void DropNewAction(Type actionType)
		{
			if (!FsmEditor.DisconnectCheck())
			{
				return;
			}
			DragAndDropManager.Reset();
			if (FsmEditor.SelectedFsm == null && Selection.activeGameObject != null)
			{
				FsmBuilder.AddFsmToSelected();
				if (FsmEditor.SelectedFsm != null)
				{
					FsmEditor.SelectStateByName(FsmEditor.SelectedFsm.StartState);
					EditorCommands.AddAction(FsmEditor.SelectedState, actionType);
					GUIUtility.ExitGUI();
				}
			}
			else if (mouseOverState != null)
			{
				EditorCommands.AddAction(mouseOverState, actionType);
				FsmEditor.SelectState(mouseOverState, frameState: false);
			}
			else
			{
				EditorCommands.AddAction(AddState(currentMousePos, Labels.GetActionLabel(actionType)), actionType);
			}
			FsmEditor.SetFsmDirty(errorCheck: true);
		}

		private void DropActions()
		{
			if (mouseOverState != null)
			{
				FsmEditor.SelectState(mouseOverState, frameState: false);
			}
			else
			{
				FsmEditor.SelectState(AddState(currentMousePos), frameState: false);
			}
			FsmEditor.StateInspector.DropDraggedActions();
			FsmEditor.SetFsmDirty(errorCheck: true);
		}

		private void DoLargeWatermarkText(string text)
		{
			FsmEditorStyles.LargeWatermarkText.Draw(new Rect(view.x + 5f, view.y + 5f, view.width - 5f, 100f), FsmEditorContent.TempContent(text), isHover: false, isActive: false, on: false, hasKeyboardFocus: false);
		}

		private void DoSelectionHints()
		{
			DoLargeWatermarkText((Selection.activeGameObject == null || EditorUtility.IsPersistent(Selection.activeGameObject)) ? Strings.Hint_Select_a_GameObject : Strings.Hint_Right_Click_to_Add_FSM);
		}

		public void UpdateVisibility()
		{
			updateVisibility = true;
		}

		private void DoUpdateVisibility()
		{
			visibleStates.Clear();
			visibleLinks.Clear();
			outputEvents.Clear();
			if (FsmEditor.SelectedFsm != null)
			{
				FsmState[] states = FsmEditor.SelectedFsm.States;
				foreach (FsmState fsmState in states)
				{
					if (!canvasView.IsVisible(fsmState.Position))
					{
						continue;
					}
					visibleStates.Add(fsmState);
					bool flag = FsmEditor.SelectedState == fsmState || FsmEditor.SelectedStates.Contains(fsmState);
					for (int j = 0; j < fsmState.Transitions.Length; j++)
					{
						if (!flag)
						{
							visibleLinks.Add(new Link
							{
								FromState = fsmState,
								TransitionIndex = j
							});
						}
						FsmEvent transitionEvent = fsmState.GetTransitionEvent(j);
						if (FsmEventManager.IsOutputEvent(transitionEvent))
						{
							outputEvents.Add(transitionEvent);
						}
					}
				}
				states = FsmEditor.SelectedFsm.States;
				foreach (FsmState fsmState2 in states)
				{
					if (visibleStates.Contains(fsmState2))
					{
						continue;
					}
					for (int k = 0; k < fsmState2.Transitions.Length; k++)
					{
						FsmTransition fsmTransition = fsmState2.Transitions[k];
						if (fsmTransition != null)
						{
							FsmState toFsmState = fsmTransition.ToFsmState;
							if (toFsmState != null && (visibleStates.Contains(toFsmState) || fsmState2.Position.Union(toFsmState.Position).IntersectsWith(canvasView.ViewRectInCanvas)))
							{
								visibleLinks.Add(new Link
								{
									FromState = fsmState2,
									TransitionIndex = k
								});
							}
						}
					}
				}
			}
			updateVisibility = false;
		}

		private bool DrawTransitionEffects()
		{
			if (!DebugFlow.Active && GameStateTracker.CurrentState == GameState.Running)
			{
				return FsmEditorSettings.EnableTransitionEffects;
			}
			return false;
		}

		private void DoFsmGraph(Rect area)
		{
			if (FsmEditor.SelectedFsm == null || (!Application.isPlaying && FsmEditor.SelectedFsmUsesTemplate))
			{
				return;
			}
			GUILayout.BeginArea(area);
			DrawCanvas();
			DrawStartArrow();
			if (DrawTransitionEffects())
			{
				DrawStateHistory(FsmTime.RealtimeSinceStartup, 0.5f);
			}
			if (FsmEditorSettings.ShowCommentsInGraphView)
			{
				foreach (FsmState visibleState in visibleStates)
				{
					DrawStateDescription(visibleState);
				}
			}
			if (!FsmEditorSettings.DrawLinksBehindStates)
			{
				foreach (FsmState visibleState2 in visibleStates)
				{
					DoFsmStateNode(visibleState2);
				}
			}
			foreach (DrawState value in Enum.GetValues(typeof(DrawState)))
			{
				foreach (Link visibleLink in visibleLinks)
				{
					if (visibleLink != null)
					{
						DoLinkGUI(visibleLink.FromState, visibleLink.TransitionIndex, value);
					}
				}
				foreach (FsmState selectedState in FsmEditor.SelectedStates)
				{
					if (selectedState != null)
					{
						for (int i = 0; i < selectedState.Transitions.Length; i++)
						{
							DoLinkGUI(selectedState, i, value);
						}
					}
				}
			}
			foreach (FsmState visibleState3 in visibleStates)
			{
				DoGlobalTransitionGUI(visibleState3);
			}
			if (FsmEditorSettings.DrawLinksBehindStates)
			{
				foreach (FsmState visibleState4 in visibleStates)
				{
					DoFsmStateNode(visibleState4);
				}
			}
			if (GameStateTracker.CurrentState != GameState.Stopped)
			{
				if (DebugFlow.Active || !FsmEditorSettings.EnableTransitionEffects)
				{
					DrawLastTransition();
				}
				else
				{
					DrawTransitionHistory(FsmTime.RealtimeSinceStartup, 0.5f);
				}
			}
			if (draggingMode == DraggingMode.Selection && isRepaint && dragStarted)
			{
				DrawSelectionRect();
			}
			DrawFsmHelUrlButton(FsmEditor.SelectedFsm);
			GUILayout.EndArea();
		}

		public Rect ScaleRect(Rect rect)
		{
			return rect.Scale(zoom);
		}

		public static Rect ScaleRect(Rect rect, float scale, Vector2 minSize)
		{
			return rect.Scale(scale).MinSize(minSize);
		}

		private void DoFsmStateNode(FsmState state)
		{
			if (isRepaint)
			{
				DrawFsmStateNode(state);
			}
			if (state.HasErrors)
			{
				DrawStateError(state);
			}
			if (FsmEditorSettings.ShowSendEventsIconOnStates)
			{
				DoSendsEventGUI(state);
			}
		}

		private void DrawFsmStateNode(FsmState state)
		{
			if (state.Position.width.Equals(0f))
			{
				UpdateStateSize(state);
			}
			Rect rect = ScaleRect(state.Position);
			if (zoom > 0.5f)
			{
				FsmEditorStyles.DropShadowBox.Draw(rect, new Color(0f, 0f, 0f, 0.5f));
			}
			bool selected = FsmEditor.Selection.Contains(state);
			DrawState drawState = FsmDrawState.GetFsmStateDrawState(FsmEditor.SelectedFsm, state, selected);
			if (DebugFlow.Active)
			{
				if (drawState == DrawState.Paused)
				{
					drawState = DrawState.Normal;
				}
				if (state == DebugFlow.DebugState)
				{
					drawState = ((DebugFlow.SelectedLogEntry == null || DebugFlow.SelectedLogEntry.LogType != FsmLogType.Break) ? DrawState.Paused : DrawState.Breakpoint);
				}
			}
			if (drawState != DrawState.Normal)
			{
				Color color = FsmEditorStyles.HighlightColors[(int)drawState];
				FsmEditorStyles.SelectionBox.Draw(rect, color);
			}
			FsmEditorStyles.StateBox.Draw(rect, isHover: false, isActive: false, on: false, hasKeyboardFocus: false);
			GUIHelpers.BeginGuiBackgroundColor(PlayMakerPrefs.Colors[state.ColorIndex]);
			GUIContent stateTitleBox = FsmEditorContent.StateTitleBox;
			string text = (FsmEditorContent.StateTitleBox.tooltip = state.Name);
			stateTitleBox.text = text;
			FsmEditorStyles.StateTitleBox.Draw(rect, FsmEditorContent.StateTitleBox, isHover: false, isActive: false, on: false, hasKeyboardFocus: false);
			for (int i = 0; i < state.Transitions.Length; i++)
			{
				FsmTransition fsmTransition = state.Transitions[i];
				Rect rect2 = new Rect(rect);
				rect2.y += FsmEditorStyles.StateRowHeight * (float)(i + 1);
				if (fsmTransition == FsmEditor.SelectedTransition)
				{
					FsmEditorStyles.TransitionBoxSelected.Draw(rect2, Labels.GetEventLabel(fsmTransition), Color.white, Color.white);
				}
				else
				{
					FsmEditorStyles.TransitionBox.Draw(rect2, Labels.GetEventLabel(fsmTransition), GetTransitionBoxColor(state, fsmTransition), Color.black);
				}
				if (outputEvents.Contains(fsmTransition.FsmEvent))
				{
					FsmEditorStyles.OutputEventIndicator.Draw(rect2);
				}
			}
			GUIHelpers.EndGuiBackgroundColor();
			if (state.IsBreakpoint)
			{
				DrawBreakpoint(state);
			}
			if (FsmEditorSettings.ShowStateLoopCounts && EditorApplication.isPlaying)
			{
				rect.Set(rect.x, rect.y - 20f, 100f, 20f);
				GUI.Label(rect, state.maxLoopCount.ToString());
			}
		}

		private void DoLinkGUI(FsmState fromState, int transitionIndex, DrawState drawStateFilter)
		{
			FsmTransition fsmTransition = fromState.Transitions[transitionIndex];
			DrawState fsmTransitionDrawState = FsmDrawState.GetFsmTransitionDrawState(FsmEditor.SelectedFsm, fsmTransition, FsmEditor.SelectedTransition == fsmTransition);
			if (fsmTransitionDrawState != drawStateFilter)
			{
				return;
			}
			FsmState toFsmState = fsmTransition.ToFsmState;
			if (FsmEditor.Selection.Contains(fsmTransition) && draggingMode == DraggingMode.Transition && dragStarted)
			{
				toFsmState = dummyDraggingState;
				if (mouseOverState != null)
				{
					dummyDraggingState.Position = mouseOverState.Position;
				}
				else
				{
					UpdateStatePosition(dummyDraggingState, currentMousePos / zoom);
					Rect position = new Rect(dummyDraggingState.Position);
					position.y -= FsmEditorStyles.StateRowHeight * 0.5f;
					position.width = 0f;
					dummyDraggingState.Position = position;
				}
			}
			if (isRepaint && toFsmState != null)
			{
				Color linkColor = GetLinkColor(fromState, fsmTransition, fsmTransitionDrawState);
				float width = FsmEditorStyles.LinkWidths[(int)fsmTransitionDrawState];
				DoDrawLink(fromState, toFsmState, transitionIndex, linkColor, width);
			}
		}

		private static Color GetLinkColor(FsmState fromState, FsmTransition transition, DrawState drawState)
		{
			if (drawState == DrawState.Normal)
			{
				bool flag = FsmEditor.SelectedState != null && FsmEditorSettings.FadeLinksNotConnectedToSelectedStates && !FsmEditor.SelectedStates.Contains(fromState) && !FsmEditor.SelectedStates.Contains(transition.ToFsmState);
				int num = transition.ColorIndex;
				if (num == 0)
				{
					num = (FsmEditorSettings.ColorLinks ? fromState.ColorIndex : transition.ColorIndex);
				}
				if (num == 0)
				{
					if (!flag)
					{
						return FsmEditorStyles.LinkColors[(int)drawState];
					}
					return FsmEditorStyles.FadedLinkColor;
				}
				if (!flag)
				{
					return PlayMakerPrefs.Colors[num];
				}
				return FsmEditorStyles.FadedColors[num];
			}
			return FsmEditorStyles.LinkColors[(int)drawState];
		}

		private static Color GetTransitionBoxColor(FsmState state, FsmTransition transition)
		{
			if (transition.ColorIndex > 0)
			{
				return Color.white * 0.5f + PlayMakerPrefs.Colors[transition.ColorIndex] * 0.5f;
			}
			return Color.white * 0.5f + PlayMakerPrefs.Colors[state.ColorIndex] * 0.5f;
		}

		[Localizable(false)]
		private void DrawStartArrow()
		{
			FsmState startState = FsmEditor.SelectedFsm.GetStartState();
			if (startState != null)
			{
				Rect source = ScaleRect(startState.Position);
				List<FsmTransition> globalTransitionsToState = FsmEditor.SelectedFsm.GetGlobalTransitionsToState(startState);
				float stateRowHeight = FsmEditorStyles.StateRowHeight;
				Rect rect = new Rect(source);
				rect.height = stateRowHeight;
				Rect rect2 = rect;
				rect2.y -= (float)globalTransitionsToState.Count * stateRowHeight + stateRowHeight + 32f * zoom;
				GUI.backgroundColor = Color.white;
				GUI.Box(rect2.RoundToInt(), "START", FsmEditorStyles.GlobalTransitionBox);
				startBox = rect2;
				if (globalTransitionsToState.Count == 0)
				{
					DrawGlobalArrow(startState, FsmEditorStyles.LinkColors[0]);
				}
			}
		}

		private void DoGlobalTransitionGUI(FsmState state)
		{
			List<FsmTransition> globalTransitionsToState = FsmEditor.SelectedFsm.GetGlobalTransitionsToState(state);
			if (globalTransitionsToState.Count == 0)
			{
				return;
			}
			Rect rect = new Rect(ScaleRect(state.Position));
			rect.height = (float)globalTransitionsToState.Count * FsmEditorStyles.StateRowHeight;
			Rect rect2 = rect;
			rect2.y -= rect2.height + 32f * zoom;
			GUILayout.BeginArea(rect2.RoundToInt());
			Color backgroundColor = GUI.backgroundColor;
			GUI.backgroundColor = Color.white;
			foreach (FsmTransition item in globalTransitionsToState)
			{
				GUILayout.Box(Labels.GetEventLabel(item), FsmEditorStyles.GlobalTransitionBox);
			}
			GUI.backgroundColor = backgroundColor;
			GUILayout.EndArea();
			DrawGlobalArrow(state, FsmEditorStyles.LinkColors[0]);
		}

		private void DoSendsEventGUI(FsmState state)
		{
			if (!FsmEditor.Search.DoesStateSendEvents(state))
			{
				return;
			}
			tempRect.Set(state.Position.x + state.Position.width - 10f, state.Position.y, 10f, 16f);
			if (isRepaint)
			{
				GUIStyle.none.Draw(tempRect.Scale(zoom), FsmEditorStyles.SendsEventsIcon);
			}
			if (eventType != EventType.MouseDown || !tempRect.Contains(currentMousePos))
			{
				return;
			}
			Event.current.Use();
			draggingMode = DraggingMode.None;
			GenericMenu genericMenu = new GenericMenu();
			foreach (FsmInfo item in FsmSearch.GetSearch(FsmEditor.SelectedFsm).FindEventsSentByState(state))
			{
				string text = ((item.eventTarget != null) ? item.eventTarget.target.ToString() : "Self") + " : " + item.eventName;
				if (FsmEventManager.IsOutputEvent(item.eventName))
				{
					text += " > Output";
				}
				genericMenu.AddItem(new GUIContent(text), on: false, FsmInfo.SelectFsmInfo, item);
			}
			genericMenu.ShowAsContext();
		}

		private void DrawStateDescription(FsmState state)
		{
			if (!string.IsNullOrEmpty(state.Description))
			{
				Rect rect = ScaleRect(state.Position);
				FsmEditorContent.StateDescription.text = state.Description;
				Rect rect2 = GUILayoutUtility.GetRect(FsmEditorContent.StateDescription, FsmEditorStyles.CommentBox, GUILayout.MaxWidth(rect.width));
				rect2.x = rect.x;
				rect2.y = rect.yMax + 5f;
				GUI.Box(rect2, state.Description, FsmEditorStyles.CommentBox);
			}
		}

		private void DrawFsmHelUrlButton(Fsm fsm)
		{
			if (!string.IsNullOrEmpty(fsm.DocUrl))
			{
				Rect position = new Rect(canvasView.ScrollPosition.x + view.width - 32f, canvasView.ScrollPosition.y + 10f, 18f, 18f);
				FsmEditorContent.HelpButton.tooltip = Strings.Tooltip_Fsm_Docs;
				if (GUI.Button(position, FsmEditorContent.HelpButton, GUIStyle.none))
				{
					Application.OpenURL(fsm.DocUrl);
				}
			}
		}

		private void DoBackground()
		{
			if (isRepaint)
			{
				FsmEditorStyles.Background.Draw(view, isHover: false, isActive: false, on: false, hasKeyboardFocus: false);
				if (canvasView.TakingScreenshot && !canvasView.ScreenshotFirstTile)
				{
					return;
				}
				if (FsmEditorSettings.EnableWatermarks)
				{
					DrawWatermark();
				}
				if (FsmEditor.SelectedFsm == null)
				{
					DoSelectionHints();
				}
				else
				{
					DoLargeWatermarkText(graphLabel);
					if (FsmEditorSettings.ShowFsmDescriptionInGraphView)
					{
						DrawFsmDescription(FsmEditor.SelectedFsm);
					}
				}
			}
			if (!Application.isPlaying && FsmEditor.SelectedFsmComponent != null && FsmEditor.SelectedFsmComponent.FsmTemplate != null)
			{
				FsmTemplate fsmTemplate = FsmEditor.SelectedFsmComponent.FsmTemplate;
				string text = ((!string.IsNullOrEmpty(fsmTemplate.Category)) ? (fsmTemplate.Category + " : ") : "") + fsmTemplate.name;
				if (GUI.Button(view, text + "\n\n" + Strings.FsmGraphView_Click_to_Edit_Template, FsmEditorStyles.CenteredLabel))
				{
					FsmEditor.SelectFsm(fsmTemplate.fsm);
				}
			}
		}

		private void DrawFsmDescription(Fsm fsm)
		{
			if (!canvasView.TakingScreenshot || canvasView.ScreenshotFirstTile)
			{
				Rect rect = default;
				if (!string.IsNullOrEmpty(fsm.Description))
				{
					int num = ((FsmEditorSettings.ShowSelectedGameObjectLabel || FsmEditorSettings.ShowSelectedFsmLabel) ? 45 : 10);
					FsmEditorContent.FsmDescription.text = fsm.Description;
					rect.height = FsmEditorStyles.SmallWatermarkText.CalcHeight(FsmEditorContent.FsmDescription, 200f);
					FsmEditorStyles.SmallWatermarkText.Draw(new Rect(view.x + 5f, view.y + (float)num, 200f, rect.height), FsmEditorContent.TempContent(fsm.Description), isHover: false, isActive: false, on: false, hasKeyboardFocus: false);
					rect.height += view.y + 40f;
				}
			}
		}

		private void DrawWatermark()
		{
			if (!canvasView.TakingScreenshot || canvasView.ScreenshotFirstTile)
			{
				Texture texture = FsmEditorStyles.DefaultWatermark;
				if (FsmEditor.SelectedFsm != null)
				{
					texture = Watermarks.Get(FsmEditor.SelectedFsm);
				}
				if (!(texture == null) && !canvasView.TakingScreenshot)
				{
					GUIStyleHelpers.Draw(rect: new Rect(view.x, view.y, view.width, view.height - EditorStyles.toolbar.fixedHeight), guiStyle: FsmEditorStyles.Watermark, texture: texture, color: FsmEditorStyles.WatermarkTint);
				}
			}
		}

		private void DrawStateHistory(float currentTime, float timeWindow)
		{
			if (!EditorApplication.isPlaying)
			{
				return;
			}
			float num = currentTime - timeWindow;
			highlightedStates.Clear();
			for (int num2 = FsmEditor.SelectedFsm.MyLog.Entries.Count - 1; num2 >= 0; num2--)
			{
				FsmLogEntry fsmLogEntry = FsmEditor.SelectedFsm.MyLog.Entries[num2];
				if (!(fsmLogEntry.Time > currentTime))
				{
					if (fsmLogEntry.Time < num)
					{
						break;
					}
					if (fsmLogEntry.LogType == FsmLogType.ExitState && fsmLogEntry.State != null && !highlightedStates.Contains(fsmLogEntry.State))
					{
						FsmEditor.Repaint();
						if (isRepaint)
						{
							Color activeHighlightColor = FsmEditorStyles.ActiveHighlightColor;
							activeHighlightColor.a = (fsmLogEntry.Time - num) / timeWindow;
							FsmEditorStyles.SelectionBox.Draw(ScaleRect(fsmLogEntry.State.Position), activeHighlightColor);
							highlightedStates.Add(fsmLogEntry.State);
						}
					}
				}
			}
		}

		private void DrawTransitionHistory(float currentTime, float timeWindow)
		{
			if (!isRepaint || !EditorApplication.isPlaying)
			{
				return;
			}
			float num = currentTime - timeWindow;
			Color color = ((!EditorApplication.isPaused) ? FsmEditorStyles.ActiveHighlightColor : FsmEditorStyles.PausedHighlightColor);
			float width = FsmEditorStyles.LinkWidths[2];
			highlightedTransitions.Clear();
			for (int num2 = FsmEditor.SelectedFsm.MyLog.Entries.Count - 1; num2 >= 0; num2--)
			{
				FsmLogEntry fsmLogEntry = FsmEditor.SelectedFsm.MyLog.Entries[num2];
				if (fsmLogEntry.Time < num)
				{
					break;
				}
				if (fsmLogEntry.LogType == FsmLogType.Transition && !(fsmLogEntry.Time > currentTime))
				{
					FsmTransition transition = fsmLogEntry.Transition;
					if (transition != null && !highlightedTransitions.Contains(transition))
					{
						FsmState state = fsmLogEntry.State;
						FsmState state2 = FsmEditor.SelectedFsm.GetState(transition.ToState);
						color.a = (fsmLogEntry.Time - num) / timeWindow;
						if (state != null)
						{
							int transitionIndex = state.GetTransitionIndex(transition);
							DoDrawLink(state, state2, transitionIndex, color, width);
						}
						else
						{
							DoDrawGlobalArrow(state2, color);
						}
						highlightedTransitions.Add(transition);
					}
				}
			}
		}

		private void DrawLastTransition()
		{
			FsmLogEntry lastTransition = DebugFlow.GetLastTransition();
			if (lastTransition == null || lastTransition.Fsm != FsmEditor.SelectedFsm)
			{
				return;
			}
			FsmTransition transition = lastTransition.Transition;
			if (transition == null)
			{
				return;
			}
			FsmState state = lastTransition.State;
			FsmState state2 = FsmEditor.SelectedFsm.GetState(transition.ToState);
			if (state2 != null)
			{
				Color color = (DebugFlow.Active ? FsmEditorStyles.PausedHighlightColor : FsmEditorStyles.ActiveHighlightColor);
				float width = FsmEditorStyles.LinkWidths[2];
				if (state != null)
				{
					int transitionIndex = state.GetTransitionIndex(transition);
					DoDrawLink(state, state2, transitionIndex, color, width);
				}
				else
				{
					DoDrawGlobalArrow(state2, color);
				}
			}
		}

		private void DrawFrame()
		{
			if (FsmEditor.SelectedFsm != null && EditorApplication.isPlaying)
			{
				DrawState drawState = FsmDrawState.GetDrawState(FsmEditor.SelectedFsm);
				FsmEditorStyles.InnerGlowBox.Draw(view, FsmEditorStyles.HighlightColors[(int)drawState]);
			}
		}

		private void DrawCanvas()
		{
			if (FsmEditor.SelectedFsm == null)
			{
				return;
			}
			if (isRepaint && FsmEditorSettings.DrawFrameAroundGraph)
			{
				GUIStyleHelpers.Draw(rect: new Rect(0f, 0f, graphSize.x * zoom, graphSize.y * zoom), guiStyle: FsmEditorStyles.SinglePixelFrame, color: FsmEditorStyles.MinimapFrameColor);
			}
			if (canvasView.TakingScreenshot)
			{
				Texture texture = Watermarks.Get(FsmEditor.SelectedFsm);
				if (texture != null)
				{
					GUIHelpers.BeginGuiColor(FsmEditorStyles.WatermarkTint);
					GUI.Box(new Rect(0f, 0f, canvasView.ContentArea.width, canvasView.ContentArea.height), texture, FsmEditorStyles.Watermark);
					GUIHelpers.EndGuiColor();
				}
			}
		}

		private void DrawHintBox()
		{
			if (FsmEditorSettings.ShowHints)
			{
				if (FsmEditor.SelectedFsm != null)
				{
					Rect position = new Rect
					{
						x = view.xMax - (FsmEditorContent.HintGraphShortcutsSize.x + 20f),
						y = view.yMax - (FsmEditorContent.HintGraphShortcutsSize.y + 20f),
						width = FsmEditorContent.HintGraphShortcutsSize.x,
						height = FsmEditorContent.HintGraphShortcutsSize.y
					};
					Rect position2 = new Rect
					{
						x = view.xMax - (FsmEditorContent.HintGraphCommandsSize.x + 20f),
						y = view.yMax - (FsmEditorContent.HintGraphCommandsSize.y + 20f),
						width = FsmEditorContent.HintGraphCommandsSize.x,
						height = FsmEditorContent.HintGraphCommandsSize.y
					};
					position2.x -= position.width;
					position2.width += position.width;
					GUI.Box(position2, FsmEditorContent.HintGraphCommands, FsmEditorStyles.HintBox);
					GUI.Box(position, FsmEditorContent.HintGraphShortcuts, FsmEditorStyles.HintBoxTextOnly);
				}
				else
				{
					GUI.Box(new Rect
					{
						x = view.xMax - (FsmEditorContent.HintGettingStartedSize.x + 20f),
						y = view.yMax - (FsmEditorContent.HintGettingStartedSize.y + 20f),
						width = FsmEditorContent.HintGettingStartedSize.x,
						height = FsmEditorContent.HintGettingStartedSize.y
					}, FsmEditorContent.HintGettingStarted, FsmEditorStyles.HintBox);
				}
			}
		}

		private void DrawSelectionRect()
		{
			float x = Mathf.Min(dragStartPos.x, currentMousePos.x);
			float y = Mathf.Min(dragStartPos.y, currentMousePos.y);
			float width = Mathf.Abs(currentMousePos.x - dragStartPos.x);
			float height = Mathf.Abs(currentMousePos.y - dragStartPos.y);
			GUIStyleHelpers.Draw(rect: new Rect(x, y, width, height), guiStyle: FsmEditorStyles.SelectionRect);
		}

		private void DoDrawLink(FsmState fromState, FsmState toState, int transitionIndex, Color color, float width)
		{
			if (toState != null)
			{
				FsmTransition obj = fromState.Transitions[transitionIndex];
				GraphViewLinkStyle graphViewLinkStyle = FsmEditorSettings.GraphViewLinkStyle;
				switch (obj.LinkStyle)
				{
				case FsmTransition.CustomLinkStyle.Bezier:
					graphViewLinkStyle = GraphViewLinkStyle.BezierLinks;
					break;
				case FsmTransition.CustomLinkStyle.Circuit:
					graphViewLinkStyle = GraphViewLinkStyle.CircuitLinks;
					break;
				case FsmTransition.CustomLinkStyle.Direct:
					graphViewLinkStyle = GraphViewLinkStyle.DirectLinks;
					break;
				}
				switch (graphViewLinkStyle)
				{
				case GraphViewLinkStyle.BezierLinks:
					BezierLink.Instance.Draw(fromState, toState, transitionIndex, color, width, zoom);
					break;
				case GraphViewLinkStyle.CircuitLinks:
					CircuitLink.Instance.Draw(fromState, toState, transitionIndex, color, width, zoom);
					break;
				case GraphViewLinkStyle.DirectLinks:
					DirectLink.Instance.Draw(fromState, toState, transitionIndex, color, width, zoom);
					break;
				}
			}
		}

		private void DrawBreakpoint(FsmState state)
		{
			Rect position = ScaleRect(state.Position);
			position.width = FsmEditorStyles.BreakpointOff.normal.background.width;
			position.height = (float)FsmEditorStyles.BreakpointOff.normal.background.height * zoom;
			if (FsmEditorSettings.BreakpointsEnabled && FsmEditor.SelectedFsm.EnableBreakpoints)
			{
				FsmEditorStyles.BreakpointOn.Draw(position, isHover: false, isActive: false, on: false, hasKeyboardFocus: false);
			}
			else
			{
				FsmEditorStyles.BreakpointOff.Draw(position, isHover: false, isActive: false, on: false, hasKeyboardFocus: false);
			}
		}

		private void DrawStateError(FsmState state)
		{
			Rect position = ScaleRect(state.Position);
			position.y -= 6f;
			position.x -= 5f;
			float width = (position.height = 14f);
			position.width = width;
			FsmEditorContent.ErrorIcon.tooltip = FsmErrorChecker.GetStateTransitionErrors(state);
			GUI.Box(position, FsmEditorContent.ErrorIcon, GUIStyle.none);
		}

		[Localizable(false)]
		private void DoGameStateIcon()
		{
			if (FsmEditor.SelectedFsm == null || !EditorApplication.isPlaying)
			{
				return;
			}
			float num = FsmEditorSettings.GameStateIconSize;
			Rect position = new Rect(10f, view.height - num, num, num + 20f);
			if (FsmEditor.SelectedFsm.Active && !FsmEditor.SelectedFsm.Finished)
			{
				Texture2D texture2D = FsmEditorStyles.GetGameStateIcons()[(int)GameStateTracker.CurrentState];
				if (texture2D != null && GUI.Button(position, texture2D, GUIStyle.none))
				{
					switch (GameStateTracker.CurrentState)
					{
					case GameState.Running:
						EditorApplication.isPaused = true;
						break;
					case GameState.Break:
					case GameState.Error:
						FsmEditor.GotoBreakpoint();
						break;
					case GameState.Paused:
						EditorApplication.isPaused = false;
						break;
					}
				}
			}
			DrawState drawState = FsmDrawState.GetDrawState(FsmEditor.SelectedFsm);
			Color color = FsmEditorStyles.HighlightColors[(int)drawState];
			position.y -= 3f;
			position.width = view.width - position.width;
			string text;
			if (!FsmEditor.SelectedFsm.Active)
			{
				position.x = 5f;
				text = Strings.Label_DISABLED;
				color = FsmEditorStyles.LargeWatermarkText.normal.textColor;
			}
			else if (FsmEditor.SelectedFsm.Finished)
			{
				position.x = 5f;
				text = Strings.Label_FINISHED;
				color = FsmEditorStyles.LargeWatermarkText.normal.textColor;
			}
			else
			{
				position.x = 45f;
				if (DebugFlow.ActiveAndScrubbing)
				{
					text = ((DebugFlow.DebugState != null) ? DebugFlow.DebugState.Name : (" " + Strings.Label_None_In_Table));
				}
				else
				{
					text = FsmEditor.SelectedFsm.ActiveStateName;
				}
			}
			GUIHelpers.BeginGuiColor(color);
			GUI.Box(position, text, FsmEditorStyles.LargeText);
			GUIHelpers.EndGuiColor();
		}

		private void DrawGlobalArrow(FsmState state, Color color)
		{
			if (FsmEditorSettings.FadeLinksNotConnectedToSelectedStates && FsmEditor.SelectedStates.Count > 0 && !FsmEditor.SelectedStates.Contains(state))
			{
				color.a = 0.3f;
			}
			else
			{
				color.a = 0.9f;
			}
			DoDrawGlobalArrow(state, color);
		}

		private void DoDrawGlobalArrow(FsmState state, Color color)
		{
			if (state != null && isRepaint)
			{
				Rect source = ScaleRect(state.Position);
				Rect rect = new Rect(source);
				rect.height = (float)FsmEditorStyles.GlobalArrow.height * zoom;
				rect.width = (float)FsmEditorStyles.GlobalArrow.width * zoom;
				Rect rect2 = rect;
				rect2.y -= rect2.height;
				rect2.x = rect2.x + source.width * 0.5f - rect2.width * 0.5f;
				FsmEditorStyles.GlobalTransitionArrow.Draw(rect2, color);
			}
		}

		private void HandleMinimapInput()
		{
			if (!FsmEditorSettings.GraphViewShowMinimap || FsmEditor.SelectedFsm == null || canvasView.TakingScreenshot)
			{
				return;
			}
			float graphViewMinimapSize = FsmEditorSettings.GraphViewMinimapSize;
			minimapOffset = (graphExpanded ? 100000f : 0f);
			float num = graphSize.x - minimapOffset * 2f;
			float num2 = graphSize.y - minimapOffset * 2f;
			minimapScale = Mathf.Min(graphViewMinimapSize / num, graphViewMinimapSize / num2, 0.15f);
			scaleToMinimap = minimapScale / zoom;
			minimapRect.Set(view.xMax - num * minimapScale - 20f, view.y + 20f, num * minimapScale, num2 * minimapScale);
			minimapLocalRect.Set(0f, 0f, minimapRect.width, minimapRect.height);
			mouseOverMinimap = minimapRect.Contains(Event.current.mousePosition);
			if (draggingMode == DraggingMode.Minimap || (mouseOverMinimap && eventType == EventType.MouseDown && currentEvent.button == 0))
			{
				canvasView.CancelAutoPan();
				canvasView.SetScrollPosition(canvasView.ContentOrigin + (currentEvent.mousePosition - minimapRect.min) / scaleToMinimap - canvasView.ViewCenter);
				draggingMode = DraggingMode.Minimap;
				UpdateVisibility();
				if (eventType == EventType.MouseDown)
				{
					Event.current.Use();
				}
			}
		}

		private void DrawMinimap()
		{
			if (!FsmEditorSettings.GraphViewShowMinimap || FsmEditor.SelectedFsm == null || canvasView.TakingScreenshot)
			{
				return;
			}
			Vector2 vector = (canvasView.ScrollPosition - canvasView.ContentOrigin - new Vector2(minimapOffset, minimapOffset)) * scaleToMinimap;
			EditorGUIUtility.AddCursorRect(minimapRect, MouseCursor.MoveArrow);
			GUIHelpers.BeginGuiColor(FsmEditorStyles.MinimapFrameColor);
			GUI.BeginGroup(minimapRect, FsmEditorStyles.SinglePixelFrame);
			GUIHelpers.EndGuiColor();
			GUIHelpers.BeginGuiColor(FsmEditorStyles.MinimapViewRectColor);
			GUI.Box(new Rect(vector.x, vector.y, view.width * scaleToMinimap, view.height * scaleToMinimap), GUIContent.none, FsmEditorStyles.SelectionRect);
			GUIHelpers.EndGuiColor();
			FsmState[] states = FsmEditor.SelectedFsm.States;
			foreach (FsmState fsmState in states)
			{
				if (Application.isPlaying && fsmState == FsmEditor.SelectedFsm.ActiveState)
				{
					DrawState fsmStateDrawState = FsmDrawState.GetFsmStateDrawState(FsmEditor.SelectedFsm, fsmState, selected: false);
					GUIHelpers.BeginGuiColor(FsmEditorStyles.HighlightColors[(int)fsmStateDrawState]);
				}
				else
				{
					GUIHelpers.BeginGuiColor(PlayMakerPrefs.MinimapColors[fsmState.ColorIndex]);
				}
				tempRect.Set(fsmState.Position.x - minimapOffset, fsmState.Position.y - minimapOffset, fsmState.Position.width, fsmState.Position.height);
				GUI.DrawTexture(tempRect.Scale(minimapScale).MinSize(new Vector2(10f, 4f)), EditorGUIUtility.whiteTexture);
				GUIHelpers.EndGuiColor();
				if (fsmState.HasErrors)
				{
					tempRect.Set(tempRect.x * minimapScale, tempRect.y * minimapScale, 2f, 2f);
					GUIHelpers.BeginGuiColor(Color.red);
					GUI.DrawTexture(tempRect, EditorGUIUtility.whiteTexture);
					GUIHelpers.EndGuiColor();
				}
			}
			GUI.EndGroup();
		}

		public void AddState()
		{
			AddState(contextMenuPos / zoom);
		}

		public FsmState AddState(Vector2 position)
		{
			return AddState(position, "");
		}

		public FsmState AddState(Vector2 position, string stateName)
		{
			if (!FsmEditor.DisconnectCheck())
			{
				return null;
			}
			FsmEditor.RecordUndo(Strings.Command_Add_State);
			FsmState fsmState = FsmEditor.SelectedFsm.AddState(position / zoom, stateName);
			UpdateStateSize(fsmState);
			UpdateStatePosition(fsmState, position);
			FsmEditor.SelectState(fsmState, frameState: false);
			if (FsmEditorSettings.SnapToGrid)
			{
				SnapStateToGrid(fsmState);
			}
			UpdateGraphBounds(contextMenuPos);
			FsmEditor.SetFsmDirty(errorCheck: true);
			return fsmState;
		}

		public void PasteStates()
		{
			EditorCommands.PasteStates(contextMenuPos / zoom);
			if (FsmEditorSettings.SnapToGrid)
			{
				SnapDraggedStatesToGrid();
			}
			UpdateGraphBounds(contextMenuPos);
		}

		public void PasteTemplate(object userdata)
		{
			EditorCommands.PasteTemplate(userdata as FsmTemplate, contextMenuPos / zoom);
			if (FsmEditorSettings.SnapToGrid)
			{
				SnapDraggedStatesToGrid();
			}
			UpdateGraphBounds(contextMenuPos);
		}

		private static void SetSelectedTransitionTarget(FsmState toState)
		{
			EditorCommands.SetTransitionTarget(FsmEditor.SelectedTransition, toState.Name);
		}

		public void DeleteGlobalTransition(object userdata)
		{
			EditorCommands.DeleteGlobalTransition(userdata as FsmTransition);
		}

		public static Vector2 GetViewCenter()
		{
			Rect rect = FsmEditor.GraphView.view;
			return new Vector2(FsmEditor.Selection.ScrollPosition.x + rect.width * 0.5f, FsmEditor.Selection.ScrollPosition.y + rect.height * 0.5f) / FsmEditor.GraphView.zoom;
		}

		public static void TranslateState(FsmState state, Vector2 offset)
		{
			Vector2 position = new Vector2(state.Position.x, state.Position.y) + offset;
			UpdateStatePosition(state, position);
		}

		public static void UpdateStatePosition(FsmState state, Vector2 position)
		{
			state.Position = new Rect(state.Position)
			{
				x = position.x,
				y = position.y
			};
		}

		public static Vector2 MoveAllStatesToOrigin(Fsm fsm, float padding = 50f)
		{
			if (fsm == null)
			{
				return Vector2.zero;
			}
			Vector2 vector = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
			FsmState[] states = fsm.States;
			for (int i = 0; i < states.Length; i++)
			{
				Rect stateBounds = GetStateBounds(states[i]);
				if (stateBounds.x < vector.x)
				{
					vector.x = stateBounds.x;
				}
				if (stateBounds.y < vector.y)
				{
					vector.y = stateBounds.y;
				}
			}
			vector.x -= padding;
			vector.y -= padding;
			vector.x = Mathf.Floor(vector.x / (float)FsmEditorSettings.SnapGridSize) * (float)FsmEditorSettings.SnapGridSize;
			vector.y = Mathf.Floor(vector.y / (float)FsmEditorSettings.SnapGridSize) * (float)FsmEditorSettings.SnapGridSize;
			MoveAllStates(fsm, -vector);
			return vector;
		}

		public static void MoveAllStates(Fsm fsm, Vector2 delta)
		{
			FsmState[] states = fsm.States;
			foreach (FsmState fsmState in states)
			{
				fsmState.Position = new Rect(fsmState.Position)
				{
					x = fsmState.Position.x + delta.x,
					y = fsmState.Position.y + delta.y
				};
			}
		}

		public void UpdateStateSize(string stateName)
		{
			if (!string.IsNullOrEmpty(stateName) && FsmEditor.SelectedFsm != null)
			{
				UpdateStateSize(FsmEditor.SelectedFsm.GetState(stateName));
			}
		}

		public void UpdateStateSize(FsmState state)
		{
			if (state != null)
			{
				Rect rect = new Rect(state.Position);
				rect.width = CalculateStateWidth(state);
				Rect position = rect;
				int num = state.Transitions.Length + 1;
				position.height = (float)num * 16f;
				state.Position = position;
				UpdateStatePosition(state, new Vector2(state.Position.x, state.Position.y));
				UpdateGraphSize();
			}
		}

		private static float CalculateStateWidth(FsmState state)
		{
			float num = FsmEditorStyles.DefaultStateBoxStyle.CalcSize(new GUIContent(state.Name)).x;
			FsmTransition[] transitions = state.Transitions;
			foreach (FsmTransition fsmTransition in transitions)
			{
				float x = FsmEditorStyles.DefaultStateBoxStyle.CalcSize(new GUIContent(fsmTransition.EventName)).x;
				if (x > num)
				{
					num = x;
				}
			}
			transitions = state.Fsm.GlobalTransitions;
			foreach (FsmTransition fsmTransition2 in transitions)
			{
				if (fsmTransition2.ToState == state.Name)
				{
					float x2 = FsmEditorStyles.DefaultStateBoxStyle.CalcSize(new GUIContent(fsmTransition2.EventName)).x;
					if (x2 > num)
					{
						num = x2;
					}
				}
			}
			if (FsmEditorSettings.ShowCommentsInGraphView && !string.IsNullOrEmpty(state.Description))
			{
				float x3 = FsmEditorStyles.DefaultStateBoxStyle.CalcSize(new GUIContent(state.Description)).x;
				if (x3 > num)
				{
					num = (num + x3) * 0.5f;
				}
			}
			return Mathf.Clamp(num + 20f, FsmEditorSettings.StateMinWidth, FsmEditorSettings.StateMaxWidth);
		}

		public void UpdateAllStateSizes()
		{
			foreach (Fsm fsm in FsmEditor.FsmList)
			{
				UpdateStateSizes(fsm);
			}
			FsmEditor.Repaint();
		}

		public void UpdateStateSizes(Fsm fsm)
		{
			if (fsm != null)
			{
				FsmState[] states = fsm.States;
				foreach (FsmState fsmState in states)
				{
					fsmState.Fsm = fsm;
					UpdateStateSize(fsmState);
				}
			}
		}

		public static Rect GetStateBounds(FsmState state)
		{
			if (state == null)
			{
				return default;
			}
			Rect result = new Rect(state.Position);
			if (state.Fsm == null)
			{
				return result;
			}
			int num = state.GetGlobalTransitions().Count;
			if (state.IsStartState())
			{
				num++;
			}
			if (num > 0)
			{
				result.yMin -= FsmEditorStyles.GlobalArrow.height;
				result.yMin -= (float)num * 16f;
			}
			return result;
		}

		public static void ToggleLinkStyle(FsmTransition transition)
		{
			if (transition != null)
			{
				FsmEditor.RecordUndo(Strings.Command_Set_Link_Style);
				switch (transition.LinkStyle)
				{
				case FsmTransition.CustomLinkStyle.Default:
					transition.LinkStyle = ((FsmEditorSettings.GraphViewLinkStyle != GraphViewLinkStyle.BezierLinks) ? FsmTransition.CustomLinkStyle.Bezier : FsmTransition.CustomLinkStyle.Circuit);
					break;
				case FsmTransition.CustomLinkStyle.Bezier:
					transition.LinkStyle = FsmTransition.CustomLinkStyle.Circuit;
					break;
				case FsmTransition.CustomLinkStyle.Circuit:
					transition.LinkStyle = FsmTransition.CustomLinkStyle.Bezier;
					break;
				}
				FsmEditor.SetFsmDirty(errorCheck: false);
			}
		}

		public static void SetLinkStyle(FsmTransition transition, FsmTransition.CustomLinkStyle linkStyle)
		{
			if (transition != null)
			{
				FsmEditor.RecordUndo(Strings.Command_Set_Link_Style);
				transition.LinkStyle = linkStyle;
				FsmEditor.SetFsmDirty(errorCheck: false);
			}
		}

		public static void SetLinkConstraint(FsmTransition transition, FsmTransition.CustomLinkConstraint linkConstraint)
		{
			if (transition != null)
			{
				FsmEditor.RecordUndo(Strings.Command_Set_Link_Constraint);
				transition.LinkConstraint = linkConstraint;
				FsmEditor.SetFsmDirty(errorCheck: false);
			}
		}

		public static void SetLinkTarget(FsmTransition transition, FsmTransition.CustomLinkTarget linkTarget)
		{
			if (transition != null)
			{
				FsmEditor.RecordUndo("Edit Link");
				transition.LinkTarget = linkTarget;
				FsmEditor.SetFsmDirty(errorCheck: false);
			}
		}

		private void InitScale(float scale)
		{
			FsmEditorStyles.InitScale(scale);
			zoom = scale;
		}

		private void SetScale(float scale)
		{
			FsmEditor.Selection.Zoom = scale;
			if (Math.Abs(scale - zoom) > Mathf.Epsilon)
			{
				zoom = Mathf.Clamp(scale, 0.3f, 1f);
				FsmEditorStyles.SetScale(zoom);
				FsmEditor.Repaint(instant: true);
				UpdateVisibility();
			}
		}

		public void ApplySettings()
		{
			canvasView.MouseWheelZoomsView = !FsmEditorSettings.MouseWheelScrollsGraphView;
			canvasView.MinScale = 0.3f;
			canvasView.MaxScale = 1f;
			canvasView.ZoomSpeed = FsmEditorSettings.GraphViewZoomSpeed;
			canvasView.EdgeScrollSpeed = FsmEditorSettings.EdgeScrollSpeed;
			canvasView.EdgeScrollZone = FsmEditorSettings.EdgeScrollZone;
			FsmEditor.Repaint(instant: true);
		}

		public void SetScrollPosition(Vector2 pos)
		{
			canvasView.SetContentScrollPosition(pos);
		}
	}
}
