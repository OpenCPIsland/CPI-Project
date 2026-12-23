using System;

namespace PuffleLaunch
{
	public class mg_pl_ShatterBox : mg_pl_Body
	{
		public mg_pl_HitZone Zone;

		private const int BROKEN = 4;

		private int m_look;

		private int m_state;

		private int m_wait;

		public bool IsWhole
		{
			get
			{
				return m_state < BROKEN;
			}
		}

		public override void Setup(mg_pl_World _world)
		{
			base.Setup(_world);
			m_look = UnityEngine.Random.Range(0, 3);
			m_state = m_look;
		}

		public override void Tick(double _speed)
		{
			if (!IsWhole && !base.Player.IsAlive)
			{
				m_state = m_look;
				Art.GotoAndStop("reappear");
			}
			if (UpdateVisible())
			{
				Art.GotoAndStop("break" + m_state + "still");
			}
			double _hitX;
			double _hitY;
			if (m_wait > 0)
			{
				m_wait--;
			}
			else if (IsWhole && !base.Player.InCannon && Zone.Find(base.X, base.Y, base.Player, false, out _hitX, out _hitY))
			{
				double angle = mg_pl_Math.Angle(_hitX, _hitY, base.X, base.Y);
				double num = mg_pl_Math.MotionX(angle, 20.0);
				double num2 = mg_pl_Math.MotionY(angle, 20.0);
				Push(num / 2.0, num2 / 2.0);
				if (Math.Abs(num) > Math.Abs(num2))
				{
					num *= 1.5;
					num2 *= 0.5;
				}
				else
				{
					num *= 0.5;
				}
				base.Player.SetMotion(num * -0.7, num2 * -1.3, Math.Abs(num) + Math.Abs(num2));
				Shatter();
			}
			PullHome(0.95, 1.0, 0.3, _speed);
		}

		public void Shatter()
		{
			m_state = BROKEN;
			Restart("break0still", "break4");
			m_wait++;
		}

		public override void OnClipEvent(mg_pl_Clip _clip, string _event)
		{
			if (_event == "reappear")
			{
				Art.GotoAndStop("break" + m_state);
			}
		}
	}
}
