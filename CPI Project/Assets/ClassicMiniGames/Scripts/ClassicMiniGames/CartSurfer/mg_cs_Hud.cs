using TMPro;
using UnityEngine;

namespace CartSurfer
{
	public class mg_cs_Hud : MonoBehaviour
	{
		private const int BIG_STEP = 20;

		private const int MEDIUM_STEP = 10;

		private const string SCORE_FORMAT = "000000";

		public GameObject LivesRoot;

		public GameObject[] Lives;

		public GameObject ScoreRoot;

		public TextMeshProUGUI ScoreText;

		public TextMeshProUGUI ScoreShadow;

		public mg_cs_PointsPopup Points;

		public mg_cs_RestartMessage Restart;

		private int m_shown;

		public void Begin()
		{
			m_shown = 0;
			ShowScore();
			Show(true);
			Points.Hide();
			Restart.Hide();
		}

		public void Show(bool _show)
		{
			LivesRoot.SetActive(_show);
			ScoreRoot.SetActive(_show);
			if (!_show)
			{
				Points.Hide();
				Restart.Hide();
			}
		}

		public void SetLives(int _lives)
		{
			for (int i = 0; i < Lives.Length; i++)
			{
				Lives[i].SetActive(i < _lives - 1);
			}
		}

		public void Step(int _score, mg_cs_EDevice _device)
		{
			if (_score > m_shown)
			{
				m_shown += (_score > m_shown + BIG_STEP) ? BIG_STEP : ((_score > m_shown + MEDIUM_STEP) ? MEDIUM_STEP : 1);
				ShowScore();
			}
			Points.Step();
			Restart.Step(_device);
		}

		private void ShowScore()
		{
			ScoreText.text = m_shown.ToString();
			ScoreShadow.text = m_shown.ToString(SCORE_FORMAT);
		}
	}
}
