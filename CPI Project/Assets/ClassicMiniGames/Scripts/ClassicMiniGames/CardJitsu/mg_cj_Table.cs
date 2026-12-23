using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace CardJitsu
{
	public class mg_cj_Table : MonoBehaviour
	{
		private const float MOVE_TIME = 0.5f;

		private const float DEAL_DELAY = 0.1f;

		private const float FLIP_TIME = 0.25f;

		private const float NO_MOVE_TIME = 2f;

		private const float SCALE_HAND = 0.28f;

		private const float SCALE_PICK = 0.4f;

		private const float SCALE_FOE = 0.15f;

		private const float SPACE_HAND = 75f;

		private const float SPACE_FOE = 35f;

		private const float SPACE_WON = 15f;

		private const float SPACE_WON_COLUMN = 50f;

		private const int ELEMENT_COUNT = 3;

		public mg_cj_CardView CardPrefab;

		public RectTransform WonLayer;

		public RectTransform HandLayer;

		public mg_cj_BattleView Battle;

		public mg_cj_EffectsView Effects;

		public mg_cj_Clock Clock;

		public mg_cj_HelpPanel Help;

		public TextMeshProUGUI FoeName;

		public TextMeshProUGUI PlayerName;

		public TextMeshProUGUI Message;

		public TextMeshProUGUI MessageOutline;

		public Vector2 DealPosition;

		public Vector2[] HandPositions;

		public Vector2[] PickPositions;

		public Vector2[] WonPositions;

		public Vector2[] FinalPositions;

		private readonly mg_cj_Routine m_routine = new mg_cj_Routine();

		private readonly List<mg_cj_CardView> m_views = new List<mg_cj_CardView>();

		private readonly mg_cj_CardView[] m_picks = new mg_cj_CardView[2];

		private mg_cj_Match m_match;

		private mg_cj_IOpponent m_opponent;

		private mg_cj_Config m_config;

		private mg_cj_Audio m_audio;

		private mg_cj_Input m_input;

		private mg_cj_CardView m_focus;

		private bool m_choosing;

		private bool m_noMove;

		public event Action<bool> Finished;

		public void Begin(mg_cj_Match _match, mg_cj_IOpponent _opponent, mg_cj_Config _config, mg_cj_Audio _audio, mg_cj_Input _input, mg_cj_Look _foe, mg_cj_Look _player, string _foeName, string _playerName)
		{
			End();
			m_match = _match;
			m_opponent = _opponent;
			m_config = _config;
			m_audio = _audio;
			m_input = _input;
			FoeName.text = _foeName;
			PlayerName.text = _playerName;
			ShowMessage(string.Empty);
			m_noMove = false;
			Clock.StopTimer();
			Battle.Init(_audio, _foe, _player);
			base.gameObject.SetActive(true);
			m_routine.Start(Play());
		}

		public void End()
		{
			m_routine.Stop();
			m_choosing = false;
			m_focus = null;
			Battle.Clear();
			Battle.Unload();
			Effects.Clear();
			foreach (mg_cj_CardView view in m_views)
			{
				UnityEngine.Object.Destroy(view.gameObject);
			}
			m_views.Clear();
			m_picks[0] = null;
			m_picks[1] = null;
			base.gameObject.SetActive(false);
		}

		public void Tick(float _deltaTime)
		{
			Help.Device = m_input.Device;
			if (m_input.Help)
			{
				Help.Toggle();
			}
			Help.Tick(_deltaTime);
			Clock.Tick(_deltaTime);
			Battle.Tick(_deltaTime);
			Effects.Tick(_deltaTime);
			for (int num = m_views.Count - 1; num >= 0; num--)
			{
				m_views[num].Tick(_deltaTime);
				if (m_views[num].IsGone)
				{
					UnityEngine.Object.Destroy(m_views[num].gameObject);
					m_views.RemoveAt(num);
				}
			}
			if (m_choosing)
			{
				UpdateFocus();
			}
			m_routine.Tick(_deltaTime);
		}

		private IEnumerator Play()
		{
			Battle.PlayWalk();
			while (!Battle.IsDone)
			{
				yield return null;
			}
			Battle.PlayAmbient();
			while (!m_match.IsOver)
			{
				yield return Deal();
				int stuck = FindStuckSeat();
				if (stuck != mg_cj_Rules.TIE)
				{
					LockHand();
					yield return NO_MOVE_TIME;
					m_noMove = true;
					m_match.Forfeit(stuck);
					break;
				}
				yield return Choose();
				yield return Judge();
			}
			yield return ShowWinner();
			if (Finished != null)
			{
				Finished(m_match.WinnerSeat == mg_cj_Match.PLAYER);
			}
		}

		private IEnumerator Deal()
		{
			List<mg_cj_HandCard> foeCards = m_match.Deal(mg_cj_Match.FOE, m_config.HandSize);
			List<mg_cj_HandCard> playerCards = m_match.Deal(mg_cj_Match.PLAYER, m_config.HandSize);
			for (int i = 0; i < Mathf.Max(foeCards.Count, playerCards.Count); i++)
			{
				if (i < foeCards.Count)
				{
					AddToHand(foeCards[i], mg_cj_Match.FOE);
				}
				if (i < playerCards.Count)
				{
					AddToHand(playerCards[i], mg_cj_Match.PLAYER);
				}
				yield return DEAL_DELAY;
			}
			yield return WaitForCards();
		}

		private IEnumerator Choose()
		{
			mg_cj_Fighter foe = m_match.GetFighter(mg_cj_Match.FOE);
			mg_cj_Fighter player = m_match.GetFighter(mg_cj_Match.PLAYER);
			m_opponent.BeginTurn(m_match, mg_cj_Match.FOE);
			LockHand();
			m_choosing = true;
			Clock.StartTimer(m_config.TurnSeconds);
			while (player.Pick == null)
			{
				if (Clock.IsUp)
				{
					Pick(FindView(player.Hand.Find((mg_cj_HandCard card) => m_match.CanPlay(mg_cj_Match.PLAYER, card))));
				}
				else
				{
					yield return null;
				}
			}
			mg_cj_HandCard foePick;
			while (!m_opponent.TryGetPick(out foePick))
			{
				yield return null;
			}
			foe.Play(foePick);
			mg_cj_CardView view = FindView(foePick);
			view.SetScale(SCALE_PICK);
			MoveToPick(view, mg_cj_Match.FOE);
			yield return WaitForCards();
		}

		private IEnumerator Judge()
		{
			yield return 1f;
			m_picks[mg_cj_Match.FOE].Flip(FLIP_TIME);
			yield return WaitForCards();
			yield return 0.5f;
			mg_cj_CardView[] picks = new mg_cj_CardView[2] { m_picks[0], m_picks[1] };
			bool sameElement = mg_cj_Powers.Change(picks[1].Card.Card.Power, picks[0].Card.Card.Element) == mg_cj_Powers.Change(picks[0].Card.Card.Power, picks[1].Card.Card.Element);
			int winner = m_match.Judge();
			yield return Effects.PlayBefore(m_match.Effects, winner, sameElement);
			for (int i = 0; i < picks.Length; i++)
			{
				if (i != winner)
				{
					picks[i].Explode();
					m_audio.Play(mg_cj_ESound.CARD_DESTROYED);
				}
				m_picks[i] = null;
			}
			yield return Effects.PlayAfter(m_match.Effects, OnDiscard);
			ArrangeWon(mg_cj_Match.FOE);
			ArrangeWon(mg_cj_Match.PLAYER);
			if (winner == mg_cj_Rules.TIE)
			{
				Battle.PlayTie(true);
			}
			else
			{
				Battle.PlayAttack(picks[winner].Card.Card, winner);
			}
			while (!Battle.IsDone)
			{
				yield return null;
			}
			Battle.PlayAmbient();
		}

		private IEnumerator ShowWinner()
		{
			int winner = m_match.WinnerSeat;
			m_audio.StopMusic();
			m_audio.Play(mg_cj_ESound.MATCH_END);
			for (int i = 0; i < m_match.WinningSet.Count; i++)
			{
				mg_cj_CardView view = FindView(m_match.WinningSet[i]);
				view.transform.SetAsLastSibling();
				view.MoveTo(new Vector2(FinalPositions[winner].x + SPACE_WON_COLUMN * i, FinalPositions[winner].y), MOVE_TIME);
			}
			yield return 1.5f;
			string text = ((winner == mg_cj_Match.PLAYER) ? PlayerName.text : FoeName.text) + " " + mg_cj_Text.Get("win");
			if (m_noMove)
			{
				text = mg_cj_Text.Get("sudden_death", (winner == mg_cj_Match.PLAYER) ? FoeName.text : PlayerName.text) + "\n" + text;
			}
			ShowMessage(text);
			Battle.PlayTie(false);
			yield return 3f;
		}

		private IEnumerator WaitForCards()
		{
			while (m_views.Exists((mg_cj_CardView view) => view.IsBusy))
			{
				yield return null;
			}
		}

		private void AddToHand(mg_cj_HandCard _card, int _seat)
		{
			bool flag = _seat == mg_cj_Match.PLAYER;
			mg_cj_CardView view = UnityEngine.Object.Instantiate(CardPrefab, HandLayer, false);
			view.Init(_card, DealPosition, flag ? SCALE_HAND : SCALE_FOE);
			view.Slot = FindSlot(_seat);
			Battle.Preload(_card.Card);
			if (flag)
			{
				view.ShowFront();
				view.Button.Clicked += OnCardClicked;
				view.Button.Hovered += OnCardHovered;
			}
			m_views.Add(view);
			Vector2 position = HandPositions[_seat];
			position.x += flag ? ((0f - SPACE_HAND) * (view.Slot + 1)) : (SPACE_FOE * view.Slot);
			view.MoveTo(position, MOVE_TIME);
		}

		private int FindSlot(int _seat)
		{
			int slot = 0;
			while (m_views.Exists((mg_cj_CardView view) => view.Slot == slot && m_match.GetFighter(_seat).Hand.Contains(view.Card)))
			{
				slot++;
			}
			return slot;
		}

		private void ArrangeWon(int _seat)
		{
			int[] counts = new int[ELEMENT_COUNT];
			foreach (mg_cj_HandCard card in m_match.GetFighter(_seat).Won)
			{
				mg_cj_CardView view = FindView(card);
				int element = (int)card.Card.Element;
				counts[element]++;
				view.transform.SetParent(WonLayer, true);
				view.transform.SetAsFirstSibling();
				view.ShowThumbnail();
				Vector2 position = WonPositions[_seat];
				position.x += SPACE_WON_COLUMN * element;
				position.y += SPACE_WON * counts[element];
				view.MoveTo(position, MOVE_TIME);
			}
		}

		private void OnDiscard(mg_cj_Effect _effect)
		{
			if (_effect.Discarded != null)
			{
				FindView(_effect.Discarded).Explode();
				m_audio.Play(mg_cj_ESound.CARD_DESTROYED);
			}
		}

		private int FindStuckSeat()
		{
			if (!m_match.HasMove(mg_cj_Match.PLAYER))
			{
				return mg_cj_Match.PLAYER;
			}
			return m_match.HasMove(mg_cj_Match.FOE) ? mg_cj_Rules.TIE : mg_cj_Match.FOE;
		}

		private void LockHand()
		{
			foreach (mg_cj_HandCard card in m_match.GetFighter(mg_cj_Match.PLAYER).Hand)
			{
				FindView(card).SetLocked(!m_match.CanPlay(mg_cj_Match.PLAYER, card));
			}
		}

		private void Pick(mg_cj_CardView _view)
		{
			if (!m_choosing || !m_match.CanPlay(mg_cj_Match.PLAYER, _view.Card) || !m_match.GetFighter(mg_cj_Match.PLAYER).Play(_view.Card))
			{
				return;
			}
			m_choosing = false;
			m_focus = null;
			Clock.StopTimer();
			foreach (mg_cj_CardView view in m_views)
			{
				view.SetOver(false);
				view.SetLocked(false);
			}
			m_audio.Play(mg_cj_ESound.CLICK);
			_view.SetScale(SCALE_PICK);
			MoveToPick(_view, mg_cj_Match.PLAYER);
			m_opponent.OnFoePicked(_view.Card);
		}

		private void MoveToPick(mg_cj_CardView _view, int _seat)
		{
			m_picks[_seat] = _view;
			_view.transform.SetAsLastSibling();
			_view.MoveTo(PickPositions[_seat], MOVE_TIME);
		}

		private void OnCardClicked(mg_cj_Button _button)
		{
			Pick(_button.GetComponent<mg_cj_CardView>());
		}

		private void OnCardHovered(mg_cj_Button _button, bool _hovered)
		{
			if (!m_choosing || m_input.Device == mg_cj_EDevice.PAD)
			{
				return;
			}
			mg_cj_CardView component = _button.GetComponent<mg_cj_CardView>();
			if (_hovered && m_match.CanPlay(mg_cj_Match.PLAYER, component.Card))
			{
				SetFocus(component);
			}
			else if (m_focus == component)
			{
				SetFocus(null);
			}
		}

		private void UpdateFocus()
		{
			if (m_input.Move.x != 0)
			{
				List<mg_cj_CardView> list = m_views.FindAll((mg_cj_CardView view) => m_match.GetFighter(mg_cj_Match.PLAYER).Hand.Contains(view.Card) && m_match.CanPlay(mg_cj_Match.PLAYER, view.Card));
				list.Sort((mg_cj_CardView a, mg_cj_CardView b) => b.Slot.CompareTo(a.Slot));
				int num = list.IndexOf(m_focus);
				num = (num < 0) ? ((m_input.Move.x > 0) ? 0 : (list.Count - 1)) : ((num + m_input.Move.x + list.Count) % list.Count);
				SetFocus(list[num]);
			}
			if (m_input.Submit && m_focus != null)
			{
				Pick(m_focus);
			}
		}

		private void SetFocus(mg_cj_CardView _view)
		{
			if (m_focus == _view)
			{
				return;
			}
			if (m_focus != null)
			{
				m_focus.SetOver(false);
			}
			m_focus = _view;
			if (m_focus != null)
			{
				m_focus.SetOver(true);
			}
		}

		private mg_cj_CardView FindView(mg_cj_HandCard _card)
		{
			return m_views.Find((mg_cj_CardView view) => view.Card == _card);
		}

		private void ShowMessage(string _text)
		{
			Message.text = _text;
			MessageOutline.text = _text;
		}
	}
}
