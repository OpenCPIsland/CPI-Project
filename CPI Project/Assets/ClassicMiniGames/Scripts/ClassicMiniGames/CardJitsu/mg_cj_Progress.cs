using System.Collections.Generic;
using ClubPenguin.Classic;

namespace CardJitsu
{
	public class mg_cj_Progress
	{
		private const string CARDS_ID = "mg_CardJitsuCards";

		private const string MATCHES_ID = "mg_CardJitsuMatches";

		private const string DAYS_ID = "mg_CardJitsuDays";

		private const int CARD_GROUP = 200;

		private const int MATCH_GROUP = 250;

		private const int DOUBLE_XP = MATCH_GROUP * 2;

		private const int WIPE = MATCH_GROUP * 4;

		private const int DAILY = MATCH_GROUP * 6;

		private const int FIRE = MATCH_GROUP * 8;

		private const int WATER = MATCH_GROUP * 12;

		private const int DAY_GROUP = 250;

		private const int CARD_SLOTS = 50;

		private const int MAX_SAVED = 256;

		private class WaitingMatch
		{
			public bool Won;

			public bool DoubleXp;

			public mg_cj_EMode Mode;
		}

		private class Request
		{
			public string GameId;

			public List<int> Ids;

			public System.Action<List<int>> OnLoaded;
		}

		private readonly mg_cj_Config m_config;

		private readonly mg_cj_CardList m_cards;

		private readonly System.Random m_random;

		private readonly HashSet<int> m_owned = new HashSet<int>();

		private readonly List<Request> m_failed = new List<Request>();

		private readonly List<WaitingMatch> m_waiting = new List<WaitingMatch>();

		private readonly List<mg_cj_Card> m_waitingCards = new List<mg_cj_Card>();

		private readonly HashSet<int> m_loadedCards = new HashSet<int>();

		private int[] m_savedCards;

		private mg_cj_Record m_record = new mg_cj_Record();

		private bool m_saveLoaded;

		private int m_lastDay = -1;

		private bool m_wipeWaiting;

		private float m_retryTime;

		private int m_pending;

		public bool IsLoaded
		{
			get;
			private set;
		}

		public int Xp
		{
			get
			{
				int num = m_config.DoubleDayMultiplier - 1;
				int num2 = 0;
				int num3 = 0;
				foreach (mg_cj_EMode mode in System.Enum.GetValues(typeof(mg_cj_EMode)))
				{
					num2 += (m_record.GetWins(mode) + m_record.GetDoubleXpWins(mode) * num) * m_config.GetWinMultiplier(mode);
					num3 += (m_record.GetLosses(mode) + m_record.GetDoubleXpLosses(mode) * num) * m_config.GetLossMultiplier(mode);
				}
				return num2 * m_config.XpWin + num3 * m_config.XpLoss + m_record.DailyVisits * m_config.XpDaily;
			}
		}

		public int Level
		{
			get
			{
				return m_config.GetLevel(Xp);
			}
		}

		public int Belt
		{
			get
			{
				return m_config.GetBelt(Level, HasAllCards);
			}
		}

		public int OwnedCount
		{
			get
			{
				return m_owned.Count;
			}
		}

		public mg_cj_Record Record
		{
			get
			{
				return m_record;
			}
		}

		public bool HasAllCards
		{
			get
			{
				return m_owned.Count >= m_cards.Cards.Length;
			}
		}

		public bool CanWipe
		{
			get
			{
				return Xp > 0 || m_owned.Count > m_cards.StarterDeck.Length;
			}
		}

		public bool HasDailyReward
		{
			get
			{
				return m_saveLoaded && Today > m_lastDay;
			}
		}

		public bool HasDailyTime
		{
			get
			{
				return m_saveLoaded;
			}
		}

		private static int Today
		{
			get
			{
				return System.Math.Max(0, (System.DateTime.UtcNow.Date - mg_cj_Constants.FIRST_DAY).Days);
			}
		}

		public mg_cj_Progress(mg_cj_Config _config, mg_cj_CardList _cards, System.Random _random)
		{
			m_config = _config;
			m_cards = _cards;
			m_random = _random;
			AddStarterDeck();
		}

		public void Load()
		{
			LoadMatches(0, new mg_cj_Record());
		}

		public void Wipe()
		{
			m_owned.Clear();
			AddStarterDeck();
			m_waiting.Clear();
			m_waitingCards.Clear();
			if (m_saveLoaded)
			{
				SaveWipe();
				return;
			}
			m_record = new mg_cj_Record();
			m_wipeWaiting = true;
		}

		private void AddStarterDeck()
		{
			foreach (int id in m_cards.StarterDeck)
			{
				m_owned.Add(id);
			}
		}

		public List<mg_cj_Card> GetDeck()
		{
			List<mg_cj_Card> list = new List<mg_cj_Card>();
			foreach (mg_cj_Card card in m_cards.Cards)
			{
				if (m_owned.Contains(card.Id))
				{
					list.Add(card);
				}
			}
			return list;
		}

		public bool Owns(int _id)
		{
			return m_owned.Contains(_id);
		}

		public mg_cj_LevelReward FinishMatch(bool _won, bool _doubleXp, mg_cj_EMode _mode)
		{
			mg_cj_LevelReward reward = StartReward(m_config.GetMatchXp(_won, _doubleXp, _mode));
			SaveMatch(_won, _doubleXp, _mode);
			FinishReward(reward);
			return reward;
		}

		public mg_cj_LevelReward ClaimDailyReward()
		{
			mg_cj_LevelReward reward = StartReward(m_config.XpDaily);
			SaveDay();
			FinishReward(reward);
			return reward;
		}

		private mg_cj_LevelReward StartReward(int _xp)
		{
			mg_cj_LevelReward reward = new mg_cj_LevelReward();
			reward.Xp = _xp;
			reward.OldLevel = Level;
			reward.OldBelt = Belt;
			return reward;
		}

		private void FinishReward(mg_cj_LevelReward reward)
		{
			reward.NewLevel = Level;
			for (int i = reward.OldLevel; i < reward.NewLevel; i++)
			{
				AddCards(reward.Cards);
			}
			reward.NewBelt = Belt;
			SaveCards(reward.Cards);
		}

		private void AddCards(List<mg_cj_Card> _rewards)
		{
			List<mg_cj_Card> list = new List<mg_cj_Card>();
			foreach (mg_cj_Card card in m_cards.Cards)
			{
				if (!m_owned.Contains(card.Id))
				{
					list.Add(card);
				}
			}
			int num = 0;
			for (int i = 0; i < m_config.CardsPerLevel; i++)
			{
				if (num >= m_config.MaxPowerCardsPerLevel && list.Exists((mg_cj_Card card) => !card.IsPower))
				{
					list.RemoveAll((mg_cj_Card card) => card.IsPower);
				}
				if (list.Count == 0)
				{
					break;
				}
				int index = m_random.Next(list.Count);
				mg_cj_Card card2 = list[index];
				list.RemoveAt(index);
				m_owned.Add(card2.Id);
				_rewards.Add(card2);
				if (card2.IsPower)
				{
					num++;
				}
			}
		}

		public void Tick(float _deltaTime)
		{
			if (m_failed.Count == 0)
			{
				m_retryTime = 0f;
				return;
			}
			m_retryTime += _deltaTime;
			if (m_retryTime >= mg_cj_Constants.SAVE_RETRY_TIME)
			{
				RetryFailed();
			}
		}

		public void RetryFailed()
		{
			m_retryTime = 0f;
			List<Request> list = new List<Request>(m_failed);
			m_failed.Clear();
			foreach (Request request in list)
			{
				Send(request);
			}
		}

		private void Send(string _gameId, List<int> _ids, System.Action<List<int>> _onLoaded)
		{
			Request request = new Request();
			request.GameId = _gameId;
			request.Ids = _ids;
			request.OnLoaded = _onLoaded;
			Send(request);
		}

		private void Send(Request _request)
		{
			ClassicMiniGames.SyncMinigameProgress(_request.GameId, _request.Ids, delegate(List<int> _ids)
			{
				if (_ids == null)
				{
					m_failed.Add(_request);
					IsLoaded |= _request.OnLoaded != null;
				}
				else if (_request.OnLoaded != null)
				{
					_request.OnLoaded(_ids);
				}
			});
		}

		private void LoadMatches(int _group, mg_cj_Record _record)
		{
			Send(MATCHES_ID + _group, new List<int>(), delegate(List<int> _ids)
			{
				if (_ids.Count == 0)
				{
					LoadDays(Today / DAY_GROUP, _record);
					return;
				}
				foreach (int id in _ids)
				{
					int match = _group * MATCH_GROUP + id % DOUBLE_XP / 2;
					bool flag = id % 2 == 1;
					if (id >= WATER)
					{
						_record.Add(match, flag, id >= WATER + DOUBLE_XP, mg_cj_EMode.WATER);
					}
					else if (id >= FIRE)
					{
						_record.Add(match, flag, id >= FIRE + DOUBLE_XP, mg_cj_EMode.FIRE);
					}
					else if (id >= DAILY)
					{
						_record.AddDaily(match);
					}
					else if (id >= WIPE)
					{
						_record.AddWipe(match, flag);
					}
					else
					{
						_record.Add(match, flag, id >= DOUBLE_XP, mg_cj_EMode.NORMAL);
					}
				}
				_record.Count();
				LoadMatches(_group + 1, _record);
			});
		}

		private void LoadDays(int _group, mg_cj_Record _record)
		{
			Send(DAYS_ID + _group, new List<int>(), delegate(List<int> _ids)
			{
				foreach (int id in _ids)
				{
					m_lastDay = System.Math.Max(m_lastDay, _group * DAY_GROUP + id);
				}
				LoadAllCards(_record);
			});
		}

		private void LoadAllCards(mg_cj_Record _record)
		{
			int num = 0;
			foreach (mg_cj_Card card in m_cards.Cards)
			{
				num = System.Math.Max(num, card.Id / CARD_GROUP + 1);
			}
			m_savedCards = new int[num];
			m_pending = num;
			for (int i = 0; i < num; i++)
			{
				LoadCards(i, _record);
			}
		}

		private void LoadCards(int _group, mg_cj_Record _record)
		{
			Send(GetCardsId(_group, _record), new List<int>(), delegate(List<int> _ids)
			{
				m_savedCards[_group] = _ids.Count;
				foreach (int id in _ids)
				{
					int num = _group * CARD_GROUP + id % CARD_GROUP;
					if (id / CARD_GROUP == _record.CardSlot && m_cards.Get(num) != null)
					{
						m_loadedCards.Add(num);
					}
				}
				m_pending--;
				if (m_pending == 0)
				{
					SaveLoaded(_record);
				}
			});
		}

		private void SaveLoaded(mg_cj_Record _record)
		{
			m_record = _record;
			m_saveLoaded = true;
			if (m_wipeWaiting)
			{
				SaveWipe();
			}
			else
			{
				m_owned.UnionWith(m_loadedCards);
			}
			foreach (WaitingMatch match in m_waiting)
			{
				SaveMatch(match.Won, match.DoubleXp, match.Mode);
			}
			SaveCards(m_waitingCards);
			m_waiting.Clear();
			m_waitingCards.Clear();
			IsLoaded = true;
		}

		private static string GetCardsId(int _group, mg_cj_Record _record)
		{
			return CARDS_ID + _group + ((_record.CardBlock > 0) ? ("_" + _record.CardBlock) : string.Empty);
		}

		private void SaveCards(List<mg_cj_Card> _cards)
		{
			if (!m_saveLoaded)
			{
				m_waitingCards.AddRange(_cards);
				return;
			}
			Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
			foreach (mg_cj_Card card in _cards)
			{
				int key = card.Id / CARD_GROUP;
				if (!dictionary.ContainsKey(key))
				{
					dictionary[key] = new List<int>();
				}
				dictionary[key].Add(m_record.CardSlot * CARD_GROUP + card.Id % CARD_GROUP);
				m_savedCards[key]++;
			}
			foreach (KeyValuePair<int, List<int>> item in dictionary)
			{
				Send(GetCardsId(item.Key, m_record), item.Value, null);
			}
		}

		private void SaveMatch(bool _won, bool _doubleXp, mg_cj_EMode _mode)
		{
			int nextMatch = m_record.NextMatch;
			m_record.Add(nextMatch, _won, _doubleXp, _mode);
			m_record.Count();
			if (m_saveLoaded)
			{
				SendMatch(nextMatch, (_won ? 1 : 0) + (_doubleXp ? DOUBLE_XP : 0) + GetModeId(_mode));
			}
			else
			{
				WaitingMatch waitingMatch = new WaitingMatch();
				waitingMatch.Won = _won;
				waitingMatch.DoubleXp = _doubleXp;
				waitingMatch.Mode = _mode;
				m_waiting.Add(waitingMatch);
			}
		}

		private static int GetModeId(mg_cj_EMode _mode)
		{
			switch (_mode)
			{
			case mg_cj_EMode.FIRE:
				return FIRE;
			case mg_cj_EMode.WATER:
				return WATER;
			default:
				return 0;
			}
		}

		private void SaveDay()
		{
			m_lastDay = Today;
			List<int> list = new List<int>();
			list.Add(m_lastDay % DAY_GROUP);
			Send(DAYS_ID + m_lastDay / DAY_GROUP, list, null);
			int nextMatch = m_record.NextMatch;
			m_record.AddDaily(nextMatch);
			m_record.Count();
			SendMatch(nextMatch, DAILY);
		}

		private void SaveWipe()
		{
			bool flag = m_record.CardSlot == CARD_SLOTS - 1;
			foreach (int count in m_savedCards)
			{
				flag |= count > MAX_SAVED - CARD_GROUP;
			}
			if (flag)
			{
				System.Array.Clear(m_savedCards, 0, m_savedCards.Length);
			}
			int nextMatch = m_record.NextMatch;
			m_record.AddWipe(nextMatch, flag);
			m_record.Count();
			SendMatch(nextMatch, WIPE + (flag ? 1 : 0));
		}

		private void SendMatch(int _match, int _result)
		{
			List<int> list = new List<int>();
			list.Add(_match % MATCH_GROUP * 2 + _result);
			Send(MATCHES_ID + _match / MATCH_GROUP, list, null);
		}
	}
}
