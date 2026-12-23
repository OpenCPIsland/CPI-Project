using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace DanceContest
{
	public class mg_dc_Input
	{
		private const float STICK_PRESS = 0.5f;

		private const float REPEAT_TIME = 0.3f;

		private readonly bool[] m_held = new bool[mg_dc_Constants.ARROWS];

		private readonly bool[] m_wasHeld = new bool[mg_dc_Constants.ARROWS];

		private readonly bool[] m_pressed = new bool[mg_dc_Constants.ARROWS];

		private readonly bool[] m_touched = new bool[mg_dc_Constants.ARROWS];

		private readonly bool[] m_tapped = new bool[mg_dc_Constants.ARROWS];

		private Vector2Int m_lastDirection;

		private float m_repeat;

		public mg_dc_EDevice Device
		{
			get;
			private set;
		}

		public Vector2Int Move
		{
			get;
			private set;
		}

		public bool Submit
		{
			get;
			private set;
		}

		public bool Cancel
		{
			get;
			private set;
		}

		public bool Exit
		{
			get;
			private set;
		}

		public mg_dc_Input()
		{
			Device = Application.isMobilePlatform ? mg_dc_EDevice.TOUCH : mg_dc_EDevice.KEYBOARD;
		}

		public bool WasPressed(mg_dc_EArrow _arrow)
		{
			return m_pressed[(int)_arrow] || (m_held[(int)_arrow] && !m_wasHeld[(int)_arrow]);
		}

		public bool WasReleased(mg_dc_EArrow _arrow)
		{
			return m_wasHeld[(int)_arrow] && (m_pressed[(int)_arrow] || !m_held[(int)_arrow]);
		}

		public void SetTouched(mg_dc_EArrow _arrow, bool _touched)
		{
			m_touched[(int)_arrow] = _touched;
			m_tapped[(int)_arrow] |= _touched;
		}

		public void Update()
		{
			Submit = false;
			Cancel = false;
			Exit = false;
			for (int i = 0; i < m_held.Length; i++)
			{
				m_wasHeld[i] = m_held[i];
				m_held[i] = m_touched[i] || m_tapped[i];
				m_pressed[i] = m_tapped[i];
				m_tapped[i] = false;
			}
			Vector2 vector = ReadKeyboard() + ReadGamepads();
			ReadPointers();
			Vector2Int vector2Int = Vector2Int.zero;
			if (vector.magnitude > STICK_PRESS)
			{
				vector2Int = (Mathf.Abs(vector.x) >= Mathf.Abs(vector.y)) ? new Vector2Int((vector.x > 0f) ? 1 : (-1), 0) : new Vector2Int(0, (vector.y > 0f) ? 1 : (-1));
			}
			m_repeat -= Time.unscaledDeltaTime;
			Move = Vector2Int.zero;
			if (vector2Int != Vector2Int.zero && (vector2Int != m_lastDirection || m_repeat <= 0f))
			{
				Move = vector2Int;
				m_repeat = REPEAT_TIME;
			}
			m_lastDirection = vector2Int;
		}

		private bool Hold(mg_dc_EArrow _arrow, ButtonControl _button)
		{
			bool isPressed = _button.isPressed;
			m_held[(int)_arrow] |= isPressed || _button.wasPressedThisFrame;
			m_pressed[(int)_arrow] |= _button.wasPressedThisFrame;
			return isPressed;
		}

		private void Hold(mg_dc_EArrow _arrow, bool _held)
		{
			m_held[(int)_arrow] |= _held;
		}

		private Vector2 ReadKeyboard()
		{
			Keyboard current = Keyboard.current;
			if (current == null)
			{
				return Vector2.zero;
			}
			if (current.anyKey.wasPressedThisFrame)
			{
				Device = mg_dc_EDevice.KEYBOARD;
			}
			Submit |= current.enterKey.wasPressedThisFrame || current.numpadEnterKey.wasPressedThisFrame || current.spaceKey.wasPressedThisFrame;
			bool flag = Hold(mg_dc_EArrow.LEFT, current.leftArrowKey) | Hold(mg_dc_EArrow.LEFT, current.aKey);
			bool flag2 = Hold(mg_dc_EArrow.RIGHT, current.rightArrowKey) | Hold(mg_dc_EArrow.RIGHT, current.dKey);
			bool flag3 = Hold(mg_dc_EArrow.UP, current.upArrowKey) | Hold(mg_dc_EArrow.UP, current.wKey);
			bool flag4 = Hold(mg_dc_EArrow.DOWN, current.downArrowKey) | Hold(mg_dc_EArrow.DOWN, current.sKey);
			return new Vector2((flag2 ? 1f : 0f) - (flag ? 1f : 0f), (flag3 ? 1f : 0f) - (flag4 ? 1f : 0f));
		}

		private Vector2 ReadGamepads()
		{
			Vector2 vector = Vector2.zero;
			foreach (Gamepad item in Gamepad.all)
			{
				Vector2 vector2 = item.dpad.ReadValue();
				Vector2 vector3 = item.leftStick.ReadValue();
				vector += (vector2 != Vector2.zero) ? vector2 : vector3;
				Hold(mg_dc_EArrow.LEFT, item.dpad.left);
				Hold(mg_dc_EArrow.LEFT, item.buttonWest);
				Hold(mg_dc_EArrow.LEFT, vector3.x < 0f - STICK_PRESS);
				Hold(mg_dc_EArrow.RIGHT, item.dpad.right);
				Hold(mg_dc_EArrow.RIGHT, item.buttonEast);
				Hold(mg_dc_EArrow.RIGHT, vector3.x > STICK_PRESS);
				Hold(mg_dc_EArrow.UP, item.dpad.up);
				Hold(mg_dc_EArrow.UP, item.buttonNorth);
				Hold(mg_dc_EArrow.UP, vector3.y > STICK_PRESS);
				Hold(mg_dc_EArrow.DOWN, item.dpad.down);
				Hold(mg_dc_EArrow.DOWN, item.buttonSouth);
				Hold(mg_dc_EArrow.DOWN, vector3.y < 0f - STICK_PRESS);
				bool wasPressedThisFrame = item.buttonSouth.wasPressedThisFrame;
				bool wasPressedThisFrame2 = item.buttonEast.wasPressedThisFrame;
				bool wasPressedThisFrame3 = item.selectButton.wasPressedThisFrame;
				Submit |= wasPressedThisFrame;
				Cancel |= wasPressedThisFrame2;
				Exit |= wasPressedThisFrame3;
				if (wasPressedThisFrame || wasPressedThisFrame2 || wasPressedThisFrame3 || item.buttonNorth.wasPressedThisFrame || item.buttonWest.wasPressedThisFrame || vector.magnitude > STICK_PRESS)
				{
					Device = mg_dc_EDevice.PAD;
				}
			}
			return vector;
		}

		private void ReadPointers()
		{
			if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
			{
				Device = mg_dc_EDevice.TOUCH;
			}
			else if (Mouse.current != null && (Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.delta.ReadValue().sqrMagnitude > 4f))
			{
				Device = mg_dc_EDevice.KEYBOARD;
			}
		}
	}
}
