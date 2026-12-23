using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CartSurfer
{
	public class mg_cs_Input
	{
		private const float STICK_PRESS = 0.5f;

		private const float FIRST_REPEAT = 0.5f;

		private const float NEXT_REPEAT = 1f / 30f;

		private readonly bool[] m_held = new bool[mg_cs_Constants.KEYS];

		private readonly bool[] m_wasHeld = new bool[mg_cs_Constants.KEYS];

		private readonly bool[] m_tapped = new bool[mg_cs_Constants.KEYS];

		private int m_repeatKey = -1;

		private float m_repeatTime;

		public event Action KeyDown;

		public event Action KeyUp;

		public mg_cs_EDevice Device
		{
			get;
			private set;
		}

		public mg_cs_EKey HeldKey
		{
			get;
			private set;
		}

		public int Move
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

		public void Update(float _deltaTime)
		{
			Submit = false;
			Cancel = false;
			Exit = false;
			for (int i = 0; i < m_held.Length; i++)
			{
				m_wasHeld[i] = m_held[i];
				m_held[i] = false;
				m_tapped[i] = false;
			}
			ReadKeyboard();
			ReadGamepads();
			ReadMouse();
			Move = (IsNew(mg_cs_EKey.DOWN) ? 1 : 0) - (IsNew(mg_cs_EKey.UP) ? 1 : 0);
			SendReleases();
			SendPresses();
			SendRepeats(_deltaTime);
		}

		private bool IsNew(mg_cs_EKey _key)
		{
			return m_tapped[(int)_key] || (m_held[(int)_key] && !m_wasHeld[(int)_key]);
		}

		private void SendReleases()
		{
			bool flag = false;
			for (int i = 0; i < m_held.Length; i++)
			{
				if (m_wasHeld[i] && (!m_held[i] || m_tapped[i]))
				{
					flag = true;
					if (m_repeatKey == i)
					{
						m_repeatKey = -1;
					}
				}
			}
			if (!flag)
			{
				return;
			}
			KeyUp();
			for (int j = 0; j < m_held.Length; j++)
			{
				if (m_held[j] && m_wasHeld[j] && !m_tapped[j])
				{
					HeldKey = GetHeldKey();
					KeyDown();
					return;
				}
			}
		}

		private void SendPresses()
		{
			for (int i = 0; i < m_held.Length; i++)
			{
				if (!IsNew((mg_cs_EKey)i))
				{
					continue;
				}
				bool flag = m_held[i];
				m_held[i] = true;
				HeldKey = GetHeldKey();
				KeyDown();
				m_held[i] = flag;
				if (flag)
				{
					m_repeatKey = i;
					m_repeatTime = FIRST_REPEAT;
				}
				else
				{
					KeyUp();
				}
			}
		}

		private void SendRepeats(float _deltaTime)
		{
			if (m_repeatKey < 0)
			{
				return;
			}
			m_repeatTime -= _deltaTime;
			if (m_repeatTime <= 0f)
			{
				m_repeatTime = NEXT_REPEAT;
				HeldKey = GetHeldKey();
				KeyDown();
			}
		}

		private mg_cs_EKey GetHeldKey()
		{
			for (int i = 0; i < m_held.Length; i++)
			{
				if (m_held[i])
				{
					return (mg_cs_EKey)i;
				}
			}
			return mg_cs_EKey.NONE;
		}

		private void Hold(mg_cs_EKey _key, bool _held, bool _pressed)
		{
			m_held[(int)_key] |= _held;
			m_tapped[(int)_key] |= _pressed;
		}

		private void ReadKeyboard()
		{
			Keyboard current = Keyboard.current;
			if (current == null)
			{
				return;
			}
			if (current.anyKey.wasPressedThisFrame)
			{
				Device = mg_cs_EDevice.KEYBOARD;
			}
			Hold(mg_cs_EKey.LEFT, current.leftArrowKey.isPressed || current.aKey.isPressed, current.leftArrowKey.wasPressedThisFrame || current.aKey.wasPressedThisFrame);
			Hold(mg_cs_EKey.RIGHT, current.rightArrowKey.isPressed || current.dKey.isPressed, current.rightArrowKey.wasPressedThisFrame || current.dKey.wasPressedThisFrame);
			Hold(mg_cs_EKey.UP, current.upArrowKey.isPressed || current.wKey.isPressed, current.upArrowKey.wasPressedThisFrame || current.wKey.wasPressedThisFrame);
			Hold(mg_cs_EKey.DOWN, current.downArrowKey.isPressed || current.sKey.isPressed, current.downArrowKey.wasPressedThisFrame || current.sKey.wasPressedThisFrame);
			Hold(mg_cs_EKey.JUMP, current.spaceKey.isPressed, current.spaceKey.wasPressedThisFrame);
			Submit |= current.spaceKey.wasPressedThisFrame || current.enterKey.wasPressedThisFrame || current.numpadEnterKey.wasPressedThisFrame;
		}

		private void ReadGamepads()
		{
			foreach (Gamepad item in Gamepad.all)
			{
				Vector2 vector = item.leftStick.ReadValue();
				bool flag = Mathf.Abs(vector.x) >= Mathf.Abs(vector.y);
				bool flag2 = item.dpad.left.isPressed || (flag && vector.x < 0f - STICK_PRESS);
				bool flag3 = item.dpad.right.isPressed || (flag && vector.x > STICK_PRESS);
				bool flag4 = item.dpad.up.isPressed || (!flag && vector.y > STICK_PRESS);
				bool flag5 = item.dpad.down.isPressed || (!flag && vector.y < 0f - STICK_PRESS);
				bool wasPressedThisFrame = item.buttonSouth.wasPressedThisFrame;
				Hold(mg_cs_EKey.LEFT, flag2, false);
				Hold(mg_cs_EKey.RIGHT, flag3, false);
				Hold(mg_cs_EKey.UP, flag4, false);
				Hold(mg_cs_EKey.DOWN, flag5, false);
				Hold(mg_cs_EKey.JUMP, item.buttonSouth.isPressed, wasPressedThisFrame);
				Submit |= wasPressedThisFrame;
				Cancel |= item.buttonEast.wasPressedThisFrame;
				Exit |= item.selectButton.wasPressedThisFrame;
				if (flag2 || flag3 || flag4 || flag5 || wasPressedThisFrame || item.buttonEast.wasPressedThisFrame || item.selectButton.wasPressedThisFrame)
				{
					Device = mg_cs_EDevice.PAD;
				}
			}
		}

		private void ReadMouse()
		{
			if (Mouse.current != null && (Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.delta.ReadValue().sqrMagnitude > 4f))
			{
				Device = mg_cs_EDevice.KEYBOARD;
			}
		}
	}
}
