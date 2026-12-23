using System;
using UnityEngine;

namespace SmoothieSmashClassic
{
	public class mg_sc_Item : mg_sc_Actor
	{
		private const double HIT_DISTANCE = 65.0;

		private const double GONE_X = -176.0;

		private const double GRAVITY = 1.0;

		private const double DRAG = 0.98;

		private const double SETTLE_SPEED = 2.0;

		private const double SQUASH_STEP = 0.05;

		private static readonly string[] s_labels = new string[6] { "still", "juice", "splat", "puddle", "knock", "hide" };

		public mg_sc_EItem Type;

		public mg_sc_ESound SmashSound;

		public bool IsHazard;

		public double Weight;

		public double Bounce;

		public double BounceSpeed;

		public double HighBounceSpeed;

		public bool FreezeWhenHit;

		public bool ClearsBelt;

		public mg_sc_Clip Art;

		public GameObject Glow;

		private double m_motionY;

		private bool m_stateChanged;

		public mg_sc_EItemState State
		{
			get;
			private set;
		}

		public bool IsGrounded
		{
			get;
			private set;
		}

		public bool IsWhole
		{
			get
			{
				return State == mg_sc_EItemState.WHOLE;
			}
		}

		private bool IsMess
		{
			get
			{
				return State == mg_sc_EItemState.PUDDLE || State == mg_sc_EItemState.SPLAT;
			}
		}

		private bool TouchesPlayer
		{
			get
			{
				return DistanceTo(World.Player.X, World.Player.Y) < HIT_DISTANCE;
			}
		}

		private bool IsLow
		{
			get
			{
				return Y > World.GroundY - 10.0;
			}
		}

		public void Init(mg_sc_World _world, double _x, double _y, double _motionY)
		{
			m_motionY = _motionY;
			Place(_world, _x, _y);
			Art.Begin();
			Art.Goto(s_labels[0]);
			SetGlow(false);
		}

		public void SetGlow(bool _glow)
		{
			if (Glow != null && Glow.activeSelf != _glow)
			{
				Glow.SetActive(_glow);
			}
		}

		private void SetState(mg_sc_EItemState _state)
		{
			State = _state;
			m_stateChanged = true;
		}

		public bool Slam()
		{
			if (!IsWhole || !IsGrounded || !TouchesPlayer)
			{
				return false;
			}
			if (IsHazard)
			{
				HitPlayer();
			}
			else
			{
				SetState(World.Smash(this) ? mg_sc_EItemState.JUICE : mg_sc_EItemState.SPLAT);
				World.Heal();
			}
			return true;
		}

		private void HitPlayer()
		{
			SetState(mg_sc_EItemState.KNOCKED);
			World.HitHazard(this);
		}

		public void Toss()
		{
			if (IsLow && IsWhole)
			{
				IsGrounded = false;
				m_motionY = -20.0 - Math.Floor(World.Random() * 20.0);
			}
		}

		public void ShakeOff()
		{
			Toss();
			if (IsMess)
			{
				Remove();
			}
		}

		public void Blast()
		{
			if (ClearsBelt)
			{
				SetState(mg_sc_EItemState.KNOCKED);
				m_motionY = 0.0;
			}
			else if (IsHazard)
			{
				Toss();
			}
			else if (IsWhole || IsMess)
			{
				Remove();
			}
		}

		public override void TickArt()
		{
			Art.Tick();
		}

		public override void Tick()
		{
			if (IsWhole && !World.Player.IsFalling && !IsGrounded && TouchesPlayer)
			{
				if (IsHazard)
				{
					m_motionY = 0.0;
					HitPlayer();
					World.Player.Bounce(this);
				}
				else
				{
					PushDown();
				}
			}
			Move();
			if (X < GONE_X)
			{
				Remove();
			}
			ScaleX = Math.Max(1.0, ScaleX - SQUASH_STEP);
			ScaleY = Math.Min(1.0, ScaleY + SQUASH_STEP);
			Animate();
		}

		private void PushDown()
		{
			if (World.Player.Y < Y && World.Player.MotionY > 0.0)
			{
				m_motionY = World.Player.MotionY;
				if (Y > World.GroundY)
				{
					Land();
				}
			}
		}

		private void Land()
		{
			IsGrounded = true;
			Y = World.GroundY;
			m_motionY = 0.0;
		}

		private void Move()
		{
			if (!IsGrounded)
			{
				m_motionY += GRAVITY + Weight;
				if (FreezeWhenHit && !IsWhole)
				{
					m_motionY = 0.0;
				}
				m_motionY *= DRAG;
			}
			X += World.BeltSpeed;
			Y += m_motionY;
			if (Y > World.GroundY && !IsGrounded)
			{
				ScaleX = 1.2;
				ScaleY = 0.8;
				if (m_motionY > SETTLE_SPEED)
				{
					m_motionY *= 0.0 - Bounce;
				}
				else
				{
					Land();
				}
			}
		}

		private void Animate()
		{
			if (m_stateChanged)
			{
				m_stateChanged = false;
				Art.Goto(s_labels[(int)State]);
			}
			if (!Art.IsFinished)
			{
				return;
			}
			if (State == mg_sc_EItemState.SPLAT)
			{
				SetState(mg_sc_EItemState.PUDDLE);
			}
			else if (State == mg_sc_EItemState.JUICE || State == mg_sc_EItemState.KNOCKED)
			{
				SetState(mg_sc_EItemState.HIDDEN);
			}
		}
	}
}
