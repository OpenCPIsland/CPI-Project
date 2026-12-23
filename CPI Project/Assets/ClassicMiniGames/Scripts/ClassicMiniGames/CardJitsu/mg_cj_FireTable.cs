using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CardJitsu
{
	public class mg_cj_FireTable : MonoBehaviour
	{
		private const float FRAME_TIME = 1f / 24f;

		private const float DEAL_TIME = 0.3f;

		private const float DEAL_DELAY = 0.1f;

		private const float DEAL_FROM = -110f;

		public mg_cj_FireSpace[] Spaces;

		[Range(0f, 1f)]
		public float SpaceTint = 0.25f;

		public mg_cj_FirePenguin PlayerPenguin;

		public mg_cj_FirePenguin SenseiPenguin;

		public mg_cj_FirePortrait PlayerPortrait;

		public mg_cj_FirePortrait SenseiPortrait;

		public mg_cj_FireTimer PlayerTimer;

		public mg_cj_FireTimer SenseiTimer;

		public mg_cj_FireBattleCard PlayerCard;

		public mg_cj_FireBattleCard SenseiCard;

		public mg_cj_FireSpinner Spinner;

		public mg_cj_FireAmbient Ambient;

		public mg_cj_FireStatus Status;

		public mg_cj_FireScroll Scroll;

		public GameObject ElementPanel;

		public mg_cj_Button[] ElementButtons;

		public mg_cj_CardView CardPrefab;

		public RectTransform CardLayer;

		public Vector2[] CardPositions;

		public float CardScale = 0.34f;

		public mg_cj_Button[] Arrows;

		public Color PlayerColor;

		public Color PlayerWaitColor;

		public Color SenseiColor;

		public Color SenseiWaitColor;

		public AudioClip TieSound;

		public AudioClip WinSound;

		[Range(0f, 1f)]
		public float TieVolume = 0.5f;

		public float SenseiMinSeconds = 0.8f;

		public float SenseiMaxSeconds = 2f;

		private readonly mg_cj_Routine m_routine = new mg_cj_Routine();

		private readonly List<mg_cj_Button> m_choices = new List<mg_cj_Button>();

		private mg_cj_CardView[] m_cards;

		private mg_cj_FirePenguin[] m_penguins;

		private mg_cj_FirePortrait[] m_portraits;

		private mg_cj_FireTimer[] m_timers;

		private mg_cj_FireBattleCard[] m_battleCards;

		private mg_cj_FireMatch m_match;

		private mg_cj_FireSensei m_sensei;

		private mg_cj_Config m_config;

		private mg_cj_Audio m_audio;

		private mg_cj_Input m_input;

		private string m_senseiName;

		private float m_frameTime;

		private int m_focus = -1;

		private int m_choice = -1;

		public event Action<bool> Finished;

		public void Begin(mg_cj_FireMatch _match, mg_cj_FireSensei _sensei, mg_cj_Config _config, mg_cj_Audio _audio, mg_cj_Input _input, mg_cj_Look _foe, mg_cj_Look _player, string _foeName, string _playerName)
		{
			m_match = _match;
			m_sensei = _sensei;
			m_config = _config;
			m_audio = _audio;
			m_input = _input;
			m_senseiName = _foeName;
			m_penguins = new mg_cj_FirePenguin[2] { SenseiPenguin, PlayerPenguin };
			m_portraits = new mg_cj_FirePortrait[2] { SenseiPortrait, PlayerPortrait };
			m_timers = new mg_cj_FireTimer[2] { SenseiTimer, PlayerTimer };
			m_battleCards = new mg_cj_FireBattleCard[2] { SenseiCard, PlayerCard };
			m_cards = new mg_cj_CardView[_config.HandSize];
			_sensei.Begin(_match);
			Ambient.Init(_audio);
			Spinner.Init(_audio);
			Status.Hide();
			Scroll.Close();
			ElementPanel.SetActive(false);
			foreach (mg_cj_FireSpace space in Spaces)
			{
				space.Clip.Init(_audio);
				space.ShowNormal();
				AddButton(space.Button);
			}
			foreach (mg_cj_FireSpinner.Tablet tablet in Spinner.Tablets)
			{
				AddButton(tablet.Button);
			}
			foreach (mg_cj_Button button in ElementButtons)
			{
				AddButton(button);
			}
			foreach (mg_cj_Button arrow in Arrows)
			{
				arrow.Clicked += OnArrowClicked;
				arrow.gameObject.SetActive(false);
			}
			AddButton(Scroll.Win.Button);
			AddButton(Scroll.Lose.Button);
			mg_cj_Look[] looks = new mg_cj_Look[2] { _foe, _player };
			string[] names = new string[2] { _foeName, _playerName };
			for (int i = 0; i < mg_cj_FireMatch.SEATS; i++)
			{
				m_penguins[i].Init(_audio, looks[i].Color, Spaces[_match.GetSpace(i)].Alone);
				m_portraits[i].Init(_audio, looks[i], names[i], _match.GetEnergy(i));
				m_battleCards[i].Init(_audio, GetColor(i, true));
				m_timers[i].StopTimer();
			}
			ShowActive();
			SortPenguins();
			m_routine.Start(Play());
		}

		public void Tick(float _deltaTime)
		{
			for (int i = 0; i < mg_cj_FireMatch.SEATS; i++)
			{
				m_timers[i].Tick(_deltaTime);
				m_battleCards[i].Tick(_deltaTime);
			}
			foreach (mg_cj_CardView card in m_cards)
			{
				if (card != null)
				{
					card.Tick(_deltaTime);
				}
			}
			m_frameTime += _deltaTime;
			while (m_frameTime >= FRAME_TIME)
			{
				m_frameTime -= FRAME_TIME;
				TickFrame();
			}
			UpdateFocus();
			m_routine.Tick(_deltaTime);
		}

		private void TickFrame()
		{
			Ambient.Tick();
			Spinner.Tick();
			Status.Tick();
			Scroll.Tick();
			foreach (mg_cj_FireSpace space in Spaces)
			{
				space.Clip.Tick();
			}
			for (int i = 0; i < mg_cj_FireMatch.SEATS; i++)
			{
				m_penguins[i].Tick();
				m_portraits[i].Tick();
				m_timers[i].TickFrame();
				m_battleCards[i].TickFrame();
			}
			if (IsJumping)
			{
				SortPenguins();
			}
		}

		private bool IsJumping
		{
			get
			{
				return SenseiPenguin.IsJumping || PlayerPenguin.IsJumping;
			}
		}

		private IEnumerator Play()
		{
			yield return DealHands();
			while (!m_match.IsOver)
			{
				yield return PlayMove();
				yield return PlayBattle();
				if (!m_match.IsOver)
				{
					yield return DealHands();
					m_match.EndTurn();
				}
			}
			yield return PlayEnd();
		}

		private IEnumerator DealHands()
		{
			while (m_match.GetFighter(mg_cj_FireMatch.FOE).Hand.Count < m_config.HandSize && m_match.Draw(mg_cj_FireMatch.FOE) != null)
			{
			}
			for (int i = 0; i < m_cards.Length; i++)
			{
				if (m_cards[i] != null)
				{
					continue;
				}
				mg_cj_HandCard handCard = m_match.Draw(mg_cj_FireMatch.PLAYER);
				if (handCard == null)
				{
					break;
				}
				m_cards[i] = AddCard(handCard, i);
				yield return DEAL_DELAY;
			}
			while (Array.Exists(m_cards, (mg_cj_CardView card) => card != null && card.IsBusy))
			{
				yield return null;
			}
		}

		private mg_cj_CardView AddCard(mg_cj_HandCard _card, int _slot)
		{
			mg_cj_CardView view = UnityEngine.Object.Instantiate(CardPrefab, CardLayer, false);
			view.Init(_card, new Vector2(DEAL_FROM, CardPositions[_slot].y), CardScale);
			view.ShowFront();
			view.Slot = _slot;
			AddButton(view.Button);
			view.MoveTo(CardPositions[_slot], DEAL_TIME);
			foreach (mg_cj_CardView card in m_cards)
			{
				if (card != null && card.Slot > _slot)
				{
					card.transform.SetAsLastSibling();
				}
			}
			return view;
		}

		private IEnumerator PlayMove()
		{
			int seat = m_match.ActiveSeat;
			bool isPlayer = seat == mg_cj_FireMatch.PLAYER;
			mg_cj_FireTimer timer = m_timers[seat];
			m_match.Spin();
			ShowActive();
			m_portraits[seat].Show(mg_cj_FirePortrait.THINKING);
			m_portraits[1 - seat].Wait();
			Status.Show(isPlayer ? mg_cj_Text.Get("fire_your_turn") : mg_cj_Text.Get("fire_foe_turn", m_senseiName.ToUpper()));
			timer.StartTimer(m_config.FireBoardSeconds);
			Spinner.Rise();
			while (!Spinner.IsUp || !Status.IsDone)
			{
				yield return null;
			}
			if (isPlayer)
			{
				Spinner.SetChoosing(true);
				foreach (mg_cj_FireSpinner.Tablet tablet in Spinner.Tablets)
				{
					m_choices.Add(tablet.Button);
				}
				yield return WaitForChoice(timer);
			}
			else
			{
				yield return GetSenseiDelay();
				m_choice = UnityEngine.Random.Range(0, Spinner.Tablets.Length);
			}
			Spinner.Flip(m_choice, m_match.SpinAmount);
			while (!Spinner.IsFlipped)
			{
				yield return null;
			}
			int[] targets = new int[2] { m_match.Backward, m_match.Forward };
			if (targets[0] != targets[1] && Spaces[targets[0]].Alone.x > Spaces[targets[1]].Alone.x)
			{
				Array.Reverse(targets);
			}
			Color color = GetColor(seat, true);
			color.a = SpaceTint;
			foreach (int target in targets)
			{
				if (isPlayer)
				{
					Spaces[target].ShowLocal(color);
					m_choices.Add(Spaces[target].Button);
				}
				else
				{
					Spaces[target].ShowRemote(color);
				}
			}
			int space;
			if (isPlayer)
			{
				yield return WaitForChoice(timer);
				space = targets[m_choice];
			}
			else
			{
				yield return GetSenseiDelay();
				space = m_sensei.ChooseSpace();
			}
			LockCards(null);
			foreach (int target2 in targets)
			{
				Spaces[target2].ShowNormal();
			}
			Spaces[space].ShowRemote(Color.clear);
			Spinner.Sink();
			int oldSpace = m_match.GetSpace(seat);
			m_match.Move(space);
			Jump(seat, oldSpace);
			while (IsJumping)
			{
				yield return null;
			}
			m_portraits[seat].Show(mg_cj_FirePortrait.BATTLING);
			if (m_match.NeedsElement)
			{
				if (isPlayer)
				{
					ElementPanel.SetActive(true);
					m_choices.AddRange(ElementButtons);
					yield return WaitForChoice(timer);
					ElementPanel.SetActive(false);
					LockCards(null);
					m_match.ChooseElement((mg_cj_EElement)m_choice);
				}
				else
				{
					yield return GetSenseiDelay();
					m_match.ChooseElement(m_sensei.ChooseElement());
				}
			}
			timer.StopTimer();
		}

		private void Jump(int _seat, int _oldSpace)
		{
			mg_cj_FireSpace space = Spaces[m_match.GetSpace(_seat)];
			mg_cj_FirePenguin friend = m_penguins[1 - _seat];
			if (m_match.GetSpace(0) == m_match.GetSpace(1))
			{
				m_penguins[0].JumpTo(space.SharedFirst, space.Alone, true);
				m_penguins[1].JumpTo(space.SharedSecond, space.Alone, true);
				return;
			}
			m_penguins[_seat].JumpTo(space.Alone, null, false);
			if (m_match.GetSpace(1 - _seat) == _oldSpace)
			{
				friend.JumpTo(Spaces[_oldSpace].Alone, null, false);
			}
		}

		private IEnumerator PlayBattle()
		{
			mg_cj_Fighter player = m_match.GetFighter(mg_cj_FireMatch.PLAYER);
			mg_cj_Fighter foe = m_match.GetFighter(mg_cj_FireMatch.FOE);
			for (int i = 0; i < mg_cj_FireMatch.SEATS; i++)
			{
				m_portraits[i].Show(mg_cj_FirePortrait.BATTLING);
				if (m_match.IsDuel)
				{
					m_battleCards[i].ShowDuelFrame();
				}
				else
				{
					m_battleCards[i].ShowElementFrame(m_match.Element, i != mg_cj_FireMatch.PLAYER || m_match.HasElement(i, m_match.Element));
				}
				m_timers[i].StartTimer(m_config.FireBattleSeconds);
			}
			Status.Show(mg_cj_Text.Get(m_match.IsDuel ? "fire_battle_duel" : ("fire_battle_" + (int)m_match.Element)));
			for (int j = 0; j < m_cards.Length; j++)
			{
				if (m_cards[j] == null)
				{
					continue;
				}
				bool flag = m_match.CanPlay(mg_cj_FireMatch.PLAYER, m_cards[j].Card);
				m_cards[j].SetLocked(!flag);
				Arrows[j].gameObject.SetActive(flag);
				if (flag)
				{
					m_choices.Add(m_cards[j].Button);
				}
			}
			List<mg_cj_Button> buttons = new List<mg_cj_Button>(m_choices);
			float senseiTime = GetSenseiDelay();
			float time = 0f;
			bool foeReady = false;
			bool playerReady = false;
			mg_cj_HandCard picked = null;
			m_choice = -1;
			while (!playerReady || !foeReady)
			{
				if (!foeReady && time >= senseiTime)
				{
					foeReady = true;
					SenseiCard.ShowCard(foe.Hand[0], false);
					SenseiTimer.StopTimer();
				}
				if (!playerReady && PlayerTimer.IsUp)
				{
					Choose(UnityEngine.Random.Range(0, buttons.Count));
				}
				if (!playerReady && m_choice >= 0)
				{
					playerReady = true;
					picked = PickCard(buttons[m_choice].GetComponent<mg_cj_CardView>());
					PlayerCard.ShowCard(picked, true);
					PlayerTimer.StopTimer();
				}
				yield return null;
				time += Time.unscaledDeltaTime;
			}
			mg_cj_HandCard foePick = m_sensei.ChooseCard(picked);
			SenseiCard.ShowCard(foePick, false);
			player.Play(picked);
			foe.Play(foePick);
			while (!Status.IsDone)
			{
				yield return null;
			}
			Resolve();
			while (!Status.IsDone || !PlayerCard.IsDone || !SenseiCard.IsDone)
			{
				yield return null;
			}
			foreach (mg_cj_FireBattleCard card in m_battleCards)
			{
				card.Hide();
			}
			foreach (mg_cj_FireSpace space in Spaces)
			{
				space.ShowNormal();
			}
		}

		private mg_cj_HandCard PickCard(mg_cj_CardView _view)
		{
			mg_cj_HandCard card = _view.Card;
			m_cards[_view.Slot] = null;
			UnityEngine.Object.Destroy(_view.gameObject);
			LockCards(null);
			return card;
		}

		private void Resolve()
		{
			m_match.Judge();
			if (m_match.GetResult(mg_cj_FireMatch.PLAYER) == mg_cj_EFireResult.TIE)
			{
				m_audio.PlayClip(TieSound, TieVolume);
			}
			for (int i = 0; i < mg_cj_FireMatch.SEATS; i++)
			{
				mg_cj_EFireResult result = m_match.GetResult(i);
				m_battleCards[i].Resolve(result, m_match.IsDuel, m_match.Element, i == mg_cj_FireMatch.PLAYER);
				m_portraits[i].SetEnergy(m_match.GetEnergy(i));
				if (result == mg_cj_EFireResult.TIE)
				{
					m_portraits[i].Wait();
				}
				else
				{
					m_portraits[i].Show((result == mg_cj_EFireResult.LOSE) ? mg_cj_FirePortrait.OUCH : mg_cj_FirePortrait.HAPPY);
				}
			}
			Status.Show(mg_cj_Text.Get("fire_result_" + (int)m_match.GetResult(mg_cj_FireMatch.PLAYER)));
		}

		private IEnumerator PlayEnd()
		{
			int winner = m_match.WinnerSeat;
			m_penguins[1 - winner].gameObject.SetActive(false);
			m_portraits[1 - winner].SetPlace("2", mg_cj_Text.Get("fire_place_2"), true);
			m_portraits[winner].SetPlace("1", mg_cj_Text.Get("fire_place_1"), false);
			foreach (mg_cj_CardView card in m_cards)
			{
				if (card != null)
				{
					card.gameObject.SetActive(false);
				}
			}
			yield return 1f;
			m_audio.StopMusic();
			m_audio.PlayClip(WinSound, 1f);
			Scroll.Open(m_audio, winner == mg_cj_FireMatch.PLAYER);
			while (!Scroll.IsOpen)
			{
				yield return null;
			}
			m_choices.Add(Scroll.Button);
			yield return WaitForChoice(null);
			if (Finished != null)
			{
				Finished(winner == mg_cj_FireMatch.PLAYER);
			}
		}

		private IEnumerator WaitForChoice(mg_cj_FireTimer _timer)
		{
			m_choice = -1;
			while (m_choice < 0)
			{
				if (_timer != null && _timer.IsUp)
				{
					Choose(UnityEngine.Random.Range(0, m_choices.Count));
				}
				else
				{
					yield return null;
				}
			}
		}

		private void Choose(int _index)
		{
			m_choice = _index;
			SetFocus(-1);
			m_choices.Clear();
			foreach (mg_cj_Button arrow in Arrows)
			{
				arrow.gameObject.SetActive(false);
			}
		}

		private float GetSenseiDelay()
		{
			return UnityEngine.Random.Range(SenseiMinSeconds, SenseiMaxSeconds);
		}

		private Color GetColor(int _seat, bool _active)
		{
			if (_seat == mg_cj_FireMatch.PLAYER)
			{
				return _active ? PlayerColor : PlayerWaitColor;
			}
			return _active ? SenseiColor : SenseiWaitColor;
		}

		private void ShowActive()
		{
			for (int i = 0; i < mg_cj_FireMatch.SEATS; i++)
			{
				bool flag = i == m_match.ActiveSeat;
				m_penguins[i].ShowHighlight(GetColor(i, flag), flag);
				m_portraits[i].SetTurn(GetColor(i, flag), flag);
			}
		}

		private void SortPenguins()
		{
			((PlayerPenguin.Position.y >= SenseiPenguin.Position.y) ? PlayerPenguin : SenseiPenguin).transform.SetAsLastSibling();
		}

		private void LockCards(mg_cj_EElement? _element)
		{
			foreach (mg_cj_CardView card in m_cards)
			{
				if (card != null)
				{
					card.SetLocked(_element.HasValue && card.Card.Card.Element != _element.Value);
				}
			}
		}

		private void AddButton(mg_cj_Button _button)
		{
			_button.Clicked += OnClicked;
			_button.Hovered += OnHovered;
		}

		private void OnArrowClicked(mg_cj_Button _button)
		{
			mg_cj_CardView view = m_cards[Array.IndexOf(Arrows, _button)];
			if (view != null)
			{
				OnClicked(view.Button);
			}
		}

		private void OnClicked(mg_cj_Button _button)
		{
			int num = m_choices.IndexOf(_button);
			if (num >= 0)
			{
				m_audio.Play(mg_cj_ESound.CLICK);
				Choose(num);
			}
		}

		private void OnHovered(mg_cj_Button _button, bool _hovered)
		{
			int num = m_choices.IndexOf(_button);
			if (num < 0)
			{
				return;
			}
			if (_hovered)
			{
				if (m_focus >= 0 && m_focus != num)
				{
					m_choices[m_focus].SetHovered(false);
				}
				m_focus = num;
			}
			else if (m_focus == num)
			{
				m_focus = -1;
			}
			ShowHover(_button, _hovered);
		}

		private void ShowHover(mg_cj_Button _button, bool _hovered)
		{
			mg_cj_CardView view = Array.Find(m_cards, (mg_cj_CardView card) => card != null && card.Button == _button);
			if (view != null)
			{
				view.Over.SetActive(_hovered);
				Arrows[view.Slot].SetHovered(_hovered);
				return;
			}
			int num = Array.IndexOf(ElementButtons, _button);
			if (num >= 0)
			{
				LockCards(_hovered ? ((mg_cj_EElement?)num) : null);
				return;
			}
			int num2 = Array.FindIndex(Spaces, (mg_cj_FireSpace space) => space.Button == _button);
			if (num2 >= 0)
			{
				bool flag = _hovered && !m_match.IsDuelSpace(num2) && m_match.GetSpaceType(num2) != mg_cj_EFireSpace.CHOOSE;
				LockCards(flag ? ((mg_cj_EElement?)m_match.GetSpaceType(num2)) : null);
			}
		}

		private void SetFocus(int _index)
		{
			if (m_focus >= 0 && m_focus != _index)
			{
				m_choices[m_focus].SetHovered(false);
			}
			if (_index >= 0)
			{
				m_choices[_index].SetHovered(true);
			}
		}

		private void UpdateFocus()
		{
			if (m_choices.Count == 0)
			{
				return;
			}
			int num = (m_input.Move.x != 0) ? m_input.Move.x : (0 - m_input.Move.y);
			if (num != 0)
			{
				SetFocus((m_focus < 0) ? ((num > 0) ? 0 : (m_choices.Count - 1)) : ((m_focus + num + m_choices.Count) % m_choices.Count));
			}
			if (m_input.Submit && m_focus >= 0)
			{
				m_choices[m_focus].Click();
			}
		}
	}
}
