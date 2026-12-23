using UnityEngine;

namespace CartSurfer
{
	public class mg_cs_RestartMessage : MonoBehaviour
	{
		public mg_cs_Label Label;

		public mg_cs_Anim In;

		public mg_cs_Anim Out;

		public string Token;

		private mg_cs_Anim m_anim;

		private mg_cs_EDevice m_device;

		public void Show(mg_cs_EDevice _device)
		{
			m_anim = In;
			base.gameObject.SetActive(true);
			SetDevice(_device);
			In.Play();
		}

		public void SetDevice(mg_cs_EDevice _device)
		{
			m_device = _device;
			Label.SetText(mg_cs_Text.Get(Token, m_device));
		}

		public void Leave()
		{
			m_anim = Out;
			Out.Play();
		}

		public void Hide()
		{
			m_anim = null;
			base.gameObject.SetActive(false);
		}

		public void Step(mg_cs_EDevice _device)
		{
			if (m_anim == null)
			{
				return;
			}
			if (_device != m_device)
			{
				SetDevice(_device);
			}
			if (m_anim == Out && Out.IsLast)
			{
				Hide();
				return;
			}
			m_anim.Step();
		}
	}
}
