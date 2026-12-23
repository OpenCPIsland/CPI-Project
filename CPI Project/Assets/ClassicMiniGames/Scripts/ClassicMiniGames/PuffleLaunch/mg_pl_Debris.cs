namespace PuffleLaunch
{
	public class mg_pl_Debris : mg_pl_Item
	{
		private double m_motionX;

		private double m_motionY;

		private double m_motionR;

		public void Drop(int _piece, double _x, double _y, double _motionX, double _motionY)
		{
			MoveTo(_x, _y);
			SetShown(true);
			Art.GotoAndStop(_piece);
			m_motionX = _motionX * (double)UnityEngine.Random.Range(0, 15) / 10.0;
			m_motionY = _motionY * (double)UnityEngine.Random.Range(0, 15) / 10.0;
			m_motionR = System.Math.Abs(m_motionX) + System.Math.Abs(m_motionY);
		}

		public override void Tick(double _speed)
		{
			if (!base.IsShown)
			{
				return;
			}
			m_motionY += 1.0;
			m_motionX *= 0.98;
			m_motionY *= 0.98;
			m_motionR *= 0.98;
			MoveBy(m_motionX, m_motionY);
			base.Rotation += m_motionR;
			if (base.Y > World.Ground)
			{
				SetShown(false);
			}
		}
	}
}
