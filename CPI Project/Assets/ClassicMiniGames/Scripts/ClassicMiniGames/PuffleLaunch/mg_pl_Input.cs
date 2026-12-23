using UnityEngine;
using UnityEngine.InputSystem;

namespace PuffleLaunch
{
	public class mg_pl_Input
	{
		private const float STICK_PRESS = 0.5f;

		private Vector2 m_direction;

		public mg_pl_EDevice Device
		{
			get;
			private set;
		}

		public bool Left
		{
			get;
			private set;
		}

		public bool Right
		{
			get;
			private set;
		}

		public bool Up
		{
			get;
			private set;
		}

		public bool Down
		{
			get;
			private set;
		}

		public bool SlowHeld
		{
			get;
			private set;
		}

		public bool LaunchPressed
		{
			get;
			private set;
		}

		public bool LeftPressed
		{
			get;
			private set;
		}

		public bool RightPressed
		{
			get;
			private set;
		}

		public Vector2 Move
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

		public void Update()
		{
			bool left = Left;
			bool right = Right;
			Left = false;
			Right = false;
			Up = false;
			Down = false;
			SlowHeld = false;
			Submit = false;
			Cancel = false;
			Exit = false;
			ReadKeyboard();
			ReadGamepads();
			ReadMouse();
			LeftPressed |= Left && !left;
			RightPressed |= Right && !right;
			Vector2 vector = new Vector2((Right ? 1 : 0) - (Left ? 1 : 0), (Up ? 1 : 0) - (Down ? 1 : 0));
			Move = (vector == m_direction) ? Vector2.zero : vector;
			m_direction = vector;
		}

		public void ClearPresses()
		{
			LaunchPressed = false;
			LeftPressed = false;
			RightPressed = false;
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
				Device = mg_pl_EDevice.KEYBOARD;
			}
			Left |= current.leftArrowKey.isPressed;
			Right |= current.rightArrowKey.isPressed;
			Up |= current.upArrowKey.isPressed;
			Down |= current.downArrowKey.isPressed;
			SlowHeld |= current.aKey.isPressed;
			LaunchPressed |= current.spaceKey.wasPressedThisFrame;
			Submit |= current.spaceKey.wasPressedThisFrame || current.enterKey.wasPressedThisFrame || current.numpadEnterKey.wasPressedThisFrame;
		}

		private void ReadGamepads()
		{
			foreach (Gamepad item in Gamepad.all)
			{
				Vector2 vector = item.leftStick.ReadValue();
				bool flag = item.dpad.left.isPressed || vector.x < 0f - STICK_PRESS;
				bool flag2 = item.dpad.right.isPressed || vector.x > STICK_PRESS;
				bool flag3 = item.dpad.up.isPressed || vector.y > STICK_PRESS;
				bool flag4 = item.dpad.down.isPressed || vector.y < 0f - STICK_PRESS;
				bool wasPressedThisFrame = item.buttonSouth.wasPressedThisFrame;
				bool wasPressedThisFrame2 = item.buttonEast.wasPressedThisFrame;
				bool wasPressedThisFrame3 = item.selectButton.wasPressedThisFrame;
				bool flag5 = item.buttonWest.isPressed || item.rightShoulder.isPressed;
				Left |= flag;
				Right |= flag2;
				Up |= flag3;
				Down |= flag4;
				SlowHeld |= flag5;
				LaunchPressed |= wasPressedThisFrame;
				Submit |= wasPressedThisFrame;
				Cancel |= wasPressedThisFrame2;
				Exit |= wasPressedThisFrame3;
				if (flag || flag2 || flag3 || flag4 || flag5 || wasPressedThisFrame || wasPressedThisFrame2 || wasPressedThisFrame3)
				{
					Device = mg_pl_EDevice.PAD;
				}
			}
		}

		private void ReadMouse()
		{
			if (Mouse.current != null && (Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.delta.ReadValue().sqrMagnitude > 4f))
			{
				Device = mg_pl_EDevice.KEYBOARD;
			}
		}
	}
}
