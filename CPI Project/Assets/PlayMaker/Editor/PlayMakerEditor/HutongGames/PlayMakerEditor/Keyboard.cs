using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class Keyboard
	{
		private static bool resetFocus;

		public static bool IsGuiEventKeyboardShortcut()
		{
			if (GUIUtility.keyboardControl != 0)
			{
				return false;
			}
			int controlID = GUIUtility.GetControlID(FocusType.Keyboard);
			if (Event.current.GetTypeForControl(controlID) != EventType.KeyDown)
			{
				return false;
			}
			return true;
		}

		public static void ResetFocus(bool immediate = false)
		{
			resetFocus = true;
			if (immediate)
			{
				Update();
			}
		}

		public static void Update()
		{
			if (resetFocus)
			{
				GUIUtility.keyboardControl = 0;
				resetFocus = false;
			}
		}

		public static bool AltAction()
		{
			if (Action())
			{
				return Alt();
			}
			return false;
		}

		public static bool Alt()
		{
			return (Event.current.modifiers & EventModifiers.Alt) == EventModifiers.Alt;
		}

		public static bool Control()
		{
			return (Event.current.modifiers & EventModifiers.Control) == EventModifiers.Control;
		}

		public static bool Action()
		{
			return EditorGUI.actionKey;
		}

		public static bool EnterKeyPressed()
		{
			if (Event.current.keyCode != KeyCode.Return)
			{
				return Event.current.keyCode == KeyCode.KeypadEnter;
			}
			return true;
		}

		public static bool CommitKeyPressed()
		{
			Event current = Event.current;
			if (current.type != EventType.KeyDown || current.keyCode != KeyCode.Return)
			{
				return current.keyCode == KeyCode.KeypadEnter;
			}
			return true;
		}
	}
}
