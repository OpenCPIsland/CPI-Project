using System;

namespace PuffleLaunch
{
	public class mg_pl_ShapeBox : mg_pl_Body
	{
		private enum Shape
		{
			SQUARE,
			CIRCLE,
			TRIANGLE
		}

		public mg_pl_HitZone Square;

		public float CircleRadius = 54f;

		public float TriangleRadius = 60f;

		public UnityEngine.Vector2 TriangleSize = new UnityEngine.Vector2(52f, 47f);

		private Shape m_shape;

		private int m_wait;

		private string Name
		{
			get
			{
				return m_shape.ToString().ToLowerInvariant();
			}
		}

		public override void Tick(double _speed)
		{
			if (UpdateVisible())
			{
				Art.GotoAndStop(Name + "still");
			}
			double _hitX;
			double _hitY;
			if (m_wait > 0)
			{
				m_wait--;
			}
			else if (!base.Player.InCannon && IsHit(out _hitX, out _hitY))
			{
				Bounce(_hitX, _hitY);
			}
			PullHome(0.35, 1.0, 0.2, _speed);
		}

		private bool IsHit(out double _x, out double _y)
		{
			_x = base.Player.X;
			_y = base.Player.Y;
			switch (m_shape)
			{
			case Shape.SQUARE:
				return Square.Find(base.X, base.Y, base.Player, false, out _x, out _y);
			case Shape.CIRCLE:
				if (DistanceTo(base.Player) >= (double)CircleRadius)
				{
					return false;
				}
				break;
			default:
				if (DistanceTo(base.Player) >= (double)TriangleRadius || !InTriangle(_x, _y))
				{
					return false;
				}
				if (!InTriangle(base.Player.HalfX, base.Player.HalfY))
				{
					return true;
				}
				break;
			}
			_x = base.Player.HalfX;
			_y = base.Player.HalfY;
			return true;
		}

		private bool InTriangle(double _x, double _y)
		{
			double num = _x - base.X;
			double num2 = _y - base.Y;
			double num3 = TriangleSize.x;
			double num4 = TriangleSize.y;
			int side = Side(0.0, 0.0 - num4, num3, num4, num, num2);
			return side == Side(num3, num4, 0.0 - num3, num4, num, num2) && side == Side(0.0 - num3, num4, 0.0, 0.0 - num4, num, num2);
		}

		private static int Side(double _ax, double _ay, double _bx, double _by, double _x, double _y)
		{
			return Math.Sign((_bx - _ax) * (_y - _ay) - (_x - _ax) * (_by - _ay));
		}

		private void Bounce(double _x, double _y)
		{
			double angle = mg_pl_Math.Angle(_x, _y, base.X, base.Y);
			double strength = (m_shape == Shape.SQUARE) ? 20.0 : 50.0;
			double num = mg_pl_Math.MotionX(angle, strength);
			double num2 = mg_pl_Math.MotionY(angle, strength);
			double num3 = (m_shape == Shape.SQUARE) ? (-0.7) : ((m_shape == Shape.CIRCLE) ? (-0.5) : (-0.8));
			double num4 = (m_shape == Shape.SQUARE) ? (-1.3) : num3;
			Push(num, num2);
			base.Player.SetMotion(num * num3, num2 * num4, Math.Abs(num) + Math.Abs(num2));
			m_shape = (Shape)((int)(m_shape + 1) % 3);
			Restart(Name + "still", Name + "morph");
			m_wait += 3;
		}

		public override void OnClipEvent(mg_pl_Clip _clip, string _event)
		{
			if (_event == "shapeStill")
			{
				Art.GotoAndStop(Name + "still");
			}
		}
	}
}
