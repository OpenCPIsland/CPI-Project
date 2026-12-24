using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ThinIce
{
	public class mg_ti_EndMenu : mg_ti_Panel
	{
		private const string CURTAIN = "Normal";

		private const string CURTAIN_MASTERED = "Mastered";

		public TextMeshProUGUI SolvedText;

		public TextMeshProUGUI FirstTryText;

		public TextMeshProUGUI BagsText;

		public TextMeshProUGUI MeltedText;

		public TextMeshProUGUI TimePointsText;

		public TextMeshProUGUI ScoreText;

		public TextMeshProUGUI CoinsText;

		public Animator Curtain;

		public GameObject SadEnding;

		public GameObject HappyEnding;

		public GameObject BestEnding;

		public event Action Finished;

		private void Awake()
		{
			DefaultButton.onClick.AddListener(delegate
			{
				if (Finished != null)
				{
					Finished();
				}
			});
		}

		public void Show(mg_ti_Maze _maze)
		{
			SolvedText.text = _maze.SolvedStages.ToString();
			FirstTryText.text = _maze.FirstTries.ToString();
			BagsText.text = _maze.TotalBags.ToString();
			MeltedText.text = _maze.TotalMelted.ToString();
			TimePointsText.text = _maze.TimePoints.ToString();
			ScoreText.text = _maze.Score.ToString();
			CoinsText.text = _maze.Coins.ToString();
			bool flag = _maze.SolvedStages >= _maze.Config.BestEndingLevels;
			bool flag2 = !flag && _maze.SolvedStages >= _maze.Config.HappyEndingLevels;
			BestEnding.SetActive(flag && !_maze.IsCustom);
			HappyEnding.SetActive(flag2 && !_maze.IsCustom);
			SadEnding.SetActive(!flag && !flag2 && !_maze.IsCustom);
			Open();
			Curtain.Play(_maze.Mastered ? CURTAIN_MASTERED : CURTAIN, 0, 0f);
		}
	}
}
