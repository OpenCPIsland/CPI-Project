using System;
using UnityEngine;

namespace PuffleLaunch
{
	public class mg_pl_Cannon : mg_pl_Item, mg_pl_ILauncher
	{
		public mg_pl_ECannon Kind;

		public float[] Angles;

		public int FirstAngle;

		public Vector2 Slide;

		public bool AlwaysMoving;

		private const double RADIUS = 40.0;

		private const int WAIT = 10;

		private const double TURN_SPEED = 10.0;

		private const double SLIDE_SPEED = 10.0;

		private int m_index;

		private int m_wait;

		private double m_angle;

		private bool m_forward = true;

		private double m_slide;

		private double m_spin;

		private double m_homeX;

		private double m_homeY;

		public bool HasPuffle
		{
			get;
			private set;
		}

		public bool CanFire
		{
			get
			{
				return true;
			}
		}

		public override void Setup(mg_pl_World _world)
		{
			base.Setup(_world);
			m_homeX = base.X;
			m_homeY = base.Y;
			if (Kind == mg_pl_ECannon.TURN)
			{
				m_index = FirstAngle;
				m_angle = Angles[m_index];
				base.Rotation = m_angle;
			}
			else if (Kind == mg_pl_ECannon.SLIDE)
			{
				m_forward = false;
			}
		}

		public override void Tick(double _speed)
		{
			UpdateVisible();
			if (!HasPuffle)
			{
				CheckPuffle();
				if (Kind == mg_pl_ECannon.SLIDE && !HasPuffle && (AlwaysMoving || m_slide > 0.0))
				{
					MoveSlide();
				}
				else if (Kind == mg_pl_ECannon.STEER)
				{
					Steer(0.0);
				}
				return;
			}
			switch (Kind)
			{
			case mg_pl_ECannon.INSTANT:
				base.Player.Fire();
				break;
			case mg_pl_ECannon.TURN:
				Turn(_speed);
				break;
			case mg_pl_ECannon.SLIDE:
				MoveSlide();
				base.Player.MoveTo(base.X, base.Y);
				break;
			case mg_pl_ECannon.SPIN:
				base.Rotation += 8.0;
				break;
			case mg_pl_ECannon.STEER:
				Steer((World.Input.Right ? 1.0 : 0.0) - (World.Input.Left ? 1.0 : 0.0));
				break;
			case mg_pl_ECannon.CHECKPOINT:
				base.Player.StartX = base.X;
				base.Player.StartY = base.Y - 60.0;
				Goto("flaggy", "show");
				base.Player.Fire();
				break;
			case mg_pl_ECannon.SLOW:
				Goto("art.charge", "charge");
				break;
			}
		}

		private void Goto(string _path, string _label)
		{
			mg_pl_Clip mg_pl_Clip = Art.Find(_path);
			if (mg_pl_Clip != null)
			{
				mg_pl_Clip.GotoAndStop(_label);
			}
		}

		private void Turn(double _speed)
		{
			if (m_wait > 0)
			{
				m_wait--;
				return;
			}
			double num = Angles[m_index];
			if (m_angle != num)
			{
				m_angle = mg_pl_Math.Toward(m_angle, num, TURN_SPEED * _speed);
				base.Rotation = m_angle;
				return;
			}
			m_wait = WAIT;
			if (Angles.Length == 2)
			{
				m_index = 1 - m_index;
			}
			else if (Angles.Length == 3)
			{
				if (m_forward ? (m_index == 2) : (m_index == 0))
				{
					m_forward = !m_forward;
				}
				m_index += m_forward ? 1 : (-1);
			}
			else if (m_index < Angles.Length - 1)
			{
				m_index++;
			}
			else
			{
				m_angle *= -1.0;
				m_index = 0;
			}
		}

		private void MoveSlide()
		{
			double num = Math.Abs(Slide.x) + Math.Abs(Slide.y);
			double num2 = m_forward ? num : 0.0;
			if (m_slide == num2)
			{
				m_forward = !m_forward;
				return;
			}
			m_slide = mg_pl_Math.Toward(m_slide, num2, SLIDE_SPEED);
			MoveTo(m_homeX + (double)Slide.x * m_slide / num, m_homeY + (double)Slide.y * m_slide / num);
		}

		private void Steer(double _direction)
		{
			m_spin += _direction * 2.0;
			m_spin *= (_direction != 0.0) ? 0.8 : 0.7;
			base.Rotation += m_spin;
		}

		private void CheckPuffle()
		{
			if (!base.Player.InCannon && base.Player.IsAlive && DistanceTo(base.Player) < RADIUS)
			{
				HasPuffle = true;
				World.ForceSlow = false;
				base.Player.Enter(this);
				base.Player.MoveTo(base.X, base.Y);
				Art.GotoAndStop("still");
				Goto("art.window.puffle", World.PuffleLabel);
			}
		}

		public void Shoot()
		{
			HasPuffle = false;
			Restart("still", "fire");
			if (Kind == mg_pl_ECannon.SLOW)
			{
				World.ForceSlow = true;
			}
		}
	}
}
