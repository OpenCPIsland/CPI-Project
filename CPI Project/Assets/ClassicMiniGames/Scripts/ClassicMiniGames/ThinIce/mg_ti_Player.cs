using System;
using UnityEngine;

namespace ThinIce
{
	public class mg_ti_Player : MonoBehaviour
	{
		public GameObject Burning;

		public GameObject Sinking;

		public GameObject Igniting;

		public mg_ti_AnimationEvents SinkEvents;

		public mg_ti_AnimationEvents IgniteEvents;

		public event Action Sunk;

		private void Awake()
		{
			SinkEvents.Finished += delegate
			{
				if (Sunk != null)
				{
					Sunk();
				}
			};
			IgniteEvents.Finished += Burn;
		}

		public void Burn()
		{
			Show(Burning);
		}

		public void Hide()
		{
			Show(null);
		}

		public void Sink()
		{
			Show(Sinking);
		}

		public void Ignite()
		{
			Show(null);
			Show(Igniting);
		}

		private void Show(GameObject _state)
		{
			Burning.SetActive(_state == Burning);
			Sinking.SetActive(_state == Sinking);
			Igniting.SetActive(_state == Igniting);
		}
	}
}
