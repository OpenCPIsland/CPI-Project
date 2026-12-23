using UnityEngine;

namespace ThinIce
{
	public class mg_ti_Board : MonoBehaviour
	{
		public const int ROWS = 15;

		public const int COLUMNS = 19;

		public mg_ti_Tile[] TilePrefabs;

		private readonly mg_ti_ETile[,] m_cells = new mg_ti_ETile[ROWS, COLUMNS];

		private readonly mg_ti_Tile[,] m_tiles = new mg_ti_Tile[ROWS, COLUMNS];

		public mg_ti_Level Level
		{
			get;
			private set;
		}

		public void Load(string _level)
		{
			Clear();
			GameObject original = ClassicMinigameAssets.Load<GameObject>(mg_ti_Constants.LEVEL_ROOT + _level);
			Level = Instantiate(original, base.transform, false).GetComponent<mg_ti_Level>();
			foreach (mg_ti_Tile tile in Level.Tiles.GetComponentsInChildren<mg_ti_Tile>())
			{
				Place(tile);
			}
		}

		public void Clear()
		{
			if (Level != null)
			{
				Level.gameObject.SetActive(false);
				Destroy(Level.gameObject);
				Level = null;
			}
			for (int i = 0; i < ROWS; i++)
			{
				for (int j = 0; j < COLUMNS; j++)
				{
					m_cells[i, j] = mg_ti_ETile.Empty;
					m_tiles[i, j] = null;
				}
			}
		}

		public static bool Inside(int _row, int _column)
		{
			return _row >= 0 && _row < ROWS && _column >= 0 && _column < COLUMNS;
		}

		public static bool IsSolid(mg_ti_ETile _tile)
		{
			return _tile >= mg_ti_ETile.Wall;
		}

		public mg_ti_ETile Cell(int _row, int _column)
		{
			return Inside(_row, _column) ? m_cells[_row, _column] : mg_ti_ETile.Empty;
		}

		public void SetCell(int _row, int _column, mg_ti_ETile _tile)
		{
			ShowTile(_row, _column, _tile);
			m_cells[_row, _column] = CellType(_tile);
		}

		public void ShowTile(int _row, int _column, mg_ti_ETile _tile)
		{
			mg_ti_Tile tile = Instantiate(FindPrefab(_tile), Level.Tiles, false);
			tile.transform.localPosition = new Vector3(_column, 0f - _row, 0f);
			Replace(_row, _column, tile);
		}

		public void Place(mg_ti_Tile _tile)
		{
			int row = _tile.Row;
			int column = _tile.Column;
			if (_tile.transform.parent != Level.Tiles)
			{
				_tile.transform.SetParent(Level.Tiles, false);
			}
			_tile.gameObject.SetActive(true);
			Replace(row, column, _tile);
			m_cells[row, column] = CellType(_tile.Type);
		}

		private void Replace(int _row, int _column, mg_ti_Tile _tile)
		{
			mg_ti_Tile tile = m_tiles[_row, _column];
			if (tile != null)
			{
				tile.gameObject.SetActive(false);
				Destroy(tile.gameObject);
			}
			m_tiles[_row, _column] = _tile;
		}

		private mg_ti_Tile FindPrefab(mg_ti_ETile _tile)
		{
			foreach (mg_ti_Tile tilePrefab in TilePrefabs)
			{
				if (tilePrefab.Type == _tile)
				{
					return tilePrefab;
				}
			}
			return null;
		}

		private static mg_ti_ETile CellType(mg_ti_ETile _tile)
		{
			return (_tile == mg_ti_ETile.SecretSocket) ? mg_ti_ETile.Socket : _tile;
		}
	}
}
