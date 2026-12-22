using UnityEngine;

namespace AquaGrabber
{
	public class mg_ag_Tile : MonoBehaviour
	{
		public int Code = 1;

		public int Columns = 1;

		public int Rows = 1;

		public mg_ag_Clip Clip;

		public int Column(float _size)
		{
			return Mathf.RoundToInt(((RectTransform)base.transform).anchoredPosition.x / _size);
		}

		public int Row(float _size)
		{
			return Mathf.RoundToInt((0f - ((RectTransform)base.transform).anchoredPosition.y) / _size);
		}
	}
}
