using System;

namespace PuffleLaunch
{
	public class mg_pl_BossGravity : mg_pl_Boss
	{
		private const double LEAD_FRAMES = 16.0;

		private bool m_playerFell;

		private bool m_changing;

		protected override void TickBoss(double _speed)
		{
			if (!base.Player.IsAlive)
			{
				m_playerFell = true;
			}
			bool flag = Follow();
			if (!flag && base.IsCollidable && !m_changing)
			{
				double num = base.Player.Y + base.Player.MotionY * LEAD_FRAMES;
				if (World.GravityInverted ? (num < base.Y) : (num > base.Y))
				{
					Art.GotoAndStop(1);
					Art.GotoAndStop("invert");
					m_playerFell = false;
					m_changing = true;
				}
			}
			if (!base.Player.InCannon && base.IsAlive && base.IsCollidable)
			{
				BreakBoxes();
				if (CheckBlow())
				{
					m_changing = false;
				}
				BumpBox();
			}
			Fall();
			MoveToTarget(_speed);
		}

		private bool Follow()
		{
			bool flag = Math.Abs(base.Player.X - base.X) < 200.0;
			base.TargetX = base.Player.X - 260.0;
			if (flag)
			{
				base.TargetX += (base.X < base.Player.X) ? (-400.0) : 400.0;
			}
			return flag;
		}

		private void BreakBoxes()
		{
			foreach (mg_pl_ShatterBox shatterBox in World.ShatterBoxes)
			{
				if (shatterBox.IsWhole && mg_pl_Math.Distance(base.X, base.Y, shatterBox.X, shatterBox.Y) < 120.0)
				{
					double angle = mg_pl_Math.Angle(shatterBox.X, shatterBox.Y, base.X, base.Y);
					base.MotionX = mg_pl_Math.MotionX(angle, 20.0);
					base.MotionY = mg_pl_Math.MotionY(angle, 20.0);
					shatterBox.Shatter();
				}
			}
		}

		private void BumpBox()
		{
			if (mg_pl_Math.Distance(base.X, base.Y + 120.0, base.Player.X, base.Player.Y) < 43.0)
			{
				mg_pl_Clip mg_pl_Clip = Art.Find("art.box");
				if (mg_pl_Clip != null)
				{
					BumpBox(mg_pl_Clip);
				}
				double angle = mg_pl_Math.Angle(base.Player.X, base.Player.Y, base.X + 120.0, base.Y);
				double num = mg_pl_Math.MotionX(angle, 20.0);
				double num2 = mg_pl_Math.MotionY(angle, 20.0);
				base.MotionX = num;
				base.MotionY = num2;
				base.Player.SetMotion(num * -0.9, num2 * -1.2, Math.Abs(num) + Math.Abs(num2));
			}
		}

		private void BumpBox(mg_pl_Clip _box)
		{
			_box.GotoAndStop("bump");
			ShowArrow(_box.Find("art.art"), !World.GravityInverted);
		}

		private static void ShowArrow(mg_pl_Clip _arrow, bool _up)
		{
			if (_arrow != null)
			{
				_arrow.GotoAndStop(_up ? "up" : "down");
			}
		}

		public override void OnClipEvent(mg_pl_Clip _clip, string _event)
		{
			switch (_event)
			{
			case "invertGravity:true":
			case "invertGravity:false":
				if (!m_playerFell)
				{
					World.GravityInverted = _event.EndsWith("true");
				}
				m_changing = false;
				break;
			case "bumpGravityBox":
				BumpBox(_clip.Child("box"));
				break;
			case "setBoxArrow":
				ShowArrow(Art.Find("art.box.art"), World.GravityInverted);
				break;
			default:
				base.OnClipEvent(_clip, _event);
				break;
			}
		}
	}
}
