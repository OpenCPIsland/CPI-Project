using UnityEngine;

namespace CardJitsu
{
	public class mg_cj_WaterRow
	{
		public readonly RectTransform Transform;

		public readonly mg_cj_WaterCell[] Cells;

		public int Distance;

		public bool IsDropping
		{
			get
			{
				return Cells[0].IsDropping;
			}
		}

		public mg_cj_WaterRow(RectTransform _parent, mg_cj_WaterCell _prefab, Vector2 _columnStep, int _columns)
		{
			Transform = (RectTransform)new GameObject("Row", typeof(RectTransform)).transform;
			Transform.SetParent(_parent, false);
			Transform.anchorMin = Vector2.up;
			Transform.anchorMax = Vector2.up;
			Transform.pivot = Vector2.up;
			Transform.sizeDelta = Vector2.zero;
			Cells = new mg_cj_WaterCell[_columns];
			for (int i = _columns - 1; i >= 0; i--)
			{
				Cells[i] = Object.Instantiate(_prefab, Transform, false);
				((RectTransform)Cells[i].transform).anchoredPosition = new Vector2(_columnStep.x * i, 0f - _columnStep.y * i);
			}
		}

		public void Show(mg_cj_WaterStack[] _data)
		{
			for (int i = 0; i < Cells.Length; i++)
			{
				Cells[i].Show(_data[i]);
			}
		}

		public void SetVisible(bool _visible)
		{
			Transform.gameObject.SetActive(_visible);
		}

		public void StartDrop()
		{
			foreach (mg_cj_WaterCell cell in Cells)
			{
				cell.StartDrop();
			}
		}

		public void EndDrop()
		{
			foreach (mg_cj_WaterCell cell in Cells)
			{
				cell.EndDrop();
			}
		}

		public void Tick()
		{
			foreach (mg_cj_WaterCell cell in Cells)
			{
				cell.Tick();
			}
		}
	}
}
