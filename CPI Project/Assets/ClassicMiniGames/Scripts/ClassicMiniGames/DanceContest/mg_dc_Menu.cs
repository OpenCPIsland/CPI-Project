using System;
using TMPro;
using UnityEngine;

namespace DanceContest
{
	public class mg_dc_Menu : MonoBehaviour
	{
		[Serializable]
		public class Option
		{
			public mg_dc_Button Button;

			public TextMeshProUGUI Label;
		}

		private const int MAX_LINES = 6;

		private const float TEXT_LINE = 30f;

		private const float TEXT_TRIM = 15f;

		private const int EXPERT_FOCUS = 100;

		private static readonly string[] OPTIONS = new string[3]
		{
			"menu_welcome_item_singleplayer",
			"menu_welcome_item_howtoplay",
			"menu_welcome_item_quit"
		};

		private static readonly string[] DIFFICULTIES = new string[4]
		{
			"menu_difficulty_item_easy",
			"menu_difficulty_item_medium",
			"menu_difficulty_item_hard",
			"menu_song_item_back"
		};

		private static readonly string[] EXPERT_OPTIONS = new string[2]
		{
			"menu_difficulty_confirm_secret",
			"menu_difficulty_change"
		};

		private static readonly string[] POSTGAME_OPTIONS = new string[4]
		{
			"menu_postgame_viewstats",
			"menu_postgame_playagain",
			"menu_postgame_newsong",
			"menu_postgame_mainmenu"
		};

		public mg_dc_Host Host;

		public GameObject Speech;

		public RectTransform Bubble;

		public TextMeshProUGUI Message;

		public float LineHeight;

		public float BubbleBase;

		public float SpeechX;

		public float LessonSpeechX;

		public GameObject Options;

		public GameObject[] Panels;

		public Option[] OptionButtons;

		public mg_dc_Button Continue;

		public mg_dc_Button Expert;

		public mg_dc_SongChooser Chooser;

		public mg_dc_Stats Stats;

		public mg_dc_Lesson Lesson;

		public string[] Tips;

		private mg_dc_Config m_config;

		private mg_dc_Audio m_audio;

		private mg_dc_Input m_input;

		private mg_dc_Score m_score;

		private mg_dc_EDevice m_device;

		private Color m_color;

		private string m_speechToken;

		private int m_optionCount;

		private int m_focus = -1;

		public event Action<mg_dc_Song, mg_dc_EDifficulty> SongStarted;

		public event Action ResultClosed;

		public event Action Quit;

		public mg_dc_EMenu Current
		{
			get;
			private set;
		}

		public mg_dc_EDifficulty Difficulty
		{
			get;
			private set;
		}

		public bool LessonOpen
		{
			get
			{
				return Current >= mg_dc_EMenu.LESSON_ENTER && Current <= mg_dc_EMenu.LESSON_EXIT;
			}
		}

		public void Init(mg_dc_Config _config, mg_dc_Audio _audio, mg_dc_Input _input, Color _color)
		{
			m_config = _config;
			m_audio = _audio;
			m_input = _input;
			m_color = _color;
			Chooser.Init(_config);
			Chooser.Chosen += OnSongChosen;
			Chooser.Changed += OnSongChanged;
			Lesson.Talked += OnLessonTalked;
			Lesson.Finished += OnLessonFinished;
			Continue.Clicked += OnContinueClicked;
			Stats.Button.Clicked += OnContinueClicked;
			Expert.Clicked += OnExpertClicked;
			foreach (Option option in OptionButtons)
			{
				option.Button.Clicked += OnOptionClicked;
				option.Button.Hovered += OnOptionHovered;
			}
		}

		public void ShowResult(mg_dc_Score _score)
		{
			m_score = _score;
			Show(mg_dc_EMenu.RESULT_ENTER);
		}

		public void Show(mg_dc_EMenu _menu)
		{
			Current = _menu;
			HideAll();
			switch (_menu)
			{
			case mg_dc_EMenu.WELCOME_ENTER:
				Host.SetPose(mg_dc_EHostPose.ENTER, OnEntered);
				break;
			case mg_dc_EMenu.WELCOME:
				Talk("menu_welcome_intro");
				break;
			case mg_dc_EMenu.OPTIONS:
				Ask("menu_welcome_choice", OPTIONS);
				break;
			case mg_dc_EMenu.TIP:
				Host.SetPose(mg_dc_EHostPose.TALK);
				Say(mg_dc_Text.Get("menu_singleplayer_intro") + "\n" + mg_dc_Text.Get(Tips[UnityEngine.Random.Range(0, Tips.Length)]));
				break;
			case mg_dc_EMenu.SONG:
				Ask("menu_song_choice", null);
				Chooser.Open();
				break;
			case mg_dc_EMenu.DIFFICULTY:
				Ask("menu_difficulty_choice", DIFFICULTIES);
				Expert.gameObject.SetActive(true);
				break;
			case mg_dc_EMenu.EXPERT:
				Ask("menu_difficulty_choice_secret", EXPERT_OPTIONS);
				break;
			case mg_dc_EMenu.PREGAME:
				m_audio.Preload(m_config.Songs[Chooser.Song]);
				Talk("menu_singleplayer_pregame");
				break;
			case mg_dc_EMenu.SONG_START:
				Host.SetPose(mg_dc_EHostPose.EXIT, OnSongReady);
				break;
			case mg_dc_EMenu.RESULT_ENTER:
				Host.SetPose(mg_dc_EHostPose.ENTER, OnEntered);
				break;
			case mg_dc_EMenu.RESULT:
				Host.SetPose(mg_dc_EHostPose.TALK);
				Say(GetOpinion());
				break;
			case mg_dc_EMenu.POSTGAME:
				Ask("menu_singleplayer_postgame", POSTGAME_OPTIONS);
				break;
			case mg_dc_EMenu.STATS:
				Host.SetPose(mg_dc_EHostPose.TALK);
				Say(mg_dc_Text.Get("menu_singleplayer_rating") + "\n" + mg_dc_Text.Get("menu_multiplayer_postgame_score", m_score.Points) + "\n" + mg_dc_Text.Get("menu_singleplayer_rating_note_percent", m_score.Percent + "%") + "\n" + mg_dc_Text.Get("menu_singleplayer_rating_biggest_combo", m_score.BestCombo));
				Stats.Open(m_score, m_color);
				break;
			case mg_dc_EMenu.LESSON_ENTER:
				Host.SetPose(mg_dc_EHostPose.HELP_ENTER, OnEntered);
				break;
			case mg_dc_EMenu.LESSON_INTRO:
				Host.SetPose(mg_dc_EHostPose.HELP_TALK);
				Say(mg_dc_Text.Get("menu_howtoplay_intro"));
				break;
			case mg_dc_EMenu.LESSON:
				Host.SetPose(mg_dc_EHostPose.HELP_WAIT);
				Lesson.Open(m_input);
				break;
			case mg_dc_EMenu.LESSON_OUTRO:
				Host.SetPose(mg_dc_EHostPose.HELP_TALK);
				Say(mg_dc_Text.Get("menu_howtoplay_outro"));
				break;
			case mg_dc_EMenu.LESSON_EXIT:
				Host.SetPose(mg_dc_EHostPose.HELP_EXIT, OnEntered);
				break;
			default:
				Host.Hide();
				break;
			}
		}

		public void Tick(float _deltaTime)
		{
			if (Current == mg_dc_EMenu.NONE)
			{
				return;
			}
			Host.Tick(_deltaTime);
			if (Current == mg_dc_EMenu.LESSON)
			{
				Lesson.Tick(_deltaTime);
				if (m_speechToken != null && m_device != m_input.Device)
				{
					OnLessonTalked(m_speechToken);
				}
				return;
			}
			if (Current == mg_dc_EMenu.SONG)
			{
				Chooser.Tick(_deltaTime);
				if (m_input.Move.x != 0)
				{
					Chooser.Move(-m_input.Move.x);
				}
				else if (m_input.Submit)
				{
					OnSongChosen();
				}
				else if (m_input.Cancel)
				{
					m_audio.Play(mg_dc_ESound.CLICK);
					Show(mg_dc_EMenu.OPTIONS);
				}
				return;
			}
			if (m_optionCount > 0)
			{
				UpdateFocus();
			}
			else if (m_input.Submit)
			{
				Advance();
			}
		}

		private void HideAll()
		{
			m_optionCount = 0;
			m_focus = -1;
			m_speechToken = null;
			Say(null);
			Options.SetActive(false);
			Expert.gameObject.SetActive(false);
			Chooser.Close();
			Stats.Close();
			Lesson.Close();
		}

		private void Talk(string _token)
		{
			Host.SetPose(mg_dc_EHostPose.TALK);
			Say(mg_dc_Text.Get(_token));
		}

		private void Ask(string _token, string[] _options)
		{
			Host.SetPose(mg_dc_EHostPose.WAIT);
			Say(mg_dc_Text.Get(_token));
			if (_options == null)
			{
				return;
			}
			m_optionCount = _options.Length;
			Options.SetActive(true);
			for (int i = 0; i < Panels.Length; i++)
			{
				Panels[i].SetActive(i == _options.Length - 1);
			}
			for (int j = 0; j < OptionButtons.Length; j++)
			{
				OptionButtons[j].Button.gameObject.SetActive(j < _options.Length);
				if (j < _options.Length)
				{
					OptionButtons[j].Label.text = mg_dc_Text.Get(_options[j]);
				}
			}
			if (m_input.Device == mg_dc_EDevice.PAD)
			{
				SetFocus(0);
			}
		}

		private void Say(string _text)
		{
			Speech.SetActive(!string.IsNullOrEmpty(_text));
			if (Speech.activeSelf)
			{
				RectTransform rectTransform = (RectTransform)Speech.transform;
				rectTransform.anchoredPosition = new Vector2(LessonOpen ? LessonSpeechX : SpeechX, rectTransform.anchoredPosition.y);
				Message.text = _text;
				Message.ForceMeshUpdate();
				int lines = Mathf.CeilToInt((Message.textInfo.lineCount * TEXT_LINE - TEXT_TRIM) / LineHeight);
				Bubble.sizeDelta = new Vector2(Bubble.sizeDelta.x, BubbleBase + LineHeight * Mathf.Clamp(lines, 1, MAX_LINES));
			}
		}

		private string GetOpinion()
		{
			float percent = m_score.Percent;
			string text = "menu_singleplayer_result_awesome";
			string text2 = null;
			if (percent < 66f)
			{
				text = "menu_singleplayer_result_bad";
			}
			else if (percent < 85f)
			{
				text = "menu_singleplayer_result_OK";
			}
			else
			{
				if (percent < 95f)
				{
					text = "menu_singleplayer_result_great";
				}
				if (Difficulty < mg_dc_EDifficulty.HARD)
				{
					text2 = mg_dc_Text.Get("menu_singleplayer_level_up");
				}
				else if (percent >= 95f)
				{
					text2 = (Difficulty == mg_dc_EDifficulty.HARD) ? mg_dc_Text.Get("menu_singleplayer_level_up_hard", m_input.Device) : mg_dc_Text.Get("menu_singleplayer_level_up_expert");
				}
			}
			text = mg_dc_Text.Get(text) + " " + mg_dc_Text.Get("menu_singleplayer_coinswon", m_score.Coins);
			return (text2 == null) ? text : (text + " " + text2);
		}

		private void Advance()
		{
			switch (Current)
			{
			case mg_dc_EMenu.WELCOME_ENTER:
				Show(mg_dc_EMenu.WELCOME);
				break;
			case mg_dc_EMenu.WELCOME:
				Show(mg_dc_EMenu.OPTIONS);
				break;
			case mg_dc_EMenu.TIP:
				Show(mg_dc_EMenu.SONG);
				break;
			case mg_dc_EMenu.PREGAME:
				Show(mg_dc_EMenu.SONG_START);
				break;
			case mg_dc_EMenu.RESULT:
				if (ResultClosed != null)
				{
					ResultClosed();
				}
				Show(mg_dc_EMenu.POSTGAME);
				break;
			case mg_dc_EMenu.STATS:
				m_audio.Play(mg_dc_ESound.CLICK);
				Show(mg_dc_EMenu.POSTGAME);
				break;
			case mg_dc_EMenu.LESSON_INTRO:
				Show(mg_dc_EMenu.LESSON);
				break;
			case mg_dc_EMenu.LESSON_OUTRO:
				Show(mg_dc_EMenu.LESSON_EXIT);
				break;
			}
		}

		private void Choose(int _option)
		{
			m_audio.Play(mg_dc_ESound.CLICK);
			switch (Current)
			{
			case mg_dc_EMenu.OPTIONS:
				if (_option == 0)
				{
					Show(mg_dc_EMenu.TIP);
				}
				else if (_option == 1)
				{
					Show(mg_dc_EMenu.LESSON_ENTER);
				}
				else if (Quit != null)
				{
					Quit();
				}
				break;
			case mg_dc_EMenu.DIFFICULTY:
				if (_option == 3)
				{
					Show(mg_dc_EMenu.OPTIONS);
				}
				else
				{
					Difficulty = (mg_dc_EDifficulty)_option;
					Show(mg_dc_EMenu.PREGAME);
				}
				break;
			case mg_dc_EMenu.EXPERT:
				if (_option == 0)
				{
					Difficulty = mg_dc_EDifficulty.EXPERT;
					Show(mg_dc_EMenu.PREGAME);
				}
				else
				{
					Show(mg_dc_EMenu.DIFFICULTY);
				}
				break;
			case mg_dc_EMenu.POSTGAME:
				Show((_option == 0) ? mg_dc_EMenu.STATS : ((_option == 1) ? mg_dc_EMenu.DIFFICULTY : ((_option == 2) ? mg_dc_EMenu.SONG : mg_dc_EMenu.OPTIONS)));
				break;
			}
		}

		private void UpdateFocus()
		{
			if (m_input.Move.y != 0)
			{
				int num = m_focus - m_input.Move.y;
				if (m_focus < 0)
				{
					num = 0;
				}
				else if (m_focus == EXPERT_FOCUS)
				{
					num = (m_input.Move.y < 0) ? 0 : (m_optionCount - 1);
				}
				else if (num < 0 && Expert.gameObject.activeSelf)
				{
					num = EXPERT_FOCUS;
				}
				SetFocus((num == EXPERT_FOCUS) ? num : ((num + m_optionCount) % m_optionCount));
			}
			if (!m_input.Submit)
			{
				return;
			}
			if (m_focus == EXPERT_FOCUS)
			{
				OnExpertClicked(null);
			}
			else if (m_focus >= 0)
			{
				OptionButtons[m_focus].Button.Click();
			}
			else
			{
				SetFocus(0);
			}
		}

		private void SetFocus(int _focus)
		{
			for (int i = 0; i < m_optionCount; i++)
			{
				OptionButtons[i].Button.SetHovered(i == _focus);
			}
			m_focus = _focus;
			if (_focus == EXPERT_FOCUS)
			{
				Host.SetPose(mg_dc_EHostPose.WAIT);
			}
		}

		private void OnOptionHovered(mg_dc_Button _button, bool _hovered)
		{
			int num = Array.FindIndex(OptionButtons, (Option _option) => _option.Button == _button);
			if (_hovered)
			{
				m_focus = num;
				for (int i = 0; i < m_optionCount; i++)
				{
					if (i != num)
					{
						OptionButtons[i].Button.SetHovered(false);
					}
				}
			}
			else if (m_focus == num)
			{
				m_focus = -1;
			}
		}

		private void OnOptionClicked(mg_dc_Button _button)
		{
			Choose(Array.FindIndex(OptionButtons, (Option _option) => _option.Button == _button));
		}

		private void OnContinueClicked(mg_dc_Button _button)
		{
			if (m_optionCount == 0)
			{
				Advance();
			}
		}

		private void OnExpertClicked(mg_dc_Button _button)
		{
			m_audio.Play(mg_dc_ESound.CLICK);
			Show(mg_dc_EMenu.EXPERT);
		}

		private void OnSongChosen()
		{
			m_audio.Play(mg_dc_ESound.CLICK);
			Show(mg_dc_EMenu.DIFFICULTY);
		}

		private void OnSongChanged()
		{
			m_audio.Play(mg_dc_ESound.CLICK);
		}

		private void OnSongReady()
		{
			Show(mg_dc_EMenu.NONE);
			if (SongStarted != null)
			{
				SongStarted(m_config.Songs[Chooser.Song], Difficulty);
			}
		}

		private void OnEntered()
		{
			switch (Current)
			{
			case mg_dc_EMenu.WELCOME_ENTER:
				Show(mg_dc_EMenu.WELCOME);
				break;
			case mg_dc_EMenu.RESULT_ENTER:
				Show(mg_dc_EMenu.RESULT);
				break;
			case mg_dc_EMenu.LESSON_ENTER:
				Show(mg_dc_EMenu.LESSON_INTRO);
				break;
			case mg_dc_EMenu.LESSON_EXIT:
				Show(mg_dc_EMenu.OPTIONS);
				break;
			}
		}

		private void OnLessonTalked(string _token)
		{
			m_device = m_input.Device;
			if (_token == null)
			{
				m_speechToken = null;
				Host.Listen();
				Say(null);
				return;
			}
			if (m_speechToken != _token)
			{
				Host.SetPose(mg_dc_EHostPose.HELP_WAIT);
			}
			m_speechToken = _token;
			Say(mg_dc_Text.Get(_token, m_device));
		}

		private void OnLessonFinished()
		{
			Show(mg_dc_EMenu.LESSON_OUTRO);
		}
	}
}
