using UnityEngine;

namespace ThinIce
{
	public class mg_ti_Maze : MonoBehaviour
	{
		private const int DIRECTIONS = 4;

		private const int SIZE = 24;

		private const int PIXELS_PER_STEP = 8;

		private const int WAIT_PLAYER = 4;

		private const int WAIT_SLIDE = 3;

		private const int NOWHERE = -30000;

		private static readonly int[] STEP_ROW = new int[DIRECTIONS] { -1, 1, 0, 0 };

		private static readonly int[] STEP_COLUMN = new int[DIRECTIONS] { 0, 0, -1, 1 };

		public mg_ti_Config Config;

		public mg_ti_Board Board;

		public mg_ti_Player Player;

		private readonly bool[] m_held = new bool[DIRECTIONS];

		private readonly bool[] m_walls = new bool[DIRECTIONS];

		private readonly bool[] m_blockWalls = new bool[DIRECTIONS];

		private readonly bool[] m_slides = new bool[DIRECTIONS];

		private readonly int[] m_warpX = new int[2];

		private readonly int[] m_warpY = new int[2];

		private mg_ti_Audio m_audio;

		private int m_variant;

		private int m_playerX;

		private int m_playerY;

		private int m_targetX;

		private int m_targetY;

		private int m_startX;

		private int m_startY;

		private int m_blockX;

		private int m_blockY;

		private int m_blockTargetX;

		private int m_blockTargetY;

		private int m_waitPlayer;

		private int m_waitSlide;

		private int m_keys;

		private bool m_sinking;

		private bool m_restart;

		private bool m_secretOpen;

		private bool m_playerWarps;

		private bool m_blockWarps;

		private bool m_lastStageSolved;

		private int m_tries;

		private int m_bags;

		private int m_solvedPoints;

		private int m_firstTryPoints;

		private int m_frames;

		private mg_ti_LevelData m_custom;

		public bool IsCustom
		{
			get
			{
				return m_custom != null;
			}
		}

		public bool Testing
		{
			get;
			private set;
		}

		public bool Running
		{
			get;
			private set;
		}

		public int Stage
		{
			get;
			private set;
		}

		public int Goal
		{
			get;
			private set;
		}

		public int SolvedStages
		{
			get;
			private set;
		}

		public int FirstTries
		{
			get;
			private set;
		}

		public int Tally
		{
			get;
			private set;
		}

		public int Melted
		{
			get;
			private set;
		}

		public int TotalMelted
		{
			get;
			private set;
		}

		public int TotalBags
		{
			get;
			private set;
		}

		public int TimePoints
		{
			get;
			private set;
		}

		public bool Mastered
		{
			get
			{
				return m_custom == null && SolvedStages == Config.Levels.Length;
			}
		}

		public Vector2 PlayerPosition
		{
			get
			{
				return Player.transform.position;
			}
		}

		public int Score
		{
			get
			{
				return Melted + TotalMelted + m_solvedPoints + (m_bags + TotalBags) * Config.PointsPerBag + m_firstTryPoints + TimePoints;
			}
		}

		public int Coins
		{
			get
			{
				return Testing ? 0 : (Score / Config.PointsPerCoin);
			}
		}

		public event System.Action Finished;

		public void Init(mg_ti_Audio _audio)
		{
			m_audio = _audio;
			Player.Sunk += delegate
			{
				m_restart = true;
			};
			base.gameObject.SetActive(false);
		}

		public void StartGame()
		{
			StartGame(null, false);
		}

		public void StartCustom(mg_ti_LevelData _level, bool _testing)
		{
			StartGame(_level, _testing);
		}

		public void ShowLevel(mg_ti_LevelData _level)
		{
			Running = false;
			Testing = false;
			m_custom = _level;
			base.gameObject.SetActive(true);
			Board.Load(_level, true);
			if (_level.HasStart)
			{
				PlacePlayer(_level.StartColumn * SIZE, _level.StartRow * SIZE);
				Player.Burn();
			}
			else
			{
				Player.Hide();
			}
			foreach (mg_ti_Warp warp in Board.Level.Warps)
			{
				warp.Show(true, false);
			}
		}

		private void StartGame(mg_ti_LevelData _custom, bool _testing)
		{
			m_custom = _custom;
			Testing = _testing;
			base.gameObject.SetActive(true);
			SolvedStages = 0;
			FirstTries = 0;
			Tally = 0;
			TotalMelted = 0;
			TotalBags = 0;
			TimePoints = 0;
			m_solvedPoints = 0;
			m_firstTryPoints = 0;
			m_frames = 0;
			m_tries = 1;
			m_lastStageSolved = false;
			m_startX = ((m_custom != null) ? m_custom.StartColumn : Config.StartColumn) * SIZE;
			m_startY = ((m_custom != null) ? m_custom.StartRow : Config.StartRow) * SIZE;
			m_variant = Random.Range(0, 2);
			Stage = 1;
			Running = true;
			Build(true);
		}

		public void EndGame()
		{
			Running = false;
			Board.Clear();
			base.gameObject.SetActive(false);
		}

		public void Restart()
		{
			m_tries++;
			Build(true);
		}

		public void Step(bool[] _held)
		{
			for (int i = 0; i < DIRECTIONS; i++)
			{
				m_held[i] = _held[i];
			}
			if (m_restart)
			{
				Restart();
			}
			m_frames++;
			int num = Cell(m_playerY);
			int num2 = Cell(m_playerX);
			mg_ti_ETile cell = Board.Cell(num, num2);
			for (int j = 0; j < DIRECTIONS; j++)
			{
				CheckWall(j, num + STEP_ROW[j], num2 + STEP_COLUMN[j]);
			}
			UseWarps(num, num2);
			int num3 = Cell(m_blockTargetY);
			int num4 = Cell(m_blockTargetX);
			for (int k = 0; k < DIRECTIONS; k++)
			{
				m_blockWalls[k] = Solid(Board.Cell(num3 + STEP_ROW[k], num4 + STEP_COLUMN[k]));
			}
			ShowWarps(num, num2);
			if (cell == mg_ti_ETile.Exit && m_waitPlayer == 0)
			{
				CompleteStage();
				CountUp();
				return;
			}
			Collect(num, num2, cell);
			MovePlayer(num, num2, cell);
			MoveBlock();
			CountUp();
		}

		private static int Cell(int _position)
		{
			return Mathf.FloorToInt((float)_position / (float)SIZE);
		}

		private static void Move(Transform _transform, int _x, int _y)
		{
			_transform.localPosition = new Vector3((float)_x / (float)SIZE, (float)(-_y) / (float)SIZE, 0f);
		}

		private void CheckWall(int _direction, int _row, int _column)
		{
			mg_ti_ETile cell = Board.Cell(_row, _column);
			if (Solid(cell))
			{
				m_walls[_direction] = true;
				if (cell == mg_ti_ETile.Lock && m_keys > 0)
				{
					m_keys--;
					Board.SetCell(_row, _column, mg_ti_ETile.Ice);
					m_audio.Play(mg_ti_ESound.Key);
				}
				return;
			}
			m_walls[_direction] = BlockAhead(_direction) && m_blockWalls[_direction];
		}

		private bool Solid(mg_ti_ETile _tile)
		{
			return mg_ti_Board.IsSolid(_tile) || (m_custom != null && _tile == mg_ti_ETile.Empty);
		}

		private bool BlockAhead(int _direction)
		{
			return m_blockTargetX == m_playerX + STEP_COLUMN[_direction] * SIZE && m_blockTargetY == m_playerY + STEP_ROW[_direction] * SIZE;
		}

		private void UseWarps(int _row, int _column)
		{
			if (m_waitPlayer != 0)
			{
				return;
			}
			if (m_playerWarps)
			{
				for (int i = 0; i < 2; i++)
				{
					if (m_playerX == m_warpX[i] && m_playerY == m_warpY[i])
					{
						m_audio.Play(mg_ti_ESound.Warp);
						for (int j = 0; j < DIRECTIONS; j++)
						{
							m_walls[j] = true;
						}
						PlacePlayer(m_warpX[1 - i], m_warpY[1 - i]);
						m_playerWarps = false;
						return;
					}
				}
			}
			if (m_walls[0] && m_walls[1] && m_walls[2] && m_walls[3] && !m_sinking && mg_ti_Board.Inside(_row, _column))
			{
				m_sinking = true;
				Board.ShowTile(_row, _column, mg_ti_ETile.Sunk);
				Player.Sink();
			}
		}

		private void ShowWarps(int _row, int _column)
		{
			bool flag = false;
			for (int i = 0; i < DIRECTIONS; i++)
			{
				flag |= Board.Cell(_row + STEP_ROW[i], _column + STEP_COLUMN[i]) == mg_ti_ETile.Warp;
			}
			foreach (mg_ti_Warp warp in Board.Level.Warps)
			{
				warp.Show(m_playerWarps, flag);
			}
		}

		private void Collect(int _row, int _column, mg_ti_ETile _cell)
		{
			switch (_cell)
			{
			case mg_ti_ETile.Bag:
				Board.SetCell(_row, _column, mg_ti_ETile.Ice);
				m_bags++;
				m_audio.Play(mg_ti_ESound.Bag);
				break;
			case mg_ti_ETile.Key:
				TakeKey(_row, _column, mg_ti_ETile.Ice);
				break;
			case mg_ti_ETile.SocketKey:
				TakeKey(_row, _column, mg_ti_ETile.Socket);
				break;
			case mg_ti_ETile.ThickIceKey:
				TakeKey(_row, _column, mg_ti_ETile.ThickIce);
				break;
			}
		}

		private void TakeKey(int _row, int _column, mg_ti_ETile _left)
		{
			Board.SetCell(_row, _column, _left);
			m_keys++;
			m_audio.Play(mg_ti_ESound.Key);
		}

		private void CompleteStage()
		{
			bool flag = m_custom == null && Stage < Config.Levels.Length;
			m_startX = m_playerX;
			m_startY = m_playerY;
			m_variant = Random.Range(0, 2);
			m_lastStageSolved = (m_custom != null) ? (Melted >= Goal) : (Melted == Goal);
			if (m_lastStageSolved)
			{
				m_solvedPoints += Melted;
				SolvedStages++;
				if (flag || m_custom != null)
				{
					m_audio.Play(mg_ti_ESound.LevelComplete);
				}
				if (m_tries == 1)
				{
					m_firstTryPoints += Melted;
					FirstTries++;
				}
			}
			TotalMelted += Melted;
			TotalBags += m_bags;
			Melted = 0;
			m_bags = 0;
			m_tries = 1;
			if (flag)
			{
				Stage++;
				Build(false);
				return;
			}
			if (Mastered)
			{
				TimePoints = TimeBonus() * Config.PointsPerCoin;
			}
			EndGame();
			if (Finished != null)
			{
				Finished();
			}
		}

		private int TimeBonus()
		{
			float num = (float)m_frames * mg_ti_Constants.STEP / 60f;
			foreach (mg_ti_Config.TimeBonus timeBonus in Config.TimeBonuses)
			{
				if (num < timeBonus.Minutes)
				{
					return timeBonus.Coins;
				}
			}
			return 0;
		}

		private void MovePlayer(int _row, int _column, mg_ti_ETile _cell)
		{
			if (m_waitPlayer == 0)
			{
				for (int i = 0; i < DIRECTIONS; i++)
				{
					if (m_held[i] && !m_walls[i])
					{
						if (BlockAhead(i) && !m_blockWalls[i])
						{
							m_slides[i] = true;
							m_audio.Play(mg_ti_ESound.Push);
						}
						LeaveTile(_row, _column, _cell);
						m_targetX += STEP_COLUMN[i] * SIZE;
						m_targetY += STEP_ROW[i] * SIZE;
						break;
					}
				}
			}
			if (m_waitPlayer > 0)
			{
				m_waitPlayer--;
			}
			if (m_waitSlide > 0)
			{
				m_waitSlide--;
			}
			Glide(ref m_playerX, ref m_playerY, m_targetX, m_targetY);
			Move(Player.transform, m_playerX, m_playerY);
		}

		private void LeaveTile(int _row, int _column, mg_ti_ETile _cell)
		{
			mg_ti_ETile cell = Board.Cell(_row, _column);
			if (_cell == mg_ti_ETile.Ice && cell == mg_ti_ETile.Ice)
			{
				Board.SetCell(_row, _column, mg_ti_ETile.Water);
				Melted++;
				m_audio.Play(mg_ti_ESound.Melt);
			}
			else if (_cell == mg_ti_ETile.ThickIce)
			{
				Board.SetCell(_row, _column, mg_ti_ETile.Ice);
				Melted++;
				m_audio.Play(mg_ti_ESound.ThickIce);
			}
			else if (Board.Cell(_row + 1, _column) == mg_ti_ETile.SecretButton || (m_custom != null && _cell == mg_ti_ETile.SecretButton))
			{
				m_audio.Play(mg_ti_ESound.Warp);
				OpenSecret();
			}
			m_waitPlayer = WAIT_PLAYER;
		}

		private static void Glide(ref int _x, ref int _y, int _targetX, int _targetY)
		{
			if (_y < _targetY)
			{
				_y += PIXELS_PER_STEP;
			}
			else if (_y > _targetY)
			{
				_y -= PIXELS_PER_STEP;
			}
			else if (_x > _targetX)
			{
				_x -= PIXELS_PER_STEP;
			}
			else if (_x < _targetX)
			{
				_x += PIXELS_PER_STEP;
			}
		}

		private void MoveBlock()
		{
			if (Board.Level.Block == null)
			{
				return;
			}
			if (!WarpBlock())
			{
				for (int i = 0; i < DIRECTIONS; i++)
				{
					if (!m_slides[i] || m_waitSlide != 0)
					{
						continue;
					}
					if (!m_blockWalls[i])
					{
						m_blockTargetX += STEP_COLUMN[i] * SIZE;
						m_blockTargetY += STEP_ROW[i] * SIZE;
						m_waitSlide = WAIT_SLIDE;
					}
					else
					{
						m_slides[i] = false;
					}
					break;
				}
			}
			Glide(ref m_blockX, ref m_blockY, m_blockTargetX, m_blockTargetY);
			Move(Board.Level.Block, m_blockX, m_blockY);
		}

		private bool WarpBlock()
		{
			if (!m_blockWarps || !m_playerWarps)
			{
				return false;
			}
			for (int i = 0; i < 2; i++)
			{
				if (m_blockTargetX == m_warpX[i] && m_blockTargetY == m_warpY[i])
				{
					m_blockWarps = false;
					m_blockX = (m_blockTargetX = m_warpX[1 - i]);
					m_blockY = (m_blockTargetY = m_warpY[1 - i]);
					return true;
				}
			}
			return false;
		}

		private void CountUp()
		{
			int score = Score;
			if (Tally < score - 110)
			{
				Tally += 110;
			}
			else if (Tally < score - 11)
			{
				Tally += 11;
			}
			else if (Tally < score)
			{
				Tally++;
			}
			else
			{
				Tally = score;
			}
		}

		private void PlacePlayer(int _x, int _y)
		{
			m_playerX = (m_targetX = _x);
			m_playerY = (m_targetY = _y);
			Move(Player.transform, _x, _y);
		}

		private void Build(bool _ignite)
		{
			if (m_custom != null)
			{
				Board.Load(m_custom);
			}
			else
			{
				string[] maps = Config.Levels[Stage - 1].Maps;
				Board.Load(maps[m_variant % maps.Length]);
			}
			mg_ti_Level level = Board.Level;
			if (level.BonusBag != null && m_lastStageSolved)
			{
				Board.Place(level.BonusBag);
			}
			Goal = level.Goal;
			m_blockX = NOWHERE;
			m_blockY = NOWHERE;
			if (level.Block != null)
			{
				m_blockX = Mathf.RoundToInt(level.Block.localPosition.x) * SIZE;
				m_blockY = Mathf.RoundToInt(0f - level.Block.localPosition.y) * SIZE;
			}
			m_blockTargetX = m_blockX;
			m_blockTargetY = m_blockY;
			for (int i = 0; i < 2; i++)
			{
				bool flag = i < level.Warps.Length;
				m_warpX[i] = flag ? (Mathf.RoundToInt(level.Warps[i].transform.localPosition.x) * SIZE) : (NOWHERE * 2);
				m_warpY[i] = flag ? (Mathf.RoundToInt(0f - level.Warps[i].transform.localPosition.y) * SIZE) : (NOWHERE * 2);
			}
			for (int j = 0; j < DIRECTIONS; j++)
			{
				m_slides[j] = false;
				m_blockWalls[j] = false;
			}
			PlacePlayer(m_startX, m_startY);
			if (_ignite)
			{
				Player.Ignite();
			}
			else
			{
				Player.Burn();
			}
			m_restart = false;
			m_secretOpen = false;
			m_sinking = false;
			m_waitPlayer = 0;
			m_waitSlide = 0;
			m_keys = 0;
			m_playerWarps = true;
			m_blockWarps = true;
			Melted = 0;
			m_bags = 0;
		}

		private void OpenSecret()
		{
			mg_ti_Secret secret = Board.Level.Secret;
			if (secret == null || (m_custom != null && m_secretOpen))
			{
				return;
			}
			m_secretOpen = true;
			foreach (mg_ti_Tile tile in secret.Tiles.GetComponentsInChildren<mg_ti_Tile>(true))
			{
				Board.SetCell(tile.Row, tile.Column, tile.Type);
			}
			for (int i = 0; i < secret.Bags.Length; i++)
			{
				mg_ti_Tile bag = secret.Bags[i];
				Board.SetCell(bag.Row, bag.Column, (SolvedStages > i) ? bag.Type : mg_ti_ETile.Ice);
			}
		}
	}
}
