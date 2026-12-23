using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace CardJitsu
{
	public class mg_cj_Input
	{
		private const float STICK_PRESS = 0.5f;

		private const float REPEAT_TIME = 0.3f;

		private Vector2Int m_lastDirection;

		private float m_repeat;

		public mg_cj_EDevice Device
		{
			get;
			private set;
		}

		public Vector2Int Move
		{
			get;
			private set;
		}

		public Vector2 Direction
		{
			get;
			private set;
		}

		public int Cycle
		{
			get;
			private set;
		}

		public int Scroll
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

		public bool Help
		{
			get;
			private set;
		}

		public bool Exit
		{
			get;
			private set;
		}

		public mg_cj_Input()
		{
			Device = Application.isMobilePlatform ? mg_cj_EDevice.TOUCH : mg_cj_EDevice.MOUSE;
		}

		public void Update()
		{
			Submit = false;
			Scroll = 0;
			Cycle = 0;
			Cancel = false;
			Help = false;
			Exit = false;
			Vector2 vector = ReadKeyboard() + ReadGamepads();
			ReadPointers();
			Direction = (vector.magnitude > STICK_PRESS) ? vector : Vector2.zero;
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

		private Vector2 ReadKeyboard()
		{
			Keyboard current = Keyboard.current;
			if (current == null)
			{
				return Vector2.zero;
			}
			Submit |= current.enterKey.wasPressedThisFrame || current.numpadEnterKey.wasPressedThisFrame || current.spaceKey.wasPressedThisFrame;
			Help |= current.hKey.wasPressedThisFrame;
			Cycle += (current.eKey.wasPressedThisFrame ? 1 : 0) - (current.qKey.wasPressedThisFrame ? 1 : 0);
			float x = Axis(current.rightArrowKey, current.dKey) - Axis(current.leftArrowKey, current.aKey);
			float y = Axis(current.upArrowKey, current.wKey) - Axis(current.downArrowKey, current.sKey);
			return new Vector2(x, y);
		}

		private static float Axis(KeyControl _first, KeyControl _second)
		{
			return (_first.isPressed || _second.isPressed) ? 1f : 0f;
		}

		private Vector2 ReadGamepads()
		{
			Vector2 vector = Vector2.zero;
			foreach (Gamepad item in Gamepad.all)
			{
				Vector2 vector2 = item.dpad.ReadValue();
				Vector2 vector3 = item.leftStick.ReadValue();
				vector += (vector2 != Vector2.zero) ? vector2 : vector3;
				bool wasPressedThisFrame = item.buttonSouth.wasPressedThisFrame;
				bool wasPressedThisFrame2 = item.buttonEast.wasPressedThisFrame;
				bool wasPressedThisFrame3 = item.buttonNorth.wasPressedThisFrame;
				bool wasPressedThisFrame4 = item.selectButton.wasPressedThisFrame;
				Submit |= wasPressedThisFrame;
				Cycle += (item.rightShoulder.wasPressedThisFrame ? 1 : 0) - (item.leftShoulder.wasPressedThisFrame ? 1 : 0);
				Cancel |= wasPressedThisFrame2;
				Help |= wasPressedThisFrame3;
				Exit |= wasPressedThisFrame4;
				if (wasPressedThisFrame || wasPressedThisFrame2 || wasPressedThisFrame3 || wasPressedThisFrame4 || vector.magnitude > STICK_PRESS)
				{
					Device = mg_cj_EDevice.PAD;
				}
			}
			return vector;
		}

		private void ReadPointers()
		{
			if (Mouse.current != null)
			{
				float y = Mouse.current.scroll.ReadValue().y;
				Scroll = (y > 0f) ? 1 : ((y < 0f) ? (-1) : 0);
			}
			if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
			{
				Device = mg_cj_EDevice.TOUCH;
			}
			else if (Mouse.current != null && (Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.delta.ReadValue().sqrMagnitude > 4f))
			{
				Device = mg_cj_EDevice.MOUSE;
			}
		}
	}
}
