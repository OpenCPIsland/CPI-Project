using TMPro;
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

		protected static void SetUsable(Button _button, bool _usable)
		{
			_button.interactable = _usable;
			Color color = _usable ? Color.white : new Color(0.55f, 0.55f, 0.55f, 0.6f);
			if (_button.image != null)
			{
				_button.image.color = color;
			}
			foreach (TextMeshProUGUI text in _button.GetComponentsInChildren<TextMeshProUGUI>(true))
			{
				text.alpha = _usable ? 1f : 0.6f;
			}
		}
	}
}
