using System;

namespace PuffleLaunch
{
	public class mg_pl_Camera
	{
		private const double START_PULL = 20.0;

		private const double START_FRICTION = 0.7;

		private readonly mg_pl_Player m_player;

		private double m_motionX;

		private double m_motionY;

		private double m_pull = START_PULL;

		private double m_friction = START_FRICTION;

		private double m_zoomMotion;

		private bool m_locked = true;

		private mg_pl_Item m_target;

		private int m_targetFrames;

		public double X
		{
			get;
			private set;
		}

		public double Y
		{
			get;
			private set;
		}

		public double Zoom
		{
			get;
			private set;
		}

		public double TargetZoom
		{
			get;
			set;
		}

		public mg_pl_Camera(mg_pl_Player _player)
		{
			m_player = _player;
			m_target = _player;
			Zoom = 100.0;
			TargetZoom = 100.0;
		}

		public void Restart()
		{
			X = 0.0;
			Y = 0.0;
			m_locked = true;
		}

		public void Chase()
		{
			m_locked = false;
			m_pull = START_PULL;
			m_friction = START_FRICTION;
		}

		public void Follow(mg_pl_Item _target, int _frames)
		{
			m_target = _target;
			m_targetFrames = _frames;
			m_locked = false;
		}

		public void StopZoom()
		{
			m_zoomMotion = 0.0;
		}

		public void Tick()
		{
			if (m_targetFrames > 0)
			{
				m_targetFrames--;
				if (m_targetFrames == 0)
				{
					m_target = m_player;
					Chase();
				}
			}
			double num = X;
			double num2 = Y;
			num2 += Limit(m_target.Y + num2 + mg_pl_Constants.WORLD_Y, 200.0, 280.0);
			num += Limit(m_target.X + num + mg_pl_Constants.WORLD_X, 300.0, 460.0);
			if (m_locked)
			{
				if (m_player.IsAlive)
				{
					X = num;
					Y = num2;
					m_motionX = 0.0;
					m_motionY = 0.0;
				}
				return;
			}
			double num3 = mg_pl_Math.Distance(X, Y, num, num2);
			if (num3 > 10.0)
			{
				double angle = mg_pl_Math.Angle(X, Y, num, num2);
				m_motionX += mg_pl_Math.MotionX(angle, num3 * 2.0 / m_pull);
				m_motionY += mg_pl_Math.MotionY(angle, num3 * 2.0 / m_pull);
			}
			m_motionX *= m_friction;
			m_motionY *= m_friction;
			X += m_motionX;
			Y += m_motionY;
			if (m_pull > 2.0)
			{
				m_pull -= 0.375;
			}
			if (m_friction > 0.4)
			{
				m_friction -= 0.00625;
			}
			if (mg_pl_Math.Distance(X, Y, num, num2) <= 10.0)
			{
				m_locked = true;
			}
		}

		private static double Limit(double _value, double _min, double _max)
		{
			if (_value > _max)
			{
				return _max - _value;
			}
			return (_value < _min) ? (_min - _value) : 0.0;
		}

		public void TickZoom()
		{
			if (Zoom < TargetZoom)
			{
				m_zoomMotion += 0.2;
			}
			else if (Zoom > TargetZoom)
			{
				m_zoomMotion -= 0.2;
			}
			m_zoomMotion *= 0.8;
			Zoom = Math.Max(1.0, Math.Min(100.0, Zoom + m_zoomMotion));
		}
	}
}
