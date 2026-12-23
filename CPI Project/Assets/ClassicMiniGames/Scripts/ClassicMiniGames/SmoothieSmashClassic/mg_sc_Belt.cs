using UnityEngine;

namespace SmoothieSmashClassic
{
	public class mg_sc_Belt : MonoBehaviour
	{
		public mg_sc_Clip Art;

		private bool m_bumping;

		public void Begin()
		{
			m_bumping = false;
			Art.Begin();
			Art.Goto("still");
		}

		public void Bump()
		{
			m_bumping = true;
			Art.Goto("bump");
		}

		public void Tick()
		{
			Art.Tick();
			if (m_bumping && Art.IsFinished)
			{
				m_bumping = false;
				Art.Goto("still");
			}
		}
	}
}
