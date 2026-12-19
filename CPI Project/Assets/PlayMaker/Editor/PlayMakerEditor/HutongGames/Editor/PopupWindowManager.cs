using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace HutongGames.Editor
{
	public class PopupWindowManager
	{
		private EditorWindow parentWindow;

		private List<PopupWindow> popupWindows;

		public PopupWindowManager(EditorWindow window)
		{
			parentWindow = window;
			popupWindows = new List<PopupWindow>();
		}

		public void OnGUI()
		{
			if (popupWindows.Count == 0)
			{
				return;
			}
			parentWindow.BeginWindows();
			foreach (PopupWindow popupWindow in popupWindows)
			{
				popupWindow.DoGUI();
			}
			parentWindow.EndWindows();
		}

		public bool HitTestPopups(Vector2 position)
		{
			foreach (PopupWindow popupWindow in popupWindows)
			{
				if (popupWindow.Position.Contains(position))
				{
					return true;
				}
			}
			return false;
		}

		public int GetNextPopupID()
		{
			return popupWindows.Count;
		}

		public PopupWindow AddWindow(Type popupType, Rect position)
		{
			PopupWindow popupWindow = (PopupWindow)Activator.CreateInstance(popupType, GetNextPopupID());
			popupWindow.Position = position;
			return AddWindow(popupWindow);
		}

		public PopupWindow AddWindow(PopupWindow popup)
		{
			popupWindows.Add(popup);
			parentWindow.Repaint();
			return popup;
		}

		public void RemoveWindow(PopupWindow popup)
		{
			popupWindows.Remove(popup);
			parentWindow.Repaint();
		}
	}
}
