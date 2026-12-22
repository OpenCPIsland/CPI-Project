using UnityEngine;

namespace ThinIce
{
	internal sealed class mg_ti_Maze
	{
		public const int TILE_EMPTY = 1;

		public const int TILE_ICE = 2;

		public const int TILE_SOCKET = 3;

		public const int TILE_THICK = 4;

		public const int TILE_EXIT = 5;

		public const int TILE_KEY = 6;

		public const int TILE_BAG = 7;

		public const int TILE_SOCKET_KEY = 8;

		public const int TILE_THICK_KEY = 9;

		public const int TILE_WARP = 11;

		public const int TILE_SUNK = 12;

		public const int TILE_HIDDEN = 13;

		public const int TILE_SECRET = 14;

		public const int TILE_SECRET_OPEN = 15;

		public const int TILE_WALL = 20;

		public const int TILE_LOCK = 21;

		public const int TILE_WATER = 22;

		private const int ROWS = 15;

		private const int COLUMNS = 19;

		private const int SIZE = 24;

		private const int HALF = 12;

		private const int PIXELS_PER_STEP = 8;

		private const int WAIT_PLAYER = 4;

		private const int WAIT_SLIDE = 3;

		private const int LEFT_EDGE = 156;

		private const int TOP_EDGE = 60;

		private const int START_X = 492;

		private const int START_Y = 300;

		private const int DEPTH_MAP = 50;

		private const int DEPTH_WARP = 51;

		private const int DEPTH_BLOCK = 54;

		private const int DEPTH_PLAYER = 55;

		private const int FRAME_BURN = 1;

		private const int FRAME_IGNITE = 3;

		private const string SOUND_COMPLETE = "8";

		private const string SOUND_BAG = "7";

		private const string SOUND_KEY = "5";

		private const string SOUND_THICK = "2";

		private const string SOUND_PUSH = "4";

		private const string SOUND_WARP = "6";

		private static readonly int[] STEP_ROW = new int[4] { -1, 1, 0, 0 };

		private static readonly int[] STEP_COLUMN = new int[4] { 0, 0, -1, 1 };

		private static readonly int[,] SECRET_BAGS = new int[18, 2]
		{
			{ 8, 14 },
			{ 6, 14 },
			{ 4, 14 },
			{ 2, 14 },
			{ 1, 15 },
			{ 3, 15 },
			{ 5, 15 },
			{ 7, 15 },
			{ 9, 15 },
			{ 8, 16 },
			{ 6, 16 },
			{ 4, 16 },
			{ 2, 16 },
			{ 1, 17 },
			{ 3, 17 },
			{ 5, 17 },
			{ 7, 17 },
			{ 9, 17 }
		};

		private static readonly int[,] SECRET_ICE = new int[24, 2]
		{
			{ 3, 13 },
			{ 9, 14 },
			{ 7, 14 },
			{ 5, 14 },
			{ 3, 14 },
			{ 1, 14 },
			{ 10, 15 },
			{ 8, 15 },
			{ 6, 15 },
			{ 4, 15 },
			{ 2, 15 },
			{ 10, 16 },
			{ 9, 16 },
			{ 7, 16 },
			{ 5, 16 },
			{ 3, 16 },
			{ 1, 16 },
			{ 12, 17 },
			{ 11, 17 },
			{ 10, 17 },
			{ 8, 17 },
			{ 6, 17 },
			{ 4, 17 },
			{ 2, 17 }
		};

		private static readonly int[,] SECRET_WALLS = new int[7, 2]
		{
			{ 2, 13 },
			{ 11, 16 },
			{ 11, 18 },
			{ 10, 18 },
			{ 9, 18 },
			{ 8, 18 },
			{ 7, 18 }
		};

		private readonly mg_ti_Game m_game;

		private readonly mg_ti_Clip m_map;

		private readonly mg_ti_Clip m_player;

		private readonly mg_ti_Clip m_block;

		private readonly mg_ti_Clip[] m_warps = new mg_ti_Clip[2];

		private readonly mg_ti_Clip[,] m_tiles = new mg_ti_Clip[ROWS, COLUMNS];

		private readonly int[,] m_cells = new int[ROWS, COLUMNS];

		private readonly bool[] m_walls = new bool[4];

		private readonly bool[] m_blockWalls = new bool[4];

		private readonly bool[] m_slides = new bool[4];

		private readonly int[] m_warpX = new int[2];

		private readonly int[] m_warpY = new int[2];

		private int m_variant;

		private int m_playerX;

		private int m_playerY;

		private int m_targetX;

		private int m_targetY;

		private int m_startX = START_X;

		private int m_startY = START_Y;

		private int m_blockX;

		private int m_blockY;

		private int m_blockTargetX;

		private int m_blockTargetY;

		private int m_waitPlayer;

		private int m_waitSlide;

		private int m_keys;

		private bool m_playerWarps;

		private bool m_blockWarps;

		private bool m_lastStageSolved;

		private int m_tries = 1;

		private int m_bags;

		private int m_savedBags;

		private int m_melted;

		private int m_savedMelted;

		private int m_solvedPoints;

		private int m_firstTryPoints;

		private int m_timePoints;

		private int m_frames;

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

		public bool Finished
		{
			get;
			private set;
		}

		public int Melted
		{
			get
			{
				return m_melted;
			}
		}

		public int TotalMelted
		{
			get
			{
				return m_savedMelted;
			}
		}

		public int TotalBags
		{
			get
			{
				return m_savedBags;
			}
		}

		public int TimePoints
		{
			get
			{
				return m_timePoints;
			}
		}

		public int PlayerX
		{
			get
			{
				return m_playerX;
			}
		}

		public int PlayerY
		{
			get
			{
				return m_playerY;
			}
		}

		public int Score
		{
			get
			{
				return m_melted + m_savedMelted + m_solvedPoints + (m_bags + m_savedBags) * mg_ti_Constants.POINTS_PER_BAG + m_firstTryPoints + m_timePoints;
			}
		}

		public mg_ti_Maze(mg_ti_Game _game, mg_ti_Clip _parent, mg_ti_Lib _lib)
		{
			m_game = _game;
			m_map = _parent.CreateEmpty("map", DEPTH_MAP);
			m_map.SetPosition(LEFT_EDGE, TOP_EDGE);
			mg_ti_Sym sym = _lib.Sym("tile");
			for (int i = 0; i < ROWS; i++)
			{
				for (int j = 0; j < COLUMNS; j++)
				{
					mg_ti_Clip mg_ti_Clip = m_map.Attach(sym, "t_" + i + "_" + j, i * COLUMNS + j + 1);
					mg_ti_Clip.Stop();
					mg_ti_Clip.SetPosition(j * SIZE, i * SIZE);
					m_tiles[i, j] = mg_ti_Clip;
				}
			}
			for (int k = 0; k < 2; k++)
			{
				m_warps[k] = _parent.Attach(_lib.Sym("warp"), "warp" + (k + 1), DEPTH_WARP + k);
			}
			m_block = _parent.Attach(_lib.Sym("movable"), "movable", DEPTH_BLOCK);
			m_player = _parent.Attach(_lib.Sym("player"), "player", DEPTH_PLAYER);
			m_variant = mg_ti_Game.Rand(2);
			Stage = 1;
			Build(true);
		}

		public void Remove()
		{
			m_map.Remove();
			m_player.Remove();
			m_block.Remove();
			m_warps[0].Remove();
			m_warps[1].Remove();
		}

		public void Restart()
		{
			m_tries++;
			Build(true);
		}

		public void Tick()
		{
			m_frames++;
			int num = Row(m_playerY);
			int num2 = Column(m_playerX);
			int cell = Cell(num, num2);
			for (int i = 0; i < 4; i++)
			{
				CheckWall(i, num + STEP_ROW[i], num2 + STEP_COLUMN[i]);
			}
			UseWarps(num, num2);
			int num3 = Row(m_blockTargetY);
			int num4 = Column(m_blockTargetX);
			for (int j = 0; j < 4; j++)
			{
				m_blockWalls[j] = Cell(num3 + STEP_ROW[j], num4 + STEP_COLUMN[j]) >= TILE_WALL;
			}
			ShowWarps(num, num2);
			if (cell == TILE_EXIT && m_waitPlayer == 0)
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

		private static int Row(int _y)
		{
			return Mathf.FloorToInt((float)(_y - TOP_EDGE) / (float)SIZE);
		}

		private static int Column(int _x)
		{
			return Mathf.FloorToInt((float)(_x - LEFT_EDGE) / (float)SIZE);
		}

		private int Cell(int _row, int _column)
		{
			return (_row >= 0 && _row < ROWS && _column >= 0 && _column < COLUMNS) ? m_cells[_row, _column] : 0;
		}

		private void SetCell(int _row, int _column, int _tile)
		{
			SetCell(_row, _column, _tile, _tile);
		}

		private void SetCell(int _row, int _column, int _tile, int _frame)
		{
			m_cells[_row, _column] = _tile;
			m_tiles[_row, _column].GotoAndStop(_frame);
		}

		private void CheckWall(int _direction, int _row, int _column)
		{
			int cell = Cell(_row, _column);
			if (cell >= TILE_WALL)
			{
				m_walls[_direction] = true;
				if (cell == TILE_LOCK && m_keys > 0)
				{
					m_keys--;
					SetCell(_row, _column, TILE_ICE);
					m_game.PlaySound(SOUND_KEY);
				}
				return;
			}
			m_walls[_direction] = BlockAhead(_direction) && m_blockWalls[_direction];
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
						m_game.PlaySound(SOUND_WARP);
						for (int j = 0; j < 4; j++)
						{
							m_walls[j] = true;
						}
						PlacePlayer(m_warpX[1 - i], m_warpY[1 - i]);
						m_playerWarps = false;
						return;
					}
				}
			}
			if (m_walls[0] && m_walls[1] && m_walls[2] && m_walls[3])
			{
				if (Inside(_row, _column) && m_tiles[_row, _column].CurrentFrame != TILE_SUNK)
				{
					m_tiles[_row, _column].GotoAndStop(TILE_SUNK);
					m_player.GotoAndStop("sink");
				}
			}
		}

		private static bool Inside(int _row, int _column)
		{
			return _row >= 0 && _row < ROWS && _column >= 0 && _column < COLUMNS;
		}

		private void ShowWarps(int _row, int _column)
		{
			string text = "gone";
			if (m_playerWarps)
			{
				text = "normal";
				for (int i = 0; i < 4; i++)
				{
					if (Cell(_row + STEP_ROW[i], _column + STEP_COLUMN[i]) == TILE_WARP)
					{
						text = "charge";
					}
				}
			}
			m_warps[0].GotoAndStop(text);
			m_warps[1].GotoAndStop(text);
		}

		private void Collect(int _row, int _column, int _cell)
		{
			switch (_cell)
			{
			case TILE_BAG:
				SetCell(_row, _column, TILE_ICE);
				m_bags++;
				m_game.PlaySound(SOUND_BAG);
				break;
			case TILE_KEY:
				SetCell(_row, _column, TILE_ICE);
				m_keys++;
				m_game.PlaySound(SOUND_KEY);
				break;
			case TILE_SOCKET_KEY:
				SetCell(_row, _column, TILE_SOCKET);
				m_keys++;
				m_game.PlaySound(SOUND_KEY);
				break;
			case TILE_THICK_KEY:
				SetCell(_row, _column, TILE_THICK);
				m_keys++;
				m_game.PlaySound(SOUND_KEY);
				break;
			}
		}

		private void CompleteStage()
		{
			bool flag = Stage < mg_ti_Levels.LEVELS.Length;
			m_startX = m_playerX;
			m_startY = m_playerY;
			m_variant = mg_ti_Game.Rand(2);
			m_lastStageSolved = m_melted == Goal;
			if (m_lastStageSolved)
			{
				m_solvedPoints += m_melted;
				SolvedStages++;
				if (flag)
				{
					m_game.PlaySound(SOUND_COMPLETE);
				}
				if (m_tries == 1)
				{
					m_firstTryPoints += m_melted;
					FirstTries++;
				}
			}
			m_savedMelted += m_melted;
			m_savedBags += m_bags;
			m_melted = 0;
			m_bags = 0;
			m_tries = 1;
			if (flag)
			{
				Stage++;
				Build(false);
				return;
			}
			if (SolvedStages == mg_ti_Levels.LEVELS.Length)
			{
				m_timePoints = TimeBonus() * mg_ti_Constants.POINTS_PER_COIN;
			}
			Finished = true;
		}

		private int TimeBonus()
		{
			double num = (double)m_frames / mg_ti_Constants.FRAMES_PER_SECOND / 60.0;
			for (int i = 0; i < mg_ti_Constants.TIME_BONUS_MINUTES.Length; i++)
			{
				if (num < (double)mg_ti_Constants.TIME_BONUS_MINUTES[i])
				{
					return mg_ti_Constants.TIME_BONUS_COINS[i];
				}
			}
			return 0;
		}

		private void MovePlayer(int _row, int _column, int _cell)
		{
			if (m_waitPlayer == 0)
			{
				for (int i = 0; i < 4; i++)
				{
					if (m_game.Held(i) && !m_walls[i])
					{
						if (BlockAhead(i) && !m_blockWalls[i])
						{
							m_slides[i] = true;
							m_game.PlaySound(SOUND_PUSH);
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
			m_player.SetPosition(m_playerX, m_playerY);
		}

		private void LeaveTile(int _row, int _column, int _cell)
		{
			int num = Cell(_row, _column);
			if (_cell == TILE_ICE && num == TILE_ICE)
			{
				SetCell(_row, _column, TILE_WATER);
				m_melted++;
			}
			else if (_cell == TILE_THICK)
			{
				SetCell(_row, _column, TILE_ICE);
				m_melted++;
				m_game.PlaySound(SOUND_THICK);
			}
			else if (Cell(_row + 1, _column) == TILE_SECRET)
			{
				m_game.PlaySound(SOUND_WARP);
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
			if (!WarpBlock())
			{
				for (int i = 0; i < 4; i++)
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
			m_block.SetPosition(m_blockX, m_blockY);
		}

		private bool WarpBlock()
		{
			if (!m_blockWarps || !m_playerWarps)
			{
				return false;
			}
			for (int i = 0; i < 2; i++)
			{
				if (m_warpX[i] != mg_ti_Levels.NOWHERE && m_blockTargetX == m_warpX[i] && m_blockTargetY == m_warpY[i])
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
			m_player.SetPosition(_x, _y);
		}

		private void Build(bool _ignite)
		{
			mg_ti_Level mg_ti_Level = mg_ti_Levels.LEVELS[Stage - 1];
			string[] array = mg_ti_Level.Maps[m_variant % mg_ti_Level.Maps.Length];
			for (int i = 0; i < ROWS; i++)
			{
				for (int j = 0; j < COLUMNS; j++)
				{
					int num = mg_ti_Levels.Tile(array[i][j]);
					if (m_lastStageSolved && i == mg_ti_Level.BagRow && j == mg_ti_Level.BagColumn)
					{
						num = TILE_BAG;
					}
					SetCell(i, j, num);
				}
			}
			Goal = mg_ti_Level.Goal;
			m_blockX = (m_blockTargetX = mg_ti_Level.BlockX);
			m_blockY = (m_blockTargetY = mg_ti_Level.BlockY);
			m_block.SetPosition(m_blockX, m_blockY);
			m_warpX[0] = mg_ti_Level.Warp1X;
			m_warpY[0] = mg_ti_Level.Warp1Y;
			m_warpX[1] = mg_ti_Level.Warp2X;
			m_warpY[1] = mg_ti_Level.Warp2Y;
			for (int k = 0; k < 2; k++)
			{
				m_warps[k].SetPosition(m_warpX[k], m_warpY[k]);
				m_warps[k].GotoAndStop("normal");
			}
			for (int l = 0; l < 4; l++)
			{
				m_slides[l] = false;
				m_blockWalls[l] = false;
			}
			PlacePlayer(m_startX, m_startY);
			m_player.GotoAndStop(FRAME_BURN);
			if (_ignite)
			{
				m_player.GotoAndStop(FRAME_IGNITE);
			}
			m_waitPlayer = 0;
			m_waitSlide = 0;
			m_keys = 0;
			m_playerWarps = true;
			m_blockWarps = true;
			m_melted = 0;
			m_bags = 0;
		}

		private void OpenSecret()
		{
			SetCells(SECRET_ICE, TILE_ICE);
			SetCells(SECRET_WALLS, TILE_WALL);
			SetCell(13, 17, TILE_SOCKET, TILE_SECRET_OPEN);
			for (int i = 0; i < SECRET_BAGS.GetLength(0); i++)
			{
				SetCell(SECRET_BAGS[i, 0], SECRET_BAGS[i, 1], (SolvedStages > i) ? TILE_BAG : TILE_ICE);
			}
		}

		private void SetCells(int[,] _cells, int _tile)
		{
			for (int i = 0; i < _cells.GetLength(0); i++)
			{
				SetCell(_cells[i, 0], _cells[i, 1], _tile);
			}
		}
	}
}
