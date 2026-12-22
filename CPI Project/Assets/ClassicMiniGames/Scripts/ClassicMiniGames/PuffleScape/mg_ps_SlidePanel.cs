using System.Collections;
using UnityEngine;

namespace PuffleScape
{
	public abstract class mg_ps_SlidePanel : mg_ps_Panel
	{
		private const string IN = "In";

		private const string OUT = "Out";

		public Animator Animator;

		public CanvasGroup Group;

		public float OutTime = 0.9f;

		private bool m_closing;

		public override bool AcceptsInput
		{
			get
			{
				return base.AcceptsInput && !m_closing;
			}
		}

		public override void Open()
		{
			m_closing = false;
			Group.blocksRaycasts = true;
			base.Open();
			Animator.Play(IN, 0, 0f);
		}

		public override void Close()
		{
			m_closing = false;
			base.Close();
		}

		public void SlideOut()
		{
			if (IsOpen && !m_closing)
			{
				m_closing = true;
				Group.blocksRaycasts = false;
				Animator.Play(OUT, 0, 0f);
				StartCoroutine(FinishSlide());
			}
		}

		private IEnumerator FinishSlide()
		{
			yield return new WaitForSeconds(OutTime);
			Close();
		}
	}
}
