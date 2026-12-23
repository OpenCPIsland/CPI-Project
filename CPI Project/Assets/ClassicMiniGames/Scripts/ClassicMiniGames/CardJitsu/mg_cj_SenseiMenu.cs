using System;
using System.Collections;
using System.Collections.Generic;
using MinigameFramework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CardJitsu
{
	public class mg_cj_SenseiMenu : MonoBehaviour
	{
		[Serializable]
		public class Option
		{
			public mg_cj_Button Button;

			public TextMeshProUGUI Label;

			public string Token;

			public string Speech;

			public mg_cj_EMenuAction Action;
		}

		[Serializable]
		public class Page
		{
			public string Token;

			public mg_cj_EPose Pose;

			public bool DeviceText;
		}

		private const float CARD_SCALE = 0.5f;

		private const float MOVE_TIME = 0.5f;

		private const float FLIP_TIME = 0.25f;

		private const float XP_SPEED = 0.8f;

		private const float BELT_FADE_TIME = 1.4583334f;

		public mg_cj_Anim[] Poses;

		public GameObject Speech;

		public RectTransform Bubble;

		public TextMeshProUGUI Message;

		public float LineHeight;

		public float BubbleBase;

		public Option[] Options;

		public Option[] Modes;

		public Page[] Instructions;

		public Page[] FireInstructions;

		public Page[] WaterInstructions;

		public mg_cj_Button Continue;

		public TextMeshProUGUI LevelText;

		public TextMeshProUGUI CardsText;

		public TextMeshProUGUI XpText;

		public RectTransform XpBar;

		public TextMeshProUGUI DailyText;

		public GameObject Panel;

		public GameObject Belt;

		public mg_cj_Anim BeltAnim;

		public Image BeltImage;

		public Image[] BeltParts;

		public mg_cj_CardView CardPrefab;

		public RectTransform CardLayer;

		public Vector2 CardStart;

		public Vector2[] CardPositions;

		private readonly mg_cj_Routine m_routine = new mg_cj_Routine();

		private readonly List<mg_cj_CardView> m_cards = new List<mg_cj_CardView>();

		private mg_cj_Config m_config;

		private mg_cj_CardList m_cardList;

		private mg_cj_Progress m_progress;

		private mg_cj_Audio m_audio;

		private mg_cj_Input m_input;

		private mg_cj_Anim m_pose;

		private Option[] m_options;

		private bool m_continue;

		private bool m_inMenu;

		private bool m_modesOpen;

		private bool m_doubleXp;

		private int m_focus = -1;

		private int m_dailyMinutes = -1;

		public event Action Played;

		public event Action FirePlayed;

		public event Action WaterPlayed;

		public event Action CardsOpened;

		public bool InMenu
		{
			get
			{
				return m_inMenu;
			}
		}

		public bool InstructionsOpen
		{
			get;
			private set;
		}

		public bool CanGoBack
		{
			get
			{
				return InstructionsOpen || (m_inMenu && m_modesOpen);
			}
		}

		public void Init(mg_cj_Config _config, mg_cj_CardList _cardList, mg_cj_Progress _progress, mg_cj_Audio _audio, mg_cj_Input _input)
		{
			m_config = _config;
			m_cardList = _cardList;
			m_progress = _progress;
			m_audio = _audio;
			m_input = _input;
			Continue.Clicked += OnContinue;
			AddOptions(Options);
			AddOptions(Modes);
			m_options = Options;
		}

		private void AddOptions(Option[] _options)
		{
			foreach (Option option in _options)
			{
				option.Button.Clicked += OnOptionClicked;
				option.Button.Hovered += OnOptionHovered;
			}
		}

		public void ShowMenu()
		{
			m_modesOpen = false;
			OpenMenu();
		}

		public void ShowModes()
		{
			m_modesOpen = true;
			OpenMenu();
		}

		public void GoBack()
		{
			if (InstructionsOpen)
			{
				OpenMenu();
			}
			else
			{
				ShowMenu();
			}
		}

		private void OpenMenu()
		{
			m_options = m_modesOpen ? Modes : Options;
			Open();
			m_doubleXp = ClassicMinigameDoubleCoins.IsActive(MinigameManager.GetActive());
			m_inMenu = true;
			InstructionsOpen = false;
			ShowOptions(true);
			SetPose(mg_cj_EPose.WAIT);
			Say(m_modesOpen ? mg_cj_Text.Get("modes_choose") : null);
			ShowProgress(m_progress.Xp);
		}

		public void ShowReward(mg_cj_LevelReward _reward, bool _won, bool _doubleXp)
		{
			Open();
			m_doubleXp = _doubleXp;
			string text = mg_cj_Text.Get(_won ? "reward_win" : "reward_loss", _reward.Xp);
			m_routine.Start(PlayReward(_reward, _doubleXp ? (text + "\n" + mg_cj_Text.Get("xp_double")) : text));
		}

		public void ShowDailyReward(mg_cj_LevelReward _reward)
		{
			Open();
			m_doubleXp = ClassicMinigameDoubleCoins.IsActive(MinigameManager.GetActive());
			m_routine.Start(PlayReward(_reward, mg_cj_Text.Get("reward_daily", _reward.Xp)));
		}

		public void Close()
		{
			m_routine.Stop();
			ClearCards();
			m_inMenu = false;
			InstructionsOpen = false;
			base.gameObject.SetActive(false);
		}

		public void Tick(float _deltaTime)
		{
			if (m_pose != null)
			{
				m_pose.Tick(_deltaTime);
			}
			foreach (mg_cj_CardView card in m_cards)
			{
				card.Tick(_deltaTime);
			}
			if (Belt.activeSelf)
			{
				BeltAnim.Tick(_deltaTime);
			}
			if (m_inMenu)
			{
				UpdateFocus();
			}
			else if (m_input.Submit)
			{
				m_continue = true;
			}
			UpdateDaily();
			m_routine.Tick(_deltaTime);
		}

		private void Open()
		{
			m_routine.Stop();
			ClearCards();
			m_inMenu = false;
			m_dailyMinutes = -1;
			UpdateDaily();
			m_continue = false;
			m_focus = -1;
			Panel.SetActive(true);
			Belt.SetActive(false);
			base.gameObject.SetActive(true);
			ShowOptions(false);
			Say(null);
			InstructionsOpen = false;
		}

		private IEnumerator PlayInstructions(Page[] _pages)
		{
			foreach (Page page in _pages)
			{
				SetPose(page.Pose);
				Say(page.DeviceText ? mg_cj_Text.Get(page.Token, m_input.Device) : mg_cj_Text.Get(page.Token, m_config.XpWin, m_config.XpLoss, m_config.XpAddedPerLevel, m_config.CardsPerLevel, m_cardList.Cards.Length, m_config.DoubleDayMultiplier, m_config.XpDaily, m_config.FireEnergy, m_config.GetMatchXp(true, false, mg_cj_EMode.FIRE), m_config.GetMatchXp(true, false, mg_cj_EMode.WATER), m_config.GetMatchXp(false, false, mg_cj_EMode.FIRE), m_config.GetMatchXp(false, false, mg_cj_EMode.WATER)));
				yield return WaitForContinue();
			}
			OpenMenu();
		}

		private IEnumerator PlayReward(mg_cj_LevelReward _reward, string _text)
		{
			int xp = m_progress.Xp - _reward.Xp;
			ShowProgress(xp);
			SetPose(mg_cj_EPose.TALK);
			Say(_text);
			yield return 0.5f;
			float shown = xp;
			float goal = m_progress.Xp;
			float speed = (goal - shown) / XP_SPEED;
			while (shown < goal)
			{
				yield return null;
				shown = Mathf.Min(goal, shown + speed * Time.unscaledDeltaTime);
				ShowProgress(shown);
			}
			yield return WaitForContinue();
			if (_reward.NewLevel > _reward.OldLevel)
			{
				yield return PlayCards(_reward);
			}
			if (_reward.NewBelt > _reward.OldBelt)
			{
				yield return PlayBelt(_reward.NewBelt - 1);
			}
			OpenMenu();
		}

		private IEnumerator PlayCards(mg_cj_LevelReward _reward)
		{
			SetPose(mg_cj_EPose.POINT);
			Say(mg_cj_Text.Get((_reward.Cards.Count > 0) ? "reward_cards" : "reward_level", _reward.NewLevel));
			for (int i = 0; i < _reward.Cards.Count; i += CardPositions.Length)
			{
				ClearCards();
				for (int j = 0; j < CardPositions.Length && i + j < _reward.Cards.Count; j++)
				{
					mg_cj_CardView view = UnityEngine.Object.Instantiate(CardPrefab, CardLayer, false);
					view.Init(new mg_cj_HandCard(0, _reward.Cards[i + j]), CardStart, CARD_SCALE);
					view.MoveTo(CardPositions[j], MOVE_TIME);
					m_cards.Add(view);
					yield return 0.15f;
				}
				yield return MOVE_TIME;
				foreach (mg_cj_CardView card in m_cards)
				{
					yield return 0.25f;
					m_audio.Play(mg_cj_ESound.CLICK);
					card.Flip(FLIP_TIME);
					yield return FLIP_TIME * 2f;
				}
				yield return WaitForContinue();
			}
			if (_reward.Cards.Count == 0)
			{
				yield return WaitForContinue();
			}
			ClearCards();
		}

		private IEnumerator PlayBelt(int _belt)
		{
			SetPose(mg_cj_EPose.TALK);
			Say(mg_cj_Text.Get("help_award_congratulations"));
			yield return WaitForContinue();
			SetPose(mg_cj_EPose.POINT);
			Panel.SetActive(false);
			Belt.SetActive(true);
			BeltAnim.Restart();
			Say(mg_cj_Text.Get("help_award_belt_earned", mg_cj_Text.Get(m_config.Belts[_belt].Token)));
			m_continue = false;
			float time = 0f;
			while (time < BELT_FADE_TIME && !m_continue)
			{
				ShowBelt(_belt, time / BELT_FADE_TIME);
				yield return null;
				time += Time.unscaledDeltaTime;
			}
			ShowBelt(_belt, 1f);
			yield return WaitForContinue();
		}

		private void ShowBelt(int _belt, float _alpha)
		{
			Color color = m_config.Belts[_belt].Color;
			color.a = _alpha;
			BeltImage.color = color;
			foreach (Image image in BeltParts)
			{
				image.color = new Color(1f, 1f, 1f, _alpha);
			}
		}

		private IEnumerator WaitForContinue()
		{
			m_continue = false;
			while (!m_continue)
			{
				yield return null;
			}
			m_continue = false;
			m_audio.Play(mg_cj_ESound.CLICK);
		}

		private void ShowProgress(float _xp)
		{
			int level = m_config.GetLevel(Mathf.FloorToInt(_xp));
			int xpForLevel = m_config.GetXpForLevel(level);
			int xpForLevel2 = m_config.GetXpForLevel(level + 1);
			int belt = m_config.GetBelt(level, m_progress.HasAllCards && level >= m_progress.Level);
			LevelText.text = mg_cj_Text.Get("level", level) + ((belt > 0) ? (" - " + mg_cj_Text.Get(m_config.Belts[belt - 1].Token + "_short")) : string.Empty);
			CardsText.text = mg_cj_Text.Get("cards", m_progress.OwnedCount, m_cardList.Cards.Length);
			XpText.text = mg_cj_Text.Get("xp", Mathf.FloorToInt(_xp) - xpForLevel, xpForLevel2 - xpForLevel) + (m_doubleXp ? (" - " + mg_cj_Text.Get("xp_double")) : string.Empty);
			XpBar.anchorMax = new Vector2(Mathf.Clamp01((_xp - xpForLevel) / (xpForLevel2 - xpForLevel)), 1f);
		}

		private void UpdateDaily()
		{
			DateTime now = DateTime.UtcNow;
			int minutes = m_progress.HasDailyTime ? Mathf.CeilToInt((float)(now.Date.AddDays(1) - now).TotalMinutes) : 0;
			if (minutes != m_dailyMinutes)
			{
				m_dailyMinutes = minutes;
				DailyText.text = (minutes > 0) ? mg_cj_Text.Get("daily_next", m_config.XpDaily, minutes / 60, minutes % 60) : string.Empty;
			}
		}

		private void SetPose(mg_cj_EPose _pose)
		{
			for (int i = 0; i < Poses.Length; i++)
			{
				Poses[i].gameObject.SetActive(i == (int)_pose);
			}
			m_pose = Poses[(int)_pose];
			m_pose.Restart();
		}

		private void Say(string _text)
		{
			Speech.SetActive(!string.IsNullOrEmpty(_text));
			if (Speech.activeSelf)
			{
				Message.text = _text;
				Message.ForceMeshUpdate();
				Bubble.sizeDelta = new Vector2(Bubble.sizeDelta.x, BubbleBase + LineHeight * Mathf.Max(1, Message.textInfo.lineCount));
			}
		}

		private void ShowOptions(bool _show)
		{
			Continue.gameObject.SetActive(!_show);
			ShowOptions(Options, _show && !m_modesOpen);
			ShowOptions(Modes, _show && m_modesOpen);
		}

		private static void ShowOptions(Option[] _options, bool _show)
		{
			foreach (Option option in _options)
			{
				option.Button.gameObject.SetActive(_show);
				option.Label.text = mg_cj_Text.Get(option.Token);
			}
		}

		private void ClearCards()
		{
			foreach (mg_cj_CardView card in m_cards)
			{
				UnityEngine.Object.Destroy(card.gameObject);
			}
			m_cards.Clear();
		}

		private void UpdateFocus()
		{
			if (m_input.Move.y != 0)
			{
				int num = (m_focus < 0) ? 0 : ((m_focus - m_input.Move.y + m_options.Length) % m_options.Length);
				for (int i = 0; i < m_options.Length; i++)
				{
					if (i != num)
					{
						m_options[i].Button.SetHovered(false);
					}
				}
				m_options[num].Button.SetHovered(true);
			}
			if (m_input.Submit && m_focus >= 0)
			{
				m_options[m_focus].Button.Click();
			}
		}

		private void OpenInstructions(Page[] _pages)
		{
			Open();
			InstructionsOpen = true;
			m_routine.Start(PlayInstructions(_pages));
		}

		private void OnContinue(mg_cj_Button _button)
		{
			m_continue = true;
		}

		private void OnOptionHovered(mg_cj_Button _button, bool _hovered)
		{
			if (!m_inMenu)
			{
				return;
			}
			int num = Array.FindIndex(m_options, (Option option) => option.Button == _button);
			if (_hovered)
			{
				m_focus = num;
				SetPose(mg_cj_EPose.TALK);
				Say(mg_cj_Text.Get(m_options[num].Speech, m_config.GetMatchXp(true, m_doubleXp, (m_options[num].Action == mg_cj_EMenuAction.WATER_MATCH) ? mg_cj_EMode.WATER : mg_cj_EMode.FIRE)));
			}
			else if (m_focus == num)
			{
				m_focus = -1;
				SetPose(mg_cj_EPose.WAIT);
				Say(null);
			}
		}

		private void OnOptionClicked(mg_cj_Button _button)
		{
			if (!m_inMenu)
			{
				return;
			}
			m_audio.Play(mg_cj_ESound.CLICK);
			switch (Array.Find(m_options, (Option option) => option.Button == _button).Action)
			{
			case mg_cj_EMenuAction.MATCH:
				if (Played != null)
				{
					Played();
				}
				break;
			case mg_cj_EMenuAction.FIRE_MATCH:
				if (FirePlayed != null)
				{
					FirePlayed();
				}
				break;
			case mg_cj_EMenuAction.WATER_MATCH:
				if (WaterPlayed != null)
				{
					WaterPlayed();
				}
				break;
			case mg_cj_EMenuAction.MODES:
				ShowModes();
				break;
			case mg_cj_EMenuAction.BACK:
				ShowMenu();
				break;
			case mg_cj_EMenuAction.CARDS:
				if (CardsOpened != null)
				{
					CardsOpened();
				}
				break;
			case mg_cj_EMenuAction.INSTRUCTIONS:
				OpenInstructions(Instructions);
				break;
			case mg_cj_EMenuAction.FIRE_INSTRUCTIONS:
				OpenInstructions(FireInstructions);
				break;
			case mg_cj_EMenuAction.WATER_INSTRUCTIONS:
				OpenInstructions(WaterInstructions);
				break;
			}
		}
	}
}
