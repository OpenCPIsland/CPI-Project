using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace PuffleScape
{
	internal class mg_ps_Input
	{
		private const float REPEAT_DELAY = 0.4f;

		private const float REPEAT_RATE = 0.15f;

		private const float MOUSE_MOVE = 4f;

		private const float TRIGGER = 0.4f;

		private readonly List<RaycastResult> m_raycasts = new List<RaycastResult>();

		private readonly Transform m_root;

		private int m_touchId = -1;

		private Vector2 m_lastNavigation;

		private float m_repeat;

		private bool m_padHeld;

		public mg_ps_EDevice Device
		{
			get;
			private set;
		}

		public int Direction
		{
			get;
			private set;
		}

		public Vector2 Pointer
		{
			get;
			private set;
		}

		public bool HasPointer
		{
			get;
			private set;
		}

		public bool PointerPressed
		{
			get;
			private set;
		}

		public bool PointerHeld
		{
			get;
			private set;
		}

		public Vector2 PadCursor
		{
			get;
			private set;
		}

		public bool PadGrabPressed
		{
			get;
			private set;
		}

		public bool PadGrabHeld
		{
			get
			{
				return m_padHeld;
			}
		}

		public Vector2 Navigation
		{
			get;
			private set;
		}

		public int TabStep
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

		public bool Pause
		{
			get;
			private set;
		}

		public bool Hint
		{
			get;
			private set;
		}

		public bool Retry
		{
			get;
			private set;
		}

		public mg_ps_Input(Transform _root)
		{
			m_root = _root;
			Device = Application.isMobilePlatform ? mg_ps_EDevice.Touch : mg_ps_EDevice.Mouse;
		}

		public void Update()
		{
			Direction = 0;
			PointerPressed = false;
			PadGrabPressed = false;
			Submit = false;
			Cancel = false;
			Pause = false;
			Hint = false;
			Retry = false;
			TabStep = 0;
			Navigation = Vector2.zero;
			ReadKeyboard();
			ReadPads();
			if (!ReadTouch())
			{
				ReadMouse();
			}
		}

		public bool IsOverUI(Vector2 _position)
		{
			EventSystem current = EventSystem.current;
			if (current == null)
			{
				return false;
			}
			PointerEventData pointerEventData = new PointerEventData(current);
			pointerEventData.position = _position;
			m_raycasts.Clear();
			current.RaycastAll(pointerEventData, m_raycasts);
			bool result = false;
			foreach (RaycastResult raycast in m_raycasts)
			{
				result |= raycast.gameObject != null && raycast.gameObject.transform.IsChildOf(m_root);
			}
			m_raycasts.Clear();
			return result;
		}

		private void ReadKeyboard()
		{
			Keyboard current = Keyboard.current;
			if (current == null)
			{
				return;
			}
			if (current.leftArrowKey.isPressed || current.aKey.isPressed)
			{
				Direction--;
			}
			if (current.rightArrowKey.isPressed || current.dKey.isPressed)
			{
				Direction++;
			}
			Pause |= current.pKey.wasPressedThisFrame;
			Hint |= current.hKey.wasPressedThisFrame;
			Retry |= current.rKey.wasPressedThisFrame;
			if (Direction != 0)
			{
				Device = mg_ps_EDevice.Mouse;
			}
		}

		private void ReadPads()
		{
			bool flag = false;
			bool flag2 = false;
			Vector2 vector = Vector2.zero;
			Vector2 vector2 = Vector2.zero;
			foreach (Gamepad item in Gamepad.all)
			{
				Vector2 vector3 = item.dpad.ReadValue();
				Vector2 vector4 = item.leftStick.ReadValue();
				Vector2 vector5 = item.rightStick.ReadValue();
				if (vector3 != Vector2.zero)
				{
					vector = vector3;
				}
				else if (vector == Vector2.zero && vector4.magnitude > mg_ps_Constants.STICK_DEAD_ZONE)
				{
					vector = vector4;
				}
				if (vector5.magnitude > mg_ps_Constants.STICK_DEAD_ZONE * 0.5f)
				{
					vector2 = vector5;
				}
				flag2 |= item.buttonSouth.isPressed || item.rightTrigger.ReadValue() > TRIGGER || item.leftTrigger.ReadValue() > TRIGGER;
				Submit |= item.buttonSouth.wasPressedThisFrame;
				Cancel |= item.buttonEast.wasPressedThisFrame;
				Pause |= item.startButton.wasPressedThisFrame;
				Hint |= item.buttonNorth.wasPressedThisFrame || item.buttonWest.wasPressedThisFrame;
				Retry |= item.selectButton.wasPressedThisFrame;
				TabStep += (item.rightShoulder.wasPressedThisFrame ? 1 : 0) - (item.leftShoulder.wasPressedThisFrame ? 1 : 0);
				flag |= item.startButton.isPressed || item.selectButton.isPressed || item.buttonEast.isPressed || item.buttonNorth.isPressed || item.buttonWest.isPressed || item.leftShoulder.isPressed || item.rightShoulder.isPressed;
			}
			PadGrabPressed = flag2 && !m_padHeld;
			m_padHeld = flag2;
			if (flag || flag2 || vector != Vector2.zero || vector2 != Vector2.zero)
			{
				Device = mg_ps_EDevice.Pad;
			}
			if (Mathf.Abs(vector.x) > mg_ps_Constants.STICK_DEAD_ZONE)
			{
				Direction = (vector.x > 0f) ? 1 : (-1);
			}
			PadCursor = vector2;
			ReadNavigation(vector);
		}

		private void ReadNavigation(Vector2 _stick)
		{
			Vector2 vector = Vector2.zero;
			if (_stick != Vector2.zero)
			{
				vector = ((Mathf.Abs(_stick.x) > Mathf.Abs(_stick.y)) ? new Vector2(Mathf.Sign(_stick.x), 0f) : new Vector2(0f, Mathf.Sign(_stick.y)));
			}
			m_repeat -= Time.unscaledDeltaTime;
			if (vector != m_lastNavigation)
			{
				Navigation = vector;
				m_repeat = REPEAT_DELAY;
			}
			else if (vector != Vector2.zero && m_repeat <= 0f)
			{
				Navigation = vector;
				m_repeat = REPEAT_RATE;
			}
			m_lastNavigation = vector;
		}

		private bool ReadTouch()
		{
			Touchscreen current = Touchscreen.current;
			if (current == null)
			{
				return false;
			}
			bool flag = false;
			TouchControl touchControl = null;
			foreach (TouchControl touch in current.touches)
			{
				bool isPressed = touch.press.isPressed;
				flag |= isPressed;
				if (m_touchId == -1 && touch.press.wasPressedThisFrame && !IsOverUI(touch.position.ReadValue()))
				{
					m_touchId = touch.touchId.ReadValue();
					PointerPressed = true;
				}
				if (m_touchId != -1 && touch.touchId.ReadValue() == m_touchId && isPressed)
				{
					touchControl = touch;
				}
			}
			if (flag)
			{
				Device = mg_ps_EDevice.Touch;
			}
			if (touchControl != null)
			{
				Pointer = touchControl.position.ReadValue();
				HasPointer = true;
				PointerHeld = true;
				return true;
			}
			m_touchId = -1;
			PointerPressed = false;
			if (Device == mg_ps_EDevice.Touch)
			{
				HasPointer = false;
				PointerHeld = false;
			}
			return flag;
		}

		private void ReadMouse()
		{
			Mouse current = Mouse.current;
			if (current == null)
			{
				return;
			}
			bool isPressed = current.leftButton.isPressed;
			if (current.leftButton.wasPressedThisFrame || (current.delta.ReadValue().sqrMagnitude > MOUSE_MOVE && !Application.isMobilePlatform))
			{
				Device = mg_ps_EDevice.Mouse;
			}
			if (Device != mg_ps_EDevice.Mouse)
			{
				HasPointer = false;
				PointerHeld = false;
				return;
			}
			Pointer = current.position.ReadValue();
			HasPointer = true;
			PointerHeld = isPressed;
			PointerPressed = current.leftButton.wasPressedThisFrame && !IsOverUI(Pointer);
		}
	}
}
