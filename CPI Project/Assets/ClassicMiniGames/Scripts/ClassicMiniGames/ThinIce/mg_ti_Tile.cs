using UnityEngine;

namespace ThinIce
{
	public class mg_ti_Tile : MonoBehaviour
	{
		public mg_ti_ETile Type;

		public int Row
		{
			get
			{
				return Mathf.RoundToInt(0f - base.transform.localPosition.y);
			}
		}

		public int Column
		{
			get
			{
				return Mathf.RoundToInt(base.transform.localPosition.x);
			}
		}
	}
}
