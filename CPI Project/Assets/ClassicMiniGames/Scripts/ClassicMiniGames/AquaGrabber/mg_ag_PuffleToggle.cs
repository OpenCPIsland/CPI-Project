using System;
using UnityEngine;
using UnityEngine.UI;

namespace AquaGrabber
{
	public class mg_ag_PuffleToggle : MonoBehaviour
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

		public Action<bool> OnChanged;

		private bool m_on;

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

		public void Toggle()
		{
			Set(!m_on);
			if (OnChanged != null)
			{
				OnChanged(m_on);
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
}
