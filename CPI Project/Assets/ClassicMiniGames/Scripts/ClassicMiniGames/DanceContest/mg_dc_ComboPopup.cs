using UnityEngine;

namespace DanceContest
{
	public class mg_dc_ComboPopup : MonoBehaviour
	{
		private const int LOST = 0;

		private const int COMBO_25 = 1;

		private const int COMBO_50 = 3;

		private const int COMBO_100 = 4;

		public mg_dc_Popup Popup;

		public GameObject[] Backs;

		public GameObject[] Pictures;

		public GameObject SpeedLines;

		public mg_dc_Anim SpeedLinesAnim;

		public void ShowCombo(int _combo, bool _effects)
		{
			int picture = (_combo == 25) ? (COMBO_25 + Random.Range(0, 2)) : ((_combo == 50) ? COMBO_50 : COMBO_100);
			Show(picture, mg_dc_Text.Get("ui_noteCombo", _combo), _effects);
		}

		public void ShowLost(bool _effects)
		{
			Show(LOST, mg_dc_Text.Get("ui_noteComboLost"), _effects);
		}

		public void Hide()
		{
			Popup.Hide();
		}

		public void Tick(float _deltaTime)
		{
			Popup.Tick(_deltaTime);
			if (Popup.gameObject.activeSelf && SpeedLines.activeSelf)
			{
				SpeedLinesAnim.Tick(_deltaTime);
			}
		}

		private void Show(int _picture, string _text, bool _effects)
		{
			for (int i = 0; i < Pictures.Length; i++)
			{
				Pictures[i].SetActive(i == _picture);
				Backs[i].SetActive(i == _picture);
			}
			SpeedLines.SetActive(_effects);
			Popup.Show(_text.ToUpper());
		}
	}
}
