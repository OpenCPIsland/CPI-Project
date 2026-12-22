using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

namespace HydroHopper
{
	internal partial class mg_hh_Input
	{
		private const float TAP_TIME = 0.3f;

		private const float TAP_DISTANCE = 0.04f;

		[AutoStaticsCleanup]
		private static readonly List<RaycastResult> m_raycastResults = new List<RaycastResult>();

		private int m_touchId = -1;

		private float m_touchTime;

		private Vector2 m_touchStart;

		private bool m_touchMoved;

		private bool m_touchOnUI;

		private bool m_hasPointer;

		private Vector2 m_pointer;

		private bool m_jump;

		public bool HasPointer
		{
			get
			{
				return m_hasPointer;
			}
		}

		public Vector2 Pointer
		{
			get
			{
				return m_pointer;
			}
		}

		public bool JumpPressed
		{
			get
			{
				return m_jump;
			}
		}

		public void Update()
		{
			m_jump = false;
			m_hasPointer = false;
			Keyboard keyboard = Keyboard.current;
			if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame)
			{
				m_jump = true;
			}
			if (ReadTouch())
			{
				return;
			}
			Pen pen = Pen.current;
			if (pen != null && pen.tip.isPressed)
			{
				m_pointer = pen.position.ReadValue();
				m_hasPointer = IsInsideWindow(m_pointer);
				if (pen.tip.wasPressedThisFrame && m_hasPointer && !OverSelectable(m_pointer))
				{
					m_jump = true;
				}
				return;
			}
			Mouse mouse = Mouse.current;
			if (mouse != null)
			{
				m_pointer = mouse.position.ReadValue();
				m_hasPointer = IsInsideWindow(m_pointer);
				if (mouse.leftButton.wasPressedThisFrame && m_hasPointer && !OverSelectable(m_pointer))
				{
					m_jump = true;
				}
			}
		}

		private bool ReadTouch()
		{
			Touchscreen touchscreen = Touchscreen.current;
			if (touchscreen == null)
			{
				m_touchId = -1;
				return false;
			}
			TouchControl touchControl = null;
			foreach (TouchControl touch in touchscreen.touches)
			{
				int num = touch.touchId.ReadValue();
				if (m_touchId == -1 && touch.press.wasPressedThisFrame)
				{
					m_touchId = num;
					m_touchTime = Time.unscaledTime;
					m_touchStart = touch.position.ReadValue();
					m_touchMoved = false;
					m_touchOnUI = OverSelectable(m_touchStart);
				}
				if (num == m_touchId)
				{
					touchControl = touch;
					break;
				}
			}
			if (touchControl == null)
			{
				m_touchId = -1;
				return false;
			}
			Vector2 vector = touchControl.position.ReadValue();
			if ((vector - m_touchStart).magnitude > Screen.height * TAP_DISTANCE)
			{
				m_touchMoved = true;
			}
			if (touchControl.press.wasReleasedThisFrame || !touchControl.press.isPressed)
			{
				if (!m_touchMoved && !m_touchOnUI && Time.unscaledTime - m_touchTime <= TAP_TIME)
				{
					m_jump = true;
				}
				m_touchId = -1;
			}
			if (m_touchOnUI)
			{
				return true;
			}
			m_pointer = vector;
			m_hasPointer = IsInsideWindow(vector);
			return true;
		}

		private static bool IsInsideWindow(Vector2 _position)
		{
			return _position.x >= 0f && _position.y >= 0f && _position.x <= Screen.width && _position.y <= Screen.height;
		}

		private static bool OverSelectable(Vector2 _position)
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

		public static bool ConfirmPressed()
		{
			Keyboard current = Keyboard.current;
			return current != null && (current.spaceKey.wasPressedThisFrame || current.enterKey.wasPressedThisFrame || current.numpadEnterKey.wasPressedThisFrame);
		}
	}
}
