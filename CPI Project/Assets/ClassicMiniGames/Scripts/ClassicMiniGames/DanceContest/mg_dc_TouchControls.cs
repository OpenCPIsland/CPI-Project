using UnityEngine;

namespace DanceContest
{
	public class mg_dc_TouchControls : MonoBehaviour
	{
		public mg_dc_TouchArrow[] Arrows;

		private readonly int[] m_touches = new int[mg_dc_Constants.ARROWS];

		private mg_dc_Input m_input;

		public void Init(mg_dc_Input _input)
		{
			m_input = _input;
			foreach (mg_dc_TouchArrow arrow in Arrows)
			{
				arrow.Touched += OnTouched;
			}
		}

		public void SetVisible(bool _visible)
		{
			if (base.gameObject.activeSelf != _visible)
			{
				for (int i = 0; i < m_touches.Length; i++)
				{
					m_touches[i] = 0;
					m_input.SetTouched((mg_dc_EArrow)i, false);
				}
				base.gameObject.SetActive(_visible);
			}
		}

		private void OnTouched(mg_dc_EArrow _arrow, bool _down)
		{
			int num = Mathf.Max(0, m_touches[(int)_arrow] + (_down ? 1 : (-1)));
			m_touches[(int)_arrow] = num;
			m_input.SetTouched(_arrow, num > 0);
		}
	}
}
