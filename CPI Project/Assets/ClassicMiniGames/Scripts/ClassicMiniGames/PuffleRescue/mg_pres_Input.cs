using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

namespace PuffleRescue
{
	internal enum mg_pres_Direction
	{
		NONE,
		UP,
		DOWN,
		LEFT,
		RIGHT
	}

	internal static partial class mg_pres_Input
	{
		[AutoStaticsCleanup]
		private static readonly List<RaycastResult> m_raycastResults = new List<RaycastResult>();

		[AutoStaticsCleanup]
		private static readonly List<Vector2> m_pointers = new List<Vector2>();

		public static mg_pres_Direction KeyboardDirection()
		{
			Keyboard current = Keyboard.current;
			if (current == null)
			{
				return mg_pres_Direction.NONE;
			}
			if (current.upArrowKey.isPressed || current.wKey.isPressed)
			{
				return mg_pres_Direction.UP;
			}
			if (current.downArrowKey.isPressed || current.sKey.isPressed)
			{
				return mg_pres_Direction.DOWN;
			}
			if (current.leftArrowKey.isPressed || current.aKey.isPressed)
			{
				return mg_pres_Direction.LEFT;
			}
			if (current.rightArrowKey.isPressed || current.dKey.isPressed)
			{
				return mg_pres_Direction.RIGHT;
			}
			return mg_pres_Direction.NONE;
		}

		public static void KeyboardAxes(out int _x, out int _y)
		{
			_x = 0;
			_y = 0;
			Keyboard current = Keyboard.current;
			if (current == null)
			{
				return;
			}
			if (current.leftArrowKey.isPressed || current.aKey.isPressed)
			{
				_x = -1;
			}
			else if (current.rightArrowKey.isPressed || current.dKey.isPressed)
			{
				_x = 1;
			}
			if (current.upArrowKey.isPressed || current.wKey.isPressed)
			{
				_y = -1;
			}
			else if (current.downArrowKey.isPressed || current.sKey.isPressed)
			{
				_y = 1;
			}
		}

		public static mg_pres_Direction PointerDirection(Camera _camera, Vector3 _playerWorld)
		{
			ReadHeldPointers();
			mg_pres_Direction result = mg_pres_Direction.NONE;
			foreach (Vector2 pointer in m_pointers)
			{
				if (!IsInsideWindow(pointer))
				{
					continue;
				}
				GameObject gameObject = RaycastSelectable(pointer);
				if (gameObject != null)
				{
					mg_pres_Direction direction = DpadDirection(gameObject.name);
					if (direction != mg_pres_Direction.NONE)
					{
						return direction;
					}
					continue;
				}
				if (_camera == null || result != mg_pres_Direction.NONE)
				{
					continue;
				}
				Vector3 vector = _camera.WorldToScreenPoint(_playerWorld);
				Vector2 vector2 = pointer - new Vector2(vector.x, vector.y);
				float num = Screen.height * 0.04f;
				if (vector2.sqrMagnitude < num * num)
				{
					continue;
				}
				if (Mathf.Abs(vector2.x) > Mathf.Abs(vector2.y))
				{
					result = ((vector2.x > 0f) ? mg_pres_Direction.RIGHT : mg_pres_Direction.LEFT);
				}
				else
				{
					result = ((vector2.y > 0f) ? mg_pres_Direction.UP : mg_pres_Direction.DOWN);
				}
			}
			return result;
		}

		public static bool AnyPressed()
		{
			Keyboard current = Keyboard.current;
			if (current != null && current.anyKey.wasPressedThisFrame)
			{
				return true;
			}
			Vector2 position;
			if (PointerPressedThisFrame(out position))
			{
				return IsInsideWindow(position) && RaycastSelectable(position) == null;
			}
			return false;
		}

		public static bool ConfirmPressed()
		{
			Keyboard current = Keyboard.current;
			return current != null && (current.enterKey.wasPressedThisFrame || current.numpadEnterKey.wasPressedThisFrame || current.spaceKey.wasPressedThisFrame);
		}

		private static mg_pres_Direction DpadDirection(string _name)
		{
			switch (_name)
			{
			case "mg_pres_dpad_up":
				return mg_pres_Direction.UP;
			case "mg_pres_dpad_down":
				return mg_pres_Direction.DOWN;
			case "mg_pres_dpad_left":
				return mg_pres_Direction.LEFT;
			case "mg_pres_dpad_right":
				return mg_pres_Direction.RIGHT;
			default:
				return mg_pres_Direction.NONE;
			}
		}

		private static void ReadHeldPointers()
		{
			m_pointers.Clear();
			Touchscreen current = Touchscreen.current;
			if (current != null)
			{
				foreach (TouchControl touch in current.touches)
				{
					if (touch.press.isPressed)
					{
						m_pointers.Add(touch.position.ReadValue());
					}
				}
			}
			Pen current2 = Pen.current;
			if (current2 != null && current2.tip.isPressed)
			{
				m_pointers.Add(current2.position.ReadValue());
			}
			Mouse current3 = Mouse.current;
			if (current3 != null && current3.leftButton.isPressed)
			{
				m_pointers.Add(current3.position.ReadValue());
			}
		}

		private static bool PointerPressedThisFrame(out Vector2 _position)
		{
			Touchscreen current = Touchscreen.current;
			if (current != null)
			{
				foreach (TouchControl touch in current.touches)
				{
					if (touch.press.wasPressedThisFrame)
					{
						_position = touch.position.ReadValue();
						return true;
					}
				}
			}
			Pen current2 = Pen.current;
			if (current2 != null && current2.tip.wasPressedThisFrame)
			{
				_position = current2.position.ReadValue();
				return true;
			}
			Mouse current3 = Mouse.current;
			if (current3 != null && current3.leftButton.wasPressedThisFrame)
			{
				_position = current3.position.ReadValue();
				return true;
			}
			_position = Vector2.zero;
			return false;
		}

		private static bool IsInsideWindow(Vector2 _position)
		{
			return _position.x >= 0f && _position.y >= 0f && _position.x <= Screen.width && _position.y <= Screen.height;
		}

		private static GameObject RaycastSelectable(Vector2 _position)
		{
			EventSystem current = EventSystem.current;
			if (current == null)
			{
				return null;
			}
			PointerEventData pointerEventData = new PointerEventData(current);
			pointerEventData.position = _position;
			m_raycastResults.Clear();
			current.RaycastAll(pointerEventData, m_raycastResults);
			GameObject result = null;
			foreach (RaycastResult raycastResult in m_raycastResults)
			{
				if (raycastResult.gameObject != null)
				{
					Selectable componentInParent = raycastResult.gameObject.GetComponentInParent<Selectable>();
					if (componentInParent != null)
					{
						result = componentInParent.gameObject;
						break;
					}
				}
			}
			m_raycastResults.Clear();
			return result;
		}
	}
}
