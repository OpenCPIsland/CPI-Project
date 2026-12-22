using UnityEngine;

namespace AquaGrabber
{
	public class mg_ag_LevelMap : MonoBehaviour
	{
		public int Columns;

		public int Rows;

		public int HazardColumns;

		public int HazardRows;

		public mg_ag_Clip Tiles;

		public mg_ag_Clip Hazards;

		public mg_ag_Clip Creatures;

		public mg_ag_Clip Foreground;

		public Vector2 PlayerStart;

		public Vector2 Net;

		public float DepthFactor;

		public int ShipParts;

		public int ShipPartsNeeded;

		public int TimeLimit;

		public int KrakenChance;

		internal mg_ag_TileRef[][] Read(Component _layer, int _rows, int _columns, float _size)
		{
			mg_ag_TileRef[][] array = new mg_ag_TileRef[_rows][];
			for (int i = 0; i < _rows; i++)
			{
				array[i] = new mg_ag_TileRef[_columns];
				for (int j = 0; j < _columns; j++)
				{
					array[i][j] = new mg_ag_TileRef();
				}
			}
			foreach (mg_ag_Tile tile in _layer.GetComponentsInChildren<mg_ag_Tile>(true))
			{
				if (tile.Clip != null)
				{
					tile.Clip.SetPresent(false);
				}
				int num = tile.Row(_size);
				int num2 = tile.Column(_size);
				for (int k = num; k < num + tile.Rows; k++)
				{
					for (int l = num2; l < num2 + tile.Columns; l++)
					{
						if (k >= 0 && k < _rows && l >= 0 && l < _columns)
						{
							array[k][l].Link = tile.Code;
							array[k][l].Tile = tile.Clip;
						}
					}
				}
			}
			return array;
		}
	}
}
