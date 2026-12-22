using UnityEngine;

namespace ThinIce
{
	public class mg_ti_Level : MonoBehaviour
	{
		public int Goal;

		public Transform Tiles;

		public mg_ti_Tile BonusBag;

		public Transform Block;

		public mg_ti_Warp[] Warps;

		public mg_ti_Secret Secret;
	}
}
