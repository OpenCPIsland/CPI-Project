using System;
using UnityEngine;

namespace PuffleScape
{
	public class mg_ps_Pickup : MonoBehaviour
	{
		public mg_ps_EPickup Type;

		public float TimeLimit;

		public GameObject Available;

		public GameObject Expired;

		public mg_ps_PickupTimer Timer;

		private float m_elapsed;

		private bool m_done;

		public event Action<mg_ps_Pickup> Collected;

		public event Action<mg_ps_Pickup> TimedOut;

		private void Awake()
		{
			Available.SetActive(true);
			if (Expired != null)
			{
				Expired.SetActive(false);
			}
			Timer.gameObject.SetActive(TimeLimit > 0f);
			Timer.SetRemaining(1f);
		}

		public void Step(float _deltaTime)
		{
			if (m_done || TimeLimit <= 0f)
			{
				return;
			}
			m_elapsed += _deltaTime;
			Timer.SetRemaining(1f - m_elapsed / TimeLimit);
			if (m_elapsed >= TimeLimit)
			{
				m_done = true;
				Timer.gameObject.SetActive(false);
				if (Expired != null)
				{
					Available.SetActive(false);
					Expired.SetActive(true);
				}
				if (TimedOut != null)
				{
					TimedOut(this);
				}
			}
		}

		private void OnTriggerEnter2D(Collider2D _other)
		{
			if (!m_done && _other.GetComponent<mg_ps_Puffle>() != null)
			{
				m_done = true;
				base.gameObject.SetActive(false);
				if (Collected != null)
				{
					Collected(this);
				}
			}
		}
	}
}
