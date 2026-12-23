using System;

namespace PuffleLaunch
{
	public class mg_pl_Portal : mg_pl_Body
	{
		private const double PULL = 0.35;

		private const double MAX_SPEED = 60.0;

		private const int COLORS = 20;

		private mg_pl_Portal m_exit;

		private int m_color = 1;

		private int m_wait;

		private bool m_isAnimating;

		public override void Setup(mg_pl_World _world)
		{
			base.Setup(_world);
			if (World.OpenPortal == null)
			{
				World.OpenPortal = this;
				return;
			}
			m_exit = World.OpenPortal;
			m_exit.m_exit = this;
			World.OpenPortal = null;
			World.Portals = World.Portals % COLORS + 1;
			m_color = World.Portals;
			m_exit.m_color = m_color;
		}

		public override void Tick(double _speed)
		{
			if (!m_isAnimating)
			{
				UpdateVisible();
			}
			if (m_wait > 0)
			{
				m_wait--;
			}
			else if (!base.Player.InCannon && DistanceTo(base.Player) < 50.0)
			{
				if (IsEntering() && m_exit != null)
				{
					Teleport();
				}
				else
				{
					Bounce();
				}
			}
			PullHome(PULL, 1.0, 0.2, _speed);
			mg_pl_Clip mg_pl_Clip = Art.Find("art.idart");
			if (mg_pl_Clip != null)
			{
				mg_pl_Clip.GotoAndStop(m_color);
			}
		}

		private bool IsEntering()
		{
			double num = mg_pl_Math.Angle(base.Player.X - base.Player.MotionX, base.Player.Y - base.Player.MotionY, base.X, base.Y);
			return Math.Abs(mg_pl_Math.Wrap(num - base.Rotation - 90.0)) <= 60.0;
		}

		private void Teleport()
		{
			mg_pl_Player player = base.Player;
			Restart("still", "bumpin");
			base.MotionY += player.MotionY;
			m_exit.PlayExit();
			double num = m_exit.Rotation - base.Rotation;
			double strength = DistanceTo(player);
			double angle = mg_pl_Math.Angle(base.X, base.Y, player.X, player.Y) + num;
			player.MoveTo(m_exit.X + mg_pl_Math.MotionX(angle, strength), m_exit.Y + mg_pl_Math.MotionY(angle, strength));
			player.BlurCharged = true;
			player.SkipNextBlur = true;
			double num2 = Math.Cos((num - 180.0) * mg_pl_Math.DEG);
			double num3 = Math.Sin((num - 180.0) * mg_pl_Math.DEG);
			double x = player.MotionX * num2 - player.MotionY * num3;
			double num4 = (player.MotionX * num3 + player.MotionY * num2) * 1.3;
			num4 = World.GravityInverted ? Math.Max(0.0 - MAX_SPEED, num4) : Math.Min(MAX_SPEED, num4);
			player.SetMotion(x, num4, player.MotionR + Math.Abs(x) + Math.Abs(num4));
			World.View.Chase();
		}

		private void PlayExit()
		{
			m_isAnimating = true;
			SetShown(true);
			Restart("still", "bumpout");
			m_wait += 6;
		}

		private void Bounce()
		{
			double angle = mg_pl_Math.Angle(base.Player.X, base.Player.Y, base.X, base.Y);
			double num = mg_pl_Math.MotionX(angle, 20.0);
			double num2 = mg_pl_Math.MotionY(angle, 20.0);
			Push(num, num2);
			base.Player.SetMotion(num * -0.9, num2 * -1.2, Math.Abs(num) + Math.Abs(num2));
			Restart("still", "bump");
			m_wait += 3;
		}

		public override void OnClipEvent(mg_pl_Clip _clip, string _event)
		{
			if (_event == "stopAnimating")
			{
				m_isAnimating = false;
			}
		}
	}
}
