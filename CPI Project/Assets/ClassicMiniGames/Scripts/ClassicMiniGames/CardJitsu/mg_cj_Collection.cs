using System;
using System.Collections;
using System.Collections.Generic;
using DevonLocalization.Core;
using Disney.MobileNetwork;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CardJitsu
{
	public class mg_cj_Collection : MonoBehaviour
	{
		[Serializable]
		public class Tab
		{
			public mg_cj_Button Button;

			public Image Image;

			public TextMeshProUGUI Label;

			public string Token;
		}

		[Serializable]
		public class BeltSlot
		{
			public Image Image;

			public TextMeshProUGUI Name;

			public TextMeshProUGUI Status;
		}

		[Serializable]
		public class StatSlot
		{
			public TextMeshProUGUI Value;

			public TextMeshProUGUI Label;
		}

		private const string OPEN = "Open";

		private const string CLOSE = "Close";

		private const int ALL = 0;

		private const int UNLOCKED = 1;

		private const int LOCKED = 2;

		private const int BELTS = 3;

		private const int STATS = 4;

		private const int NO_FOCUS = -1;

		private const int TAB_FOCUS = 1000;

		private const int WIPE_FOCUS = 2000;

		public mg_cj_Anim Anim;

		public float OpenLength;

		public float CloseLength;

		public GameObject Logo;

		public GameObject LogoPortuguese;

		public GameObject Content;

		public TextMeshProUGUI Details;

		public mg_cj_Button[] CloseButtons;

		public Tab[] Tabs;

		public Color TabColor;

		public Color TabSelectedColor;

		public Color TabTextColor;

		public Color TabTextSelectedColor;

		public GameObject CardsPage;

		public TextMeshProUGUI PageText;

		public mg_cj_Button PreviousButton;

		public mg_cj_Button NextButton;

		public Image PreviousImage;

		public Image NextImage;

		public float DullAlpha;

		public mg_cj_CardView CardPrefab;

		public RectTransform CardLayer;

		public Vector2 FirstCard;

		public Vector2 CardStep;

		public int Rows;

		public int Columns;

		public float CardScale;

		public GameObject BeltsPage;

		public BeltSlot[] Belts;

		public float LockedBeltAlpha;

		public GameObject StatsPage;

		public StatSlot Wins;

		public StatSlot Losses;

		public StatSlot WinRate;

		public StatSlot Streak;

		public StatSlot BestWinStreak;

		public StatSlot LongestLosingStreak;

		public mg_cj_Button WipeButton;

		public TextMeshProUGUI WipeLabel;

		public GameObject WipePanel;

		public TextMeshProUGUI WipeTitle;

		public TextMeshProUGUI WipeText;

		public mg_cj_Button WipeYesButton;

		public TextMeshProUGUI WipeYesLabel;

		public mg_cj_Button WipeNoButton;

		public TextMeshProUGUI WipeNoLabel;

		public Color WinColor;

		public Color LossColor;

		public GameObject Zoom;

		public mg_cj_Button ZoomButton;

		public RectTransform ZoomLayer;

		public Vector2 ZoomPosition;

		public float ZoomScale;

		public Vector2 PowerZoomPosition;

		public float PowerZoomScale;

		private readonly mg_cj_Routine m_routine = new mg_cj_Routine();

		private readonly List<mg_cj_CardView> m_slots = new List<mg_cj_CardView>();

		private readonly List<mg_cj_Card> m_cards = new List<mg_cj_Card>();

		private mg_cj_Config m_config;

		private mg_cj_CardList m_cardList;

		private mg_cj_Progress m_progress;

		private mg_cj_Audio m_audio;

		private mg_cj_Input m_input;

		private mg_cj_CardView m_zoomed;

		private mg_cj_Button m_wipeFocus;

		private int m_tab;

		private int m_page;

		private int m_focus = NO_FOCUS;

		private bool m_opening;

		private bool m_closing;

		public event Action Closed;

		public bool IsOpen
		{
			get
			{
				return base.gameObject.activeSelf;
			}
		}

		private int PageSize
		{
			get
			{
				return Rows * Columns;
			}
		}

		private int PageCount
		{
			get
			{
				return Mathf.Max(1, (m_cards.Count + PageSize - 1) / PageSize);
			}
		}

		private int CardsOnPage
		{
			get
			{
				return (m_tab >= BELTS) ? 0 : Mathf.Clamp(m_cards.Count - m_page * PageSize, 0, PageSize);
			}
		}

		public void Init(mg_cj_Config _config, mg_cj_CardList _cardList, mg_cj_Progress _progress, mg_cj_Audio _audio, mg_cj_Input _input)
		{
			m_config = _config;
			m_cardList = _cardList;
			m_progress = _progress;
			m_audio = _audio;
			m_input = _input;
			PreviousButton.Clicked += OnPreviousClicked;
			NextButton.Clicked += OnNextClicked;
			ZoomButton.Clicked += OnZoomClicked;
			WipeButton.Clicked += OnWipeClicked;
			WipeButton.Hovered += OnWipeHovered;
			WipeYesButton.Clicked += OnWipeYesClicked;
			WipeYesButton.Hovered += OnWipeAnswerHovered;
			WipeNoButton.Clicked += OnWipeNoClicked;
			WipeNoButton.Hovered += OnWipeAnswerHovered;
			foreach (mg_cj_Button button in CloseButtons)
			{
				button.Clicked += OnCloseClicked;
			}
			foreach (Tab tab in Tabs)
			{
				tab.Button.Clicked += OnTabClicked;
				tab.Button.Hovered += OnTabHovered;
			}
		}

		public void Open()
		{
			bool flag = Service.IsSet<Localizer>() && Service.Get<Localizer>().Language == DevonLocalization.Core.Language.pt_BR;
			Logo.SetActive(!flag);
			LogoPortuguese.SetActive(flag);
			Content.SetActive(false);
			Zoom.SetActive(false);
			WipePanel.SetActive(false);
			base.gameObject.SetActive(true);
			m_focus = NO_FOCUS;
			m_opening = true;
			m_closing = false;
			Anim.Length = OpenLength;
			Anim.Restart(OPEN);
		}

		public void Back()
		{
			if (m_zoomed != null)
			{
				CloseZoom();
			}
			else if (WipePanel.activeSelf)
			{
				WipePanel.SetActive(false);
			}
			else if (!m_opening && !m_closing)
			{
				m_routine.Stop();
				Content.SetActive(false);
				m_closing = true;
				Anim.Length = CloseLength;
				Anim.Restart(CLOSE);
			}
		}

		public void Hide()
		{
			m_routine.Stop();
			CloseZoom();
			WipePanel.SetActive(false);
			foreach (mg_cj_CardView slot in m_slots)
			{
				UnityEngine.Object.Destroy(slot.gameObject);
			}
			m_slots.Clear();
			base.gameObject.SetActive(false);
		}

		public void Tick(float _deltaTime)
		{
			Anim.Tick(_deltaTime);
			if (m_opening)
			{
				if (Anim.IsDone)
				{
					m_opening = false;
					Content.SetActive(true);
					CreateSlots();
					SelectTab(ALL);
				}
				return;
			}
			if (m_closing)
			{
				if (Anim.IsDone)
				{
					Hide();
					if (Closed != null)
					{
						Closed();
					}
				}
				return;
			}
			if (m_zoomed != null)
			{
				m_zoomed.Tick(_deltaTime);
				if (m_input.Submit)
				{
					CloseZoom();
				}
				return;
			}
			if (WipePanel.activeSelf)
			{
				TickWipePanel();
				return;
			}
			m_routine.Tick(_deltaTime);
			foreach (mg_cj_CardView slot in m_slots)
			{
				if (slot.gameObject.activeSelf)
				{
					slot.Tick(_deltaTime);
				}
			}
			if (m_input.Scroll != 0)
			{
				ChangePage(-m_input.Scroll);
			}
			if (m_input.Move != Vector2Int.zero)
			{
				MoveFocus(m_input.Move);
			}
			else if (m_input.Submit)
			{
				SubmitFocus();
			}
		}

		private void CreateSlots()
		{
			for (int i = 0; i < PageSize; i++)
			{
				mg_cj_CardView view = UnityEngine.Object.Instantiate(CardPrefab, CardLayer, false);
				view.Slot = i;
				view.Button.Clicked += delegate
				{
					ShowZoom(view.Slot);
				};
				view.Button.Hovered += delegate(mg_cj_Button _button, bool _hovered)
				{
					OnCardHovered(view, _hovered);
				};
				view.gameObject.SetActive(false);
				m_slots.Add(view);
			}
		}

		private void SelectTab(int _tab)
		{
			m_tab = _tab;
			for (int i = 0; i < Tabs.Length; i++)
			{
				Tabs[i].Label.text = mg_cj_Text.Get(Tabs[i].Token);
				Tabs[i].Label.color = (i == _tab) ? TabTextSelectedColor : TabTextColor;
				Tabs[i].Image.color = (i == _tab) ? TabSelectedColor : TabColor;
			}
			m_cards.Clear();
			CardsPage.SetActive(_tab < BELTS);
			BeltsPage.SetActive(_tab == BELTS);
			StatsPage.SetActive(_tab == STATS);
			if (_tab >= BELTS)
			{
				m_routine.Stop();
				if (_tab == BELTS)
				{
					ShowBelts();
				}
				else
				{
					ShowStats();
				}
				return;
			}
			int num = 0;
			int num2 = 0;
			foreach (mg_cj_Card card in m_cardList.Cards)
			{
				bool flag = m_progress.Owns(card.Id);
				if (card.IsPower)
				{
					num++;
					num2 += (flag ? 1 : 0);
				}
				if (_tab == ALL || flag == (_tab == UNLOCKED))
				{
					m_cards.Add(card);
				}
			}
			Details.text = mg_cj_Text.Get("cards", m_progress.OwnedCount, m_cardList.Cards.Length) + "\n" + mg_cj_Text.Get("power_cards", num2, num);
			ShowPage(0);
		}

		private void ShowBelts()
		{
			int level = m_progress.Level;
			int xpForLevel = m_config.GetXpForLevel(level);
			Details.text = mg_cj_Text.Get("level", level) + "\n" + mg_cj_Text.Get("xp", m_progress.Xp - xpForLevel, m_config.GetXpForLevel(level + 1) - xpForLevel);
			for (int i = 0; i < Belts.Length; i++)
			{
				mg_cj_Config.Belt belt = m_config.Belts[i];
				bool flag = i < m_progress.Belt;
				int num = belt.Level - level;
				Color color = Belts[i].Image.color;
				color.a = flag ? 1f : LockedBeltAlpha;
				Belts[i].Image.color = color;
				Belts[i].Name.text = mg_cj_Text.Get(belt.Token + "_short");
				if (!flag && belt.AllCards)
				{
					Belts[i].Status.text = mg_cj_Text.Get("belt_all_cards", m_cardList.Cards.Length);
				}
				else if (!flag)
				{
					Belts[i].Status.text = (num == 1) ? mg_cj_Text.Get("belt_next_level") : mg_cj_Text.Get("belt_locked", num);
				}
				else
				{
					Belts[i].Status.text = mg_cj_Text.Get((i == m_progress.Belt - 1) ? "belt_current" : "belt_unlocked");
				}
			}
		}

		private void ShowStats()
		{
			mg_cj_Record record = m_progress.Record;
			Details.text = mg_cj_Text.Get("stats_matches", record.Wins + record.Losses);
			ShowStat(Wins, record.Wins.ToString(), "stats_wins");
			ShowStat(Losses, record.Losses.ToString(), "stats_losses");
			ShowStat(WinRate, mg_cj_Text.Get("stats_percent", record.WinPercent), "stats_win_rate");
			ShowStat(Streak, record.Streak.ToString(), (record.Streak == 0) ? "stats_no_streak" : (record.IsWinStreak ? "stats_win_streak" : "stats_losing_streak"));
			Streak.Value.color = (record.Streak == 0) ? WinRate.Value.color : (record.IsWinStreak ? WinColor : LossColor);
			ShowStat(BestWinStreak, record.BestWinStreak.ToString(), "stats_best_win_streak");
			WipeLabel.text = mg_cj_Text.Get("wipe");
			WipeButton.gameObject.SetActive(m_progress.CanWipe);
			ShowStat(LongestLosingStreak, record.LongestLosingStreak.ToString(), "stats_longest_losing_streak");
		}

		private static void ShowStat(StatSlot _slot, string _value, string _token)
		{
			_slot.Value.text = _value;
			_slot.Label.text = mg_cj_Text.Get(_token);
		}

		private void ShowPage(int _page)
		{
			m_page = _page;
			foreach (mg_cj_CardView slot in m_slots)
			{
				slot.gameObject.SetActive(false);
			}
			PageText.text = mg_cj_Text.Get("page", _page + 1, PageCount);
			SetAlpha(PreviousImage, (_page > 0) ? 1f : DullAlpha);
			SetAlpha(NextImage, (_page < PageCount - 1) ? 1f : DullAlpha);
			m_routine.Start(FillPage());
		}

		private IEnumerator FillPage()
		{
			int count = CardsOnPage;
			for (int i = 0; i < count; i++)
			{
				mg_cj_CardView view = m_slots[i];
				view.gameObject.SetActive(true);
				Setup(view, m_cards[m_page * PageSize + i], FirstCard + new Vector2(CardStep.x * (i % Columns), CardStep.y * (i / Columns)), CardScale);
				if (m_focus == i)
				{
					view.Button.SetHovered(true);
				}
				yield return null;
			}
		}

		private void Setup(mg_cj_CardView _view, mg_cj_Card _card, Vector2 _position, float _scale)
		{
			_view.Init(new mg_cj_HandCard(0, _card), _position, _scale);
			_view.ShowFront();
			_view.SetLocked(!m_progress.Owns(_card.Id));
		}

		private bool ChangePage(int _direction)
		{
			int num = m_page + _direction;
			if (m_tab >= BELTS || num < 0 || num >= PageCount)
			{
				return false;
			}
			m_audio.Play(mg_cj_ESound.CLICK);
			ShowPage(num);
			return true;
		}

		private void TickWipePanel()
		{
			if (m_input.Move.x != 0)
			{
				bool flag = m_wipeFocus == WipeNoButton;
				WipeNoButton.SetHovered(!flag);
				WipeYesButton.SetHovered(flag);
			}
			else if (m_input.Submit && m_wipeFocus != null)
			{
				m_wipeFocus.Click();
			}
		}

		private void MoveFocus(Vector2Int _move)
		{
			int cardsOnPage = CardsOnPage;
			if (m_focus == NO_FOCUS)
			{
				SetFocus((cardsOnPage > 0) ? 0 : (TAB_FOCUS + m_tab));
				return;
			}
			if (m_focus == WIPE_FOCUS)
			{
				if (_move.y < 0)
				{
					SetFocus(TAB_FOCUS + m_tab);
				}
				return;
			}
			if (m_focus >= TAB_FOCUS)
			{
				int num = m_focus - TAB_FOCUS;
				if (_move.x != 0)
				{
					SetFocus(TAB_FOCUS + (num + _move.x + Tabs.Length) % Tabs.Length);
				}
				else if (_move.y > 0 && m_tab == STATS && WipeButton.gameObject.activeSelf)
				{
					SetFocus(WIPE_FOCUS);
				}
				else if (_move.y > 0 && cardsOnPage > 0)
				{
					SetFocus(Mathf.Min(cardsOnPage - 1, (cardsOnPage - 1) / Columns * Columns + num));
				}
				return;
			}
			int num2 = m_focus / Columns;
			int num3 = m_focus % Columns;
			if (_move.y > 0)
			{
				if (num2 > 0)
				{
					SetFocus(m_focus - Columns);
				}
			}
			else if (_move.y < 0)
			{
				SetFocus((m_focus + Columns < cardsOnPage) ? (m_focus + Columns) : (TAB_FOCUS + m_tab));
			}
			else if (_move.x > 0)
			{
				if (num3 < Columns - 1 && m_focus + 1 < cardsOnPage)
				{
					SetFocus(m_focus + 1);
				}
				else if (ChangePage(1))
				{
					m_focus = Mathf.Min(CardsOnPage - 1, num2 * Columns);
				}
			}
			else if (num3 > 0)
			{
				SetFocus(m_focus - 1);
			}
			else if (ChangePage(-1))
			{
				m_focus = num2 * Columns + Columns - 1;
			}
		}

		private void SetFocus(int _focus)
		{
			mg_cj_Button button = GetFocusButton();
			if (button != null)
			{
				button.SetHovered(false);
			}
			m_focus = _focus;
			button = GetFocusButton();
			if (button != null && button.gameObject.activeInHierarchy)
			{
				button.SetHovered(true);
			}
		}

		private mg_cj_Button GetFocusButton()
		{
			if (m_focus == NO_FOCUS)
			{
				return null;
			}
			if (m_focus == WIPE_FOCUS)
			{
				return WipeButton;
			}
			return (m_focus >= TAB_FOCUS) ? Tabs[m_focus - TAB_FOCUS].Button : m_slots[m_focus].Button;
		}

		private void SubmitFocus()
		{
			mg_cj_Button button = GetFocusButton();
			if (button != null && button.gameObject.activeInHierarchy)
			{
				button.Click();
			}
		}

		private void ShowZoom(int _slot)
		{
			if (m_zoomed != null || m_closing || _slot >= CardsOnPage)
			{
				return;
			}
			m_audio.Play(mg_cj_ESound.CLICK);
			Zoom.SetActive(true);
			m_zoomed = UnityEngine.Object.Instantiate(CardPrefab, ZoomLayer, false);
			m_zoomed.Button.Clicked += OnZoomClicked;
			mg_cj_Card card = m_cards[m_page * PageSize + _slot];
			Setup(m_zoomed, card, card.IsPower ? PowerZoomPosition : ZoomPosition, card.IsPower ? PowerZoomScale : ZoomScale);
			if (card.IsPower)
			{
				m_zoomed.SetOver(true);
			}
		}

		private void CloseZoom()
		{
			if (m_zoomed != null)
			{
				UnityEngine.Object.Destroy(m_zoomed.gameObject);
				m_zoomed = null;
			}
			Zoom.SetActive(false);
		}

		private static void SetAlpha(Image _image, float _alpha)
		{
			Color color = _image.color;
			color.a = _alpha;
			_image.color = color;
		}

		private void OnCardHovered(mg_cj_CardView _view, bool _hovered)
		{
			_view.SetOver(_hovered);
			SetHoverFocus(_view.Slot, _hovered);
		}

		private void OnTabHovered(mg_cj_Button _button, bool _hovered)
		{
			SetHoverFocus(TAB_FOCUS + Array.FindIndex(Tabs, (Tab tab) => tab.Button == _button), _hovered);
		}

		private void SetHoverFocus(int _focus, bool _hovered)
		{
			if (_hovered && m_focus != _focus)
			{
				SetFocus(_focus);
			}
			else if (!_hovered && m_focus == _focus)
			{
				m_focus = NO_FOCUS;
			}
		}

		private void OnTabClicked(mg_cj_Button _button)
		{
			int num = Array.FindIndex(Tabs, (Tab tab) => tab.Button == _button);
			if (num != m_tab)
			{
				m_audio.Play(mg_cj_ESound.CLICK);
				SelectTab(num);
			}
		}

		private void OnPreviousClicked(mg_cj_Button _button)
		{
			ChangePage(-1);
		}

		private void OnNextClicked(mg_cj_Button _button)
		{
			ChangePage(1);
		}

		private void OnZoomClicked(mg_cj_Button _button)
		{
			CloseZoom();
		}

		private void OnWipeHovered(mg_cj_Button _button, bool _hovered)
		{
			SetHoverFocus(WIPE_FOCUS, _hovered);
		}

		private void OnWipeAnswerHovered(mg_cj_Button _button, bool _hovered)
		{
			if (_hovered)
			{
				m_wipeFocus = _button;
				((_button == WipeYesButton) ? WipeNoButton : WipeYesButton).SetHovered(false);
			}
			else if (m_wipeFocus == _button)
			{
				m_wipeFocus = null;
			}
		}

		private void OnWipeClicked(mg_cj_Button _button)
		{
			m_audio.Play(mg_cj_ESound.CLICK);
			WipeTitle.text = mg_cj_Text.Get("wipe_title");
			WipeText.text = mg_cj_Text.Get("wipe_text");
			WipeYesLabel.text = mg_cj_Text.Get("wipe_yes");
			WipeNoLabel.text = mg_cj_Text.Get("wipe_no");
			WipePanel.SetActive(true);
			if (m_input.Device != mg_cj_EDevice.TOUCH)
			{
				WipeNoButton.SetHovered(true);
			}
		}

		private void OnWipeYesClicked(mg_cj_Button _button)
		{
			m_audio.Play(mg_cj_ESound.CARD_DESTROYED);
			m_progress.Wipe();
			WipePanel.SetActive(false);
			SelectTab(STATS);
		}

		private void OnWipeNoClicked(mg_cj_Button _button)
		{
			m_audio.Play(mg_cj_ESound.CLICK);
			WipePanel.SetActive(false);
		}

		private void OnCloseClicked(mg_cj_Button _button)
		{
			if (!m_opening && !m_closing)
			{
				m_audio.Play(mg_cj_ESound.CLICK);
				Back();
			}
		}
	}
}
