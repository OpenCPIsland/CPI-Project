using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace AquaGrabber
{
	internal partial class mg_ag_Input
	{
		[AutoStaticsCleanup]
		private static readonly List<RaycastResult> m_raycastResults = new List<RaycastResult>();

		private readonly bool[] m_keys = new bool[5];

		private int m_touchId = -1;

		private bool m_touchActive;

		private Vector2 m_touchLast;

		private bool m_pointerDown;

		private Vector2 m_pointer;

		private bool m_hasPointer;

		public bool Left
		{
			get
			{
				return m_keys[0];
			}
		}

		public bool Up
		{
			get
			{
				return m_keys[1];
			}
		}

		public bool Right
		{
			get
			{
				return m_keys[2];
			}
		}

		public bool Down
		{
			get
			{
				return m_keys[3];
			}
		}

		public bool Space
		{
			get
			{
				return m_keys[4];
			}
		}

		public double MouseX
		{
			get
			{
				return m_pointer.x;
			}
		}

		public double MouseY
		{
			get
			{
				return m_pointer.y;
			}
		}

		public bool HasPointer
		{
			get
			{
				return m_hasPointer;
			}
		}

		public bool PointerDown
		{
			get
			{
				return m_pointerDown;
			}
		}

		public void Update(RectTransform _stage, Camera _camera, Transform _touchRoot)
		{
			UpdateKeys();
			UpdatePointer(_stage, _camera, _touchRoot);
		}

		private void UpdateKeys()
		{
			bool[] array = new bool[5];
			Keyboard current = Keyboard.current;
			if (current != null)
			{
				array[0] = current.leftArrowKey.isPressed || current.aKey.isPressed;
				array[1] = current.upArrowKey.isPressed || current.wKey.isPressed;
				array[2] = current.rightArrowKey.isPressed || current.dKey.isPressed;
				array[3] = current.downArrowKey.isPressed || current.sKey.isPressed;
				array[4] = current.spaceKey.isPressed;
			}
			foreach (Gamepad item in Gamepad.all)
			{
				Vector2 vector = item.leftStick.ReadValue() + item.dpad.ReadValue();
				if (vector.magnitude >= mg_ag_Constants.STICK_DEAD_ZONE)
				{
					float num = Mathf.Abs(vector.x);
					float num2 = Mathf.Abs(vector.y);
					if (num2 >= num * 0.4142f)
					{
						array[(vector.y > 0f) ? 1 : 3] = true;
					}
					if (num >= num2 * 0.4142f)
					{
						array[(vector.x > 0f) ? 2 : 0] = true;
					}
				}
				if (item.buttonSouth.isPressed)
				{
					array[4] = true;
				}
			}
			for (int i = 0; i < 5; i++)
			{
				if (array[i] != m_keys[i])
				{
					m_keys[i] = array[i];
				}
			}
		}

		public void ReleaseAll()
		{
			for (int i = 0; i < 5; i++)
			{
				if (m_keys[i])
				{
					m_keys[i] = false;
				}
			}
			if (m_pointerDown)
			{
				m_pointerDown = false;
			}
			m_touchId = -1;
		}

		private void UpdatePointer(RectTransform _stage, Camera _camera, Transform _touchRoot)
		{
			Vector2 position;
			bool flag;
			bool flag2 = ReadTouch(_touchRoot, out position, out flag);
			if (!flag2)
			{
				Pen current = Pen.current;
				if (current != null && (current.tip.isPressed || current.tip.wasReleasedThisFrame))
				{
					position = current.position.ReadValue();
					flag = current.tip.isPressed;
					flag2 = true;
				}
			}
			if (!flag2)
			{
				Mouse current2 = Mouse.current;
				if (current2 == null)
				{
					return;
				}
				position = current2.position.ReadValue();
				flag = current2.leftButton.isPressed;
				flag2 = true;
			}
			Vector2 localPoint;
			if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_stage, position, _camera, out localPoint))
			{
				return;
			}
			m_pointer = new Vector2(localPoint.x, 0f - localPoint.y);
			m_hasPointer = true;
			m_pointerDown = flag;
		}

		private bool ReadTouch(Transform _touchRoot, out Vector2 _position, out bool _down)
		{
			_position = Vector2.zero;
			_down = false;
			Touchscreen current = Touchscreen.current;
			if (current == null)
			{
				m_touchId = -1;
				return false;
			}
			TouchControl touchControl = null;
			foreach (TouchControl touch in current.touches)
			{
				int num = touch.touchId.ReadValue();
				if (m_touchId == -1 && touch.press.wasPressedThisFrame)
				{
					Vector2 position = touch.position.ReadValue();
					if (_touchRoot != null && OverTouchControls(position, _touchRoot))
					{
						continue;
					}
					m_touchId = num;
				}
				if (num == m_touchId && m_touchId != -1)
				{
					touchControl = touch;
					break;
				}
			}
			if (touchControl == null)
			{
				m_touchId = -1;
				if (m_touchActive)
				{
					m_touchActive = false;
					_position = m_touchLast;
					return true;
				}
				return false;
			}
			_position = touchControl.position.ReadValue();
			m_touchLast = _position;
			m_touchActive = true;
			_down = touchControl.press.isPressed && !touchControl.press.wasReleasedThisFrame;
			if (!_down)
			{
				m_touchId = -1;
				m_touchActive = false;
			}
			return true;
		}

		private static bool OverTouchControls(Vector2 _position, Transform _touchRoot)
		{
			if (!_touchRoot.gameObject.activeInHierarchy)
			{
				return false;
			}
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
				if (raycastResult.gameObject != null && raycastResult.gameObject.transform.IsChildOf(_touchRoot))
				{
					result = true;
					break;
				}
			}
			m_raycastResults.Clear();
			return result;
		}
	}
}
