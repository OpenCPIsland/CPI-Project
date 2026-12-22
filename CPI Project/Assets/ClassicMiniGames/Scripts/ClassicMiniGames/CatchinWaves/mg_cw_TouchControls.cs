using UnityEngine;
using UnityEngine.UI;

namespace CatchinWaves
{
	public class mg_cw_TouchControls : MonoBehaviour
	{
		public const int BALANCE = 4;

		public mg_cw_TouchPress[] Buttons;

		public Image[] Images;

		public CanvasGroup RootGroup;

		public float IdleAlpha = 0.6f;

		public float ActiveAlpha = 0.95f;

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
				if (Images[i] != null)
				{
					Color color = Pressed(i) ? new Color(0.75f, 0.75f, 0.75f, ActiveAlpha) : new Color(1f, 1f, 1f, IdleAlpha);
					if (Images[i].color != color)
					{
						Images[i].color = color;
					}
				}
			}
		}
	}
}
