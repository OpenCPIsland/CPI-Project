using System;
using System.ComponentModel;
using HutongGames.Editor;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	[Localizable(false)]
	public class BottomPanel
	{

		public Action DrawPanel;

		public bool HasSplitter;

		public string HighlightId;

		private readonly EditorWindow window;

		private Vector2 scrollPosition;

		private Rect splitterRect;

		private float fixedHeight;

		private bool resetHeight;

		private float minPanelHeight;

		public Rect PanelArea { get; private set; }

		public Rect ContentArea { get; private set; }

		public bool ExpandHeight => fixedHeight > 0f;

		public BottomPanel(EditorWindow _window)
		{
			window = _window;
		}

		public void ResetHeight()
		{
			resetHeight = true;
			fixedHeight = 0f;
		}

		public void OnGUI()
		{
			bool flag = Event.current.type == EventType.Repaint;
			if (fixedHeight > 0f)
			{
				GUILayout.BeginVertical(FsmEditorStyles.BottomBarBG, GUILayout.Height(fixedHeight));
			}
			else
			{
				GUILayout.BeginVertical(FsmEditorStyles.BottomBarBG, GUILayout.Height(minPanelHeight));
			}
			scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition, GUILayout.ExpandHeight(expand: false));
			GUILayout.BeginVertical();
			if (DrawPanel != null)
			{
				GUI.SetNextControlName("defaultFocus");
				DrawPanel();
			}
			GUILayout.EndVertical();
			if (flag)
			{
				ContentArea = GUILayoutUtility.GetLastRect();
				if (resetHeight)
				{
					minPanelHeight = ContentArea.height + 10f;
					Repaint();
					resetHeight = false;
				}
			}
			EditorGUILayout.EndScrollView();
			HighlighterHelper.EndVertical(HighlightId);
			if (flag)
			{
				PanelArea = GUILayoutUtility.GetLastRect();
			}
			if (HasSplitter && window != null)
			{
				DoSplitter();
			}
		}

		public void Focus()
		{
			GUI.FocusControl("defaultFocus");
		}

		private void DoSplitter()
		{
			Event current = Event.current;
			EventType type = Event.current.type;
			Rect position = window.position;
			if (DragAndDropManager.IsDraggingSplitter)
			{
				splitterRect.Set(0f, 0f, position.width, position.height);
			}
			else
			{
				splitterRect.Set(PanelArea.x, PanelArea.y, PanelArea.width, 6f);
			}
			EditorGUIUtility.AddCursorRect(splitterRect, MouseCursor.ResizeVertical);
			if (splitterRect.Contains(current.mousePosition) && type == EventType.MouseDown)
			{
				DragAndDropManager.DraggingSplitter(state: true);
				fixedHeight = PanelArea.height;
				current.Use();
			}
			if (DragAndDropManager.IsDraggingSplitter)
			{
				if (type == EventType.MouseDrag)
				{
					fixedHeight = Mathf.Clamp(PanelArea.yMax - current.mousePosition.y, minPanelHeight, window.position.height - 150f);
					current.Use();
				}
				if (current.rawType == EventType.MouseUp)
				{
					DragAndDropManager.DraggingSplitter(state: false);
				}
			}
		}

		private void Repaint()
		{
			if (window != null)
			{
				window.Repaint();
			}
			else
			{
				FsmEditor.RepaintAll();
			}
		}
	}
}
