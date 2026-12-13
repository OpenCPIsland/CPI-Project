using System;
using HutongGames.Editor;
using HutongGames.PlayMaker;
using JetBrains.Annotations;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public abstract class BaseEditorWindow : EditorWindow, IHasCustomMenu
	{
		public bool Initialized;

		protected bool isToolWindow;

		protected bool needsMainEditor;

		protected Event currentEvent;

		protected EventType eventType;

		protected bool isRepaint;

		private bool justEnabled;

		private float lastWindowWidth;

		private float lastWindowHeight;

		protected virtual void OnEnable()
		{
			FsmEditorSettings.LoadSettings();
			justEnabled = true;
			EditorApplication.update = (EditorApplication.CallbackFunction)Delegate.Remove(EditorApplication.update, new EditorApplication.CallbackFunction(CheckForWindowResize));
			EditorApplication.update = (EditorApplication.CallbackFunction)Delegate.Combine(EditorApplication.update, new EditorApplication.CallbackFunction(CheckForWindowResize));
			Undo.undoRedoPerformed = (Undo.UndoRedoCallback)Delegate.Combine(Undo.undoRedoPerformed, new Undo.UndoRedoCallback(Repaint));
			Selection.selectionChanged = (Action)Delegate.Combine(Selection.selectionChanged, new Action(Repaint));
			FsmEditor.OnFsmChanged = (Action<Fsm>)Delegate.Combine(FsmEditor.OnFsmChanged, new Action<Fsm>(OnFsmChanged));
			InitWindowTitle();
		}

		[UsedImplicitly]
		private void OnHierarchyChange()
		{
			Repaint();
		}

		[UsedImplicitly]
		private void OnDisable()
		{
			Undo.undoRedoPerformed = (Undo.UndoRedoCallback)Delegate.Remove(Undo.undoRedoPerformed, new Undo.UndoRedoCallback(Repaint));
			Selection.selectionChanged = (Action)Delegate.Remove(Selection.selectionChanged, new Action(Repaint));
			FsmEditor.OnFsmChanged = (Action<Fsm>)Delegate.Remove(FsmEditor.OnFsmChanged, new Action<Fsm>(OnFsmChanged));
		}

		public abstract void Initialize();

		public virtual void OnWindowResized()
		{
		}

		public virtual void OnFsmChanged(Fsm fsm)
		{
		}

		public virtual void InitWindowTitle()
		{
		}

		protected void SetTitle(string titleText)
		{
			titleContent.text = titleText;
			titleContent.image = FsmEditorStyles.WanTabIcon;
		}

		protected void SetMinSize(Vector2 _minSize)
		{
			if (position.height < minSize.y)
			{
				position = new Rect(position.x, position.y, position.width, _minSize.y);
			}
			if (position.width < minSize.x)
			{
				position = new Rect(position.x, position.y, _minSize.x, position.height);
			}
			minSize = _minSize;
		}

		protected virtual void DoUpdateHighlightIdentifiers()
		{
		}

		public void OnGUI()
		{
			if (justEnabled)
			{
				Initialize();
				justEnabled = false;
				Initialized = true;
			}
			if (!isToolWindow || FsmEditorGUILayout.ToolWindowsCommonGUI(this))
			{
				currentEvent = Event.current;
				eventType = currentEvent.type;
				isRepaint = eventType == EventType.Repaint;
				HighlighterHelper.Init(this);
				HighlighterHelper.FromWindowArea("Window");
				if (isRepaint)
				{
					HighlighterHelper.FromWindowArea(titleContent.text);
					DoUpdateHighlightIdentifiers();
				}
				DoGUI();
				HighlighterHelper.OnGUI();
			}
		}

		public abstract void DoGUI();

		protected void LargeHeader(string header)
		{
			FsmEditorStyles.Init();
			FsmEditorGUILayout.ToolWindowLargeTitle(this, header);
		}

		public void SafeClose()
		{
			EditorApplication.update = (EditorApplication.CallbackFunction)Delegate.Remove(EditorApplication.update, new EditorApplication.CallbackFunction(CheckForWindowResize));
			HighlighterHelper.Reset(GetType());
			if (!justEnabled)
			{
				Close();
			}
		}

		public static void CloseAllWindowsThatNeedMainEditor()
		{
			BaseEditorWindow[] array = Resources.FindObjectsOfTypeAll<BaseEditorWindow>();
			foreach (BaseEditorWindow baseEditorWindow in array)
			{
				if (baseEditorWindow.needsMainEditor || baseEditorWindow.isToolWindow)
				{
					baseEditorWindow.SafeClose();
				}
			}
		}

		protected void CheckForWindowResize()
		{
			if (Math.Abs(position.width - lastWindowWidth) > float.Epsilon || Math.Abs(position.height - lastWindowHeight) > float.Epsilon)
			{
				OnWindowResized();
			}
			lastWindowWidth = position.width;
			lastWindowHeight = position.height;
		}

		public virtual void AddItemsToMenu(GenericMenu menu)
		{
		}
	}
}
