using UnityEngine;
using UnityEngine.InputSystem;

namespace IceFishingClassic
{
	public class mg_ifc_Input
	{
		private const float STICK_PRESS = 0.5f;

		private float m_lastAxis;

		public mg_ifc_EDevice Device
		{
			get;
			private set;
		}

		public float Axis
		{
			get;
			private set;
		}

		public int Step
		{
			get;
			private set;
		}

		public bool MouseMoved
		{
			get;
			private set;
		}

		public bool MousePressed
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

		public Vector2 MouseScreen
		{
			get;
			private set;
		}

		public void Update()
		{
			Axis = 0f;
			Submit = false;
			Cancel = false;
			Exit = false;
			MousePressed = false;
			MouseMoved = false;
			ReadMouse();
			ReadKeyboard();
			ReadGamepads();
			float num = (Axis > STICK_PRESS) ? 1f : ((Axis < 0f - STICK_PRESS) ? (-1f) : 0f);
			Step = (num != m_lastAxis) ? (int)num : 0;
			m_lastAxis = num;
		}

		private void ReadMouse()
		{
			Mouse current = Mouse.current;
			if (current == null)
			{
				return;
			}
			MouseScreen = current.position.ReadValue();
			MousePressed = current.leftButton.wasPressedThisFrame;
			MouseMoved = current.delta.ReadValue().sqrMagnitude > 1f;
			if (MousePressed || MouseMoved)
			{
				Device = mg_ifc_EDevice.MOUSE;
			}
		}

		private void ReadKeyboard()
		{
			Keyboard current = Keyboard.current;
			if (current == null)
			{
				return;
			}
			float num = (current.upArrowKey.isPressed || current.wKey.isPressed ? 1f : 0f) - (current.downArrowKey.isPressed || current.sKey.isPressed ? 1f : 0f);
			bool flag = current.spaceKey.wasPressedThisFrame || current.enterKey.wasPressedThisFrame || current.numpadEnterKey.wasPressedThisFrame;
			if (num != 0f || flag)
			{
				Device = mg_ifc_EDevice.KEYBOARD;
			}
			Axis += num;
			Submit |= flag;
		}

		private void ReadGamepads()
		{
			foreach (Gamepad item in Gamepad.all)
			{
				float num = item.leftStick.ReadValue().y;
				if (item.dpad.up.isPressed)
				{
					num = 1f;
				}
				else if (item.dpad.down.isPressed)
				{
					num = -1f;
				}
				if (Mathf.Abs(num) < 0.2f)
				{
					num = 0f;
				}
				bool wasPressedThisFrame = item.buttonSouth.wasPressedThisFrame;
				bool wasPressedThisFrame2 = item.buttonEast.wasPressedThisFrame;
				bool wasPressedThisFrame3 = item.selectButton.wasPressedThisFrame;
				if (num != 0f || wasPressedThisFrame || wasPressedThisFrame2 || wasPressedThisFrame3)
				{
					Device = mg_ifc_EDevice.PAD;
				}
				Axis += num;
				Submit |= wasPressedThisFrame;
				Cancel |= wasPressedThisFrame2;
				Exit |= wasPressedThisFrame3;
			}
			Axis = Mathf.Clamp(Axis, -1f, 1f);
		}
	}
}
