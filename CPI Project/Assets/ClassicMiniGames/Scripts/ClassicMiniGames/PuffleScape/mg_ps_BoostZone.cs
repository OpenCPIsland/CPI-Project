using UnityEngine;

namespace PuffleScape
{
	public class mg_ps_BoostZone : mg_ps_Zone
	{
		public Vector2 MinimumSpeed;

		public bool SetSpeed;

		public Vector2 Speed;

		private bool m_used;

		public override void Step(mg_ps_GameLogic _game)
		{
			if (m_used || !ContainsPuffle(_game))
			{
				return;
			}
			m_used = true;
			Rigidbody2D rigidbody = _game.Puffle.Rigidbody;
			Vector2 linearVelocity = rigidbody.linearVelocity;
			if (Reaches(linearVelocity.x, MinimumSpeed.x) && Reaches(linearVelocity.y, MinimumSpeed.y))
			{
				rigidbody.linearVelocity = SetSpeed ? Speed : (linearVelocity + Speed);
			}
		}

		private static bool Reaches(float _speed, float _minimum)
		{
			return _minimum == 0f || ((_minimum > 0f) ? (_speed > _minimum) : (_speed < _minimum));
		}
	}
}
