using UnityEngine;

namespace CardJitsu
{
	public class mg_cj_HelpPanel : MonoBehaviour
	{
		private const string OPEN = "Open";

		private const string CLOSE = "Close";

		public mg_cj_Button Button;

		public mg_cj_Anim Anim;

		private bool m_open;

		private void Awake()
		{
			Button.Clicked += OnClicked;
			Button.Hovered += OnHovered;
		}

		public mg_cj_EDevice Device
		{
			get;
			set;
		}

		public void Toggle()
		{
			SetOpen(!m_open);
		}

		public void Close()
		{
			SetOpen(false);
		}

		public void Tick(float _deltaTime)
		{
			Anim.Tick(_deltaTime);
		}

		private void OnClicked(mg_cj_Button _button)
		{
			if (Device == mg_cj_EDevice.TOUCH)
			{
				Toggle();
			}
		}

		private void OnHovered(mg_cj_Button _button, bool _hovered)
		{
			if (Device == mg_cj_EDevice.MOUSE)
			{
				SetOpen(_hovered);
			}
		}

		private void SetOpen(bool _open)
		{
			if (m_open != _open)
			{
				m_open = _open;
				Anim.Restart(_open ? OPEN : CLOSE);
			}
		}
	}
}
