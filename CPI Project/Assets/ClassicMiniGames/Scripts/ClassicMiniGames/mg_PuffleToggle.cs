using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class mg_PuffleToggle : MonoBehaviour
{
	public Button Button;

	public Image Circle;

	public Image Tag;

	public Sprite CircleOn;

	public Sprite CircleOff;

	public Sprite TagOn;

	public Sprite TagOff;

	public GameObject LabelOn;

	public GameObject LabelOff;

	private bool m_on;

	public event Action<bool> Changed;

	public bool IsOn
	{
		get
		{
			return m_on;
		}
	}

	private void Awake()
	{
		if (Button != null)
		{
			Button.onClick.AddListener(Toggle);
		}
		Set(m_on);
	}

	private void OnDestroy()
	{
		if (Button != null)
		{
			Button.onClick.RemoveListener(Toggle);
		}
	}

	private void Update()
	{
		bool flag = Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame;
		foreach (Gamepad item in Gamepad.all)
		{
			flag |= item.buttonNorth.wasPressedThisFrame;
		}
		if (flag)
		{
			Toggle();
		}
	}

	public void Toggle()
	{
		Set(!m_on);
		if (this.Changed != null)
		{
			this.Changed(m_on);
		}
	}

	public void Set(bool _on)
	{
		m_on = _on;
		if (Circle != null)
		{
			Circle.sprite = _on ? CircleOn : CircleOff;
		}
		if (Tag != null)
		{
			Tag.sprite = _on ? TagOn : TagOff;
		}
		if (LabelOn != null)
		{
			LabelOn.SetActive(_on);
		}
		if (LabelOff != null)
		{
			LabelOff.SetActive(!_on);
		}
	}

	public void SetVisible(bool _visible)
	{
		if (base.gameObject.activeSelf != _visible)
		{
			base.gameObject.SetActive(_visible);
		}
	}
}
