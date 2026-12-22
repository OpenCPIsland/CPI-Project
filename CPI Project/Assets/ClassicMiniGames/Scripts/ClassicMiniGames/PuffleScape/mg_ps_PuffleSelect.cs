using System;
using UnityEngine;

namespace PuffleScape
{
	public class mg_ps_PuffleSelect : mg_ps_Panel
	{
		public mg_ps_PuffleButton[] Puffles;

		private bool m_chosen;

		public event Action<string> Chosen;

		public event Action Closed;

		public override bool AcceptsInput
		{
			get
			{
				return base.AcceptsInput && !m_chosen;
			}
		}

		private void Awake()
		{
			foreach (mg_ps_PuffleButton puffle in Puffles)
			{
				mg_ps_PuffleButton button = puffle;
				puffle.Button.onClick.AddListener(delegate
				{
					Choose(button);
				});
			}
			CancelButton.onClick.AddListener(delegate
			{
				if (Closed != null)
				{
					Closed();
				}
			});
		}

		public override void Open()
		{
			m_chosen = false;
			base.Open();
		}

		private void Choose(mg_ps_PuffleButton _button)
		{
			if (!m_chosen)
			{
				m_chosen = true;
				_button.Press();
				if (Chosen != null)
				{
					Chosen(_button.PuffleName);
				}
			}
		}
	}
}
