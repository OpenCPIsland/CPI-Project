using UnityEngine;

namespace PuffleLaunch
{
	public class mg_pl_Bumper : mg_pl_Item
	{
		public string BumpLabel = "bump";

		public float Radius = 50f;

		public Rect[] HitBoxes;

		public Vector2 Slide;

		public bool WaitFirst;

		private const int WAIT = 10;

		private const double SLIDE_SPEED = 5.0;

		private const double POWER = 40.0;

		private double m_homeX;

		private double m_homeY;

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
			if (!base.Player.InCannon && IsHit())
			{
				Art.GotoAndStop(BumpLabel);
				double angle = mg_pl_Math.Angle(base.X, base.Y, base.Player.X, base.Player.Y);
				base.Player.SetMotion(mg_pl_Math.MotionX(angle, POWER), mg_pl_Math.MotionY(angle, POWER));
			}
			if (Slide != Vector2.zero)
			{
				MoveSlide();
			}
		}

		private bool IsHit()
		{
			if (DistanceTo(base.Player) < (double)Radius)
			{
				return true;
			}
			if (HitBoxes.Length == 0)
			{
				return false;
			}
			Rect bounds = base.Player.GetBounds();
			bounds.x -= (float)base.X;
			bounds.y -= (float)base.Y;
			foreach (Rect rect in HitBoxes)
			{
				if (rect.Overlaps(bounds))
				{
					return true;
				}
			}
			return false;
		}

		private void MoveSlide()
		{
			if (m_wait > 0)
			{
				m_wait--;
				return;
			}
			double num = System.Math.Abs(Slide.x) + System.Math.Abs(Slide.y);
			double num2 = m_forward ? num : 0.0;
			if (m_slide == num2)
			{
				m_forward = !m_forward;
				m_wait = WAIT;
				return;
			}
			m_slide = mg_pl_Math.Toward(m_slide, num2, SLIDE_SPEED);
			MoveTo(m_homeX + (double)Slide.x * m_slide / num, m_homeY + (double)Slide.y * m_slide / num);
		}
	}
}
