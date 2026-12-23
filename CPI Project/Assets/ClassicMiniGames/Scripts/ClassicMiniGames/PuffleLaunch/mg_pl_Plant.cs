using System;

namespace PuffleLaunch
{
	public class mg_pl_Plant : mg_pl_Body
	{
		private double m_motionR;

		private double m_scale = 1.0;

		private int m_pot;

		public bool IsShrinking
		{
			get;
			set;
		}

		public override void Setup(mg_pl_World _world)
		{
			base.Setup(_world);
			m_pot = UnityEngine.Random.Range(1, 4);
		}

		public override void Tick(double _speed)
		{
			if (UpdateVisible())
			{
				ShowPot("art");
			}
			if (!base.Player.InCannon && !IsShrinking && DistanceTo(base.Player) < 50.0)
			{
				Art.GotoAndStop("bump");
				ShowPot("art.art");
				World.ForceSlow = false;
				double angle = mg_pl_Math.Angle(base.X, base.Y, base.Player.X, base.Player.Y);
				double num = mg_pl_Math.MotionX(angle, 50.0);
				double num2 = mg_pl_Math.MotionY(angle, 50.0);
				base.Player.SetMotion(num * 0.8, num2 * 0.8);
				Push((0.0 - num) / 4.0, (0.0 - num2) / 4.0);
			}
			if (IsShrinking)
			{
				m_motionR += 4.0;
				m_scale *= 0.9;
				SetScale(m_scale, m_scale);
				if (m_scale < 0.01)
				{
					Remove();
					return;
				}
			}
			m_motionR *= 1.0 - 0.1 * _speed;
			PullHome(0.001, 1.0, 0.1, _speed);
			base.Rotation += m_motionR;
		}

		private void ShowPot(string _path)
		{
			mg_pl_Clip mg_pl_Clip = Art.Find(_path);
			if (mg_pl_Clip != null)
			{
				mg_pl_Clip.GotoAndStop(m_pot);
			}
		}
	}
}
