using System;
using UnityEngine;

namespace PuffleScape
{
	public class mg_ps_Instructions : mg_ps_Panel
	{
		public GameObject[] MouseTexts;

		public GameObject[] TouchTexts;

		public GameObject[] PadTexts;

		public event Action Closed;

		private void Awake()
		{
			CancelButton.onClick.AddListener(delegate
			{
				Close();
				if (Closed != null)
				{
					Closed();
				}
			});
		}

		public void SetDevice(mg_ps_EDevice _device)
		{
			SetActive(MouseTexts, _device == mg_ps_EDevice.Mouse);
			SetActive(TouchTexts, _device == mg_ps_EDevice.Touch);
			SetActive(PadTexts, _device == mg_ps_EDevice.Pad);
		}

		private static void SetActive(GameObject[] _objects, bool _active)
		{
			foreach (GameObject item in _objects)
			{
				if (item.activeSelf != _active)
				{
					item.SetActive(_active);
				}
			}
		}
	}
}
