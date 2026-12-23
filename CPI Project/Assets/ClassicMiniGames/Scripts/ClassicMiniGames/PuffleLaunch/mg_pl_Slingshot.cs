using UnityEngine;

namespace PuffleLaunch
{
	public class mg_pl_Slingshot : mg_pl_Item, mg_pl_ILauncher
	{
		public Vector2 Reach = new Vector2(98f, 166f);

		private const double ROPE_Y = 15.0;

		private mg_pl_Clip m_cannon;

		private mg_pl_Clip m_ropeLeft;

		private mg_pl_Clip m_ropeRight;

		private bool m_hasPuffle;

		private double m_motionX;

		private double m_motionY;

		private double m_pullX;

		private double m_pullY;

		public bool CanFire
		{
			get
			{
				return false;
			}
		}

		public void Shoot()
		{
		}

		public override void Tick(double _speed)
		{
			if (m_hasPuffle)
			{
				SetShown(true);
			}
			else if (UpdateVisible())
			{
				m_cannon = null;
			}
			if (!base.IsShown)
			{
				return;
			}
			if (m_cannon == null)
			{
				m_cannon = Art.Find("cannon");
				m_ropeLeft = Art.Find("ropeL");
				m_ropeRight = Art.Find("ropeR");
			}
			if (!m_hasPuffle && !base.Player.InCannon && base.Player.IsAlive && mg_pl_Math.Distance(CupX, CupY, base.Player.X, base.Player.Y) < 40.0)
			{
				Catch();
			}
			double num = 0.0;
			bool flag = false;
			if (m_hasPuffle)
			{
				num = (World.Input.Right ? 1.0 : 0.0) - (World.Input.Left ? 1.0 : 0.0);
				flag = World.Input.Down;
			}
			Pull(num, flag);
			if (m_hasPuffle)
			{
				base.Player.MoveTo(CupX, CupY);
				if (m_motionY < -20.0 && m_cannon.Y < -4.0)
				{
					Launch();
				}
			}
		}

		private double CupX
		{
			get
			{
				return base.X + Art.X + m_cannon.X;
			}
		}

		private double CupY
		{
			get
			{
				return base.Y + Art.Y + m_cannon.Y;
			}
		}

		private void Catch()
		{
			m_hasPuffle = true;
			m_motionX += base.Player.MotionX;
			m_motionY = System.Math.Max(-10.0, m_motionY + base.Player.MotionY);
			base.Player.Enter(this);
			base.Player.MoveTo(CupX, CupY);
			ShowPuffle(World.PuffleLabel);
		}

		private void ShowPuffle(string _label)
		{
			mg_pl_Clip mg_pl_Clip = m_cannon.Find("window.puffle");
			if (mg_pl_Clip != null)
			{
				mg_pl_Clip.GotoAndStop(_label);
			}
		}

		private void Pull(double _x, bool _down)
		{
			if (_down)
			{
				if (m_cannon.Y < (double)Reach.y)
				{
					m_pullY += 3.0;
				}
				else
				{
					m_motionY = 0.0;
				}
			}
			if (_x != 0.0)
			{
				if (m_cannon.X * _x < (double)Reach.x)
				{
					m_pullX += _x * 2.0;
				}
				else
				{
					m_motionX = 0.0;
				}
			}
			if (System.Math.Abs(m_cannon.X) > 4.0)
			{
				m_motionX -= m_cannon.X * 0.5;
			}
			if (System.Math.Abs(m_cannon.Y) > 4.0)
			{
				m_motionY -= m_cannon.Y * 0.5;
			}
			m_pullX = (_x != 0.0) ? (m_pullX * 0.98) : 0.0;
			m_pullY = _down ? (m_pullY * 0.98) : 0.0;
			m_motionX = (m_motionX + m_pullX) * 0.8;
			m_motionY = (m_motionY + m_pullY) * 0.8;
			double x = System.Math.Max(0f - Reach.x, System.Math.Min(Reach.x, m_cannon.X + m_motionX));
			double y = System.Math.Min(Reach.y, m_cannon.Y + m_motionY);
			m_cannon.SetPosition(x, y);
			Stretch(m_ropeLeft);
			Stretch(m_ropeRight);
		}

		private void Stretch(mg_pl_Clip _rope)
		{
			_rope.Rotation = mg_pl_Math.Angle(_rope.X, _rope.Y, m_cannon.X, m_cannon.Y - ROPE_Y);
			_rope.XScale = mg_pl_Math.Distance(_rope.X, _rope.Y, m_cannon.X, m_cannon.Y - ROPE_Y);
		}

		private void Launch()
		{
			m_hasPuffle = false;
			ShowPuffle("none");
			base.Player.Leave();
			base.Player.SetMotion(m_motionX / 5.0, m_motionY, System.Math.Abs(m_motionX) + System.Math.Abs(m_motionY));
			base.Player.MoveBy(m_motionX, m_motionY);
		}
	}
}
