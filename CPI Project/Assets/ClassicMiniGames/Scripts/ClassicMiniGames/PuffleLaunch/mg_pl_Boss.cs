using System;

namespace PuffleLaunch
{
	public abstract class mg_pl_Boss : mg_pl_Item
	{
		public int Health = 8;

		private const int ENGINE_FRAMES = 35;

		private const double BLOW_RANGE = 50.0;

		private int m_engine = ENGINE_FRAMES;

		public bool IsAlive
		{
			get;
			protected set;
		}

		protected bool IsCollidable
		{
			get;
			set;
		}

		protected bool IsLeaving
		{
			get;
			set;
		}

		protected bool IsGoingDown
		{
			get;
			private set;
		}

		protected int HitPoints
		{
			get;
			set;
		}

		protected double MoveSpeed
		{
			get;
			set;
		}

		protected double MotionX
		{
			get;
			set;
		}

		protected double MotionY
		{
			get;
			set;
		}

		protected double StartX
		{
			get;
			set;
		}

		protected double StartY
		{
			get;
			set;
		}

		protected double TargetX
		{
			get;
			set;
		}

		protected double TargetY
		{
			get;
			set;
		}

		protected int Countdown
		{
			get;
			private set;
		}

		public override void Setup(mg_pl_World _world)
		{
			base.Setup(_world);
			HitPoints = Health;
			MoveSpeed = 0.003;
			IsAlive = true;
			IsCollidable = true;
			StartX = base.X;
			StartY = base.Y;
			TargetX = base.X;
			TargetY = base.Y;
		}

		public override void Tick(double _speed)
		{
			SetShown(true);
			if (IsAlive)
			{
				if (m_engine > 0)
				{
					m_engine--;
				}
				else
				{
					m_engine = ENGINE_FRAMES;
					PlayNear(mg_pl_ESound.ENGINE);
				}
			}
			TickBoss(_speed);
			if (!IsAlive && base.Y > World.Ground + 100.0)
			{
				Remove();
			}
		}

		protected abstract void TickBoss(double _speed);

		protected bool CheckBlow()
		{
			if (base.Player.InCannon || !IsAlive || !IsCollidable || DistanceTo(base.Player) >= BLOW_RANGE)
			{
				return false;
			}
			Art.GotoAndStop(1);
			Art.GotoAndStop("hit");
			double angle = mg_pl_Math.Angle(base.Player.X, base.Player.Y, base.X, base.Y);
			double num = mg_pl_Math.MotionX(angle, 20.0);
			double num2 = mg_pl_Math.MotionY(angle, 20.0);
			MotionX = num * 1.5;
			MotionY = num2 * 1.5;
			KnockPlayer(num, num2, -0.2);
			TakeBlow(num * 6.0, num2 * 6.0);
			return true;
		}

		protected void KnockPlayer(double _pushX, double _pushY, double _scaleX)
		{
			double num = Math.Abs(_pushX) + Math.Abs(_pushY);
			double num2 = 0.0 - _pushY;
			base.Player.SetMotion(_pushX * _scaleX, (num2 >= 0.0) ? (num * -0.5) : num2, num);
			IsCollidable = false;
		}

		protected bool TakeBlow(double _hitX, double _hitY)
		{
			if (HitPoints <= 0)
			{
				return false;
			}
			HitPoints--;
			World.Effects.Hit(base.Player.X + _hitX, base.Player.Y + _hitY);
			DropDebris(0.0);
			if (HitPoints > 0)
			{
				return false;
			}
			IsAlive = false;
			IsGoingDown = true;
			return true;
		}

		protected void Fall()
		{
			if (!IsAlive)
			{
				IsCollidable = false;
				MotionY += 0.4;
			}
		}

		protected void MoveToTarget(double _speed)
		{
			if (IsAlive && !IsLeaving)
			{
				MotionX += (TargetX - base.X) * MoveSpeed * _speed;
				MotionY += (TargetY - base.Y) * MoveSpeed * _speed;
			}
			MotionX *= 1.0 - 0.1 * _speed;
			MotionY *= 1.0 - 0.1 * _speed;
			MoveBy(MotionX * _speed, MotionY * _speed);
		}

		protected void Patrol(double _range)
		{
			if (Countdown > 0)
			{
				Countdown--;
				return;
			}
			Countdown = 40;
			TargetX = StartX + ((TargetX > StartX) ? (0.0 - _range) : _range);
		}

		protected void DropDebris(double _offsetX)
		{
			World.Effects.DropDebris(base.X + _offsetX, base.Y, MotionX, MotionY);
		}

		protected void PlayNear(mg_pl_ESound _sound)
		{
			double num = DistanceTo(base.Player);
			int num2 = (num < 200.0) ? 0 : ((int)(num / 100.0) - 1);
			World.Audio.PlayFrom(_sound, num2);
		}

		protected void BeginIntro()
		{
			World.InCutscene = true;
			World.ForceSlow = true;
		}

		protected void EndIntro()
		{
			World.InCutscene = false;
			World.ForceSlow = false;
		}

		protected virtual void Recover()
		{
			if (HitPoints > 0)
			{
				IsCollidable = true;
				Art.GotoAndStop("still");
				return;
			}
			IsAlive = false;
			Art.GotoAndStop("finish");
			World.Finish.MoveTo(base.X, base.Y);
			World.Finish.HomeX = StartX;
			World.Finish.HomeY = StartY;
		}

		public override void OnClipEvent(mg_pl_Clip _clip, string _event)
		{
			string[] array = _event.Split(':');
			string text = (array.Length > 1) ? array[1] : string.Empty;
			switch (array[0])
			{
			case "collidable":
				IsCollidable = true;
				break;
			case "recover":
				Recover();
				break;
			case "hitend":
				Art.GotoAndStop(IsGoingDown ? "freefall" : text);
				break;
			case "debris":
				DropDebris((text == "left") ? (-60.0) : 60.0);
				break;
			case "boom":
				PlayNear(mg_pl_ESound.BOOM);
				break;
			case "armextend":
				PlayNear(mg_pl_ESound.ARM_EXTEND);
				break;
			case "armretract":
				PlayNear(mg_pl_ESound.ARM_RETRACT);
				break;
			case "music":
				World.Audio.SetMusic((mg_pl_EMusic)Enum.Parse(typeof(mg_pl_EMusic), text, true));
				break;
			case "startIntro":
				BeginIntro();
				break;
			case "endIntro":
				IsAlive = false;
				EndIntro();
				Remove();
				break;
			}
		}
	}
}
