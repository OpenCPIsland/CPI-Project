using System;
using System.Collections;
using MinigameFramework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PuffleScape
{
	public class mg_ps_WinMenu : mg_ps_SlidePanel
	{
		public Button RetryButton;

		public Button NextButton;

		public Button LevelSelectButton;

		public TextMeshProUGUI LevelText;

		public TextMeshProUGUI TimeText;

		public GameObject[] WinningPuffles;

		public mg_ps_PopIn[] PuffleOs;

		public mg_ps_PopIn Bunch;

		public GameObject ExtremeUnlocked;

		public float PopInterval = 0.5f;

		public bool FinalSound;

		public event Action Retried;

		public event Action NextChosen;

		public event Action LevelSelectChosen;

		private void Awake()
		{
			Listen(RetryButton, delegate
			{
				Raise(Retried);
			});
			Listen(NextButton, delegate
			{
				Raise(NextChosen);
			});
			Listen(LevelSelectButton, delegate
			{
				Raise(LevelSelectChosen);
			});
		}

		public void Show(string _level, float _time, int _puffle, int _collected, int _total, bool _bunch, bool _next, bool _unlocks)
		{
			Open();
			if (LevelText != null)
			{
				LevelText.text = _level;
			}
			if (TimeText != null)
			{
				int num = Mathf.FloorToInt(_time);
				TimeText.text = string.Format("{0:00}:{1:00}", num / 60, num % 60);
			}
			for (int j = 0; j < WinningPuffles.Length; j++)
			{
				WinningPuffles[j].SetActive(j == _puffle);
			}
			if (NextButton != null)
			{
				NextButton.gameObject.SetActive(_next);
				DefaultButton = _next ? NextButton : LevelSelectButton;
			}
			for (int i = 0; i < PuffleOs.Length; i++)
			{
				PuffleOs[i].gameObject.SetActive(i < _total);
				if (i < _total)
				{
					PuffleOs[i].Hide();
				}
			}
			if (Bunch != null)
			{
				Bunch.Hide();
			}
			if (ExtremeUnlocked != null)
			{
				ExtremeUnlocked.SetActive(false);
			}
			StartCoroutine(PopIn(_collected, _bunch, _unlocks));
		}

		private IEnumerator PopIn(int _collected, bool _bunch, bool _unlocks)
		{
			mg_ps_Audio audio = MinigameManager.GetActive<mg_PuffleScape>().Audio;
			for (int i = 0; i < Mathf.Min(_collected, PuffleOs.Length); i++)
			{
				yield return new WaitForSeconds(PopInterval);
				PuffleOs[i].Pop();
				audio.Play(mg_ps_ESound.PuffleO);
			}
			if (_bunch && Bunch != null)
			{
				yield return new WaitForSeconds(PopInterval);
				Bunch.Pop();
				audio.Play(mg_ps_ESound.Bunch);
				if (ExtremeUnlocked != null)
				{
					ExtremeUnlocked.SetActive(_unlocks);
				}
			}
			if (FinalSound)
			{
				yield return new WaitForSeconds(1f);
				audio.Play(mg_ps_ESound.FinalComplete);
			}
		}

		private static void Listen(Button _button, UnityEngine.Events.UnityAction _action)
		{
			if (_button != null)
			{
				_button.onClick.AddListener(_action);
			}
		}

		private static void Raise(Action _event)
		{
			if (_event != null)
			{
				_event();
			}
		}
	}
}
