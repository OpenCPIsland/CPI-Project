using UnityEngine;
using Unity.Scripting.LifecycleManagement;
using UnityEngine.InputSystem;

namespace SystemDefender
{
	internal struct mg_sdef_Pointer
	{
		public bool Valid;

		public bool Down;

		public bool Held;

		public bool Up;

		public bool Touch;

		public Vector2 Screen;

		public Vector2 Stage;
	}

	[AutoStaticsCleanup]
	internal static partial class mg_sdef_Input
	{
		private static mg_sdef_Pointer m_last;

		private static int m_lastFrame = -1;

		public static mg_sdef_Pointer Read(RectTransform stage, Camera camera)
		{
			if (m_lastFrame == Time.frameCount)
			{
				return m_last;
			}
			m_lastFrame = Time.frameCount;
			mg_sdef_Pointer pointer = default(mg_sdef_Pointer);
			Touchscreen current = Touchscreen.current;
			bool flag = false;
			if (current != null)
			{
				var primaryTouch = current.primaryTouch;
				if (primaryTouch.press.isPressed || primaryTouch.press.wasPressedThisFrame || primaryTouch.press.wasReleasedThisFrame)
				{
					pointer.Valid = true;
					pointer.Touch = true;
					pointer.Screen = primaryTouch.position.ReadValue();
					pointer.Down = primaryTouch.press.wasPressedThisFrame;
					pointer.Held = primaryTouch.press.isPressed;
					pointer.Up = primaryTouch.press.wasReleasedThisFrame;
					flag = true;
				}
			}
			if (!flag)
			{
				Pen current2 = Pen.current;
				if (current2 != null && (current2.tip.isPressed || current2.tip.wasPressedThisFrame || current2.tip.wasReleasedThisFrame))
				{
					pointer.Valid = true;
					pointer.Touch = true;
					pointer.Screen = current2.position.ReadValue();
					pointer.Down = current2.tip.wasPressedThisFrame;
					pointer.Held = current2.tip.isPressed;
					pointer.Up = current2.tip.wasReleasedThisFrame;
					flag = true;
				}
			}
			if (!flag)
			{
				Mouse current3 = Mouse.current;
				if (current3 != null)
				{
					pointer.Valid = true;
					pointer.Screen = current3.position.ReadValue();
					pointer.Down = current3.leftButton.wasPressedThisFrame;
					pointer.Held = current3.leftButton.isPressed;
					pointer.Up = current3.leftButton.wasReleasedThisFrame;
				}
				else if (m_last.Valid && m_last.Touch)
				{
					pointer = m_last;
					pointer.Down = false;
					pointer.Up = false;
					pointer.Held = false;
				}
			}
			if (pointer.Valid && stage != null)
			{
				Vector2 localPoint;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(stage, pointer.Screen, camera, out localPoint);
				pointer.Stage = new Vector2(localPoint.x, 0f - localPoint.y);
			}
			m_last = pointer;
			return pointer;
		}

		public static bool HoverAllowed(mg_sdef_Pointer pointer)
		{
			return pointer.Valid && (!pointer.Touch || pointer.Held);
		}
	}
}
