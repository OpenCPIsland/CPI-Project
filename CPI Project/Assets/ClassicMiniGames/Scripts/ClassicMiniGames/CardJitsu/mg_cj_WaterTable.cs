using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CardJitsu
{
	public class mg_cj_WaterTable : MonoBehaviour
	{
		private const float FRAME_TIME = 1f / 24f;

		private const int LAUNCH_DISTANCE = mg_cj_WaterMatch.HIDDEN_ROWS - 1;

		private const float REACH = 1f;

		[Header("Board")]
		public mg_cj_WaterCell CellPrefab;

		public RectTransform RowLayer;

		public Vector2 Origin;

		public Vector2 RowStep;

		public Vector2 ColumnStep;

		public Vector2 CellCenter;

		public mg_cj_WaterArea Area;

		[Header("Characters")]
		public mg_cj_WaterPenguin PlayerPenguin;

		public mg_cj_WaterPenguin SenseiPenguin;

		public RectTransform JumpLayer;

		public AudioClip FallSound;

		[Range(0f, 1f)]
		public float FallVolume = 0.4f;

		[Header("Scenery")]
		public mg_cj_Clip[] Scenery;

		public mg_cj_WaterLauncher[] Launchers;

		public mg_cj_WaterGong Gong;

		[Header("Effects")]
		public mg_cj_WaterPoof[] Poofs;

		public mg_cj_WaterBurst[] Bursts;

		[Header("Panels")]
		public mg_cj_WaterHand Hand;

		public mg_cj_WaterStart StartPanel;

		public mg_cj_FireScroll Scroll;

		private readonly mg_cj_Routine m_routine = new mg_cj_Routine();

		private readonly List<mg_cj_WaterRow> m_rows = new List<mg_cj_WaterRow>();

		private readonly List<mg_cj_WaterRow> m_dropping = new List<mg_cj_WaterRow>();

		private readonly List<mg_cj_WaterRow> m_unused = new List<mg_cj_WaterRow>();

		private mg_cj_WaterPenguin[] m_penguins;

		private mg_cj_WaterMatch m_match;

		private mg_cj_WaterSensei m_sensei;

		private mg_cj_Config m_config;

		private mg_cj_Audio m_audio;

		private mg_cj_Input m_input;

		private mg_cj_WaterStack m_focus;

		private Vector2? m_pointer;

		private Vector2Int m_aim;

		private bool m_aiming;

		private bool m_moving;

		private bool m_continue;

		private float m_progress;

		private float m_frameTime;

		private int m_poof;

		private int m_burst;

		public event Action<bool> Finished;

		public void Begin(mg_cj_WaterMatch _match, mg_cj_WaterSensei _sensei, mg_cj_Config _config, mg_cj_Audio _audio, mg_cj_Input _input, mg_cj_Look _foe, mg_cj_Look _player)
		{
			m_match = _match;
			m_sensei = _sensei;
			m_config = _config;
			m_audio = _audio;
			m_input = _input;
			m_penguins = new mg_cj_WaterPenguin[mg_cj_WaterMatch.SEATS] { SenseiPenguin, PlayerPenguin };
			foreach (mg_cj_Clip clip in Scenery)
			{
				clip.Init(_audio);
				clip.Begin();
			}
			foreach (mg_cj_WaterLauncher launcher in Launchers)
			{
				launcher.Init(_audio);
			}
			foreach (mg_cj_WaterPoof poof in Poofs)
			{
				poof.Init(_audio);
			}
			foreach (mg_cj_WaterBurst burst in Bursts)
			{
				burst.Init(_audio);
			}
			Gong.Init(_audio);
			for (int i = _match.RowCount - 1; i >= 0; i--)
			{
				AddRow(_match.GetRow(i));
			}
			PlaceRows();
			mg_cj_Look[] looks = new mg_cj_Look[mg_cj_WaterMatch.SEATS] { _foe, _player };
			for (int j = 0; j < mg_cj_WaterMatch.SEATS; j++)
			{
				m_penguins[j].Init(_audio, looks[j].Color);
				m_penguins[j].PlaceOn(GetCell(_match.GetStone(j)).Slot);
			}
			Area.Moved += OnPointerMoved;
			Area.Pressed += OnPointerPressed;
			Area.Exited += OnPointerExited;
			Hand.Selected += OnCardSelected;
			Hand.Lost += OnCardLost;
			Hand.Begin(() => _match.Draw(mg_cj_WaterMatch.PLAYER), delegate(mg_cj_HandCard _card)
			{
				_match.Discard(mg_cj_WaterMatch.PLAYER, _card);
			}, _config.WaterCardSeconds);
			Scroll.Win.Button.Clicked += OnContinue;
			Scroll.Lose.Button.Clicked += OnContinue;
			Scroll.Close();
			StartPanel.Begin(_audio, _config.WaterStartSeconds);
			m_routine.Start(Play());
		}

		public void Tick(float _deltaTime)
		{
			if (m_moving)
			{
				m_progress += _deltaTime / m_config.WaterRowSeconds;
				while (m_progress >= 1f)
				{
					m_progress -= 1f;
					NextRow();
				}
			}
			PlaceRows();
			SenseiPenguin.UpdateJump(_deltaTime);
			bool isJumping = PlayerPenguin.IsJumping;
			PlayerPenguin.UpdateJump(_deltaTime);
			if (isJumping && !PlayerPenguin.IsJumping && Hand.Card != null)
			{
				PlayerPenguin.Summon(Hand.Card.Card.Element);
			}
			Hand.Tick(_deltaTime, m_moving);
			m_frameTime += _deltaTime;
			while (m_frameTime >= FRAME_TIME)
			{
				m_frameTime -= FRAME_TIME;
				TickFrame();
			}
			if (m_moving)
			{
				if (m_sensei.Tick(_deltaTime, m_config.HandSize) && !SenseiPenguin.IsJumping)
				{
					Act(mg_cj_WaterMatch.FOE, m_sensei.Target, m_sensei.Card);
				}
				UpdateInput();
			}
			UpdateLight();
			m_routine.Tick(_deltaTime);
		}

		private void TickFrame()
		{
			foreach (mg_cj_Clip clip in Scenery)
			{
				clip.Tick();
			}
			foreach (mg_cj_WaterLauncher launcher in Launchers)
			{
				launcher.Tick();
			}
			foreach (mg_cj_WaterRow row in m_rows)
			{
				if (row.Distance >= mg_cj_WaterMatch.HIDDEN_ROWS)
				{
					row.Tick();
				}
			}
			for (int i = m_dropping.Count - 1; i >= 0; i--)
			{
				m_dropping[i].Tick();
				if (!m_dropping[i].IsDropping)
				{
					FinishDrop(m_dropping[i]);
					m_dropping.RemoveAt(i);
				}
			}
			foreach (mg_cj_WaterPenguin penguin in m_penguins)
			{
				penguin.Tick();
			}
			foreach (mg_cj_WaterPoof poof in Poofs)
			{
				poof.Tick();
			}
			foreach (mg_cj_WaterBurst burst in Bursts)
			{
				burst.Tick();
			}
			Gong.Tick();
			StartPanel.TickFrame();
			Scroll.Tick();
		}

		private IEnumerator Play()
		{
			while (!StartPanel.IsDone)
			{
				yield return null;
				StartPanel.Tick(Time.unscaledDeltaTime);
			}
			Launch();
			m_moving = true;
			while (!m_match.IsOver)
			{
				yield return null;
			}
			Hand.Disable();
			m_pointer = null;
			m_aiming = false;
			if (m_match.HasFallen(mg_cj_WaterMatch.PLAYER))
			{
				while (m_dropping.Count > 0)
				{
					yield return null;
				}
				m_moving = false;
			}
			else
			{
				m_moving = false;
				yield return PlayGong(m_match.WinnerSeat);
			}
			m_audio.StopMusic();
			yield return PlayEnd(m_match.WinnerSeat == mg_cj_WaterMatch.PLAYER);
		}

		private IEnumerator PlayGong(int _seat)
		{
			mg_cj_WaterPenguin penguin = m_penguins[_seat];
			while (penguin.IsJumping)
			{
				yield return null;
			}
			penguin.JumpTo(JumpLayer, GetPosition(m_match.GetStone(_seat)), () => Gong.Position, Gong.Slot);
			while (penguin.IsJumping)
			{
				yield return null;
			}
			penguin.Celebrate();
			while (!penguin.HasKicked)
			{
				yield return null;
			}
			Gong.Kick();
			while (!penguin.HasCelebrated)
			{
				yield return null;
			}
			Gong.StartWave();
			while (!Gong.IsDone)
			{
				if (Gong.FloodedRows > 0)
				{
					Flood(Gong.FloodedRows);
				}
				yield return null;
			}
		}

		private void Flood(int _rows)
		{
			foreach (mg_cj_WaterLauncher launcher in Launchers)
			{
				launcher.Opening.SetActive(false);
			}
			foreach (mg_cj_WaterRow row in m_rows)
			{
				if (row.Distance < mg_cj_WaterMatch.HIDDEN_ROWS + _rows)
				{
					row.SetVisible(false);
				}
			}
		}

		private IEnumerator PlayEnd(bool _won)
		{
			Scroll.Open(m_audio, _won);
			while (!Scroll.IsOpen)
			{
				yield return null;
			}
			m_continue = false;
			while (!m_continue)
			{
				yield return null;
				if (m_input.Submit)
				{
					Scroll.Button.Click();
				}
				else if (m_input.Move != Vector2Int.zero)
				{
					Scroll.Button.SetHovered(true);
				}
			}
			if (Finished != null)
			{
				Finished(_won);
			}
		}

		private void AddRow(mg_cj_WaterStack[] _data)
		{
			mg_cj_WaterRow row;
			if (m_unused.Count > 0)
			{
				row = m_unused[m_unused.Count - 1];
				m_unused.RemoveAt(m_unused.Count - 1);
			}
			else
			{
				row = new mg_cj_WaterRow(RowLayer, CellPrefab, ColumnStep, mg_cj_WaterMatch.COLUMNS);
			}
			row.Show(_data);
			row.Transform.SetAsFirstSibling();
			m_rows.Insert(0, row);
			for (int i = 0; i < m_rows.Count; i++)
			{
				m_rows[i].Distance = i;
				m_rows[i].SetVisible(i >= mg_cj_WaterMatch.HIDDEN_ROWS);
			}
		}

		private void NextRow()
		{
			mg_cj_WaterStack[] array = m_match.AddRow();
			AddRow(m_match.GetRow(0));
			if (array != null)
			{
				mg_cj_WaterRow row = m_rows[m_rows.Count - 1];
				m_rows.RemoveAt(m_rows.Count - 1);
				m_dropping.Add(row);
				row.StartDrop();
				foreach (mg_cj_WaterPenguin penguin in m_penguins)
				{
					if (penguin.transform.IsChildOf(row.Transform))
					{
						penguin.Fall();
						m_audio.PlayClip(FallSound, FallVolume);
					}
				}
			}
			Launch();
		}

		private void FinishDrop(mg_cj_WaterRow _row)
		{
			for (int i = 0; i < m_penguins.Length; i++)
			{
				if (m_match.HasFallen(i) && m_penguins[i].transform.IsChildOf(_row.Transform))
				{
					m_penguins[i].transform.SetParent(JumpLayer, false);
					m_penguins[i].gameObject.SetActive(false);
				}
			}
			_row.EndDrop();
			_row.SetVisible(false);
			m_unused.Add(_row);
		}

		private void Launch()
		{
			for (int i = 0; i < mg_cj_WaterMatch.COLUMNS; i++)
			{
				Launchers[i].Launch(m_rows[LAUNCH_DISTANCE].Cells[i]);
			}
		}

		private void PlaceRows()
		{
			foreach (mg_cj_WaterRow row in m_rows)
			{
				Place(row);
			}
			foreach (mg_cj_WaterRow row2 in m_dropping)
			{
				Place(row2);
			}
			if (m_moving)
			{
				foreach (mg_cj_WaterLauncher launcher in Launchers)
				{
					launcher.SetProgress(m_progress);
				}
			}
		}

		private void Place(mg_cj_WaterRow _row)
		{
			Vector2 vector = Origin + RowStep * (_row.Distance + m_progress);
			_row.Transform.anchoredPosition = new Vector2(vector.x, 0f - vector.y);
		}

		private Vector2 GetPosition(mg_cj_WaterStack _stone)
		{
			return Origin + RowStep * (m_match.GetDistance(_stone) + m_progress) + ColumnStep * _stone.Column;
		}

		private mg_cj_WaterCell GetCell(mg_cj_WaterStack _stone)
		{
			int distance = m_match.GetDistance(_stone);
			return (distance < m_rows.Count) ? m_rows[distance].Cells[_stone.Column] : null;
		}

		private void Act(int _seat, mg_cj_WaterStack _stone, mg_cj_HandCard _card)
		{
			if (!m_match.CanReach(_seat, _stone))
			{
				return;
			}
			if (!_stone.IsEmpty)
			{
				if (_card == null)
				{
					ShowPoof(_stone, 0);
					return;
				}
				Throw(_seat, _stone, _card);
			}
			if (_stone.IsEmpty)
			{
				Jump(_seat, _stone);
			}
		}

		private void Throw(int _seat, mg_cj_WaterStack _stone, mg_cj_HandCard _card)
		{
			List<mg_cj_WaterStack> list = m_match.Throw(_seat, _card, _stone);
			m_penguins[_seat].Throw(_card.Card.Element);
			if (list.Count == 0)
			{
				ShowPoof(_stone, 0);
				return;
			}
			if (_seat == mg_cj_WaterMatch.PLAYER)
			{
				Hand.Consume();
			}
			mg_cj_WaterBurst burst = Bursts[m_burst];
			burst.Hide();
			foreach (mg_cj_WaterStack stone in list)
			{
				GetCell(stone).Refresh();
				ShowPoof(stone, (_card.Card.Element == stone.Element) ? 1 : (-1));
				burst.Charge(_card.Card.Element, stone.Row - _stone.Row, stone.Column - _stone.Column);
			}
			if (list.Count > 1)
			{
				burst.Play(GetPosition(_stone));
				m_burst = (m_burst + 1) % Bursts.Length;
			}
		}

		private void Jump(int _seat, mg_cj_WaterStack _stone)
		{
			Vector2 position = GetPosition(m_match.GetStone(_seat));
			if (!m_match.Move(_seat, _stone))
			{
				return;
			}
			m_penguins[_seat].JumpTo(JumpLayer, position, () => GetPosition(_stone), GetCell(_stone).Slot);
			if (_seat == mg_cj_WaterMatch.PLAYER)
			{
				m_aim = Vector2Int.zero;
			}
		}

		private void ShowPoof(mg_cj_WaterStack _stone, int _change)
		{
			Poofs[m_poof].Play(GetPosition(_stone), _change);
			m_poof = (m_poof + 1) % Poofs.Length;
		}

		private void UpdateInput()
		{
			if (m_input.Cycle != 0)
			{
				m_aiming = true;
				Hand.Cycle(m_input.Cycle);
			}
			mg_cj_WaterStack stone = m_match.GetStone(mg_cj_WaterMatch.PLAYER);
			if (PlayerPenguin.IsJumping || stone == null)
			{
				m_focus = null;
				return;
			}
			if (m_input.Direction != Vector2.zero)
			{
				m_aiming = true;
				m_aim = GetAim(stone, m_input.Direction);
			}
			else if (m_input.Submit)
			{
				m_aiming = true;
			}
			if (m_aiming)
			{
				m_focus = Find(stone, m_aim) ?? Find(stone, new Vector2Int(0, 1)) ?? Find(stone, new Vector2Int(-1, 1)) ?? Find(stone, new Vector2Int(1, 1));
			}
			else
			{
				m_focus = m_pointer.HasValue ? FindNearest(m_pointer.Value) : null;
			}
			if (m_input.Submit && m_focus != null)
			{
				Act(mg_cj_WaterMatch.PLAYER, m_focus, Hand.Card);
			}
		}

		private Vector2Int GetAim(mg_cj_WaterStack _stone, Vector2 _direction)
		{
			Vector2Int result = m_aim;
			float num = 0f;
			for (int i = -1; i <= 1; i++)
			{
				for (int j = -1; j <= 1; j++)
				{
					Vector2 vector = ColumnStep * i - RowStep * j;
					vector.y = 0f - vector.y;
					if ((i == 0 && j == 0) || Find(_stone, new Vector2Int(i, j)) == null)
					{
						continue;
					}
					float num2 = Vector2.Dot(vector.normalized, _direction.normalized);
					if (num2 > num)
					{
						num = num2;
						result = new Vector2Int(i, j);
					}
				}
			}
			return result;
		}

		private mg_cj_WaterStack Find(mg_cj_WaterStack _stone, Vector2Int _aim)
		{
			int distance = m_match.GetDistance(_stone) - _aim.y;
			int column = _stone.Column + _aim.x;
			if (distance < 0 || distance >= m_match.RowCount || column < 0 || column >= mg_cj_WaterMatch.COLUMNS)
			{
				return null;
			}
			mg_cj_WaterStack stone = m_match.GetRow(distance)[column];
			return m_match.CanReach(mg_cj_WaterMatch.PLAYER, stone) ? stone : null;
		}

		private mg_cj_WaterStack FindNearest(Vector2 _point)
		{
			mg_cj_WaterStack result = null;
			float num = REACH;
			float num2 = RowStep.x * ColumnStep.y - RowStep.y * ColumnStep.x;
			foreach (mg_cj_WaterRow row in m_rows)
			{
				if (row.Distance < mg_cj_WaterMatch.HIDDEN_ROWS)
				{
					continue;
				}
				foreach (mg_cj_WaterStack stone in m_match.GetRow(row.Distance))
				{
					Vector2 vector = _point - GetPosition(stone) - CellCenter;
					float a = Mathf.Abs((vector.x * ColumnStep.y - vector.y * ColumnStep.x) / num2);
					float b = Mathf.Abs((RowStep.x * vector.y - RowStep.y * vector.x) / num2);
					float num3 = Mathf.Max(a, b);
					if (num3 < num)
					{
						num = num3;
						result = stone;
					}
				}
			}
			return (result != null && m_match.CanReach(mg_cj_WaterMatch.PLAYER, result)) ? result : null;
		}

		private void UpdateLight()
		{
			bool flag = m_moving && !PlayerPenguin.IsJumping;
			foreach (mg_cj_WaterRow row in m_rows)
			{
				foreach (mg_cj_WaterCell cell in row.Cells)
				{
					cell.SetLit(flag && m_match.CanReach(mg_cj_WaterMatch.PLAYER, cell.Data));
					cell.SetHovered(flag && cell.Data == m_focus);
				}
			}
		}

		private void OnPointerMoved(Vector2 _point)
		{
			m_pointer = _point;
			m_aiming = false;
		}

		private void OnPointerExited()
		{
			m_pointer = null;
		}

		private void OnPointerPressed(Vector2 _point)
		{
			m_pointer = _point;
			m_aiming = false;
			if (!m_moving || PlayerPenguin.IsJumping)
			{
				return;
			}
			mg_cj_WaterStack stone = FindNearest(_point);
			if (stone != null)
			{
				Act(mg_cj_WaterMatch.PLAYER, stone, Hand.Card);
			}
		}

		private void OnCardSelected(mg_cj_HandCard _card)
		{
			m_audio.Play(mg_cj_ESound.CLICK);
			if (!PlayerPenguin.IsJumping)
			{
				PlayerPenguin.Summon(_card.Card.Element);
			}
		}

		private void OnCardLost()
		{
			PlayerPenguin.Idle();
		}

		private void OnContinue(mg_cj_Button _button)
		{
			if (!m_continue && Scroll.IsOpen)
			{
				m_audio.Play(mg_cj_ESound.CLICK);
				m_continue = true;
			}
		}
	}
}
