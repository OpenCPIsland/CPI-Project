using UnityEngine;
using UnityEngine.UI;

namespace ThinIce
{
	public class mg_ti_TouchControls : MonoBehaviour
	{
		public mg_ti_TouchPress[] Buttons;

		public Image[] Images;

		public Sprite Normal;

		public Sprite Down;

		public CanvasGroup RootGroup;

		public bool Visible
		{
			get;
			private set;
		}

		public bool Pressed(int _index)
		{
			return Visible && Buttons != null && _index < Buttons.Length && Buttons[_index] != null && Buttons[_index].Pressed;
		}

		public void SetVisible(bool _visible)
		{
			Visible = _visible;
			if (RootGroup != null)
			{
				RootGroup.alpha = _visible ? 1f : 0f;
				RootGroup.blocksRaycasts = _visible;
				RootGroup.interactable = _visible;
			}
		}

		private void LateUpdate()
		{
			if (Images == null)
			{
				return;
			}
			for (int i = 0; i < Images.Length; i++)
			{
				Sprite sprite = Pressed(i) ? Down : Normal;
				if (Images[i] != null && sprite != null && Images[i].sprite != sprite)
				{
					Images[i].sprite = sprite;
				}
			}
		}
	}
}
