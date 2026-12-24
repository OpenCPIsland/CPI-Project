using System.Collections.Generic;

namespace ThinIce
{
	public class mg_ti_LevelData
	{
		public const int ROWS = mg_ti_Board.ROWS;

		public const int COLUMNS = mg_ti_Board.COLUMNS;

		public const int MAX_TILES = ROWS * COLUMNS;

		public const int PART_SIZE = 250;

		private const int CELLS = ROWS * COLUMNS;

		private const int START_BASE = 5000;

		private const int BLOCK_BASE = 5500;

		private const int SECRET_BASE = 6000;

		private const int SLOT_BASE = 9000;

		private const int COUNT_BASE = 9500;

		private const int VERSION_BASE = 9900;

		private const int VERSION = 1;

		private const int DELETED = 9899;

		private const int PART_BASE = 9800;

		private const int DENSE_VERSION = 2;

		private const int DENSE_START = 8000;

		private const int DENSE_BLOCK = 8300;

		private const int DENSE_BITS = 5;

		private const int MAX_VALUES = 256;

		private static readonly mg_ti_ETile[] CODES = new mg_ti_ETile[16]
		{
			mg_ti_ETile.Empty,
			mg_ti_ETile.Ice,
			mg_ti_ETile.Socket,
			mg_ti_ETile.ThickIce,
			mg_ti_ETile.Exit,
			mg_ti_ETile.Key,
			mg_ti_ETile.Bag,
			mg_ti_ETile.SocketKey,
			mg_ti_ETile.ThickIceKey,
			mg_ti_ETile.Warp,
			mg_ti_ETile.HiddenPath,
			mg_ti_ETile.Wall,
			mg_ti_ETile.Lock,
			mg_ti_ETile.Water,
			mg_ti_ETile.SecretButton,
			mg_ti_ETile.Empty
		};

		public readonly mg_ti_ETile[,] Cells = new mg_ti_ETile[ROWS, COLUMNS];

		public readonly bool[,] Secret = new bool[ROWS, COLUMNS];

		public int StartRow;

		public int StartColumn;

		public int BlockRow = -1;

		public int BlockColumn = -1;

		public bool HasBlock
		{
			get
			{
				return BlockRow >= 0 && BlockColumn >= 0;
			}
		}

		public bool HasStart
		{
			get
			{
				return StartRow >= 0 && StartColumn >= 0;
			}
		}

		public mg_ti_LevelData()
		{
			Clear();
		}

		public void Clear()
		{
			for (int i = 0; i < ROWS; i++)
			{
				for (int j = 0; j < COLUMNS; j++)
				{
					Cells[i, j] = mg_ti_ETile.Empty;
					Secret[i, j] = false;
				}
			}
			StartRow = -1;
			StartColumn = -1;
			BlockRow = -1;
			BlockColumn = -1;
		}

		public mg_ti_LevelData Clone()
		{
			mg_ti_LevelData mg_ti_LevelData = new mg_ti_LevelData();
			System.Array.Copy(Cells, mg_ti_LevelData.Cells, Cells.Length);
			System.Array.Copy(Secret, mg_ti_LevelData.Secret, Secret.Length);
			mg_ti_LevelData.StartRow = StartRow;
			mg_ti_LevelData.StartColumn = StartColumn;
			mg_ti_LevelData.BlockRow = BlockRow;
			mg_ti_LevelData.BlockColumn = BlockColumn;
			return mg_ti_LevelData;
		}

		public int Goal
		{
			get
			{
				int num = 0;
				for (int i = 0; i < ROWS; i++)
				{
					for (int j = 0; j < COLUMNS; j++)
					{
						if (!Secret[i, j])
						{
							num += Melts(Cells[i, j]);
						}
					}
				}
				return num;
			}
		}

		public int SecretCount
		{
			get
			{
				int num = 0;
				foreach (bool flag in Secret)
				{
					if (flag)
					{
						num++;
					}
				}
				return num;
			}
		}

		public bool HasSecret
		{
			get
			{
				return SecretCount > 0;
			}
		}

		private static int Melts(mg_ti_ETile _tile)
		{
			switch (_tile)
			{
			case mg_ti_ETile.Ice:
			case mg_ti_ETile.Key:
			case mg_ti_ETile.Bag:
			case mg_ti_ETile.Lock:
				return 1;
			case mg_ti_ETile.ThickIce:
			case mg_ti_ETile.ThickIceKey:
				return 2;
			default:
				return 0;
			}
		}

		public List<int> Find(mg_ti_ETile _tile)
		{
			List<int> list = new List<int>();
			for (int i = 0; i < ROWS; i++)
			{
				for (int j = 0; j < COLUMNS; j++)
				{
					if (Cells[i, j] == _tile)
					{
						list.Add(i * COLUMNS + j);
					}
				}
			}
			return list;
		}

		public static bool CanHide(mg_ti_ETile _tile)
		{
			return _tile == mg_ti_ETile.Ice || _tile == mg_ti_ETile.ThickIce || _tile == mg_ti_ETile.Bag;
		}

		public static bool IsKey(mg_ti_ETile _tile)
		{
			return _tile == mg_ti_ETile.Key || _tile == mg_ti_ETile.SocketKey || _tile == mg_ti_ETile.ThickIceKey;
		}

		public int KeyCount
		{
			get
			{
				int num = 0;
				foreach (mg_ti_ETile cell in Cells)
				{
					if (IsKey(cell))
					{
						num++;
					}
				}
				return num;
			}
		}

		public string Problem()
		{
			if (TileCount > MAX_TILES)
			{
				return "maker_too_many";
			}
			if (KeyCount > 1)
			{
				return "maker_one_key";
			}
			if (Find(mg_ti_ETile.Exit).Count == 0)
			{
				return "maker_need_exit";
			}
			int count = Find(mg_ti_ETile.Warp).Count;
			if (count != 0 && count != 2)
			{
				return "maker_warp_pairs";
			}
			if (!HasStart)
			{
				return "maker_need_start";
			}
			if (HasSecret && Find(mg_ti_ETile.SecretButton).Count == 0)
			{
				return "maker_secret_button";
			}
			if (Secret[StartRow, StartColumn])
			{
				return "maker_bad_start";
			}
			mg_ti_ETile tile = Cells[StartRow, StartColumn];
			if (mg_ti_Board.IsSolid(tile) || tile == mg_ti_ETile.Empty || tile == mg_ti_ETile.Exit || tile == mg_ti_ETile.Warp)
			{
				return "maker_bad_start";
			}
			if (HasBlock && (Secret[BlockRow, BlockColumn] || mg_ti_Board.IsSolid(Cells[BlockRow, BlockColumn]) || Cells[BlockRow, BlockColumn] == mg_ti_ETile.Empty || (BlockRow == StartRow && BlockColumn == StartColumn)))
			{
				return "maker_bad_block";
			}
			return null;
		}

		public int TileCount
		{
			get
			{
				int num = 0;
				foreach (mg_ti_ETile cell in Cells)
				{
					if (cell != mg_ti_ETile.Empty)
					{
						num++;
					}
				}
				return num;
			}
		}

		private static int Code(mg_ti_ETile _tile)
		{
			for (int i = 0; i < CODES.Length; i++)
			{
				if (CODES[i] == _tile)
				{
					return i;
				}
			}
			return -1;
		}

		public static bool CanSave(mg_ti_ETile _tile)
		{
			return _tile == mg_ti_ETile.Empty || Code(_tile) > 0;
		}

		public List<int> Encode(int _slot)
		{
			List<int> list = new List<int>
			{
				VERSION_BASE + VERSION,
				SLOT_BASE + _slot,
				COUNT_BASE + TileCount
			};
			if (HasStart)
			{
				list.Add(START_BASE + StartRow * COLUMNS + StartColumn);
			}
			if (HasBlock)
			{
				list.Add(BLOCK_BASE + BlockRow * COLUMNS + BlockColumn);
			}
			for (int k = 0; k < ROWS; k++)
			{
				for (int l = 0; l < COLUMNS; l++)
				{
					if (Secret[k, l] && Code(Cells[k, l]) > 0)
					{
						list.Add(SECRET_BASE + k * COLUMNS + l);
					}
				}
			}
			for (int i = 0; i < ROWS; i++)
			{
				for (int j = 0; j < COLUMNS; j++)
				{
					int num = Code(Cells[i, j]);
					if (num > 0)
					{
						list.Add((i * COLUMNS + j) * CODES.Length + num);
					}
				}
			}
			return list;
		}

		public List<List<int>> EncodeParts(int _slot)
		{
			List<int> list = Encode(_slot);
			if (list.Count > MAX_VALUES)
			{
				list = EncodeDense(_slot);
			}
			return new List<List<int>>
			{
				list
			};
		}

		private int State(int _row, int _column)
		{
			mg_ti_ETile tile = Cells[_row, _column];
			if (Secret[_row, _column] && CanHide(tile))
			{
				return 16 + ((tile == mg_ti_ETile.Ice) ? 0 : ((tile == mg_ti_ETile.ThickIce) ? 1 : 2));
			}
			return System.Math.Max(0, Code(tile));
		}

		private void SetState(int _row, int _column, int _state)
		{
			if (_state >= 16)
			{
				Cells[_row, _column] = (_state == 16) ? mg_ti_ETile.Ice : ((_state == 17) ? mg_ti_ETile.ThickIce : mg_ti_ETile.Bag);
				Secret[_row, _column] = true;
			}
			else
			{
				Cells[_row, _column] = CODES[_state];
				Secret[_row, _column] = false;
			}
		}

		public List<int> EncodeDense(int _slot)
		{
			List<int> list = new List<int>
			{
				VERSION_BASE + DENSE_VERSION,
				SLOT_BASE + _slot
			};
			if (HasStart)
			{
				list.Add(DENSE_START + StartRow * COLUMNS + StartColumn);
			}
			if (HasBlock)
			{
				list.Add(DENSE_BLOCK + BlockRow * COLUMNS + BlockColumn);
			}
			List<bool> bits = new List<bool>();
			for (int i = 0; i < CELLS; i += 3)
			{
				int num = State(i / COLUMNS, i % COLUMNS) * 361 + State((i + 1) / COLUMNS, (i + 1) % COLUMNS) * 19 + State((i + 2) / COLUMNS, (i + 2) % COLUMNS);
				for (int num2 = 12; num2 >= 0; num2--)
				{
					bits.Add(((num >> num2) & 1) != 0);
				}
			}
			for (int j = 0; j * DENSE_BITS < bits.Count; j++)
			{
				int num3 = 0;
				for (int k = 0; k < DENSE_BITS; k++)
				{
					int num4 = j * DENSE_BITS + k;
					num3 = (num3 << 1) | ((num4 < bits.Count && bits[num4]) ? 1 : 0);
				}
				list.Add(j * (1 << DENSE_BITS) + num3);
			}
			return list;
		}

		private static mg_ti_LevelData DecodeDense(List<int> _ids, out int _slot)
		{
			_slot = -1;
			int num = (CELLS / 3 * 13 + DENSE_BITS - 1) / DENSE_BITS;
			int[] array = new int[num];
			bool[] array2 = new bool[num];
			mg_ti_LevelData mg_ti_LevelData = new mg_ti_LevelData();
			foreach (int id in _ids)
			{
				if (id >= SLOT_BASE && id < SLOT_BASE + 500)
				{
					_slot = id - SLOT_BASE;
				}
				else if (id >= DENSE_BLOCK && id < DENSE_BLOCK + CELLS)
				{
					mg_ti_LevelData.BlockRow = (id - DENSE_BLOCK) / COLUMNS;
					mg_ti_LevelData.BlockColumn = (id - DENSE_BLOCK) % COLUMNS;
				}
				else if (id >= DENSE_START && id < DENSE_START + CELLS)
				{
					mg_ti_LevelData.StartRow = (id - DENSE_START) / COLUMNS;
					mg_ti_LevelData.StartColumn = (id - DENSE_START) % COLUMNS;
				}
				else if (id >= 0 && id < num << DENSE_BITS)
				{
					array[id >> DENSE_BITS] = id & ((1 << DENSE_BITS) - 1);
					array2[id >> DENSE_BITS] = true;
				}
			}
			for (int i = 0; i < num; i++)
			{
				if (!array2[i])
				{
					return null;
				}
			}
			if (_slot < 0)
			{
				return null;
			}
			int num2 = 0;
			for (int j = 0; j < CELLS; j += 3)
			{
				int num3 = 0;
				for (int k = 0; k < 13; k++)
				{
					int num4 = num2 + k;
					num3 = (num3 << 1) | ((array[num4 / DENSE_BITS] >> (DENSE_BITS - 1 - num4 % DENSE_BITS)) & 1);
				}
				num2 += 13;
				if (num3 >= 6859)
				{
					return null;
				}
				mg_ti_LevelData.SetState(j / COLUMNS, j % COLUMNS, num3 / 361);
				mg_ti_LevelData.SetState((j + 1) / COLUMNS, (j + 1) % COLUMNS, num3 / 19 % 19);
				mg_ti_LevelData.SetState((j + 2) / COLUMNS, (j + 2) % COLUMNS, num3 % 19);
			}
			return mg_ti_LevelData;
		}

		public List<List<int>> EncodeSplit(int _slot)
		{
			List<int> list = Encode(_slot);
			list.RemoveRange(0, 2);
			int num = (list.Count + PART_SIZE - 1) / PART_SIZE;
			List<List<int>> list2 = new List<List<int>>();
			for (int i = 0; i < num; i++)
			{
				List<int> list3 = new List<int>
				{
					VERSION_BASE + VERSION,
					SLOT_BASE + _slot,
					PART_BASE + num * 10 + i
				};
				list3.AddRange(list.GetRange(i * PART_SIZE, System.Math.Min(PART_SIZE, list.Count - i * PART_SIZE)));
				list2.Add(list3);
			}
			return list2;
		}

		public static bool IsPart(List<int> _ids, out int _count, out int _index)
		{
			_count = 0;
			_index = 0;
			if (_ids == null)
			{
				return false;
			}
			foreach (int id in _ids)
			{
				if (id > PART_BASE && id < PART_BASE + 100 && id != DELETED && (id - PART_BASE) / 10 > 0)
				{
					_count = (id - PART_BASE) / 10;
					_index = (id - PART_BASE) % 10;
					return true;
				}
			}
			return false;
		}

		public static mg_ti_LevelData Decode(List<List<int>> _parts, out int _slot)
		{
			List<int> list = new List<int>();
			foreach (List<int> part in _parts)
			{
				foreach (int id in part)
				{
					if ((id < PART_BASE || id >= PART_BASE + 100 || id == DELETED) && !list.Contains(id))
					{
						list.Add(id);
					}
				}
			}
			return Decode(list, out _slot);
		}

		public static List<int> EncodeDelete(int _slot)
		{
			return new List<int>
			{
				VERSION_BASE + VERSION,
				SLOT_BASE + _slot,
				DELETED
			};
		}

		public static bool IsDelete(List<int> _ids, out int _slot)
		{
			_slot = -1;
			if (_ids == null || !_ids.Contains(VERSION_BASE + VERSION) || !_ids.Contains(DELETED))
			{
				return false;
			}
			foreach (int id in _ids)
			{
				if (id >= SLOT_BASE && id < COUNT_BASE)
				{
					_slot = id - SLOT_BASE;
				}
			}
			return true;
		}

		public static mg_ti_LevelData Decode(List<int> _ids, out int _slot)
		{
			_slot = -1;
			if (_ids != null && _ids.Contains(VERSION_BASE + DENSE_VERSION))
			{
				return DecodeDense(_ids, out _slot);
			}
			if (_ids == null || !_ids.Contains(VERSION_BASE + VERSION))
			{
				return null;
			}
			mg_ti_LevelData mg_ti_LevelData = new mg_ti_LevelData();
			for (int i = 0; i < ROWS; i++)
			{
				for (int j = 0; j < COLUMNS; j++)
				{
					mg_ti_LevelData.Cells[i, j] = mg_ti_ETile.Empty;
				}
			}
			int num = -1;
			int num2 = -1;
			int num3 = 0;
			foreach (int id in _ids)
			{
				if (id >= COUNT_BASE && id <= COUNT_BASE + CELLS)
				{
					num2 = id - COUNT_BASE;
				}
				else if (id >= SLOT_BASE && id < COUNT_BASE)
				{
					_slot = id - SLOT_BASE;
				}
				else if (id >= SECRET_BASE && id < SECRET_BASE + CELLS)
				{
					mg_ti_LevelData.Secret[(id - SECRET_BASE) / COLUMNS, (id - SECRET_BASE) % COLUMNS] = true;
				}
				else if (id >= BLOCK_BASE && id < BLOCK_BASE + CELLS)
				{
					mg_ti_LevelData.BlockRow = (id - BLOCK_BASE) / COLUMNS;
					mg_ti_LevelData.BlockColumn = (id - BLOCK_BASE) % COLUMNS;
				}
				else if (id >= START_BASE && id < START_BASE + CELLS)
				{
					num = id - START_BASE;
				}
				else if (id >= 0 && id < CELLS * CODES.Length && id % CODES.Length > 0)
				{
					mg_ti_LevelData.Cells[id / CODES.Length / COLUMNS, id / CODES.Length % COLUMNS] = CODES[id % CODES.Length];
					num3++;
				}
			}
			if (_slot < 0 || num2 != num3)
			{
				return null;
			}
			if (num >= 0)
			{
				mg_ti_LevelData.StartRow = num / COLUMNS;
				mg_ti_LevelData.StartColumn = num % COLUMNS;
			}
			if (mg_ti_LevelData.HasBlock && !mg_ti_Board.Inside(mg_ti_LevelData.BlockRow, mg_ti_LevelData.BlockColumn))
			{
				return null;
			}
			return mg_ti_LevelData;
		}
	}
}
