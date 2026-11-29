using UnityEngine;
using UnityEngine.UI;

namespace ClubPenguin.ClothingDesigner.Inventory
{
	public class SavedOutfitCell : MonoBehaviour
	{
		[SerializeField]
		private Button deleteButton;

		public Button DeleteButton
		{
			get
			{
				return deleteButton;
			}
		}

		public void SetEditable(bool isEditable)
		{
			if (deleteButton != null)
			{
				deleteButton.gameObject.SetActive(isEditable);
			}
		}
	}
}
