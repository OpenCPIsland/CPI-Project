using System;
using UnityEngine;

namespace PuffleLaunch
{
	public class mg_pl_Player : mg_pl_Item
	{
		private double m_facing = 1.0;

		public double StartX
		{
			get;
			set;
		}

		public double StartY
		{
			get;
			set;
		}

		public double MotionX
		{
			get;
			set;
		}

		public double MotionY
		{
			get;
			set;
		}

		public double MotionR
		{
			get;
			set;
		}

		public double HalfX
		{
			get;
			private set;
		}

		public double HalfY
		{
			get;
			private set;
		}

		public double LateX
		{
			get;
			private set;
		}

		public double LateY
		{
			get;
			private set;
		}

		public bool IsAlive
		{
			get;
			private set;
		}

		public bool InCannon
		{
			get
			{
				return Launcher != null;
			}
		}

		public mg_pl_ILauncher Launcher
		{
			get;
			private set;
		}

		public bool BlurCharged
		{
			get;
			set;
		}

		public bool SkipNextBlur
		{
			get;
			set;
		}

		public bool IsVisible
		{
			get
			{
				return Art.Visible;
			}
			set
			{
				Art.Visible = value;
			}
		}

		public void Begin(double _x, double _y)
		{
			StartX = _x;
			StartY = _y;
			SetShown(false);
			SetShown(true);
			Art.GotoAndStop(World.PuffleLabel);
			Restart();
			HalfX = _x;
			HalfY = _y;
		}

		public void Restart()
		{
			MoveTo(StartX, StartY);
			base.Rotation = 0.0;
			SetMotion(0.0, 0.0, 0.0);
			Launcher = null;
			IsVisible = true;
			IsAlive = true;
			SkipNextBlur = true;
			BlurCharged = false;
		}

		public void SetMotion(double _x, double _y, double _r)
		{
			MotionX = _x;
			MotionY = _y;
			MotionR = _r;
		}

		public void SetMotion(double _x, double _y)
		{
			MotionX = _x;
			MotionY = _y;
		}

		public void Enter(mg_pl_ILauncher _launcher)
		{
			Launcher = _launcher;
			SetMotion(0.0, 0.0);
		}

		public void Leave()
		{
			Launcher = null;
			SkipNextBlur = true;
			BlurCharged = true;
		}

		public void Fire()
		{
			if (InCannon && Launcher.CanFire)
			{
				mg_pl_ILauncher launcher = Launcher;
				double num = mg_pl_Math.MotionX(launcher.Rotation, World.Config.CannonPower);
				double num2 = mg_pl_Math.MotionY(launcher.Rotation, World.Config.CannonPower);
				Leave();
				SetMotion(num * 0.8, num2 * 0.8, Math.Abs(num) + Math.Abs(num2));
				MoveBy(num, num2);
				launcher.Shoot();
			}
		}

		public override void Tick(double _speed)
		{
			if (!InCannon)
			{
				Fly(_speed);
			}
			else if (World.Input.LaunchPressed && !World.InCutscene)
			{
				Fire();
			}
			HalfX = base.X + MotionX * _speed / 2.0;
			HalfY = base.Y + MotionY * _speed / 2.0;
			LateX = HalfX + MotionX * _speed / 3.0;
			LateY = HalfY + MotionY * _speed / 3.0;
			base.Rotation += MotionR * _speed;
			MoveBy(MotionX * _speed, MotionY * _speed);
			World.Input.ClearPresses();
		}

		private void Fly(double _speed)
		{
			if (Math.Abs(MotionX) < 5.0 && Math.Abs(MotionY) < 5.0)
			{
				BlurCharged = false;
			}
			mg_pl_Config config = World.Config;
			MotionY += (World.GravityInverted ? (0f - config.Gravity) : config.Gravity) * _speed;
			double num = 1.0 - (double)config.Drag * _speed;
			MotionX *= num;
			MotionY *= num;
			MotionR *= num;
			if (!World.InCutscene)
			{
				if (World.Input.Left)
				{
					Steer(-1.0, World.Input.LeftPressed, _speed);
				}
				if (World.Input.Right)
				{
					Steer(1.0, World.Input.RightPressed, _speed);
				}
			}
			if (IsAlive)
			{
				CheckFall();
			}
		}

		private void Steer(double _direction, bool _pressed, double _speed)
		{
			MotionX += _direction * (double)(World.Config.SteerSpeed + (_pressed ? World.Config.SteerTapSpeed : 0f)) / _speed;
			MotionR += 0.4;
			if (m_facing != _direction)
			{
				m_facing = _direction;
				SetScale(_direction, 1.0);
			}
		}

		private void CheckFall()
		{
			if (!World.GravityInverted)
			{
				if (base.Y > World.Ground)
				{
					FallOut(false);
				}
			}
			else if (base.Y < World.Ceiling)
			{
				if (World.Sky == mg_pl_Constants.SPACE)
				{
					FallOut(true);
				}
				else
				{
					World.GravityInverted = false;
				}
			}
		}

		private void FallOut(bool _up)
		{
			IsAlive = false;
			World.ForceSlow = false;
			World.GravityInverted = false;
			SetMotion(0.0, 0.0);
			IsVisible = false;
			World.Effects.Splash(base.X, base.Y, _up);
		}

		public Rect GetBounds()
		{
			double num = Math.Abs(mg_pl_Math.MotionX(base.Rotation, 1.0));
			double num2 = Math.Abs(mg_pl_Math.MotionY(base.Rotation, 1.0));
			float num3 = (float)(num * (double)Size.x + num2 * (double)Size.y);
			float num4 = (float)(num2 * (double)Size.x + num * (double)Size.y);
			return new Rect((float)base.X - num3 * 0.5f, (float)base.Y - num4 * 0.5f, num3, num4);
		}
	}
}
