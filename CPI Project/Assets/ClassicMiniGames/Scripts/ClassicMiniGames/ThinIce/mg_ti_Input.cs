using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace ThinIce
{
	internal class mg_ti_Input
	{
		public const int DEVICE_MOUSE = 0;

		public const int DEVICE_TOUCH = 1;

		public const int DEVICE_PAD = 2;

		public const int UP = 0;

		public const int DOWN = 1;

		public const int LEFT = 2;

		public const int RIGHT = 3;

		private static readonly List<RaycastResult> m_raycastResults = new List<RaycastResult>();

		private readonly bool[] m_directions = new bool[4];

		private readonly bool[] m_directionLatch = new bool[4];

		private mg_ti_TouchControls m_controls;

		private int m_touchId = -1;

		private Vector2 m_pointer;

		private bool m_hasPointer;

		private bool m_down;

		private bool m_downLatch;

		private bool m_submit;

		private bool m_cancel;

		private bool m_exit;

		private bool m_reset;

		private Vector2 m_navigation;

		private Vector2 m_lastNavigation;

		private float m_navigationTime;

		public int Device
		{
			get;
			private set;
		}

		public bool IsTouch
		{
			get
			{
				return Device == DEVICE_TOUCH;
			}
		}

		public double PointerX
		{
			get
			{
				return m_pointer.x;
			}
		}

		public double PointerY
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
				return m_down || m_downLatch;
			}
		}

		public mg_ti_Input()
		{
			Device = mg_ti_Constants.IS_MOBILE ? DEVICE_TOUCH : DEVICE_MOUSE;
		}

		public bool Direction(int _direction)
		{
			return m_directions[_direction] || m_directionLatch[_direction];
		}

		public void EndStep()
		{
			m_downLatch = false;
			for (int i = 0; i < m_directionLatch.Length; i++)
			{
				m_directionLatch[i] = false;
			}
		}

		public bool TakeSubmit()
		{
			return Take(ref m_submit);
		}

		public bool TakeCancel()
		{
			return Take(ref m_cancel);
		}

		public bool TakeExit()
		{
			return Take(ref m_exit);
		}

		public bool TakeReset()
		{
			return Take(ref m_reset);
		}

		private static bool Take(ref bool _flag)
		{
			bool result = _flag;
			_flag = false;
			return result;
		}

		public Vector2 TakeNavigation()
		{
			Vector2 navigation = m_navigation;
			m_navigation = Vector2.zero;
			return navigation;
		}

		public void ReleaseAll()
		{
			for (int i = 0; i < m_directions.Length; i++)
			{
				m_directions[i] = false;
				m_directionLatch[i] = false;
			}
			m_down = false;
			m_downLatch = false;
			m_submit = false;
			m_cancel = false;
			m_exit = false;
			m_reset = false;
			m_navigation = Vector2.zero;
			m_touchId = -1;
		}

		public void Update(RectTransform _stage, Camera _camera, mg_ti_TouchControls _controls)
		{
			m_controls = _controls;
			for (int i = 0; i < m_directions.Length; i++)
			{
				m_directions[i] = m_controls != null && m_controls.Pressed(i);
			}
			ReadKeyboard();
			ReadGamepads();
			bool down = m_down;
			if (!ReadTouch(_stage, _camera))
			{
				ReadMouse(_stage, _camera);
			}
			if (m_down && !down)
			{
				m_downLatch = true;
			}
			for (int j = 0; j < m_directions.Length; j++)
			{
				m_directionLatch[j] |= m_directions[j];
			}
		}

		private void ReadKeyboard()
		{
			Keyboard current = Keyboard.current;
			if (current == null)
			{
				return;
			}
			m_directions[UP] |= current.upArrowKey.isPressed || current.wKey.isPressed;
			m_directions[DOWN] |= current.downArrowKey.isPressed || current.sKey.isPressed;
			m_directions[LEFT] |= current.leftArrowKey.isPressed || current.aKey.isPressed;
			m_directions[RIGHT] |= current.rightArrowKey.isPressed || current.dKey.isPressed;
			m_reset |= current.rKey.wasPressedThisFrame;
		}

		private void ReadGamepads()
		{
			bool flag = false;
			Vector2 vector = Vector2.zero;
			foreach (Gamepad item in Gamepad.all)
			{
				Vector2 vector2 = item.dpad.ReadValue();
				Vector2 vector3 = item.leftStick.ReadValue();
				if (vector2 != Vector2.zero)
				{
					vector = vector2;
				}
				else if (vector == Vector2.zero && vector3.magnitude > mg_ti_Constants.STICK_DEAD_ZONE)
				{
					vector = vector3;
				}
				m_submit |= item.buttonSouth.wasPressedThisFrame || item.startButton.wasPressedThisFrame;
				m_cancel |= item.buttonEast.wasPressedThisFrame;
				m_exit |= item.selectButton.wasPressedThisFrame;
				m_reset |= item.buttonNorth.wasPressedThisFrame || item.buttonWest.wasPressedThisFrame;
				flag |= item.buttonSouth.isPressed || item.buttonEast.isPressed || item.buttonNorth.isPressed || item.buttonWest.isPressed || item.startButton.isPressed || item.selectButton.isPressed;
			}
			if (vector != Vector2.zero)
			{
				flag = true;
				if (Mathf.Abs(vector.x) > Mathf.Abs(vector.y))
				{
					m_directions[(vector.x > 0f) ? RIGHT : LEFT] = true;
				}
				else
				{
					m_directions[(vector.y > 0f) ? UP : DOWN] = true;
				}
			}
			if (flag)
			{
				Device = DEVICE_PAD;
			}
			UpdateNavigation(vector);
		}

		private void UpdateNavigation(Vector2 _direction)
		{
			Vector2 vector = Vector2.zero;
			if (_direction != Vector2.zero)
			{
				vector = ((Mathf.Abs(_direction.x) > Mathf.Abs(_direction.y)) ? new Vector2(Mathf.Sign(_direction.x), 0f) : new Vector2(0f, 0f - Mathf.Sign(_direction.y)));
			}
			m_navigationTime -= Time.unscaledDeltaTime;
			if (vector != m_lastNavigation || (vector != Vector2.zero && m_navigationTime <= 0f))
			{
				m_lastNavigation = vector;
				m_navigationTime = mg_ti_Constants.NAV_REPEAT;
				if (vector != Vector2.zero)
				{
					m_navigation = vector;
				}
			}
		}

		private bool MovePointer(RectTransform _stage, Camera _camera, Vector2 _position)
		{
			Vector2 localPoint;
			if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_stage, _position, _camera, out localPoint))
			{
				return false;
			}
			localPoint.y = 0f - localPoint.y;
			m_pointer = localPoint;
			m_hasPointer = true;
			return true;
		}

		private void ReadMouse(RectTransform _stage, Camera _camera)
		{
			Pen current = Pen.current;
			Mouse current2 = Mouse.current;
			Vector2 position;
			bool flag;
			if (current != null && current.inRange.isPressed)
			{
				position = current.position.ReadValue();
				flag = current.tip.isPressed;
			}
			else
			{
				if (current2 == null)
				{
					m_down = false;
					return;
				}
				position = current2.position.ReadValue();
				flag = current2.leftButton.isPressed;
			}
			Vector2 pointer = m_pointer;
			bool hasPointer = m_hasPointer;
			if (position.x < 0f || position.y < 0f || position.x > (float)Screen.width || position.y > (float)Screen.height || !MovePointer(_stage, _camera, position))
			{
				m_down = false;
				return;
			}
			if (Device != DEVICE_MOUSE && (flag || (hasPointer && (m_pointer - pointer).sqrMagnitude > 9f)))
			{
				Device = DEVICE_MOUSE;
			}
			m_down = flag;
		}

		private bool ReadTouch(RectTransform _stage, Camera _camera)
		{
			Touchscreen current = Touchscreen.current;
			if (current == null)
			{
				return false;
			}
			TouchControl touchControl = null;
			bool flag = false;
			foreach (TouchControl touch in current.touches)
			{
				bool isPressed = touch.press.isPressed;
				flag |= isPressed;
				int num = touch.touchId.ReadValue();
				if (m_touchId == -1 && touch.press.wasPressedThisFrame && !OverControls(touch.position.ReadValue()))
				{
					m_touchId = num;
				}
				if (num == m_touchId && m_touchId != -1)
				{
					touchControl = touch;
				}
			}
			if (flag)
			{
				Device = DEVICE_TOUCH;
			}
			if (touchControl == null)
			{
				m_touchId = -1;
				if (IsTouch)
				{
					m_down = false;
				}
				return flag || (IsTouch && Mouse.current == null);
			}
			Device = DEVICE_TOUCH;
			MovePointer(_stage, _camera, touchControl.position.ReadValue());
			m_down = touchControl.press.isPressed;
			if (!m_down)
			{
				m_touchId = -1;
			}
			return true;
		}

		private bool OverControls(Vector2 _position)
		{
			EventSystem current = EventSystem.current;
			if (m_controls == null || !m_controls.Visible || current == null)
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
				if (raycastResult.gameObject != null && raycastResult.gameObject.transform.IsChildOf(m_controls.transform))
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
