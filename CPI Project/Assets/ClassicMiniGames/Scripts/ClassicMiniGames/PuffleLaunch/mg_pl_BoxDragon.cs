namespace PuffleLaunch
{
	public class mg_pl_BoxDragon : mg_pl_Item
	{
		public mg_pl_HitZone[] Zones;

		private bool m_flipped;

		public override void Tick(double _speed)
		{
			UpdateVisible();
			if (!base.IsShown || base.Player.InCannon)
			{
				return;
			}
			foreach (mg_pl_HitZone zone in Zones)
			{
				CheckHit(zone);
			}
		}

		public void Flip()
		{
			m_flipped = true;
			SetScale(-1.0, 1.0);
		}

		private void CheckHit(mg_pl_HitZone _zone)
		{
			double num = Art.X + (double)_zone.Position.x;
			double num2 = base.X + (m_flipped ? (0.0 - num) : num);
			double num3 = base.Y + Art.Y + (double)_zone.Position.y;
			double _hitX;
			double _hitY;
			if (!_zone.Find(num2, num3, base.Player, true, out _hitX, out _hitY))
			{
				return;
			}
			double num4 = mg_pl_Math.MotionY(mg_pl_Math.Angle(_hitX, _hitY, num2, num3), 20.0);
			num4 = 20 * System.Math.Sign(num4);
			base.Player.SetMotion(base.Player.MotionX, 0.0 - num4, System.Math.Abs(num4));
			mg_pl_Clip mg_pl_Clip = string.IsNullOrEmpty(_zone.Part) ? null : Art.Child(_zone.Part);
			if (mg_pl_Clip != null)
			{
				mg_pl_Clip.GotoAndStop(_zone.Label);
			}
		}
	}
}
