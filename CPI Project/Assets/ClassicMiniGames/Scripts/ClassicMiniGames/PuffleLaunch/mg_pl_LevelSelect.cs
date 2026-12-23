using System;
using UnityEngine;

namespace PuffleLaunch
{
	public class mg_pl_LevelSelect : mg_pl_Page
	{
		private const int LEVELS = mg_pl_Constants.LEVELS_PER_AREA;

		public mg_pl_Button[] LevelButtons;

		public mg_pl_Button[] AreaButtons;

		public mg_pl_Button RewardButton;

		public mg_pl_Button RewardPanel;

		public mg_pl_Button TurboButton;

		public mg_pl_Button SkipButton;

		public mg_pl_ResultPopup Popup;

		private readonly mg_pl_Focus m_focus = new mg_pl_Focus();

		private int m_area;

		private int m_level;

		private bool m_rewardOpen;

		public int Area
		{
			get
			{
				return m_area;
			}
		}

		public override void Init(mg_pl_GameScreen _screen, mg_pl_Audio _audio, mg_pl_Input _input)
		{
			base.Init(_screen, _audio, _input);
			foreach (mg_pl_Button levelButton in LevelButtons)
			{
				levelButton.Clicked += OnLevelClicked;
				levelButton.Hovered += OnLevelHovered;
			}
			foreach (mg_pl_Button areaButton in AreaButtons)
			{
				areaButton.Clicked += OnAreaClicked;
			}
			RewardButton.Clicked += OnRewardClicked;
			RewardButton.Hovered += OnRewardHovered;
			RewardPanel.Hovered += OnRewardPanelHovered;
			TurboButton.Clicked += OnTurboClicked;
			SkipButton.Clicked += OnSkipClicked;
			m_focus.Add(LevelButtons);
			m_focus.Add(AreaButtons);
			m_focus.Add(new mg_pl_Button[1] { RewardButton });
			Popup.Init(this, _screen.Config);
		}

		public void Open(int _level, mg_pl_Result _result)
		{
			Open();
			Art.Find("logoHolder.logo").GotoAndStop(mg_pl_Text.LanguageLabel);
			m_level = _level;
			m_focus.Set(null);
			ShowArea(_level / LEVELS);
			if (_result != null)
			{
				Popup.Begin(Art, GetLevel(_level), _result, base.Progress);
				SkipButton.gameObject.SetActive(true);
				ShowButtons();
			}
			else
			{
				FinishSetup();
			}
		}

		private mg_pl_Clip GetLevel(int _level)
		{
			return Art.Child("level" + (_level + 1));
		}

		public void ShowArea(int _area)
		{
			m_area = _area;
			m_rewardOpen = false;
			Art.GotoAndStop(_area + 1);
			Art.Child("popup").GotoAndStop("hide");
			Art.Child("fadebox").GotoAndStop("hide");
			for (int i = 0; i < LEVELS; i++)
			{
				ShowLevel(_area * LEVELS + i);
			}
			ShowReward();
			ShowButtons();
		}

		private void ShowLevel(int _level)
		{
			mg_pl_Clip level = GetLevel(_level);
			level.Child("box").GotoAndStop("area" + (m_area + 1));
			level.Child("highlite").GotoAndStop((_level == m_level) ? "show" : "hide");
			if (_level >= base.Progress.UnlockedLevels)
			{
				return;
			}
			mg_pl_LevelRecord level2 = base.Progress.GetLevel(_level);
			level.Find("box.lock").GotoAndStop("circle");
			level.Child("puffleo").GotoAndStop(level2.Ranking.ToString().ToLowerInvariant());
			mg_pl_Clip mg_pl_Clip = level.Child("stats");
			mg_pl_Clip.GotoAndStop("show");
			mg_pl_Clip.Child("levelNum").SetText((_level + 1).ToString());
			mg_pl_Clip.Child("ratingScore").SetText((level2.PuffleOs == 0) ? string.Empty : (level2.PuffleOs + " / " + level2.Total));
			bool isMastered = base.Progress.IsMastered;
			mg_pl_Clip.Child("bestTime").SetText(isMastered ? mg_pl_Text.Time(level2.Seconds, " : ") : string.Empty);
			mg_pl_Clip.Child("icons").GotoAndStop((level2.PuffleOs == 0) ? "new" : "scores");
			mg_pl_Clip mg_pl_Clip2 = mg_pl_Clip.Find("icons.clock");
			if (mg_pl_Clip2 != null)
			{
				mg_pl_Clip2.GotoAndStop(isMastered ? "show" : "hide");
			}
		}

		private void ShowReward()
		{
			int reward = base.Progress.Reward;
			mg_pl_Clip mg_pl_Clip = Art.Child("rewardProgressBar");
			string label = (reward < mg_pl_Progress.TIME_REWARD) ? "puffleO" : ((reward < mg_pl_Progress.TURBO_REWARD) ? "time" : "turbo");
			mg_pl_Clip.Child("fillbars").GotoAndStop(label);
			mg_pl_Clip.Child("smallicon").GotoAndStop((reward == mg_pl_Progress.SLOW_REWARD) ? "hide" : label);
			mg_pl_Clip.Find("fillbars.fillbar").GotoAndStop(Mathf.FloorToInt(Mathf.Clamp01(base.Progress.GetRewardProgress()) * 100f + 0.001f) + 1);
			mg_pl_Clip mg_pl_Clip2 = mg_pl_Clip.Child("icons");
			mg_pl_Clip2.GotoAndStop(m_rewardOpen ? "big" : "small");
			mg_pl_Clip2.Child("art").GotoAndStop(reward);
			RewardPanel.gameObject.SetActive(m_rewardOpen);
			TurboButton.gameObject.SetActive(m_rewardOpen && reward >= mg_pl_Progress.TURBO_REWARD);
			if (!m_rewardOpen)
			{
				return;
			}
			mg_pl_Clip mg_pl_Clip3 = mg_pl_Clip2.Child("blueprint");
			mg_pl_Clip3.GotoAndStop(reward);
			mg_pl_Clip mg_pl_Clip4 = mg_pl_Clip3.Child("gameBestTime");
			if (mg_pl_Clip4 != null)
			{
				mg_pl_Clip4.SetText(mg_pl_Text.Time(base.Progress.Seconds, ":"));
			}
			mg_pl_Clip mg_pl_Clip5 = mg_pl_Clip3.Child("art");
			if (mg_pl_Clip5 != null)
			{
				mg_pl_Clip5.GotoAndStop(base.Progress.TurboMode ? "on" : "off");
			}
		}

		private void ShowButtons()
		{
			bool flag = !Popup.IsRunning && !m_rewardOpen;
			for (int i = 0; i < LEVELS; i++)
			{
				LevelButtons[i].gameObject.SetActive(flag && m_area * LEVELS + i < base.Progress.UnlockedLevels);
			}
			for (int j = 0; j < AreaButtons.Length; j++)
			{
				AreaButtons[j].gameObject.SetActive(flag && j != m_area);
			}
			RewardButton.gameObject.SetActive(flag);
		}

		public void FinishSetup()
		{
			Popup.End();
			SkipButton.gameObject.SetActive(false);
			base.Progress.TryEarnReward();
			ShowReward();
			ShowButtons();
		}

		public void RefreshProgress()
		{
			if (base.IsOpen && !Popup.IsRunning)
			{
				ShowArea(m_area);
			}
		}

		public override void Tick()
		{
			base.Tick();
			if (Popup.IsRunning && base.IsOpen)
			{
				Popup.Tick();
			}
		}

		public override void ReadInput()
		{
			if (Popup.IsRunning)
			{
				if (base.Input.Submit)
				{
					FinishSetup();
				}
			}
			else if (m_rewardOpen)
			{
				if (base.Input.Cancel || base.Input.Move != Vector2.zero)
				{
					SetRewardOpen(false);
					m_focus.Set(RewardButton);
				}
				else if (base.Input.Submit)
				{
					if (TurboButton.isActiveAndEnabled)
					{
						TurboButton.Click();
					}
					else
					{
						SetRewardOpen(false);
						m_focus.Set(RewardButton);
					}
				}
			}
			else
			{
				if (base.Input.Move != Vector2.zero)
				{
					m_focus.Move(base.Input.Move, LevelButtons[(m_level / LEVELS == m_area) ? (m_level % LEVELS) : 0]);
				}
				if (base.Input.Submit)
				{
					(m_focus.Current ?? GetNextButton()).Click();
				}
			}
		}

		private mg_pl_Button GetNextButton()
		{
			int num = base.Progress.UnlockedLevels - 1 - m_area * LEVELS;
			return (num >= 0) ? LevelButtons[Math.Min(num, LEVELS - 1)] : AreaButtons[0];
		}

		private void SetRewardOpen(bool _open)
		{
			m_rewardOpen = _open;
			ShowReward();
			ShowButtons();
		}

		private void OnLevelHovered(mg_pl_Button _button, bool _hovered)
		{
			if (base.IsOpen)
			{
				mg_pl_Clip level = GetLevel(m_area * LEVELS + Array.IndexOf(LevelButtons, _button));
				if (level != null)
				{
					level.Child("box").GotoAndStop("area" + (m_area + 1) + (_hovered ? "hover" : string.Empty));
					level.Find("box.lock").GotoAndStop("circle");
				}
			}
		}

		private void OnLevelClicked(mg_pl_Button _button)
		{
			base.Screen.StartLevel(m_area * LEVELS + Array.IndexOf(LevelButtons, _button));
		}

		private void OnAreaClicked(mg_pl_Button _button)
		{
			m_focus.Set(null);
			ShowArea(Array.IndexOf(AreaButtons, _button));
		}

		private void OnRewardClicked(mg_pl_Button _button)
		{
			SetRewardOpen(true);
		}

		private void OnRewardHovered(mg_pl_Button _button, bool _hovered)
		{
			if (_hovered && m_focus.Current != RewardButton)
			{
				SetRewardOpen(true);
			}
		}

		private void OnRewardPanelHovered(mg_pl_Button _button, bool _hovered)
		{
			if (!_hovered && m_rewardOpen)
			{
				SetRewardOpen(false);
			}
		}

		private void OnTurboClicked(mg_pl_Button _button)
		{
			base.Progress.TurboMode = !base.Progress.TurboMode;
			ShowReward();
		}

		private void OnSkipClicked(mg_pl_Button _button)
		{
			FinishSetup();
		}
	}
}
