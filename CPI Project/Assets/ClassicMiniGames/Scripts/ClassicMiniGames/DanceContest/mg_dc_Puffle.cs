using UnityEngine;

namespace DanceContest
{
	public class mg_dc_Puffle : MonoBehaviour
	{
		private const int SPECIAL = 4;

		public mg_dc_Anim[] Dances;

		public mg_dc_Popup Bonus;

		private int m_dance;

		public void Dance(mg_dc_ERating _rating)
		{
			switch (_rating)
			{
			case mg_dc_ERating.BAD:
				Show(Random.Range(0, 2));
				break;
			case mg_dc_ERating.OK:
				Show(Random.Range(0, 3));
				break;
			default:
				Show(Random.Range(1, 5));
				break;
			}
		}

		public void DanceSpecial()
		{
			Show(SPECIAL);
		}

		public void Show(int _dance)
		{
			m_dance = _dance;
			base.gameObject.SetActive(true);
			for (int i = 0; i < Dances.Length; i++)
			{
				Dances[i].gameObject.SetActive(i == _dance);
			}
		}

		public void ShowFrame(int _frame, bool _secondLoop)
		{
			mg_dc_Anim mg_dc_Anim2 = Dances[m_dance];
			if (_secondLoop && mg_dc_Anim2.States[0].Frames > mg_dc_Constants.DANCE_FRAMES)
			{
				_frame += mg_dc_Constants.DANCE_FRAMES;
			}
			mg_dc_Anim2.ShowFrame(_frame);
		}
	}
}
