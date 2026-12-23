namespace PuffleLaunch
{
	public class mg_pl_GravityBox : mg_pl_Body
	{
		private bool m_spinning;

		public override void Tick(double _speed)
		{
			bool isShown = base.IsShown;
			if (UpdateVisible())
			{
				ShowArrow("art", World.GravityInverted);
			}
			else if (isShown && !base.IsShown && m_spinning)
			{
				Invert();
			}
			if (!base.Player.InCannon && DistanceTo(base.Player) < 43.0)
			{
				double angle = mg_pl_Math.Angle(base.Player.X, base.Player.Y, base.X, base.Y);
				double num = mg_pl_Math.MotionX(angle, 20.0);
				double num2 = mg_pl_Math.MotionY(angle, 20.0);
				Push(num, num2);
				base.Player.SetMotion(num * -0.9, num2 * -1.2, System.Math.Abs(num) + System.Math.Abs(num2));
				Restart("still", "bump");
				ShowArrow("art.art", !World.GravityInverted);
				m_spinning = true;
			}
			PullHome(0.35, 1.0, 0.2, _speed);
		}

		private void ShowArrow(string _path, bool _inverted)
		{
			mg_pl_Clip mg_pl_Clip = Art.Find(_path);
			if (mg_pl_Clip != null)
			{
				mg_pl_Clip.GotoAndStop(_inverted ? "up" : "down");
			}
		}

		private void Invert()
		{
			World.GravityInverted = !World.GravityInverted;
			m_spinning = false;
		}

		public override void OnClipEvent(mg_pl_Clip _clip, string _event)
		{
			if (_event == "invertGravity" && m_spinning)
			{
				Invert();
			}
		}
	}
}
