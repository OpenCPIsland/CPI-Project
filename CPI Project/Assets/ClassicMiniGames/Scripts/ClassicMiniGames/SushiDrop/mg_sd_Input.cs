using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SushiDrop
{
	internal struct mg_sd_Pointer
	{
		public bool Valid;

		public bool Down;

		public bool Held;

		public bool Up;

		public Vector2 Position;
	}

	internal static class mg_sd_Input
	{
		private static readonly List<RaycastResult> m_raycastResults = new List<RaycastResult>();

		public static mg_sd_Pointer ReadPointer()
		{
			mg_sd_Pointer result = default(mg_sd_Pointer);
			Touchscreen touchscreen = Touchscreen.current;
			if (touchscreen != null)
			{
				var touch = touchscreen.primaryTouch;
				if (touch.press.isPressed || touch.press.wasPressedThisFrame || touch.press.wasReleasedThisFrame)
				{
					result.Valid = true;
					result.Position = touch.position.ReadValue();
					result.Down = touch.press.wasPressedThisFrame;
					result.Held = touch.press.isPressed;
					result.Up = touch.press.wasReleasedThisFrame;
					return result;
				}
			}
			Pen pen = Pen.current;
			if (pen != null && (pen.tip.isPressed || pen.tip.wasPressedThisFrame || pen.tip.wasReleasedThisFrame))
			{
				result.Valid = true;
				result.Position = pen.position.ReadValue();
				result.Down = pen.tip.wasPressedThisFrame;
				result.Held = pen.tip.isPressed;
				result.Up = pen.tip.wasReleasedThisFrame;
				return result;
			}
			Mouse mouse = Mouse.current;
			if (mouse != null)
			{
				result.Valid = true;
				result.Position = mouse.position.ReadValue();
				result.Down = mouse.leftButton.wasPressedThisFrame;
				result.Held = mouse.leftButton.isPressed;
				result.Up = mouse.leftButton.wasReleasedThisFrame;
			}
			return result;
		}

		public static bool IsInsideWindow(Vector2 _position)
		{
			return _position.x >= 0f && _position.y >= 0f && _position.x <= Screen.width && _position.y <= Screen.height;
		}

		public static bool IsOverButton(Vector2 _position)
		{
			EventSystem current = EventSystem.current;
			if (current == null)
			{
				return false;
			}
			PointerEventData pointerEventData = new PointerEventData(current);
			pointerEventData.position = _position;
			m_raycastResults.Clear();
			current.RaycastAll(pointerEventData, m_raycastResults);
			bool result = false;
			foreach (RaycastResult raycastResult in m_raycastResults)
			{
				if (raycastResult.gameObject != null && raycastResult.gameObject.GetComponentInParent<Selectable>() != null)
				{
					result = true;
					break;
				}
			}
			m_raycastResults.Clear();
			return result;
		}

		public static float HorizontalAxis()
		{
			Keyboard current = Keyboard.current;
			if (current == null)
			{
				return 0f;
			}
			float num = 0f;
			if (current.leftArrowKey.isPressed || current.aKey.isPressed)
			{
				num -= 1f;
			}
			if (current.rightArrowKey.isPressed || current.dKey.isPressed)
			{
				num += 1f;
			}
			return num;
		}

		public static bool DropPressed()
		{
			Keyboard current = Keyboard.current;
			return current != null && (current.spaceKey.wasPressedThisFrame || current.enterKey.wasPressedThisFrame || current.numpadEnterKey.wasPressedThisFrame);
		}

		public static bool BubblePressed()
		{
			Keyboard current = Keyboard.current;
			return current != null && (current.downArrowKey.wasPressedThisFrame || current.sKey.wasPressedThisFrame || current.bKey.wasPressedThisFrame);
		}

		public static bool CollectPressed()
		{
			Keyboard current = Keyboard.current;
			return current != null && (current.upArrowKey.wasPressedThisFrame || current.wKey.wasPressedThisFrame);
		}

		public static bool ConfirmPressed()
		{
			Keyboard current = Keyboard.current;
			return current != null && (current.enterKey.wasPressedThisFrame || current.numpadEnterKey.wasPressedThisFrame || current.spaceKey.wasPressedThisFrame);
		}

		public static bool BackPressed()
		{
			Keyboard current = Keyboard.current;
			return current != null && current.backspaceKey.wasPressedThisFrame;
		}
	}
}
