using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace ThinIce
{
	internal class mg_ti_Input
	{
		public const int UP = 0;

		public const int DOWN = 1;

		public const int LEFT = 2;

		public const int RIGHT = 3;

		private const float MOUSE_MOVE = 4f;

		private readonly bool[] m_directions = new bool[4];

		private readonly bool[] m_latched = new bool[4];

		private Vector2 m_lastNavigation;

		private float m_repeat;

		public mg_ti_EDevice Device
		{
			get;
			private set;
		}

		public Vector2 Navigation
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

		public bool Reset
		{
			get;
			private set;
		}

		public mg_ti_Input()
		{
			Device = Application.isMobilePlatform ? mg_ti_EDevice.Touch : mg_ti_EDevice.Mouse;
		}

		public void Update()
		{
			Submit = false;
			Cancel = false;
			Exit = false;
			Reset = false;
			Navigation = Vector2.zero;
			for (int i = 0; i < m_directions.Length; i++)
			{
				m_directions[i] = false;
			}
			ReadKeyboard();
			ReadPads();
			ReadPointers();
		}

		public void Hold(int _direction)
		{
			m_directions[_direction] = true;
			m_latched[_direction] = true;
		}

		public bool IsHeld(int _direction)
		{
			return m_directions[_direction] || m_latched[_direction];
		}

		public void EndStep()
		{
			for (int i = 0; i < m_latched.Length; i++)
			{
				m_latched[i] = false;
			}
		}

		private void ReadKeyboard()
		{
			Keyboard current = Keyboard.current;
			if (current == null)
			{
				return;
			}
			Hold(UP, current.upArrowKey, current.wKey);
			Hold(DOWN, current.downArrowKey, current.sKey);
			Hold(LEFT, current.leftArrowKey, current.aKey);
			Hold(RIGHT, current.rightArrowKey, current.dKey);
			Reset |= current.rKey.wasPressedThisFrame;
			if (current.anyKey.isPressed)
			{
				Device = mg_ti_EDevice.Mouse;
			}
		}

		private void Hold(int _direction, KeyControl _key, KeyControl _otherKey)
		{
			if (_key.isPressed || _otherKey.isPressed)
			{
				Hold(_direction);
			}
		}

		private void ReadPads()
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
				Submit |= item.buttonSouth.wasPressedThisFrame || item.startButton.wasPressedThisFrame;
				Cancel |= item.buttonEast.wasPressedThisFrame;
				Exit |= item.selectButton.wasPressedThisFrame;
				Reset |= item.buttonNorth.wasPressedThisFrame || item.buttonWest.wasPressedThisFrame;
				flag |= item.buttonSouth.isPressed || item.buttonEast.isPressed || item.buttonNorth.isPressed || item.buttonWest.isPressed || item.startButton.isPressed || item.selectButton.isPressed;
			}
			if (vector != Vector2.zero)
			{
				flag = true;
				vector = ((Mathf.Abs(vector.x) > Mathf.Abs(vector.y)) ? new Vector2(Mathf.Sign(vector.x), 0f) : new Vector2(0f, Mathf.Sign(vector.y)));
				if (vector.x != 0f)
				{
					Hold((vector.x > 0f) ? RIGHT : LEFT);
				}
				else
				{
					Hold((vector.y > 0f) ? UP : DOWN);
				}
			}
			if (flag)
			{
				Device = mg_ti_EDevice.Pad;
			}
			m_repeat -= Time.unscaledDeltaTime;
			if (vector != m_lastNavigation || (vector != Vector2.zero && m_repeat <= 0f))
			{
				Navigation = vector;
				m_lastNavigation = vector;
				m_repeat = mg_ti_Constants.NAV_REPEAT;
			}
		}

		private void ReadPointers()
		{
			Touchscreen current = Touchscreen.current;
			if (current != null && current.primaryTouch.press.isPressed)
			{
				Device = mg_ti_EDevice.Touch;
				return;
			}
			Mouse current2 = Mouse.current;
			if (current2 != null && !Application.isMobilePlatform && (current2.leftButton.wasPressedThisFrame || current2.delta.ReadValue().sqrMagnitude > MOUSE_MOVE))
			{
				Device = mg_ti_EDevice.Mouse;
			}
		}
	}
}
