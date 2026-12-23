using System;
using UnityEngine;

namespace PuffleLaunch
{
	public class mg_pl_BossDragon : mg_pl_Boss
	{
		[Serializable]
		public class Shot
		{
			public int Frame;

			public int Life;

			public int ExtraLife;
		}

		[Serializable]
		public class Stage
		{
			public int MinHealth;

			public float FlySpeed;

			public float FireSpeed;

			public float Wind;

			public Shot[] Shots;
		}

		private enum Phase
		{
			WAIT,
			INTRO,
			FIGHT,
			DEFEATED,
			GONE
		}

		public mg_pl_HitZone[] Zones;

		public Stage[] Stages;

		public mg_pl_FireBox FireBoxPrefab;

		public mg_pl_BoxDragon BoxDragonPrefab;

		public mg_pl_Effect DefeatPrefab;

		public Vector2 Mouth = new Vector2(-80f, 160f);

		public Vector2 Pilot = new Vector2(33f, -16f);

		public float PilotRadius = 70f;

		public Vector2 FreedOffset = new Vector2(660f, 200f);

		private const int INTRO_CANNONS = 48;

		private const int INTRO_END = 192;

		private const int FIRST_SHOT = 25;

		private const int LAST_SHOT = 55;

		private const int GONE_FRAMES = 48;

		private const double MIN_ZOOM = 50.0;

		private Phase m_phase;

		private int m_time;

		private double m_fly;

		private mg_pl_Effect m_defeat;

		protected override void TickBoss(double _speed)
		{
			switch (m_phase)
			{
			case Phase.WAIT:
				if (DistanceTo(base.Player) < 320.0 && base.Player.Y > base.Y)
				{
					m_phase = Phase.INTRO;
					Art.GotoAndStop("cutscene");
					TickIntro();
				}
				break;
			case Phase.INTRO:
				TickIntro();
				break;
			case Phase.FIGHT:
				TickFight();
				break;
			case Phase.DEFEATED:
				TickDefeat();
				break;
			}
			if (!base.IsGone)
			{
				MoveToTarget(_speed);
			}
		}

		private void TickIntro()
		{
			m_time++;
			switch (m_time)
			{
			case 1:
				BeginIntro();
				break;
			case INTRO_CANNONS:
				World.RemoveCannons();
				break;
			case INTRO_END:
				EndIntro();
				m_phase = Phase.FIGHT;
				m_time = 0;
				m_fly = 6.0;
				break;
			}
		}

		private void TickFight()
		{
			m_time++;
			Attack();
			mg_pl_FireBox newestFireBox = World.NewestFireBox;
			if (newestFireBox != null && newestFireBox.IsAlive)
			{
				base.Player.StartX = newestFireBox.X + newestFireBox.MotionX * 10.0;
				base.Player.StartY = newestFireBox.Y - 80.0;
			}
			double num = mg_pl_Math.Distance(base.X + (double)Pilot.x, base.Y + (double)Pilot.y, base.Player.X, base.Player.Y);
			double num2 = mg_pl_Math.Round(100.0 - num / 10.0);
			if (num2 < MIN_ZOOM)
			{
				num2 = MIN_ZOOM;
				World.View.StopZoom();
			}
			World.View.TargetZoom = num2;
			if (!base.Player.InCannon && base.IsAlive && base.IsCollidable && num < (double)PilotRadius)
			{
				BumpPilot();
			}
			base.TargetX += m_fly;
			if (base.Player.InCannon || !base.IsAlive)
			{
				return;
			}
			foreach (mg_pl_HitZone zone in Zones)
			{
				CheckBody(zone);
			}
		}

		private void Attack()
		{
			Stage stage = Array.Find(Stages, (Stage _stage) => base.HitPoints >= _stage.MinHealth);
			if (m_time == FIRST_SHOT - 1 && stage == Stages[0])
			{
				PlayPart("art.head", "still", "attackbegin");
			}
			if (m_time == FIRST_SHOT)
			{
				m_fly = stage.FlySpeed;
			}
			foreach (Shot shot in stage.Shots)
			{
				if (shot.Frame == m_time)
				{
					mg_pl_FireBox mg_pl_FireBox = World.Spawn(FireBoxPrefab, base.X + (double)Mouth.x, base.Y + (double)Mouth.y);
					mg_pl_FireBox.Throw(stage.FireSpeed, UnityEngine.Random.Range(0, 12), shot.Life + UnityEngine.Random.Range(0, Math.Max(1, shot.ExtraLife)), stage.Wind);
				}
			}
			if (m_time == LAST_SHOT)
			{
				m_time = FIRST_SHOT + 1;
			}
		}

		private void PlayPart(string _path, string _first, string _label)
		{
			mg_pl_Clip mg_pl_Clip = Art.Find(_path);
			if (mg_pl_Clip != null)
			{
				if (_first != null)
				{
					mg_pl_Clip.GotoAndStop(_first);
				}
				mg_pl_Clip.GotoAndStop(_label);
			}
		}

		private void BumpPilot()
		{
			PlayPart("art.crab", "still", "hit");
			double angle = mg_pl_Math.Angle(base.Player.X, base.Player.Y, base.X, base.Y);
			double num = mg_pl_Math.MotionX(angle, 40.0);
			double num2 = mg_pl_Math.MotionY(angle, 20.0);
			if (num < 0.0)
			{
				num *= -0.5;
			}
			num += 10.0;
			KnockPlayer(num, num2, -0.6);
			if (TakeBlow(num * 3.0, num2 * 3.0))
			{
				Lose();
			}
		}

		private void Lose()
		{
			m_phase = Phase.DEFEATED;
			m_time = 0;
			m_fly = 0.0;
			PlayPart("art.head", null, "attackend");
			PlayPart("art.crab", null, "hide");
			base.Player.SetMotion(0.0, -27.0);
			mg_pl_Finish finish = World.Finish;
			finish.MoveTo(base.X, base.Y + 1000.0);
			finish.HomeX = base.X + 1500.0;
			finish.HomeY = base.Y;
			base.TargetX = base.X;
			base.TargetY = base.Y;
			m_defeat = World.Effects.Spawn(DefeatPrefab, base.X + (double)Pilot.x, base.Y + (double)Pilot.y);
			base.Player.StartX = base.X;
			base.Player.StartY = base.Y - 200.0;
			World.Audio.SetMusic(mg_pl_EMusic.WIN);
		}

		private void TickDefeat()
		{
			m_time++;
			m_defeat.MoveTo((double)(mg_pl_Constants.STAGE_W * 0.5f) - World.View.X - mg_pl_Constants.WORLD_X, 0.0 - World.View.Y);
			if (m_time == GONE_FRAMES)
			{
				World.View.TargetZoom = 100.0;
				World.Spawn(BoxDragonPrefab, base.X + (double)FreedOffset.x, base.Y + (double)FreedOffset.y).Flip();
				Art.Visible = false;
			}
		}

		private void CheckBody(mg_pl_HitZone _zone)
		{
			double num = base.X + Art.X + (double)_zone.Position.x;
			double num2 = base.Y + Art.Y + (double)_zone.Position.y;
			double _hitX;
			double _hitY;
			if (_zone.Find(num, num2, base.Player, true, out _hitX, out _hitY))
			{
				double num3 = 20 * Math.Sign(mg_pl_Math.MotionY(mg_pl_Math.Angle(_hitX, _hitY, num, num2), 20.0));
				base.Player.SetMotion(-20.0, 0.0 - num3, Math.Abs(num3));
			}
		}
	}
}
