using System;
using System.ComponentModel;
using UnityEditor;
using UnityEngine;

namespace HutongGames.Editor
{
	[Localizable(false)]
	public abstract class BaseControl
	{
		public Action OnRepaint;

		private static int nextControlID;

		protected readonly EditorWindow window;

		protected string controlName;

		private bool focus;

		public string ControlName
		{
			get
			{
				return controlName;
			}
			set
			{
				controlName = value;
			}
		}

		public bool HasFocus { get; private set; }

		public GUIStyle Style { get; set; }

		public int ID { get; set; }

		protected BaseControl(EditorWindow window)
		{
			this.window = window;
			controlName = GetType().Name + "_" + nextControlID++;
		}

		public virtual void OnGUI(params GUILayoutOption[] options)
		{
			GUI.SetNextControlName(controlName);
		}

		public virtual void OnGUI(Rect rect)
		{
			GUI.SetNextControlName(controlName);
		}

		public void Focus()
		{
			focus = true;
		}

		public void UpdateFocus()
		{
			if (focus)
			{
				GUI.FocusControl(controlName);
				EditorGUI.FocusTextInControl(controlName);
				focus = false;
			}
			HasFocus = GUI.GetNameOfFocusedControl() == controlName;
		}

		public void Repaint()
		{
			if (window != null)
			{
				window.Repaint();
			}
			else if (Event.current != null)
			{
				HandleUtility.Repaint();
			}
			if (OnRepaint != null)
			{
				OnRepaint();
			}
		}
	}
}
