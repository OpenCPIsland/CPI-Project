using UnityEngine;
using UnityEngine.UI;

namespace ThinIce
{
	public abstract class mg_ti_Panel : MonoBehaviour
	{
		public Button DefaultButton;

		public Button CancelButton;

		public bool IsOpen
		{
			get
			{
				return base.gameObject.activeSelf;
			}
		}

		public virtual void Open()
		{
			base.gameObject.SetActive(true);
		}

		public virtual void Close()
		{
			base.gameObject.SetActive(false);
		}
	}
}
