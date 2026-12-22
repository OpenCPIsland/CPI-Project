using UnityEngine;
using UnityEngine.UI;

namespace PuffleScape
{
	public abstract class mg_ps_Panel : MonoBehaviour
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

		public virtual bool AcceptsInput
		{
			get
			{
				return IsOpen;
			}
		}

		public virtual void Open()
		{
			base.gameObject.SetActive(true);
			base.transform.SetAsLastSibling();
		}

		public virtual void Close()
		{
			base.gameObject.SetActive(false);
		}
	}
}
