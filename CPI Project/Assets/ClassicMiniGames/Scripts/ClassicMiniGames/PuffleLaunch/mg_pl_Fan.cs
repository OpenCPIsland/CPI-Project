using UnityEngine;

namespace PuffleLaunch
{
	public class mg_pl_Fan : mg_pl_Item
	{
		public float Range = 220f;

		public float HalfWidth = 60f;

		public float Strength = 1.8f;

		public float Direction = -90f;

		public Vector2 Slide;

		public bool WaitFirst;

		private const int WAIT = 10;

		private double m_homeX;

		private double m_homeY;

		private double m_motion;

		private double m_slide;

		private bool m_forward;

		private int m_wait;

		public override void Setup(mg_pl_World _world)
		{
			base.Setup(_world);
			m_homeX = base.X;
			m_homeY = base.Y;
			m_forward = !WaitFirst;
		}

		public override void Tick(double _speed)
		{
			UpdateVisible();
			mg_pl_Player player = base.Player;
			if (!player.InCannon && player.Y < base.Y && System.Math.Abs(player.X - base.X) < (double)HalfWidth && DistanceTo(player) < (double)Range)
			{
				double num = mg_pl_Math.MotionY(Direction, Strength);
				player.MotionX += mg_pl_Math.MotionX(Direction, Strength);
				player.MotionY += (player.MotionY > 0.0) ? (num - player.MotionY / 3.0) : num;
				player.MotionR += num;
			}
			if (Slide != Vector2.zero)
			{
				MoveSlide();
			}
		}

		private void MoveSlide()
		{
			double num = System.Math.Abs(Slide.x) + System.Math.Abs(Slide.y);
			if (m_wait > 0)
			{
				m_wait--;
			}
			else if (m_forward ? (m_slide >= num) : (m_slide <= 0.0))
			{
				m_forward = !m_forward;
				m_wait = WAIT;
			}
			else
			{
				m_motion += m_forward ? 1.0 : (-1.0);
			}
			m_motion *= 0.9;
			m_slide += m_motion;
			MoveTo(m_homeX + (double)Slide.x * m_slide / num, m_homeY + (double)Slide.y * m_slide / num);
		}
	}
}
