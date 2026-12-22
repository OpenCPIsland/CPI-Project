using UnityEngine;

namespace ThinIce
{
	public class mg_ti_TouchControls : MonoBehaviour
	{
		public mg_ti_TouchPress[] Buttons;

		public bool Visible
		{
			get
			{
				return base.gameObject.activeSelf;
			}
			set
			{
				if (base.gameObject.activeSelf != value)
				{
					base.gameObject.SetActive(value);
				}
			}
		}

		public bool Pressed(int _direction)
		{
			return Visible && Buttons[_direction].Pressed;
		}
	}
}
