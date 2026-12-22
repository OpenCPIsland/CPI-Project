using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace CatchinWaves
{
	internal partial class mg_cw_Input
	{
		public const int DEVICE_MOUSE = 0;

		public const int DEVICE_TOUCH = 1;

		public const int DEVICE_PAD = 2;

		private const float START_X = 600f;

		private const float START_Y = 260f;

		[AutoStaticsCleanup]
		private static readonly List<RaycastResult> m_raycastResults = new List<RaycastResult>();

		private readonly bool[] m_tricks = new bool[4];

		private mg_cw_TouchControls m_controls;

		private int m_touchId = -1;

		private Vector2 m_touchLast;

		private Vector2 m_pointer;

		private Vector2 m_cursor = new Vector2(START_X, START_Y);

		private Vector2 m_stick;

		private Vector2 m_airCenter = new Vector2(START_X, START_Y);

		private bool m_hasPointer;

		private bool m_down;

		private bool m_downLatch;

		private bool m_balance;

		private bool m_submit;

		private bool m_cancel;

		private bool m_exit;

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

		public double CursorX
		{
			get
			{
				return m_cursor.x;
			}
		}

		public double CursorY
		{
			get
			{
				return m_cursor.y;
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

		public bool Balance
		{
			get
			{
				return m_balance;
			}
		}

		public mg_cw_Input()
		{
			Device = mg_cw_Constants.IS_MOBILE ? DEVICE_TOUCH : DEVICE_MOUSE;
		}

		public bool Trick(int _trick)
		{
			return m_tricks[_trick];
		}

		public void EndStep()
		{
			m_downLatch = false;
		}

		public bool TakeSubmit()
		{
			bool submit = m_submit;
			m_submit = false;
			return submit;
		}

		public bool TakeCancel()
		{
			bool cancel = m_cancel;
			m_cancel = false;
			return cancel;
		}

		public bool TakeExit()
		{
			bool exit = m_exit;
			m_exit = false;
			return exit;
		}

		public Vector2 TakeNavigation()
		{
			Vector2 navigation = m_navigation;
			m_navigation = Vector2.zero;
			return navigation;
		}

		public void ResetCursor()
		{
			if (Device != DEVICE_MOUSE)
			{
				m_cursor = new Vector2(START_X, START_Y);
				m_airCenter = m_cursor;
			}
		}

		public void AimStick(double _playerX, double _playerY, bool _onwater)
		{
			if (Device != DEVICE_PAD)
			{
				return;
			}
			Vector2 vector = new Vector2((float)_playerX, (float)_playerY);
			if (_onwater)
			{
				m_airCenter = vector;
				if (m_stick.magnitude < mg_cw_Constants.STICK_DEAD_ZONE)
				{
					m_cursor = vector + new Vector2(100f, 0f);
				}
				else
				{
					m_cursor = vector + new Vector2(m_stick.x * mg_cw_Constants.STICK_REACH_X, (0f - m_stick.y) * mg_cw_Constants.STICK_REACH_Y);
				}
				return;
			}
			m_cursor = m_airCenter + new Vector2(m_stick.x, 0f - m_stick.y) * mg_cw_Constants.STICK_AIR_REACH;
		}

		public void ReleaseAll()
		{
			for (int i = 0; i < m_tricks.Length; i++)
			{
				m_tricks[i] = false;
			}
			m_balance = false;
			m_down = false;
			m_downLatch = false;
			m_submit = false;
			m_cancel = false;
			m_exit = false;
			m_stick = Vector2.zero;
			m_navigation = Vector2.zero;
			m_touchId = -1;
		}

		public void Update(RectTransform _stage, Camera _camera, mg_cw_TouchControls _controls)
		{
			m_controls = _controls;
			bool[] array = new bool[4];
			bool flag = ReadKeyboard(array);
			flag |= ReadGamepads(array);
			flag |= ReadTouchButtons(array);
			for (int i = 0; i < array.Length; i++)
			{
				m_tricks[i] = array[i];
			}
			bool down = m_down;
			if (!ReadTouch(_stage, _camera))
			{
				flag |= ReadMouse(_stage, _camera);
			}
			if (m_down && !down)
			{
				m_downLatch = true;
			}
			m_balance = flag;
		}

		private static bool ReadKeyboard(bool[] _tricks)
		{
			Keyboard current = Keyboard.current;
			if (current == null)
			{
				return false;
			}
			_tricks[mg_cw_Game.TRICK_WAVE] = current.upArrowKey.isPressed || current.wKey.isPressed;
			_tricks[mg_cw_Game.TRICK_HANDSTAND] = current.leftArrowKey.isPressed || current.aKey.isPressed;
			_tricks[mg_cw_Game.TRICK_SIT] = current.downArrowKey.isPressed || current.sKey.isPressed;
			_tricks[mg_cw_Game.TRICK_DANCE] = current.rightArrowKey.isPressed || current.dKey.isPressed;
			return current.spaceKey.isPressed;
		}

		private bool ReadGamepads(bool[] _tricks)
		{
			bool flag = false;
			bool flag2 = false;
			Vector2 vector = Vector2.zero;
			Vector2 vector2 = Vector2.zero;
			foreach (Gamepad item in Gamepad.all)
			{
				Vector2 vector3 = item.leftStick.ReadValue();
				Vector2 vector4 = item.dpad.ReadValue();
				bool flag3 = item.leftTrigger.isPressed || item.rightTrigger.isPressed || item.leftShoulder.isPressed || item.rightShoulder.isPressed;
				bool isPressed = item.buttonNorth.isPressed;
				bool isPressed2 = item.buttonWest.isPressed;
				bool isPressed3 = item.buttonSouth.isPressed;
				bool isPressed4 = item.buttonEast.isPressed;
				if (vector3.magnitude > vector.magnitude)
				{
					vector = vector3;
				}
				if (vector4 != Vector2.zero)
				{
					vector2 = vector4;
				}
				_tricks[mg_cw_Game.TRICK_WAVE] |= isPressed || vector4.y > 0.5f;
				_tricks[mg_cw_Game.TRICK_HANDSTAND] |= isPressed2 || vector4.x < -0.5f;
				_tricks[mg_cw_Game.TRICK_SIT] |= isPressed3 || vector4.y < -0.5f;
				_tricks[mg_cw_Game.TRICK_DANCE] |= isPressed4 || vector4.x > 0.5f;
				flag |= flag3;
				m_submit |= item.buttonSouth.wasPressedThisFrame || item.startButton.wasPressedThisFrame;
				m_cancel |= item.buttonEast.wasPressedThisFrame;
				m_exit |= item.selectButton.wasPressedThisFrame;
				flag2 |= flag3 || isPressed || isPressed2 || isPressed3 || isPressed4 || vector4 != Vector2.zero || vector3.magnitude > mg_cw_Constants.STICK_DEAD_ZONE || item.startButton.isPressed || item.selectButton.isPressed;
			}
			m_stick = Vector2.ClampMagnitude(vector, 1f);
			if (flag2)
			{
				Device = DEVICE_PAD;
			}
			UpdateNavigation((vector2 != Vector2.zero) ? vector2 : vector);
			return flag;
		}

		private void UpdateNavigation(Vector2 _direction)
		{
			Vector2 vector = Vector2.zero;
			if (_direction.magnitude > 0.5f)
			{
				vector = ((Mathf.Abs(_direction.x) >= Mathf.Abs(_direction.y)) ? new Vector2(Mathf.Sign(_direction.x), 0f) : new Vector2(0f, 0f - Mathf.Sign(_direction.y)));
			}
			m_navigationTime -= Time.unscaledDeltaTime;
			if (vector != m_lastNavigation || (vector != Vector2.zero && m_navigationTime <= 0f))
			{
				m_lastNavigation = vector;
				m_navigationTime = mg_cw_Constants.NAV_REPEAT;
				if (vector != Vector2.zero)
				{
					m_navigation = vector;
				}
			}
		}

		private bool ReadTouchButtons(bool[] _tricks)
		{
			if (m_controls == null)
			{
				return false;
			}
			for (int i = 0; i < _tricks.Length; i++)
			{
				_tricks[i] |= m_controls.Pressed(i);
			}
			return m_controls.Pressed(mg_cw_TouchControls.BALANCE);
		}

		private static bool ToStage(RectTransform _stage, Camera _camera, Vector2 _position, out Vector2 _point)
		{
			if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_stage, _position, _camera, out _point))
			{
				return false;
			}
			_point.y = 0f - _point.y;
			return true;
		}

		private bool ReadMouse(RectTransform _stage, Camera _camera)
		{
			Vector2 position;
			bool flag;
			Pen current = Pen.current;
			Mouse current2 = Mouse.current;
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
					return false;
				}
				position = current2.position.ReadValue();
				flag = current2.leftButton.isPressed;
			}
			Vector2 _point;
			if (!ToStage(_stage, _camera, position, out _point))
			{
				return false;
			}
			if (Device != DEVICE_MOUSE)
			{
				if (!flag && (!m_hasPointer || (_point - m_pointer).sqrMagnitude < 9f))
				{
					m_pointer = _point;
					m_hasPointer = true;
					m_down = false;
					return false;
				}
				Device = DEVICE_MOUSE;
			}
			m_pointer = _point;
			m_cursor = _point;
			m_hasPointer = true;
			m_down = flag;
			return flag;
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
				if (touch.press.isPressed)
				{
					flag = true;
				}
				int num = touch.touchId.ReadValue();
				if (m_touchId == -1 && touch.press.wasPressedThisFrame)
				{
					Vector2 position = touch.position.ReadValue();
					if (OverControls(position))
					{
						continue;
					}
					Vector2 _point;
					if (ToStage(_stage, _camera, position, out _point))
					{
						m_touchId = num;
						m_touchLast = _point;
					}
				}
				if (num == m_touchId && m_touchId != -1)
				{
					touchControl = touch;
				}
			}
			if (touchControl == null)
			{
				if (IsTouch)
				{
					m_down = false;
				}
				m_touchId = -1;
				if (flag)
				{
					Device = DEVICE_TOUCH;
				}
				return flag || IsTouch && Mouse.current == null;
			}
			Device = DEVICE_TOUCH;
			Vector2 _point2;
			if (ToStage(_stage, _camera, touchControl.position.ReadValue(), out _point2))
			{
				Vector2 vector = m_cursor + (_point2 - m_touchLast) * mg_cw_Constants.TOUCH_SENSITIVITY;
				m_cursor = new Vector2(Mathf.Clamp(vector.x, 0f, mg_cw_Constants.STAGE_W), Mathf.Clamp(vector.y, 0f, mg_cw_Constants.STAGE_H));
				m_touchLast = _point2;
				m_pointer = _point2;
				m_hasPointer = true;
			}
			m_down = touchControl.press.isPressed;
			if (!m_down)
			{
				m_touchId = -1;
			}
			return true;
		}

		private bool OverControls(Vector2 _position)
		{
			if (m_controls == null || !m_controls.Visible)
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
