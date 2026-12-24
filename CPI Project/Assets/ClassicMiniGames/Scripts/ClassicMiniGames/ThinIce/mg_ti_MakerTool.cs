using UnityEngine;
using UnityEngine.UI;

namespace ThinIce
{
	[RequireComponent(typeof(Button))]
	public class mg_ti_MakerTool : MonoBehaviour
	{
		public mg_ti_EMakerTool Tool;

		public mg_ti_ETile Tile;

		public GameObject Selected;

		public Button Button
		{
			get
			{
				return GetComponent<Button>();
			}
		}

		public void Select(bool _selected)
		{
			if (Selected != null && Selected.activeSelf != _selected)
			{
				Selected.SetActive(_selected);
			}
		}
	}
}
