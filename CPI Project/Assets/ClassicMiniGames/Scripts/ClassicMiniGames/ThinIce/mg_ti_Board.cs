using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace ThinIce
{
	public class mg_ti_Board : MonoBehaviour
	{
		private const string BUNDLE = "classicminigames/mg-thinice.sa.unity3d.txt";

		private static T LoadFromBundle<T>(string _path) where T : UnityEngine.Object
		{
			AsyncOperationHandle<IList<IResourceLocation>> locations = Addressables.LoadResourceLocationsAsync(new List<object> { _path, BUNDLE }, Addressables.MergeMode.Intersection, typeof(T));
			IList<IResourceLocation> found = locations.WaitForCompletion();
			T asset = (found != null && found.Count > 0) ? Addressables.LoadAssetAsync<T>(found[0]).WaitForCompletion() : null;
			Addressables.Release(locations);
			return asset;
		}

		public const int ROWS = 15;

		public const int COLUMNS = 19;

		private static readonly Color SECRET_TINT = new Color(0.7f, 0.45f, 1f, 1f);

		public mg_ti_Tile[] TilePrefabs;

		public mg_ti_Level CustomLevel;

		public Transform BlockPrefab;

		public mg_ti_Warp WarpPrefab;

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
			GameObject original = LoadFromBundle<GameObject>(mg_ti_Constants.LEVEL_ROOT + _level);
			Level = Instantiate(original, base.transform, false).GetComponent<mg_ti_Level>();
			foreach (mg_ti_Tile tile in Level.Tiles.GetComponentsInChildren<mg_ti_Tile>())
			{
				Place(tile);
			}
		}

		public void Load(mg_ti_LevelData _data)
		{
			Load(_data, false);
		}

		public void Load(mg_ti_LevelData _data, bool _reveal)
		{
			Clear();
			Level = Instantiate(CustomLevel, base.transform, false);
			Level.Secret = null;
			for (int i = 0; i < ROWS; i++)
			{
				for (int j = 0; j < COLUMNS; j++)
				{
					mg_ti_ETile tile = _data.Cells[i, j];
					if (tile == mg_ti_ETile.Empty)
					{
						continue;
					}
					if (tile == mg_ti_ETile.SecretButton && !_reveal)
					{
						ShowTile(i, j, mg_ti_ETile.HiddenPath);
						m_cells[i, j] = mg_ti_ETile.SecretButton;
					}
					else if (!_data.Secret[i, j])
					{
						SetCell(i, j, tile);
					}
					else if (_reveal)
					{
						SetCell(i, j, mg_ti_ETile.Wall);
						Tint(m_tiles[i, j], SECRET_TINT);
					}
					else
					{
						SetCell(i, j, mg_ti_ETile.Wall);
						AddSecret(i, j, tile);
					}
				}
			}
			Level.Goal = _data.Goal;
			if (_data.HasBlock)
			{
				Level.Block = Instantiate(BlockPrefab, Level.transform, false);
				Level.Block.localPosition = new Vector3(_data.BlockColumn, -_data.BlockRow, 0f);
			}
			System.Collections.Generic.List<int> list = _data.Find(mg_ti_ETile.Warp);
			Level.Warps = new mg_ti_Warp[(list.Count == 2) ? 2 : 0];
			for (int k = 0; k < Level.Warps.Length; k++)
			{
				mg_ti_Warp mg_ti_Warp = Instantiate(WarpPrefab, Level.transform, false);
				mg_ti_Warp.transform.localPosition = new Vector3(list[k] % COLUMNS, -(list[k] / COLUMNS), 0f);
				Level.Warps[k] = mg_ti_Warp;
			}
		}

		private void AddSecret(int _row, int _column, mg_ti_ETile _tile)
		{
			if (Level.Secret == null)
			{
				GameObject gameObject = new GameObject("Secret");
				gameObject.transform.SetParent(Level.transform, false);
				Level.Secret = gameObject.AddComponent<mg_ti_Secret>();
				Level.Secret.Tiles = gameObject.transform;
				Level.Secret.Bags = new mg_ti_Tile[0];
			}
			GameObject gameObject2 = new GameObject(_tile.ToString());
			gameObject2.transform.SetParent(Level.Secret.Tiles, false);
			gameObject2.transform.localPosition = new Vector3(_column, -_row, 0f);
			gameObject2.AddComponent<mg_ti_Tile>().Type = _tile;
		}

		private static void Tint(mg_ti_Tile _tile, Color _color)
		{
			if (_tile == null)
			{
				return;
			}
			foreach (SpriteRenderer spriteRenderer in _tile.GetComponentsInChildren<SpriteRenderer>(true))
			{
				spriteRenderer.color = _color;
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
