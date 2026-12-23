using System;

namespace PuffleLaunch
{
	public class mg_pl_NestedBoxes : mg_pl_Item
	{
		private class Box
		{
			public mg_pl_Clip Clip;

			public bool IsOut;

			public double HomeX;

			public double MotionX;

			public double MotionY;
		}

		public mg_pl_HitZone[] Zones;

		private const double PULL = 0.95;

		private Box[] m_boxes;

		private int m_wait;

		public override void Setup(mg_pl_World _world)
		{
			base.Setup(_world);
			m_boxes = new Box[Zones.Length];
			for (int i = 0; i < m_boxes.Length; i++)
			{
				m_boxes[i] = new Box();
				m_boxes[i].HomeX = Zones[i].Position.x;
				m_boxes[i].IsOut = i == 0;
			}
		}

		public override void Tick(double _speed)
		{
			if (UpdateVisible())
			{
				for (int i = 0; i < m_boxes.Length; i++)
				{
					m_boxes[i].Clip = Art.Child(Zones[i].Part);
					if (m_boxes[i].IsOut)
					{
						m_boxes[i].Clip.GotoAndStop("still");
					}
				}
			}
			if (!base.IsShown)
			{
				return;
			}
			if (m_wait > 0)
			{
				m_wait--;
			}
			else if (!base.Player.InCannon)
			{
				for (int j = 0; j < m_boxes.Length; j++)
				{
					if (m_boxes[j].IsOut)
					{
						CheckHit(j);
					}
				}
			}
			foreach (Box box in m_boxes)
			{
				PullHome(box, _speed);
			}
		}

		private void CheckHit(int _index)
		{
			Box box = m_boxes[_index];
			double num = base.X + box.Clip.X;
			double num2 = base.Y + box.Clip.Y;
			double _hitX;
			double _hitY;
			if (!Zones[_index].Find(num, num2, base.Player, false, out _hitX, out _hitY))
			{
				return;
			}
			double angle = mg_pl_Math.Angle(_hitX, _hitY, num, num2);
			double num3 = mg_pl_Math.MotionX(angle, 20.0);
			double num4 = mg_pl_Math.MotionY(angle, 20.0);
			box.MotionX += num3 / 2.0;
			box.MotionY += num4 / 2.0;
			if (Math.Abs(num3) > Math.Abs(num4))
			{
				num3 *= 1.5;
				num4 *= 0.5;
			}
			else
			{
				num3 *= 0.5;
			}
			base.Player.SetMotion(num3 * -0.7, num4 * -1.0, Math.Abs(num3) + Math.Abs(num4));
			box.Clip.GotoAndStop("bump");
			if (_index + 1 < m_boxes.Length)
			{
				Box box2 = m_boxes[_index + 1];
				box2.IsOut = !box2.IsOut;
				box2.Clip.GotoAndStop(box2.IsOut ? "appear" : "remove");
			}
			else
			{
				Dissolve(box);
			}
			m_wait++;
		}

		private static void Dissolve(Box _box)
		{
			_box.IsOut = false;
			_box.Clip.GotoAndStop("dissipate");
		}

		private static void PullHome(Box _box, double _speed)
		{
			double num = _box.Clip.X - _box.HomeX;
			double y = _box.Clip.Y;
			if (Math.Abs(num) > 1.0)
			{
				_box.MotionX -= num * PULL * _speed;
			}
			if (Math.Abs(y) > 1.0)
			{
				_box.MotionY -= y * PULL * _speed;
			}
			_box.MotionX *= 1.0 - 0.3 * _speed;
			_box.MotionY *= 1.0 - 0.3 * _speed;
			_box.Clip.SetPosition(_box.Clip.X + _box.MotionX * _speed, _box.Clip.Y + _box.MotionY * _speed);
		}

		public override void OnClipEvent(mg_pl_Clip _clip, string _event)
		{
			int num = _event.StartsWith("chain:") ? (_event[6] - 49) : (-1);
			if (num >= 0 && num < m_boxes.Length && m_boxes[num].IsOut)
			{
				Dissolve(m_boxes[num]);
			}
		}
	}
}
