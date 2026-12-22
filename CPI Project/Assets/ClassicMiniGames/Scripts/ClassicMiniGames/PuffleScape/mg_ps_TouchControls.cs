using UnityEngine;

namespace PuffleScape
{
	public class mg_ps_TouchControls : MonoBehaviour
	{
		public mg_ps_TouchPress Left;

		public mg_ps_TouchPress Right;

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

		public int Direction
		{
			get
			{
				return Visible ? ((Right.Pressed ? 1 : 0) - (Left.Pressed ? 1 : 0)) : 0;
			}
		}
	}
}
