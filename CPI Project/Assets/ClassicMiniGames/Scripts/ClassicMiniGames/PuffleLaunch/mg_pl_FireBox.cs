using System;

namespace PuffleLaunch
{
	public class mg_pl_FireBox : mg_pl_Item
	{
		public mg_pl_HitZone Zone;

		private const int LONG_LIFE = 48;

		private const int STATES = 3;

		private double m_motionX;

		private double m_motionY;

		private double m_wind;

		private int m_life;

		private int m_time;

		private int m_state = 1;

		public bool IsAlive
		{
			get;
			private set;
		}

		public double MotionX
		{
			get
			{
				return m_motionX;
			}
		}

		public void Throw(double _motionX, double _motionY, int _life, double _wind)
		{
			m_motionX = _motionX;
			m_motionY = _motionY;
			m_life = _life;
			m_time = _life;
			m_wind = _wind;
			IsAlive = true;
			SetShown(true);
		}

		public override void Tick(double _speed)
		{
			double _hitX;
			double _hitY;
			if (IsAlive && !base.Player.InCannon && Zone.Find(base.X, base.Y, base.Player, false, out _hitX, out _hitY))
			{
				Explode(_hitX, _hitY);
			}
			if (m_time > 0)
			{
				m_time--;
			}
			else
			{
				m_time = m_life;
				if (IsAlive)
				{
					Age();
				}
			}
			m_motionY -= 0.2;
			m_motionX -= m_wind;
			m_motionX *= 1.0 - 0.02 * _speed;
			m_motionY *= 1.0 - 0.02 * _speed;
			MoveBy(m_motionX * _speed, m_motionY * _speed);
			if (m_state > STATES && DistanceTo(base.Player) < 160.0 && !base.Player.InCannon)
			{
				base.Player.SetMotion(base.Player.MotionX, -30.0, 60.0);
			}
		}

		private void Age()
		{
			m_state++;
			if (m_state > STATES)
			{
				IsAlive = false;
				Art.GotoAndStop("expire");
				return;
			}
			if (m_state == 2)
			{
				World.NewestFireBox = this;
			}
			Art.GotoAndStop("still" + m_state);
		}

		private void Explode(double _x, double _y)
		{
			double num = mg_pl_Math.Angle(_x, _y, base.X, base.Y);
			double num2 = mg_pl_Math.MotionX(num, 20.0);
			double num3 = mg_pl_Math.MotionY(num, 20.0);
			m_motionX += num2 * 3.0;
			m_motionY += num3 * 3.0;
			double num4 = -1.1;
			double num5 = -2.0;
			if (m_life == LONG_LIFE && m_state > 1)
			{
				num4 = (m_state == 2) ? (-0.9) : (-0.7);
				num5 = (m_state == 2) ? (-1.7) : (-1.3);
			}
			double num6 = num2 * num4;
			base.Player.SetMotion((num6 < 0.0) ? (num6 * 0.5) : num6, num3 * num5, Math.Abs(num2) + Math.Abs(num3) + 30.0);
			base.Rotation = num - 90.0;
			Restart("still1", "explode");
			IsAlive = false;
		}

		public override void OnClipEvent(mg_pl_Clip _clip, string _event)
		{
			if (_event == "destroy")
			{
				Remove();
			}
		}
	}
}
