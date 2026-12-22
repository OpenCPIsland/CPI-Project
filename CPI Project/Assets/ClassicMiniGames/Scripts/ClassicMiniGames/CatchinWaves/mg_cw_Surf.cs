using System;
using UnityEngine;

namespace CatchinWaves
{
	internal sealed partial class mg_cw_Game
	{
		private const double CAMERA_FREE = -1.0;

		private const int DEPTH_PUFFLE_BEHIND = 99;

		private const int DEPTH_PLAYER = 100;

		private const int DEPTH_PUFFLE_FRONT = 101;

		private const int DEPTH_SHARK = 102;

		private const int DEPTH_WAVE = 103;

		private const int DEPTH_HUD = 104;

		private const int DEPTH_CUTSCENE = 105;

		private const int DEPTH_EXIT = 106;

		private const int DEPTH_POPUP = 200;

		private const int DEPTH_HAZARD = 6000;

		private const double WATER_LEFT = -403.0;

		private const double WATER_RIGHT = 849.0;

		private const double WATER_BOTTOM = 704.0;

		private const double WATER_SCALE = 5840.0;

		private mg_cw_Clip m_player;

		private mg_cw_Clip m_puffle;

		private mg_cw_Clip m_shark;

		private mg_cw_Clip m_water;

		private mg_cw_Clip m_wave;

		private mg_cw_Clip m_waveCurl;

		private mg_cw_Clip m_surface1;

		private mg_cw_Clip m_surface2;

		private mg_cw_Clip m_surface3;

		private mg_cw_Clip m_surface4;

		private mg_cw_Clip m_wake;

		private mg_cw_Clip m_ripples;

		private mg_cw_Clip m_hud;

		private mg_cw_Clip m_background;

		private mg_cw_Clip m_hazard1;

		private mg_cw_Clip m_hazard2;

		private mg_cw_Clip m_cutscene;

		private bool m_surfing;

		private bool m_gameplay;

		private bool m_cutscenePlaced;

		private int m_rippleIndex = -1;

		private int m_rippleFrame = 1;

		private double m_waveOffset;

		private bool m_waveOffsetUp = true;

		private const double GRAVITY = 1.0;

		private bool m_onwater;

		private double m_playerX;

		private double m_playerY;

		private double m_playerXmomentum;

		private double m_playerYmomentum;

		private double m_puffleX;

		private double m_puffleY;

		private double m_lastPlayerY;

		private double m_playercamera;

		private bool m_falling;

		private double m_flipspeed;

		private double m_flipdegree;

		private double m_flippoints;

		private int m_flipsmade;

		private int m_totalflips;

		private double m_tubepoints;

		private double m_totaltubepoints;

		private int m_tubepointcount;

		private int m_defaulttubepointcount;

		private bool m_shootingthetube;

		private bool m_stabilizing;

		private bool m_leanBack;

		private double m_risklevel;

		private double m_playerspeed;

		private int m_backfliptest;

		private int m_frontfliptest;

		private double m_recordBackX;

		private double m_recordBackY;

		private double m_recordFrontX;

		private double m_recordFrontY;

		private bool m_grinding;

		private bool m_didgrind;

		private double m_mostgrindpoints;

		private int m_grindpointcount;

		private int m_defaultgrindpointcount;

		private double m_grindpoints;

		private double m_totalgrindpoints;

		private double m_totaltrickgrindpoints;

		private int m_holdpointcount;

		private double m_holdpoints;

		private bool m_puffleJumped;

		private bool m_puffleOnwater;

		private bool m_puffleWasOnwater;

		private bool m_puffleBehind = true;

		private double m_baseoffset;

		private double m_waveXlimit;

		private bool m_waveending;

		private bool m_waveOver;

		private bool m_wipeout;

		private bool m_sharkBite;

		private double m_balance;

		private double m_totalbalance;

		private int m_balancecount;

		private bool m_jumped;

		private double m_wavespeed;

		private double m_defaultwavespeed;

		private int m_lives;

		private double m_angle;

		private double LandingAngle
		{
			get
			{
				return (Input != null && Input.IsTouch) ? mg_cw_Constants.TOUCH_LANDING_ANGLE : mg_cw_Constants.MOUSE_LANDING_ANGLE;
			}
		}

		private double MouseX
		{
			get
			{
				return Input.CursorX;
			}
		}

		private double MouseY
		{
			get
			{
				return Input.CursorY;
			}
		}

		private void SetupSurf()
		{
			m_surfing = true;
			m_background = MyGame.Child("bg");
			ResetRun();
			m_gameplay = true;
			m_lives = 3;
			m_tubepoints = 0.0;
			m_tubepointcount = 10;
			m_defaulttubepointcount = 10;
			m_shootingthetube = false;
			m_mostgrindpoints = 0.0;
			m_grindpointcount = 1;
			m_defaultgrindpointcount = 1;
			m_holdpointcount = 2;
			m_waveOver = false;
			m_puffleBehind = true;
			m_puffleOnwater = false;
			m_puffleWasOnwater = false;
			m_doneWave1 = false;
			m_doneWave2 = false;
			m_doneWave3 = false;
			m_doneWave4 = false;
			m_challenge1 = false;
			m_challenge2 = false;
			m_challenge3 = false;
			m_challenge4 = false;
			m_challengecount = 0.0;
			m_challengegoal = 0.0;
			m_distancetravelled = 0.0;
			m_debris1 = DEBRIS_OFF;
			m_debris2 = DEBRIS_OFF;
			m_sharkcount = 0;
			m_sharkattack = PlayStyle == STYLE_SURVIVAL;
			ResetJudgeTotals();
			SetupLesson();
			if (m_sharkattack)
			{
				m_shark = MyGame.Attach(Sym("shark"), "shark", DEPTH_SHARK);
				m_shark.SetPosition(-3000.0, 740.0);
				m_shark.GotoAndStop("gone");
				m_sharkspeed = 2.0;
				m_sharkenergy = 10;
			}
			m_player = MyGame.Attach(Sym("player"), "player", DEPTH_PLAYER);
			m_player.SetPosition(480.0, 0.0);
			if (HasPuffle)
			{
				m_puffle = MyGame.Attach(Sym("puffle"), "puffle", DEPTH_PUFFLE_BEHIND);
			}
			else
			{
				m_puffle = MyGame.CreateEmpty("puffle", DEPTH_PUFFLE_BEHIND);
			}
			m_puffle.SetPosition(580.0, -300.0);
			m_puffle.GotoAndStop("air");
			m_water = MyGame.Attach(Lib().Sym(163), "water", -1004);
			m_water.SetScale(WATER_SCALE);
			m_water.SetPosition(380.0, 240.0);
			m_surface1 = MyGame.Attach(Sym("watersurface"), "watersurface", -1003);
			m_wake = MyGame.Attach(Sym("playerswake"), "playerswake", -1002);
			m_wake.Child("watermask").Visible = false;
			m_ripples = m_wake.Child("ripples");
			m_waveCurl = MyGame.Attach(Sym("wavecurl"), "wavecurl", -1001);
			m_surface2 = MyGame.Attach(Sym("watersurface2"), "watersurface2", -1000);
			m_surface3 = MyGame.Attach(Sym("watersurface3"), "watersurface3", -999);
			m_surface4 = MyGame.Attach(Sym("watersurface4"), "watersurface4", -998);
			m_wave = MyGame.Attach(Sym("wave"), "wave", DEPTH_WAVE);
			m_wave.SetPosition(-1400.0, 240.0);
			m_waveCurl.SetPosition(m_wave.X + 1510.0, m_water.Y);
			PlaceSurfaces();
			ClipRipples();
			m_defaultwavespeed = 4.0;
			m_wavespeed = m_defaultwavespeed;
			m_lastPlayerY = m_player.Y;
			m_hud = MyGame.Attach(Sym("screeninterface"), "screeninterface", DEPTH_HUD);
			SetupHud();
		}

		private void PlaceSurfaces()
		{
			m_surface1.SetPosition(380.0, m_water.Y + 502.0);
			m_surface2.SetPosition(380.0, m_water.Y + 502.0);
			m_surface3.SetPosition(380.0, m_water.Y + 502.0);
			m_surface4.SetPosition(380.0, m_water.Y + 502.0);
		}

		private void ClipRipples()
		{
			m_ripples.ClipTo(-664.6, m_water.Y + 1.2, 2347.3, 704.1);
		}

		private void ResetRun()
		{
			m_gameplay = true;
			m_rippleIndex = -1;
			m_rippleFrame = 1;
			m_waveOffset = 0.0;
			m_waveOffsetUp = true;
			m_onwater = false;
			m_cutscenePlaced = false;
			m_playerX = 0.0;
			m_playercamera = 480.0;
			m_playerY = 0.0;
			m_playerXmomentum = 0.0;
			m_playerYmomentum = 0.0;
			m_puffleX = 12.0;
			m_puffleY = 0.0;
			m_falling = false;
			m_flipspeed = 0.0;
			m_flipdegree = 0.0;
			m_flipsmade = 0;
			m_playerspeed = 0.0;
			m_backfliptest = 0;
			m_frontfliptest = 0;
			m_wipeout = false;
			m_balance = 100.0;
			m_balancecount = 2;
			m_doingtrick = false;
			m_doingAdvancedTrick = false;
			m_trickType = TRICK_NONE;
			m_lastTrick = TRICK_NONE;
			m_jumped = true;
			m_flippoints = 0.0;
			m_stabilizing = false;
			m_puffleJumped = true;
			m_baseoffset = 0.0;
			m_risklevel = 0.0;
			m_grinding = false;
			m_didgrind = false;
			m_grindpoints = 0.0;
			m_holdpoints = 0.0;
			m_waveXlimit = -2000.0;
			m_waveending = false;
			m_sharkBite = false;
			m_leanBack = false;
			m_angle = 0.0;
			if (Input != null)
			{
				Input.ResetCursor();
			}
		}

		private bool WaterHit(double _x, double _y)
		{
			if (m_water.CurrentLabel == "shallow")
			{
				return _x >= m_water.X - 666.0 && _x <= m_water.X + 584.0 && _y >= m_water.Y + 245.0 && _y <= m_water.Y + 654.0;
			}
			return _x >= m_water.X + WATER_LEFT && _x <= m_water.X + WATER_RIGHT && _y >= m_water.Y && _y <= m_water.Y + WATER_BOTTOM;
		}

		private void SurfTick()
		{
			if (!m_surfing)
			{
				return;
			}
			if (m_player == null || m_player.Removed)
			{
				RaiseWaves();
				LoopSurfaces();
				return;
			}
			if (m_gameplay)
			{
				UpdateWaveSchedule();
				if (!m_surfing || m_player.Removed)
				{
					return;
				}
			}
			UpdateContact();
			UpdatePuffleSteering();
			if (m_onwater && !m_wipeout)
			{
				SteerTowardCursor();
			}
			if (m_gameplay)
			{
				UpdateTricks();
				CountComboTricks();
			}
			if (m_doingtrick)
			{
				m_basictrickpoints += 1.0;
			}
			if (!m_onwater && !m_grinding)
			{
				m_playerY += GRAVITY;
				m_playerYmomentum = 0.0;
				m_playerXmomentum = 0.0;
			}
			if (!m_puffleOnwater)
			{
				m_puffleY += GRAVITY;
				if (!m_puffleJumped)
				{
					m_puffleJumped = true;
					PuffleTrick();
				}
			}
			ApplyFriction();
			UpdateMomentum();
			m_playerspeed = (Math.Abs(m_playerX) + Math.Abs(m_playerY)) / 2.0;
			ScrollSideways();
			UpdateCamera();
			if (m_player.Y > 380.0 && m_playerY > 0.0)
			{
				if (m_water.Y > -150.0)
				{
					ScrollVertically();
				}
			}
			else if (m_player.Y < 100.0 && m_playerY < 0.0)
			{
				ScrollVertically();
			}
			else
			{
				m_player.Y += m_playerY;
			}
			m_puffle.SetPosition(m_puffle.X + m_puffleX, m_puffle.Y + m_puffleY);
			if (!m_gameplay)
			{
				RaiseWaves();
			}
			ClipRipples();
			LoopSurfaces();
			double num = m_wave.X + m_wavespeed + m_tubepoints / 1000.0;
			if (!m_wipeout)
			{
				num -= PullAhead();
			}
			else
			{
				num += 100.0 - m_playerX;
			}
			m_lastPlayerY = m_player.Y;
			m_wave.SetPosition(Math.Max(num, m_waveXlimit), m_water.Y);
			m_waveCurl.SetPosition(m_wave.X + 1510.0, m_water.Y);
			KeepOnScreen();
			ApplyPerspective(m_player);
			if (HasPuffle)
			{
				ApplyPerspective(m_puffle);
			}
			if (m_onwater && !m_wipeout)
			{
				RideWater();
			}
			else if (!m_onwater)
			{
				FlyThroughAir();
			}
			UpdateLatestRipple();
			UpdateTube();
			UpdateBalance();
			if (HasPuffle && m_gameplay)
			{
				ScorePuffleSplash();
			}
			if (m_gameplay)
			{
				UpdateRunningCoins();
			}
			ShowPlayer();
			ShowPuffle();
			if (m_playerX < 20.0 && !m_wipeout)
			{
				m_playerX = 20.0;
			}
			if (m_wave.X > 100.0 && m_gameplay)
			{
				m_gameplay = false;
				m_water.GotoAndStop("shallow");
				SurfaceTop("hide");
				m_ripples.X -= 1000.0;
				MoveDebrisAway();
			}
			if (PlayStyle == STYLE_FREESTYLE && ShowTips)
			{
				UpdateLesson();
			}
			else if (PlayStyle == STYLE_COMPETITION)
			{
				UpdateJudges();
			}
			else if (PlayStyle == STYLE_SURVIVAL)
			{
				PlaceDebris();
			}
			if (m_gameplay && !m_waveending)
			{
				m_surface1.Y = m_water.Y + 502.0;
			}
		}

		private void UpdateContact()
		{
			m_puffleOnwater = WaterHit(m_puffle.X, m_puffle.Y - 20.0);
			bool flag = Input.Balance && m_jumped && Math.Abs(m_player.Rotation) < mg_cw_Constants.MOUSE_LANDING_ANGLE && m_balance == 100.0 && !m_waveending;
			if (flag && WaterHit(m_player.X, m_player.Y) && m_wave.X < -1200.0 + m_player.X - 480.0 - (m_wavespeed - 4.0) * 10.0)
			{
				Grind();
			}
			else if (m_grinding)
			{
				EndGrind();
			}
			else if (WaterHit(m_player.X, m_player.Y - 10.0))
			{
				m_onwater = true;
				m_grinding = false;
			}
			else
			{
				HoldInAir();
			}
		}

		private void UpdatePuffleSteering()
		{
			if (m_puffleOnwater && !m_wipeout)
			{
				SteerPuffle();
			}
			else if (m_wipeout)
			{
				m_puffle.X += 100.0 - m_playerX;
			}
			if (!HasPuffle)
			{
				return;
			}
			if (m_gameplay)
			{
				if (m_puffle.X < -40.0)
				{
					m_puffle.X = -30.0;
					m_puffleX = 20.0;
					m_puffleY = 0.0;
				}
				if (m_puffle.X > 800.0)
				{
					m_puffle.X = 799.0;
				}
			}
			if (m_puffle.Y > m_player.Y && m_puffleBehind)
			{
				m_puffle.SetDepth(DEPTH_PUFFLE_FRONT);
				m_puffleBehind = false;
			}
			else if (m_puffle.Y < m_player.Y && !m_puffleBehind)
			{
				m_puffle.SetDepth(DEPTH_PUFFLE_BEHIND);
				m_puffleBehind = true;
			}
		}

		private void SteerPuffle()
		{
			if (m_puffle.Y < m_player.Y + 50.0)
			{
				if (m_puffleY < 4.0)
				{
					m_puffleY += (m_player.Y - m_puffle.Y) / 100.0;
				}
				else if (m_puffleY > 4.0)
				{
					m_puffleY = 4.0;
				}
			}
			else if (m_puffle.Y > m_player.Y + 50.0)
			{
				if (m_puffleY > -40.0)
				{
					m_puffleY -= (m_puffle.Y - m_player.Y) / 100.0;
				}
				else if (m_puffleY < -40.0)
				{
					m_puffleY = -40.0;
				}
			}
			if (m_puffle.X < m_player.X - 100.0)
			{
				double num = (m_puffle.X < 170.0) ? 30.0 : 20.0;
				if (m_puffleX < num)
				{
					m_puffleX += (m_player.X - (m_puffle.X + 100.0)) / 100.0;
				}
				else if (m_puffleX > 30.0 && num == 30.0)
				{
					m_puffleX = 30.0;
				}
			}
			else if (m_puffle.X > m_player.X - 100.0 && m_puffleX > -20.0)
			{
				m_puffleX -= (m_puffle.X + 100.0 - m_player.X) / 100.0;
			}
			m_puffleJumped = false;
		}

		private void PuffleTrick()
		{
			if (m_puffleY < -10.0)
			{
				m_puffle.GotoAndStop(Rand(7) + 2);
			}
			else
			{
				m_puffle.GotoAndStop("air");
			}
		}

		private void ScorePuffleSplash()
		{
			bool puffleWasOnwater = m_puffleWasOnwater;
			m_puffleWasOnwater = m_puffleOnwater;
			if (puffleWasOnwater || !m_puffleOnwater)
			{
				return;
			}
			int num = Rand(3) + 1;
			mg_cw_Clip mg_cw_Clip = m_wake.Attach(Sym("popuppointspuffle"), "popuppuffle", DEPTH_POPUP + 1);
			SetPathText(mg_cw_Clip, "points_mc.points_tf", num.ToString());
			mg_cw_Clip.SetPosition(m_puffle.X, m_puffle.Y - 40.0);
			AddStylePoints(num);
		}

		private void SteerTowardCursor()
		{
			double num = MouseX - m_player.X;
			double num2 = MouseY - m_player.Y;
			if (!m_grinding)
			{
				if (num2 > 0.0)
				{
					m_playerYmomentum = num2 / 100.0;
					m_playerXmomentum = (num2 + num) / 200.0;
				}
				else if (num2 < 0.0)
				{
					m_playerYmomentum = num2 / 100.0;
					if (num < 0.0)
					{
						m_playerXmomentum = (num2 + num) / 200.0;
					}
				}
			}
			if (num > 0.0)
			{
				m_leanBack = false;
			}
			else if (num < 0.0)
			{
				m_leanBack = true;
			}
		}

		private void ApplyFriction()
		{
			if (m_puffleY > 20.0)
			{
				m_puffleY *= 0.9;
			}
			else if (m_puffleY > 0.0)
			{
				m_puffleY -= 0.5;
			}
			else if (m_puffleY < 0.0)
			{
				m_puffleY += 0.5;
			}
			if (m_playerY > 30.0)
			{
				m_playerY *= 0.9;
			}
			else if (m_playerY > 0.0)
			{
				m_playerY -= 0.5;
			}
			else if (m_playerY < 0.0)
			{
				m_playerY += 0.5;
			}
			if (m_playerX > 40.0 || m_playerX < -40.0)
			{
				m_playerX *= 0.9;
			}
			else if (m_playerX > 0.0)
			{
				m_playerX -= 0.5;
			}
			else if (m_playerX < 0.0)
			{
				m_playerX += 0.5;
			}
			m_playerY = Math.Max(m_playerY, -52.0);
			m_playerX = Math.Min(m_playerX, 52.0);
		}

		private void UpdateMomentum()
		{
			if (!m_wipeout)
			{
				m_playerY += m_playerYmomentum;
				m_playerX += m_playerXmomentum;
				return;
			}
			m_playerYmomentum = 0.0;
			m_playerXmomentum = 0.0;
			if (Round(m_playerX) == 0.0)
			{
				m_playerX = 0.0;
			}
			else if (m_playerX > 0.0)
			{
				m_playerX -= 1.0;
			}
		}

		private void ScrollSideways()
		{
			m_puffle.X -= m_playerX / 2.0;
			m_ripples.X -= m_playerX;
			m_surface1.X -= m_playerX;
			m_surface2.X -= m_playerX * 1.5;
			m_surface3.X -= m_playerX * 2.0;
			m_surface4.X -= m_playerX * 3.0;
		}

		private void ScrollVertically()
		{
			m_puffle.Y -= m_playerY;
			m_ripples.Y -= m_playerY;
			m_surface1.Y -= m_playerY;
			m_surface2.Y -= m_playerY;
			m_surface3.Y -= m_playerY;
			m_surface4.Y -= m_playerY;
			m_water.Y -= m_playerY;
			ShiftUp(m_hazard1, m_playerY);
			ShiftUp(m_hazard2, m_playerY);
			ShiftUp(m_wake.Child("popup"), m_playerY);
			ShiftUp(m_wake.Child("popuppuffle"), m_playerY);
		}

		private static void ShiftUp(mg_cw_Clip _clip, double _distance)
		{
			if (_clip != null && !_clip.Removed)
			{
				_clip.Y -= _distance;
			}
		}

		private void UpdateCamera()
		{
			if (!m_gameplay || m_wipeout)
			{
				return;
			}
			if (m_playercamera == 480.0)
			{
				if (Round(m_player.X) == m_playercamera)
				{
					m_player.X = m_playercamera;
				}
				else
				{
					m_player.X += (m_player.X > m_playercamera) ? (-1.0) : 1.0;
				}
			}
			if (m_playercamera == 200.0)
			{
				if (m_player.X > m_playercamera + 0.05)
				{
					m_player.X -= (m_player.X - m_playercamera) / 20.0;
				}
				else if (m_player.X < m_playercamera - 0.05)
				{
					m_player.X += 1.0;
				}
				else
				{
					m_playercamera = CAMERA_FREE;
				}
			}
			if (m_playercamera != CAMERA_FREE)
			{
				return;
			}
			if (m_balance < 100.0)
			{
				m_player.X += (m_balance - 100.0) / 10.0;
			}
			else if (m_playerY > 0.0 && m_onwater)
			{
				m_player.X += m_playerY / 4.0;
			}
			if (m_player.X >= 480.0)
			{
				m_player.X = 480.0;
			}
			if (m_challengecount < m_challengegoal)
			{
				if (m_player.X >= 480.0 && m_playerY > 0.0)
				{
					m_challengecount += Round(m_playerY / 10.0);
				}
				else if (StylePoints > m_challengecount)
				{
					m_challengecount += 1.0;
				}
			}
		}

		private double PullAhead()
		{
			if (!(m_playerY > 0.0) || !m_onwater || !(m_lastPlayerY < m_player.Y))
			{
				return (m_playerX - 20.0) / 10.0;
			}
			double num = m_playerY + (m_playerX - 20.0) / 10.0;
			if (m_sharkattack && m_shark != null)
			{
				m_shark.X -= num;
			}
			if (m_puffleOnwater)
			{
				m_puffleX -= (m_playerY + (m_playerX - 20.0) / 8.0) / 20.0;
			}
			return num;
		}

		private void RaiseWaves()
		{
			double num;
			if (m_waveOffsetUp)
			{
				if (!(m_waveOffset > -10.0))
				{
					m_waveOffsetUp = false;
					return;
				}
				num = -0.5;
			}
			else
			{
				if (!(m_waveOffset < 0.0))
				{
					m_waveOffsetUp = true;
					return;
				}
				num = 0.5;
			}
			m_waveOffset += num;
			m_surface1.Y += num;
			m_surface2.Y += num * 2.0;
			m_surface3.Y += num * 3.0;
			m_surface4.Y += num * 4.0;
		}

		private void LoopSurfaces()
		{
			LoopSurface(m_surface1);
			LoopSurface(m_surface2);
			LoopSurface(m_surface3);
			LoopSurface(m_surface4);
		}

		private static void LoopSurface(mg_cw_Clip _clip)
		{
			if (_clip.X < -800.0)
			{
				_clip.X += 800.0;
			}
			else if (_clip.X > 0.0)
			{
				_clip.X -= 800.0;
			}
		}

		private void KeepOnScreen()
		{
			m_player.SetPosition(Bound(m_player.X, 0.0, 760.0), Bound(m_player.Y, 0.0, 480.0));
			m_puffle.SetPosition(Bound(m_puffle.X, -100.0, 860.0), (m_puffle.Y > 680.0) ? 679.0 : m_puffle.Y);
		}

		private static double Bound(double _value, double _min, double _max)
		{
			if (_value > _max)
			{
				return _max - 1.0;
			}
			return (_value < _min) ? (_min + 1.0) : _value;
		}

		private void ApplyPerspective(mg_cw_Clip _clip)
		{
			_clip.SetScale(Math.Min(200.0, Math.Max(100.0, (_clip.Y - m_water.Y + 200.0 - m_baseoffset) / 4.0)));
		}

		private void RideWater()
		{
			m_backfliptest = 1;
			m_frontfliptest = 1;
			m_stabilizing = false;
			PlaceRipple();
			if (m_falling)
			{
				m_wipeout = true;
				m_balance -= 100.0;
			}
			else if (Math.Abs(m_player.Rotation) > LandingAngle)
			{
				if (m_jumped)
				{
					if (m_doingtrick || m_wave.X > -1100.0 + m_player.X - 480.0)
					{
						m_balance -= 100.0;
					}
					else
					{
						m_balance -= 80.0;
						PlaySound("agliss1");
					}
					m_doingtrick = false;
					m_doingAdvancedTrick = false;
				}
			}
			else if (m_jumped)
			{
				LandJump();
			}
			m_player.Rotation = 0.0 - m_angle;
			m_jumped = false;
			m_flipspeed = 0.0;
			m_flipdegree = 0.0;
			m_flippoints = 0.0;
			m_grindpoints = 0.0;
			m_holdpoints = 0.0;
			m_flipsmade = 0;
		}

		private void LandJump()
		{
			bool flag = m_wave.X < -1100.0 + m_player.X - 480.0;
			if (flag)
			{
				m_balance = 100.0;
				m_didgrind = false;
			}
			else
			{
				m_balance -= 100.0;
			}
			m_flipdegree = Math.Abs(m_flipdegree);
			m_flipsmade = (int)Round(m_flipdegree / 360.0);
			m_totalflips += m_flipsmade;
			if (m_flipsmade >= 6)
			{
				PlaySound("achord1");
			}
			else if (m_flipsmade >= 3)
			{
				PlaySound("achord3");
			}
			else if (m_flipsmade >= 1)
			{
				PlaySound("achord2");
			}
			m_flippoints += FlipPoints(m_flipsmade, m_doingtrick);
			if (!((double)m_flipsmade + m_grindpoints + m_holdpoints > 0.0) || !flag)
			{
				return;
			}
			double num = m_flippoints + m_grindpoints + m_holdpoints;
			AddStylePoints(num);
			AddFlipCoins(m_flipsmade, m_doingtrick, m_flippoints);
			m_totalgrindpoints += m_grindpoints;
			ShowPopup(m_wipeout ? 0.0 : num, 0.0, -100.0, FlipText(m_flipsmade));
		}

		private static double FlipPoints(int _flips, bool _trick)
		{
			return (double)(_flips * (_flips + 1) / 2) * (_trick ? 20.0 : 10.0);
		}

		private string FlipText(int _flips)
		{
			if (_flips <= 0)
			{
				return " ";
			}
			return _flips + " " + Text((_flips == 1) ? "game_flip" : "game_flips").ToUpper();
		}

		private void ShowPopup(double _points, double _offsetX, double _offsetY, string _flips)
		{
			mg_cw_Clip mg_cw_Clip = m_wake.Attach(Sym("popuppoints"), "popup", DEPTH_POPUP);
			if (mg_cw_Clip != null)
			{
				SetPathText(mg_cw_Clip, "points_mc.points_tf", ((int)_points).ToString());
				SetPathText(mg_cw_Clip, "flips_mc.flips_tf", _flips);
				mg_cw_Clip.SetPosition(m_player.X + _offsetX, m_player.Y + _offsetY);
			}
		}

		private void FlyThroughAir()
		{
			if (m_balance < 100.0 && !m_wipeout)
			{
				if (!m_falling)
				{
					PlaySound("agliss2");
				}
				m_falling = true;
				m_player.Rotation = 0.0;
				m_balance = 80.0;
			}
			m_jumped = true;
			mg_cw_Clip mg_cw_Clip = m_ripples.Child("ripple" + (m_rippleIndex + 1));
			if (mg_cw_Clip != null)
			{
				mg_cw_Clip.X = 0.0;
			}
			m_playerX += 1.0;
			if (m_puffleX < 12.0)
			{
				m_puffleX += 1.0;
			}
			if (!m_grinding)
			{
				m_wave.X -= Round(m_risklevel / 100.0);
			}
			else
			{
				m_risklevel = 0.0;
			}
			DetectBackflip();
			DetectFrontflip();
			m_flipspeed = Math.Min(62.0, Math.Max(-62.0, m_flipspeed));
			m_stabilizing = Input.Balance && !m_falling && !m_grinding;
			if (m_stabilizing)
			{
				m_backfliptest = 0;
				m_frontfliptest = 0;
				SlowFlip();
				if (m_flipspeed != 0.0)
				{
					Stabilize((m_flipspeed < 0.0) ? (-1) : 1);
				}
			}
			m_player.Rotation += m_flipspeed;
			m_flipdegree += m_flipspeed;
		}

		private void DetectBackflip()
		{
			double num = MouseX - m_recordBackX;
			double num2 = MouseY - m_recordBackY;
			bool flag = false;
			switch (m_backfliptest)
			{
			case 1:
				if (!m_falling && !m_grinding && !m_didgrind)
				{
					m_backfliptest = 2;
					flag = true;
				}
				break;
			case 2:
				if (num < -1.0 && num2 > 1.0)
				{
					m_backfliptest = 3;
					m_flipspeed -= 2.0;
					flag = true;
				}
				else
				{
					m_backfliptest = 1;
				}
				break;
			case 3:
				if (num > 1.0 && num2 > 1.0)
				{
					m_backfliptest = 4;
					m_flipspeed -= 2.0;
					flag = true;
				}
				break;
			case 4:
				if (num > 1.0 && num2 < -1.0)
				{
					m_backfliptest = 5;
					m_flipspeed -= 2.0;
					flag = true;
				}
				break;
			case 5:
				if (num < -1.0 && num2 < -1.0)
				{
					m_backfliptest = 2;
					m_flipspeed -= 4.0;
					m_frontfliptest = 0;
					flag = true;
				}
				break;
			}
			if (flag)
			{
				m_recordBackX = MouseX;
				m_recordBackY = MouseY;
			}
		}

		private void DetectFrontflip()
		{
			double num = MouseX - m_recordFrontX;
			double num2 = MouseY - m_recordFrontY;
			bool flag = false;
			switch (m_frontfliptest)
			{
			case 1:
				if (!m_falling && !m_grinding && !m_didgrind)
				{
					m_frontfliptest = 2;
					flag = true;
				}
				break;
			case 2:
				if (num > 1.0 && num2 > 1.0)
				{
					m_frontfliptest = 3;
					m_flipspeed += 2.0;
					flag = true;
				}
				else
				{
					m_frontfliptest = 1;
				}
				break;
			case 3:
				if (num < -1.0 && num2 > 1.0)
				{
					m_frontfliptest = 4;
					m_flipspeed += 2.0;
					flag = true;
				}
				break;
			case 4:
				if (num < -1.0 && num2 < -1.0)
				{
					m_frontfliptest = 5;
					m_flipspeed += 2.0;
					flag = true;
				}
				break;
			case 5:
				if (num > 1.0 && num2 < -1.0)
				{
					m_frontfliptest = 2;
					m_flipspeed += 4.0;
					m_backfliptest = 0;
					flag = true;
				}
				break;
			}
			if (flag)
			{
				m_recordFrontX = MouseX;
				m_recordFrontY = MouseY;
			}
		}

		private void SlowFlip()
		{
			double num = Math.Abs(m_flipspeed);
			double num2 = (num > 20.0) ? 10.0 : ((num > 10.0) ? 5.0 : ((num > 0.0) ? 1.0 : 0.0));
			m_flipspeed -= (double)Math.Sign(m_flipspeed) * num2;
		}

		private void Stabilize(int _direction)
		{
			m_flipspeed += _direction;
			bool flag = m_flipspeed * (double)_direction > 20.0;
			double num = Math.Abs(m_player.Rotation);
			double num2;
			if (num > 120.0)
			{
				num2 = flag ? 120.0 : 40.0;
			}
			else if (num > 60.0)
			{
				num2 = flag ? 60.0 : 20.0;
			}
			else if (num > 30.0)
			{
				num2 = flag ? 30.0 : 10.0;
			}
			else if (num > 10.0)
			{
				num2 = flag ? 10.0 : 4.0;
			}
			else
			{
				if (Round(m_player.Rotation) != 0.0)
				{
					m_flipdegree -= Round(m_player.Rotation);
					m_player.Rotation = 0.0;
					m_flipspeed = 0.0;
				}
				return;
			}
			m_player.Rotation += num2 * (double)_direction;
			m_flipdegree += num2 * (double)_direction;
		}

		private int PointInterval()
		{
			return m_doingAdvancedTrick ? 0 : (m_doingtrick ? 1 : 2);
		}

		private static int StepToward(int _value, int _target)
		{
			return _value + Math.Sign(_target - _value);
		}

		private void Grind()
		{
			m_playerY = 0.0;
			m_playerYmomentum = 0.0;
			m_grinding = true;
			m_flipspeed = 0.0;
			m_backfliptest = 1;
			m_frontfliptest = 1;
			m_angle = Round(Math.Atan2(MouseY - m_player.Y, MouseX - m_player.X) / Math.PI * 180.0);
			m_player.Rotation += (m_angle - m_player.Rotation) / 6.0;
			if (Math.Abs(m_player.Rotation) >= 80.0)
			{
				m_balance -= 100.0;
				m_wipeout = true;
				m_player.Rotation = 0.0;
				m_grinding = false;
			}
			m_flipdegree = Math.Abs(m_flipdegree);
			m_flipsmade = (int)Round(m_flipdegree / 360.0);
			if (m_grindpointcount > 0)
			{
				m_grindpointcount--;
			}
			else
			{
				m_grindpoints += 1.0;
				if (m_doingtrick)
				{
					m_totaltrickgrindpoints += 1.0;
				}
				if (m_doingAdvancedTrick)
				{
					m_grindpoints += 1.0;
				}
				m_defaultgrindpointcount = StepToward(m_defaultgrindpointcount, PointInterval());
				m_grindpointcount = m_defaultgrindpointcount;
			}
			if (m_grindpoints > 0.0)
			{
				ShowPopup(FlipPoints(m_flipsmade, m_doingtrick) + m_grindpoints + m_holdpoints, 0.0, -100.0, FlipText(m_flipsmade));
			}
		}

		private void EndGrind()
		{
			mg_cw_Clip mg_cw_Clip = m_wake.Child("popup");
			if (mg_cw_Clip != null)
			{
				mg_cw_Clip.GotoAndStop(1);
			}
			m_playerY = -10.0;
			m_grinding = false;
			m_didgrind = true;
			m_mostgrindpoints = Math.Max(m_mostgrindpoints, m_grindpoints);
			m_grindpointcount = 1;
			m_defaultgrindpointcount = 1;
		}

		private void HoldInAir()
		{
			m_onwater = false;
			m_grinding = false;
			if (m_doingtrick)
			{
				if (m_holdpointcount > 0)
				{
					m_holdpointcount--;
				}
				else
				{
					m_holdpoints += 1.0;
					m_holdpointcount = (m_doingAdvancedTrick ? 1 : 2) - ((m_flipsmade > 0) ? 1 : 0);
				}
			}
			double num = FlipPoints(m_flipsmade, m_doingtrick) + m_grindpoints + m_holdpoints;
			if (num > 0.0)
			{
				ShowPopup(m_wipeout ? 0.0 : num, 0.0, -100.0, string.Empty);
			}
		}

		private void UpdateTube()
		{
			if (m_wave.X > -1000.0 + m_player.X - 480.0 && m_onwater && m_gameplay)
			{
				ShootTube();
			}
			else
			{
				if (m_gameplay && m_shootingthetube)
				{
					if (m_tubepoints > 1000.0)
					{
						PlaySound("dchord2");
					}
					else if (m_tubepoints > 10.0)
					{
						PlaySound("dchord1");
					}
					AddStylePoints(m_tubepoints);
					m_totaltubepoints += m_tubepoints;
				}
				m_shootingthetube = false;
				m_tubepoints = 0.0;
				m_tubepointcount = 10;
				m_defaulttubepointcount = 10;
			}
			m_canWeakTrick = m_onwater && m_gameplay;
			if (m_risklevel > 0.0 && !m_shootingthetube)
			{
				m_risklevel = m_onwater ? 0.0 : (m_risklevel - 1.0);
			}
		}

		private void ShootTube()
		{
			m_shootingthetube = true;
			if (m_tubepointcount > 0)
			{
				m_tubepointcount--;
			}
			else
			{
				m_risklevel += 1.0;
				m_tubepoints += 1.0;
				for (int i = 1; i <= 3; i++)
				{
					if (m_tubepoints > (double)(i * 1000))
					{
						m_tubepoints += 1.0;
					}
				}
				m_defaulttubepointcount = StepToward(m_defaulttubepointcount, PointInterval());
				m_tubepointcount = m_defaulttubepointcount;
			}
			if (m_tubepoints > 0.0)
			{
				ShowPopup(m_wipeout ? 0.0 : m_tubepoints, 100.0, -20.0, string.Empty);
			}
		}

		private void UpdateBalance()
		{
			if (m_wave.X > -550.0 + m_player.X - 480.0 && m_onwater)
			{
				m_balance -= m_doingtrick ? 100.0 : 1.0;
			}
			if (m_player.Y > 380.0 && m_water.Y + m_baseoffset < -150.0)
			{
				m_balance -= 100.0;
			}
			else if (m_player.Y - m_water.Y - m_baseoffset > 410.0)
			{
				m_balance -= m_doingtrick ? 100.0 : 1.0;
			}
			if (m_balancecount > 0)
			{
				m_balancecount--;
			}
			m_balance = Math.Max(0.0, m_balance);
			if (m_balance < 1.0)
			{
				m_wipeout = true;
				m_player.Rotation = 0.0;
				mg_cw_Clip mg_cw_Clip = m_hud.Find("livesRemaining.boardRemaining");
				if (mg_cw_Clip != null)
				{
					mg_cw_Clip.GotoAndStop("break");
				}
			}
			else if (m_balance < 100.0 && m_balancecount <= 0)
			{
				if (m_totalbalance > 0.0)
				{
					m_totalbalance -= 0.5;
				}
				if (m_player.Y - m_water.Y < 410.0 && m_wave.X < -500.0 + m_player.X - 480.0 && m_onwater)
				{
					RecoverBalance();
				}
				else if (m_playerspeed > 20.0 && m_balance < 50.0)
				{
					m_balance -= 0.5;
				}
				m_balancecount = 2;
			}
			m_balance = Math.Min(100.0, m_balance);
		}

		private void RecoverBalance()
		{
			if (Input.Balance)
			{
				m_balance += 4.0;
			}
			if (m_leanBack)
			{
				m_balance += 4.0;
			}
			if (m_playerspeed <= 11.0)
			{
				m_balance += 6.0;
			}
			else if (m_playerspeed <= 16.0)
			{
				m_balance += 4.0;
			}
			else if (m_playerspeed <= 20.0)
			{
				m_balance += 2.0;
			}
			else if (m_balance < 50.0)
			{
				m_balance -= 0.5;
			}
			else
			{
				m_balance += 1.0;
			}
		}

		private void ShowPlayer()
		{
			if (m_wipeout)
			{
				m_player.GotoAndStop(m_sharkBite ? "sharkattacked" : "wipeout");
			}
			else if (m_stabilizing)
			{
				m_player.GotoAndStop(m_doingtrick ? (m_trickType + "stabilizing") : "stabilizing");
			}
			else if (m_grinding)
			{
				m_player.GotoAndStop(m_doingtrick ? (m_trickType + "grinding") : "grinding");
			}
			else if (m_onwater && m_balance < 100.0)
			{
				m_player.GotoAndStop("offbalance");
				mg_cw_Clip mg_cw_Clip = m_player.Child("penguin");
				if (mg_cw_Clip != null)
				{
					mg_cw_Clip.GotoAndStop((int)Round(m_balance + 1.0));
				}
			}
			else if (!m_onwater && m_balance < 100.0)
			{
				m_player.GotoAndStop("falling");
			}
			else if (m_doingtrick)
			{
				m_player.GotoAndStop(m_trickType);
			}
			else
			{
				m_player.GotoAndStop(m_leanBack ? "normalback" : "normalforward");
				m_trickType = TRICK_NONE;
			}
		}

		private void ShowPuffle()
		{
			if (m_wave.X > -150.0 && m_balance < 1.0)
			{
				m_puffle.GotoAndStop("gone");
			}
			else if (m_puffleOnwater)
			{
				bool flag = m_wavespeed > m_defaultwavespeed || m_wave.X - m_puffle.X > -1500.0;
				m_puffle.GotoAndStop(flag ? "scared" : "normal");
			}
			if (m_puffleOnwater)
			{
				m_puffle.Rotation = m_puffleY * 1.5;
			}
		}

		private void PlaceRipple()
		{
			mg_cw_Clip mg_cw_Clip = m_ripples.Attach(Sym("ripple"), "ripple" + m_rippleIndex, m_rippleIndex);
			if (mg_cw_Clip == null)
			{
				return;
			}
			mg_cw_Clip.SetPosition(m_player.X - m_ripples.X, m_player.Y - m_ripples.Y);
			mg_cw_Clip mg_cw_Clip2 = mg_cw_Clip.Child("ripple");
			if (mg_cw_Clip2 != null)
			{
				foreach (mg_cw_Clip child in mg_cw_Clip2.Children)
				{
					child.GotoAndPlay(m_rippleFrame * 2);
				}
			}
			m_rippleFrame = (m_rippleFrame < 6) ? (m_rippleFrame + 2) : 1;
			mg_cw_Clip mg_cw_Clip3 = m_ripples.Child("ripple" + (m_rippleIndex + 1));
			if ((mg_cw_Clip3 != null && mg_cw_Clip3.X == 0.0) || m_playerspeed < 3.0)
			{
				mg_cw_Clip.GotoAndStop("gone");
			}
			mg_cw_Clip.XScale = m_playerspeed * 10.0;
			mg_cw_Clip mg_cw_Clip4 = (m_rippleIndex == -1) ? m_ripples.Child("ripple" + (m_rippleIndex - 40)) : mg_cw_Clip3;
			m_angle = ((mg_cw_Clip4 != null) ? Round(Math.Atan2(0.0 - (mg_cw_Clip.Y - mg_cw_Clip4.Y), mg_cw_Clip.X - mg_cw_Clip4.X) / Math.PI * 180.0) : 0.0);
			mg_cw_Clip.Rotation = 0.0 - m_angle;
			m_rippleIndex = (m_rippleIndex < -40) ? (-1) : (m_rippleIndex - 1);
		}

		private void UpdateLatestRipple()
		{
			mg_cw_Clip mg_cw_Clip = m_ripples.Child("ripple" + ((m_rippleIndex == -1) ? (m_rippleIndex - 40) : (m_rippleIndex + 1)));
			if (mg_cw_Clip != null)
			{
				mg_cw_Clip.YScale = m_player.YScale * 2.0 - 150.0;
			}
		}

		private void DriftWake(mg_cw_Clip _clip)
		{
			if (m_player == null || m_water == null)
			{
				return;
			}
			double num = m_player.Y - m_water.Y;
			if (num < 100.0)
			{
				Drift(_clip, 14.0, 42.0);
			}
			else if (num < 150.0)
			{
				Drift(_clip, 12.0, 38.0);
			}
			else if (num < 200.0)
			{
				Drift(_clip, 10.0, 34.0);
			}
			else if (num < 250.0)
			{
				Drift(_clip, 8.0, 22.0);
			}
			else if (num < 300.0)
			{
				Drift(_clip, 6.0, 18.0);
			}
			else if (num < 350.0)
			{
				Drift(_clip, 4.0, 12.0);
			}
			else if (num < 400.0)
			{
				Drift(_clip, 3.0, 9.0);
			}
		}

		private static void Drift(mg_cw_Clip _clip, double _distance, double _rotation)
		{
			_clip.Y -= _distance;
			_clip.Rotation = _rotation;
		}

		private void SurfaceTop(string _label)
		{
			mg_cw_Clip mg_cw_Clip = m_surface1.Child("watertop");
			if (mg_cw_Clip != null)
			{
				mg_cw_Clip.GotoAndStop(_label);
			}
		}

		private void WaveBulk(string _label)
		{
			mg_cw_Clip mg_cw_Clip = m_wave.Find("wave.bulk");
			if (mg_cw_Clip != null)
			{
				mg_cw_Clip.GotoAndStop(_label);
			}
		}

		private void EndStorm()
		{
			mg_cw_Clip mg_cw_Clip = m_background.Child("storm");
			if (mg_cw_Clip != null)
			{
				mg_cw_Clip.GotoAndPlay("end");
			}
		}
	}
}
