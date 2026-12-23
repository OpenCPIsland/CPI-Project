using System;
using System.Collections.Generic;
using UnityEngine;

namespace SmoothieSmashClassic
{
	public class mg_sc_Page : MonoBehaviour
	{
		public mg_sc_Button ExitButton;

		public mg_sc_Button FirstButton;

		public mg_sc_Skin Skin;

		public mg_sc_Logo Logo;

		private readonly mg_sc_Focus m_focus = new mg_sc_Focus();

		private mg_sc_Label[] m_labels;

		public event Action<mg_sc_Page> Closed;

		public bool IsOpen
		{
			get
			{
				return base.gameObject.activeSelf;
			}
		}

		public virtual void Init(Color _penguinColor)
		{
			m_labels = GetComponentsInChildren<mg_sc_Label>(true);
			m_focus.Add(GetComponentsInChildren<mg_sc_Button>(true));
			if (Skin != null)
			{
				Skin.SetColor(_penguinColor);
			}
			if (ExitButton != null)
			{
				ExitButton.Clicked += delegate
				{
					Exit();
				};
			}
			base.gameObject.SetActive(false);
		}

		public void Exit()
		{
			if (Closed != null)
			{
				Closed(this);
			}
		}

		public void Open(mg_sc_EDevice _device)
		{
			base.gameObject.SetActive(true);
			m_focus.Set(null);
			Refresh(_device);
		}

		public void Close()
		{
			base.gameObject.SetActive(false);
		}

		public void Refresh(mg_sc_EDevice _device)
		{
			if (!IsOpen)
			{
				return;
			}
			if (Logo != null)
			{
				Logo.Refresh();
			}
			Dictionary<string, float> dictionary = new Dictionary<string, float>();
			foreach (mg_sc_Label label in m_labels)
			{
				label.Refresh(_device);
				if (!string.IsNullOrEmpty(label.Group))
				{
					dictionary[label.Group] = dictionary.ContainsKey(label.Group) ? Mathf.Min(dictionary[label.Group], label.FontSize) : label.FontSize;
				}
			}
			foreach (mg_sc_Label label2 in m_labels)
			{
				if (!string.IsNullOrEmpty(label2.Group))
				{
					label2.FontSize = dictionary[label2.Group];
				}
			}
		}

		public virtual void ReadInput(mg_sc_Input _input)
		{
			if (_input.Cancel)
			{
				Exit();
				return;
			}
			if (_input.Move != Vector2.zero)
			{
				m_focus.Move(_input.Move, FirstButton);
			}
			if (_input.Submit)
			{
				mg_sc_Button mg_sc_Button = m_focus.Current ?? FirstButton;
				if (mg_sc_Button != null)
				{
					mg_sc_Button.Click();
				}
			}
		}
	}
}
