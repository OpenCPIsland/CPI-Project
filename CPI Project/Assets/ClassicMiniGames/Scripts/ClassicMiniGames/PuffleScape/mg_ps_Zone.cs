using System.Collections.Generic;
using UnityEngine;

namespace PuffleScape
{
	public abstract class mg_ps_Zone : MonoBehaviour
	{
		private readonly List<Collider2D> m_inside = new List<Collider2D>();

		protected List<Collider2D> Inside
		{
			get
			{
				m_inside.RemoveAll(IsGone);
				return m_inside;
			}
		}

		public virtual void Step(mg_ps_GameLogic _game)
		{
		}

		protected bool ContainsPuffle(mg_ps_GameLogic _game)
		{
			return m_inside.Contains(_game.Puffle.Collider);
		}

		private static bool IsGone(Collider2D _collider)
		{
			return _collider == null || !_collider.enabled || !_collider.gameObject.activeInHierarchy;
		}

		private void OnTriggerEnter2D(Collider2D _other)
		{
			if (!_other.isTrigger && _other.attachedRigidbody != null && !m_inside.Contains(_other))
			{
				m_inside.Add(_other);
			}
		}

		private void OnTriggerExit2D(Collider2D _other)
		{
			m_inside.Remove(_other);
		}
	}
}
