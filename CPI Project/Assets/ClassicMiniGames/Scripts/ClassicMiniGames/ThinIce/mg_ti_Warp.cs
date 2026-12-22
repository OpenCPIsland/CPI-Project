using UnityEngine;

namespace ThinIce
{
	public class mg_ti_Warp : MonoBehaviour
	{
		public GameObject Normal;

		public GameObject Charged;

		public void Show(bool _open, bool _charged)
		{
			SetActive(Normal, _open && !_charged);
			SetActive(Charged, _open && _charged);
		}

		private static void SetActive(GameObject _object, bool _active)
		{
			if (_object.activeSelf != _active)
			{
				_object.SetActive(_active);
			}
		}
	}
}
