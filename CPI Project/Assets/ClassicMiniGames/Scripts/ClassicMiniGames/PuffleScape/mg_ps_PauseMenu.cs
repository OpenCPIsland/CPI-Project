using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PuffleScape
{
	public class mg_ps_PauseMenu : mg_ps_SlidePanel
	{
		public Button RetryButton;

		public Button LevelSelectButton;

		public TextMeshProUGUI LevelText;

		public GameObject[] SleepingPuffles;

		public event Action Resumed;

		public event Action Retried;

		public event Action LevelSelectChosen;

		private void Awake()
		{
			CancelButton.onClick.AddListener(delegate
			{
				if (Resumed != null)
				{
					Resumed();
				}
			});
			RetryButton.onClick.AddListener(delegate
			{
				if (Retried != null)
				{
					Retried();
				}
			});
			LevelSelectButton.onClick.AddListener(delegate
			{
				if (LevelSelectChosen != null)
				{
					LevelSelectChosen();
				}
			});
		}

		public void Show(string _level, int _puffle)
		{
			LevelText.text = _level;
			for (int i = 0; i < SleepingPuffles.Length; i++)
			{
				SleepingPuffles[i].SetActive(i == _puffle);
			}
			Open();
		}
	}
}
