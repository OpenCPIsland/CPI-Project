namespace PuffleLaunch
{
	public class mg_pl_PuffleO : mg_pl_Item
	{
		private double m_homeX;

		private double m_homeY;

		private double m_motionX;

		private double m_motionY;

		private bool m_collected;

		private bool m_emptied;

		public override void Setup(mg_pl_World _world)
		{
			base.Setup(_world);
			m_homeX = base.X;
			m_homeY = base.Y;
		}

		public override void Tick(double _speed)
		{
			if (!m_collected || m_emptied)
			{
				if (UpdateVisible() && m_emptied)
				{
					Art.GotoAndStop("done");
				}
			}
			if (m_collected)
			{
				return;
			}
			if (DistanceTo(base.Player) < World.Config.PuffleORadius)
			{
				World.CollectPuffleO();
				Collect();
			}
			else if (World.Magnet != null && World.Magnet.IsAlive)
			{
				FollowMagnet(World.Magnet);
			}
		}

		private void FollowMagnet(mg_pl_BossMagnet _magnet)
		{
			double num = _magnet.X + (double)_magnet.MagnetOffset.x;
			double num2 = _magnet.Y + (double)_magnet.MagnetOffset.y;
			double num3 = mg_pl_Math.Distance(base.X, base.Y, num, num2);
			if (num3 < _magnet.MagnetRange)
			{
				double angle = mg_pl_Math.Angle(base.X, base.Y, num, num2);
				double strength = (_magnet.MagnetRange - num3) / 100.0;
				m_motionX += mg_pl_Math.MotionX(angle, strength);
				m_motionY += mg_pl_Math.MotionY(angle, strength);
			}
			m_motionX *= 0.9;
			m_motionY *= 0.9;
			MoveBy(m_motionX, m_motionY);
			if (num3 < World.Config.PuffleORadius)
			{
				Collect();
				_magnet.Laugh();
			}
		}

		private void Collect()
		{
			m_collected = true;
			SetShown(true);
			Art.GotoAndStop("collected");
		}

		public override void OnClipEvent(mg_pl_Clip _clip, string _event)
		{
			if (_event == "reset")
			{
				MoveTo(m_homeX, m_homeY);
				m_emptied = true;
			}
		}
	}
}
