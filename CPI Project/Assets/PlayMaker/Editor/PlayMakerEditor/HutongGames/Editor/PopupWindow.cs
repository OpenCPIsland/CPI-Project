using UnityEngine;

namespace HutongGames.Editor
{
	public class PopupWindow
	{
		private int id;

		public Rect Position { get; set; }

		public bool UseGUILayout { get; set; }

		public GUIContent Title { get; set; }

		public GUIStyle Style { get; set; }

		public bool CanDrag { get; set; }

		public PopupWindow(int id)
		{
			this.id = id;
			Title = GUIContent.none;
		}

		public void DoGUI()
		{
			if (UseGUILayout)
			{
				Position = ((Style != null) ? GUILayout.Window(id, Position, DoWindow, Title, Style) : GUILayout.Window(id, Position, DoWindow, Title));
			}
			else
			{
				Position = ((Style != null) ? GUI.Window(id, Position, DoWindow, Title, Style) : GUI.Window(id, Position, DoWindow, Title));
			}
		}

		public virtual void DoWindow(int id)
		{
			if (CanDrag)
			{
				GUI.DragWindow();
			}
		}
	}
}
