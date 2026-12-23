using UnityEngine;

namespace PuffleLaunch
{
	public class mg_pl_BossMagnet : mg_pl_Boss
	{
		public Vector2 MagnetOffset = new Vector2(0f, 120f);

		public float MagnetRange = 300f;

		public Vector2[] Path;

		private const double REACHED = 100.0;

		private int m_point = -1;

		private bool m_moving;

		public override void Setup(mg_pl_World _world)
		{
			base.Setup(_world);
			World.Magnet = this;
		}

		public void Laugh()
		{
			Art.GotoAndStop("laugh");
		}

		protected override void TickBoss(double _speed)
		{
			CheckBlow();
			Fall();
			if (base.IsAlive)
			{
				FollowPath();
			}
			MoveToTarget(_speed);
		}

		private void FollowPath()
		{
			if (m_moving)
			{
				m_moving = mg_pl_Math.Distance(base.X, base.Y, base.TargetX, base.TargetY) >= REACHED;
			}
			else if (m_point + 1 < Path.Length)
			{
				m_point++;
				base.TargetX = Path[m_point].x;
				base.TargetY = Path[m_point].y;
				m_moving = true;
			}
		}
	}
}
