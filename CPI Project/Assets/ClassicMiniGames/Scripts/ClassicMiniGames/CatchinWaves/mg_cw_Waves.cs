using System;

namespace CatchinWaves
{
	internal sealed partial class mg_cw_Game
	{
		private const int DEBRIS_OFF = 0;

		private const int DEBRIS_ON = 1;

		private const int DEBRIS_PLACED = 2;

		private const string BOARD_NORMAL = "normal";

		private bool m_challenge1;

		private bool m_challenge2;

		private bool m_challenge3;

		private bool m_challenge4;

		private bool m_doneWave1;

		private bool m_doneWave2;

		private bool m_doneWave3;

		private bool m_doneWave4;

		private double m_challengecount;

		private double m_challengegoal;

		private double m_distancetravelled;

		private int m_debris1;

		private int m_debris2;

		private bool m_debrisWarning;

		private bool m_sharkattack;

		private int m_sharkcount;

		private double m_sharkspeed;

		private int m_sharkenergy;

		private static readonly mg_cw_WaveStage[] SURVIVAL_1 = new mg_cw_WaveStage[12]
		{
			new mg_cw_WaveStage(34.0, 4.0, true) { IceStorm = true, Debris1 = DEBRIS_OFF, Debris2 = DEBRIS_OFF },
			new mg_cw_WaveStage(36.0, 4.0, true) { Camera = 200.0 },
			new mg_cw_WaveStage(200.0, 4.0, true),
			new mg_cw_WaveStage(201.0, 4.0, true) { Debris1 = DEBRIS_ON, Warning = 1 },
			new mg_cw_WaveStage(300.0, 6.0, false) { Goal = 2100.0 },
			new mg_cw_WaveStage(1000.0, 7.0, false),
			new mg_cw_WaveStage(1001.0, 7.0, false) { Debris1 = DEBRIS_OFF },
			new mg_cw_WaveStage(1100.0, 6.0, false) { IceStorm = true, Debris1 = DEBRIS_OFF },
			new mg_cw_WaveStage(1200.0, 8.0, false),
			new mg_cw_WaveStage(2040.0, 9.0, false),
			new mg_cw_WaveStage(2080.0, 7.0, false),
			new mg_cw_WaveStage(2100.0, 6.0, false)
		};

		private static readonly mg_cw_WaveStage[] SURVIVAL_2 = new mg_cw_WaveStage[16]
		{
			new mg_cw_WaveStage(2164.0, 5.0, true) { IceStorm = true },
			new mg_cw_WaveStage(2165.0, 5.0, true) { Camera = 200.0 },
			new mg_cw_WaveStage(2300.0, 5.0, true),
			new mg_cw_WaveStage(2301.0, 5.0, true) { Debris1 = DEBRIS_ON, Warning = 0 },
			new mg_cw_WaveStage(3099.0, 5.0, false) { Goal = 3100.0 },
			new mg_cw_WaveStage(3100.0, 6.0, false),
			new mg_cw_WaveStage(3200.0, 7.0, true) { IceStorm = true },
			new mg_cw_WaveStage(3300.0, 8.0, true) { Warning = 1 },
			new mg_cw_WaveStage(4300.0, 9.0, true),
			new mg_cw_WaveStage(4400.0, 8.0, true),
			new mg_cw_WaveStage(4500.0, 7.0, true),
			new mg_cw_WaveStage(4501.0, 7.0, true) { Debris1 = DEBRIS_OFF },
			new mg_cw_WaveStage(4600.0, 8.0, true) { IceStorm = true, Debris1 = DEBRIS_OFF },
			new mg_cw_WaveStage(5700.0, 9.0, true),
			new mg_cw_WaveStage(5800.0, 8.0, true),
			new mg_cw_WaveStage(5900.0, 7.0, true)
		};

		private static readonly mg_cw_WaveStage[] SURVIVAL_3 = new mg_cw_WaveStage[29]
		{
			new mg_cw_WaveStage(5964.0, 7.0, true) { IceStorm = true },
			new mg_cw_WaveStage(5965.0, 7.0, true) { Camera = 200.0 },
			new mg_cw_WaveStage(6100.0, 7.0, true),
			new mg_cw_WaveStage(6101.0, 7.0, true) { Debris1 = DEBRIS_ON, Warning = 0 },
			new mg_cw_WaveStage(6125.0, 7.0, true),
			new mg_cw_WaveStage(6126.0, 7.0, true) { Debris2 = DEBRIS_ON },
			new mg_cw_WaveStage(6127.0, 8.0, false) { Goal = 7000.0 },
			new mg_cw_WaveStage(6400.0, 7.0, false),
			new mg_cw_WaveStage(6900.0, 8.0, false),
			new mg_cw_WaveStage(7000.0, 9.0, false),
			new mg_cw_WaveStage(7001.0, 9.0, true) { IceStorm = true, Debris1 = DEBRIS_ON },
			new mg_cw_WaveStage(7099.0, 9.0, true) { Debris1 = DEBRIS_ON },
			new mg_cw_WaveStage(7100.0, 9.0, true) { Debris2 = DEBRIS_ON },
			new mg_cw_WaveStage(7101.0, 8.0, false) { Goal = 8200.0 },
			new mg_cw_WaveStage(7500.0, 8.0, false),
			new mg_cw_WaveStage(7600.0, 8.0, false) { Debris2 = DEBRIS_OFF },
			new mg_cw_WaveStage(7800.0, 9.0, false),
			new mg_cw_WaveStage(8100.0, 9.0, false) { Debris1 = DEBRIS_OFF },
			new mg_cw_WaveStage(8200.0, 8.0, false),
			new mg_cw_WaveStage(8301.0, 7.0, true),
			new mg_cw_WaveStage(8400.0, 7.0, true) { IceStorm = true },
			new mg_cw_WaveStage(8500.0, 8.0, true),
			new mg_cw_WaveStage(8600.0, 9.0, true),
			new mg_cw_WaveStage(9600.0, 10.0, true),
			new mg_cw_WaveStage(9700.0, 11.0, true),
			new mg_cw_WaveStage(9800.0, 9.0, true),
			new mg_cw_WaveStage(9900.0, 8.0, true),
			new mg_cw_WaveStage(9999.0, 8.0, true),
			new mg_cw_WaveStage(10000.0, 4.0, true) { IceStormEnds = true }
		};

		private static readonly mg_cw_WaveStage[] FREESTYLE = new mg_cw_WaveStage[1]
		{
			new mg_cw_WaveStage(3000.0, 0.0, true)
		};

		private static readonly mg_cw_WaveStage[] COMPETITION_1 = new mg_cw_WaveStage[6]
		{
			new mg_cw_WaveStage(1000.0, 0.0, true),
			new mg_cw_WaveStage(1100.0, 0.0, true) { Sky = "storm" },
			new mg_cw_WaveStage(1200.0, 5.0, true) { Surface = "angry" },
			new mg_cw_WaveStage(2200.0, 6.0, true),
			new mg_cw_WaveStage(2201.0, 0.0, true) { StormEnds = true },
			new mg_cw_WaveStage(2300.0, 5.0, true)
		};

		private static readonly mg_cw_WaveStage[] COMPETITION_2 = new mg_cw_WaveStage[8]
		{
			new mg_cw_WaveStage(1400.0, 0.0, true),
			new mg_cw_WaveStage(1500.0, 0.0, true) { Sky = "storm" },
			new mg_cw_WaveStage(1600.0, 5.0, true) { Surface = "angry" },
			new mg_cw_WaveStage(1700.0, 6.0, true),
			new mg_cw_WaveStage(2700.0, 7.0, true),
			new mg_cw_WaveStage(2800.0, 6.0, true),
			new mg_cw_WaveStage(2801.0, 0.0, true) { StormEnds = true },
			new mg_cw_WaveStage(3300.0, 0.0, true)
		};

		private static readonly mg_cw_WaveStage[] COMPETITION_3 = new mg_cw_WaveStage[8]
		{
			new mg_cw_WaveStage(1400.0, 0.0, true),
			new mg_cw_WaveStage(1500.0, 0.0, true) { Sky = "storm" },
			new mg_cw_WaveStage(1600.0, 6.0, true) { Surface = "angry" },
			new mg_cw_WaveStage(1700.0, 6.0, true),
			new mg_cw_WaveStage(2900.0, 7.0, true),
			new mg_cw_WaveStage(3000.0, 6.0, true),
			new mg_cw_WaveStage(3001.0, 6.0, true) { StormEnds = true },
			new mg_cw_WaveStage(3500.0, 0.0, true)
		};

		private void UpdateWaveSchedule()
		{
			switch (PlayStyle)
			{
			case STYLE_SURVIVAL:
				UpdateSurvival();
				break;
			case STYLE_COMPETITION:
				UpdateCompetition();
				break;
			default:
				UpdateFreestyle();
				break;
			}
		}

		private bool RunSchedule(mg_cw_WaveStage[] _stages)
		{
			foreach (mg_cw_WaveStage stage in _stages)
			{
				if (m_challengecount < stage.Until)
				{
					ApplyStage(stage);
					return false;
				}
			}
			return true;
		}

		private void ApplyStage(mg_cw_WaveStage _stage)
		{
			if (_stage.Speed > 0.0)
			{
				m_wavespeed = _stage.Speed;
			}
			if (_stage.Counts)
			{
				m_challengecount += 1.0;
			}
			if (_stage.Sky != null)
			{
				m_background.GotoAndStop(_stage.Sky);
			}
			if (_stage.IceStorm)
			{
				m_background.GotoAndStop("icestorm");
				m_water.GotoAndStop("waveicestorm");
				SurfaceTop("icestorm");
				WaveBulk("icestorm");
			}
			if (_stage.StormEnds || _stage.IceStormEnds)
			{
				EndStorm();
			}
			if (_stage.IceStormEnds)
			{
				m_water.GotoAndStop("waveendicestorm");
				SurfaceTop("icestormend");
				WaveBulk("icestormend");
			}
			if (_stage.Surface != null)
			{
				SurfaceTop(_stage.Surface);
			}
			if (_stage.Camera != mg_cw_WaveStage.KEEP)
			{
				m_playercamera = _stage.Camera;
			}
			if (_stage.Goal != mg_cw_WaveStage.KEEP)
			{
				m_challengegoal = _stage.Goal;
			}
			if (_stage.Warning != mg_cw_WaveStage.KEEP)
			{
				m_debrisWarning = _stage.Warning == 1;
			}
			m_debris1 = NextDebris(m_debris1, _stage.Debris1);
			m_debris2 = NextDebris(m_debris2, _stage.Debris2);
		}

		private static int NextDebris(int _current, int _wanted)
		{
			if (_wanted == mg_cw_WaveStage.KEEP || (_wanted == DEBRIS_ON && _current == DEBRIS_PLACED))
			{
				return _current;
			}
			return _wanted;
		}

		private void UpdateSurvival()
		{
			if (!m_doneWave4 && m_challenge4)
			{
				if (!m_wipeout)
				{
					EndWave();
				}
			}
			else if (!m_challenge4 && m_challenge3)
			{
				if (m_sharkattack)
				{
					UpdateShark();
				}
				else if (!m_wipeout)
				{
					m_wavespeed = m_defaultwavespeed;
					m_challenge4 = true;
					SurfaceTop("show");
				}
			}
			else if (!m_wipeout)
			{
				if (!m_challenge3 && m_challenge2)
				{
					if (RunSchedule(SURVIVAL_3))
					{
						m_defaultwavespeed = 4.0;
						m_wavespeed = m_defaultwavespeed;
						m_challenge3 = true;
						m_sharkcount = 0;
					}
				}
				else if (!m_challenge2 && m_challenge1)
				{
					if (RunSchedule(SURVIVAL_2))
					{
						m_defaultwavespeed = 7.0;
						m_wavespeed = m_defaultwavespeed;
						m_challenge2 = true;
					}
				}
				else if (!m_challenge1 && RunSchedule(SURVIVAL_1))
				{
					m_defaultwavespeed = 5.0;
					m_wavespeed = m_defaultwavespeed;
					m_challenge1 = true;
				}
				if (m_shootingthetube)
				{
					m_wavespeed -= 1.0;
				}
			}
			m_distancetravelled = Math.Max(m_distancetravelled, m_challengecount);
		}

		private void UpdateCompetition()
		{
			if (m_wipeout)
			{
				return;
			}
			if (m_doneWave3 || m_challenge3)
			{
				EndWave();
			}
			else if (m_doneWave2)
			{
				if (RunSchedule(COMPETITION_3))
				{
					m_wavespeed = m_defaultwavespeed;
					m_challengecount = 0.0;
					m_challenge3 = true;
					SurfaceTop("show");
				}
			}
			else if (m_challenge2)
			{
				EndWave();
			}
			else if (m_doneWave1)
			{
				if (RunSchedule(COMPETITION_2))
				{
					m_defaultwavespeed = 6.0;
					m_wavespeed = m_defaultwavespeed;
					m_challengecount = 0.0;
					m_challenge2 = true;
					SurfaceTop("show");
				}
			}
			else if (m_challenge1)
			{
				EndWave();
			}
			else if (RunSchedule(COMPETITION_1))
			{
				m_defaultwavespeed = 5.0;
				m_wavespeed = m_defaultwavespeed;
				m_challengecount = 0.0;
				m_challenge1 = true;
				SurfaceTop("show");
			}
		}

		private void UpdateFreestyle()
		{
			if (m_wipeout || m_doneWave1)
			{
				return;
			}
			if (m_challenge1)
			{
				HideLesson();
				EndWave();
			}
			else if (RunSchedule(FREESTYLE))
			{
				m_defaultwavespeed = 5.0;
				m_wavespeed = m_defaultwavespeed;
				m_challengecount = 900.0;
				m_challenge1 = true;
				SurfaceTop("show");
			}
		}

		private void EndWave()
		{
			if (m_challengecount < 1000.0)
			{
				m_challengecount += 1.0;
			}
			else
			{
				m_waveending = true;
			}
			if (m_waveOver || m_wipeout || !m_waveending || !m_gameplay)
			{
				return;
			}
			m_water.Y += 2.0;
			m_wavespeed -= 1.0;
			m_baseoffset -= 2.0;
			m_waveXlimit = -8000.0;
			m_water.GotoAndStop("waveend");
			if (m_grinding || m_onwater)
			{
				m_player.Y += 2.0;
			}
			if (m_surface1.YScale < 50.0)
			{
				m_surface1.GotoAndStop("end");
				m_surface1.X += m_playerX;
			}
			if (m_surface1.YScale > 40.0)
			{
				m_surface1.YScale -= 0.4;
				return;
			}
			m_waveOver = true;
			if (m_challenge4)
			{
				m_doneWave4 = true;
			}
			else if (m_challenge3)
			{
				m_doneWave3 = true;
			}
			else if (m_challenge2)
			{
				m_doneWave2 = true;
			}
			else if (m_challenge1)
			{
				m_doneWave1 = true;
			}
			bool flag = (PlayStyle == STYLE_FREESTYLE && m_doneWave1) || (PlayStyle == STYLE_SURVIVAL && m_doneWave4);
			if (flag)
			{
				FinishRun();
			}
			else
			{
				ResetLevel();
			}
		}

		private void UpdateShark()
		{
			if (m_shark == null)
			{
				m_sharkattack = false;
				return;
			}
			m_wave.X -= 6.0;
			m_shark.Y = m_water.Y + 400.0;
			if (m_wipeout)
			{
				m_shark.X += 100.0 - m_playerX;
			}
			if (m_sharkcount < 1)
			{
				if (m_shark.X < -100.0)
				{
					m_shark.X = -100.0;
				}
				m_shark.X += m_wavespeed;
				m_shark.GotoAndStop("normal");
				if (m_shark.X < m_player.X)
				{
					m_shark.X += m_sharkspeed;
					m_sharkspeed += 0.01;
				}
				else
				{
					m_sharkcount++;
				}
			}
			else
			{
				m_shark.GotoAndStop("bite");
				m_shark.X += m_wavespeed / 2.0;
				if (m_shark.X < m_player.X - 1600.0 || m_sharkenergy < 1)
				{
					m_sharkattack = false;
					m_shark.Remove();
					m_shark = null;
					return;
				}
			}
			mg_cw_Clip mg_cw_Clip = m_shark.Find("shark.shark");
			if (mg_cw_Clip != null && mg_cw_Clip.HitTestPoint(m_player.X, m_player.Y, true))
			{
				m_falling = true;
				m_player.Rotation = 0.0;
				m_balance = 80.0;
				if (m_onwater)
				{
					m_sharkBite = true;
				}
			}
		}

		private void SharkJumpEnded(mg_cw_Clip _clip)
		{
			if (m_shark == null || m_player == null)
			{
				return;
			}
			if (m_sharkenergy > 0)
			{
				m_sharkenergy--;
			}
			if (m_shark.X > m_player.X - 1200.0)
			{
				_clip.GotoAndPlay("jump");
			}
			else
			{
				_clip.Stop();
			}
			if (m_shark.X > m_player.X + 600.0 && !m_wipeout)
			{
				m_shark.X = m_player.X - 300.0;
			}
		}

		private void PlaceDebris()
		{
			if (!m_gameplay || m_wipeout)
			{
				return;
			}
			if (m_debris1 == DEBRIS_ON)
			{
				m_ripples.Attach(Sym("debrisice"), "debri", 6000);
				m_debris1 = DEBRIS_PLACED;
				m_hazard1 = PositionDebris("debri", "hazard", DEPTH_HAZARD);
			}
			if (m_debris2 == DEBRIS_ON)
			{
				m_ripples.Attach(Sym("debrisice"), "debri2", 6001);
				m_debris2 = DEBRIS_PLACED;
				m_hazard2 = PositionDebris("debri2", "hazard2", DEPTH_HAZARD + 1);
			}
			if (DebrisPassed("debri"))
			{
				if (m_debris1 == DEBRIS_OFF)
				{
					m_ripples.Child("debri").Remove();
				}
				else
				{
					m_hazard1 = PositionDebris("debri", "hazard", DEPTH_HAZARD);
				}
			}
			if (DebrisPassed("debri2"))
			{
				if (m_debris2 == DEBRIS_OFF)
				{
					m_ripples.Child("debri2").Remove();
				}
				else
				{
					m_hazard2 = PositionDebris("debri2", "hazard2", DEPTH_HAZARD + 1);
				}
			}
			HitDebris(m_ripples.Child("debri"));
			HitDebris(m_ripples.Child("debri2"));
		}

		private bool DebrisPassed(string _name)
		{
			mg_cw_Clip mg_cw_Clip = m_ripples.Child(_name);
			return mg_cw_Clip != null && mg_cw_Clip.X < -800.0 - m_ripples.X;
		}

		private mg_cw_Clip PositionDebris(string _name, string _hazardName, int _hazardDepth)
		{
			mg_cw_Clip mg_cw_Clip = m_ripples.Child(_name);
			if (mg_cw_Clip == null)
			{
				return null;
			}
			mg_cw_Clip.SetPosition((m_debrisWarning ? 1600.0 : 1280.0) - m_ripples.X, Rand(300) + 301);
			mg_cw_Clip.GotoAndStop(Rand(3) + 1);
			mg_cw_Clip mg_cw_Clip2 = MyGame.Attach(Sym("hazard"), _hazardName, _hazardDepth);
			mg_cw_Clip2.SetPosition(700.0, mg_cw_Clip.Y + m_ripples.Y);
			return mg_cw_Clip2;
		}

		private void HitDebris(mg_cw_Clip _debris)
		{
			double _x;
			double _y;
			double _x2;
			double _y2;
			if (_debris == null || !_debris.WorldBounds(out _x, out _y, out _x2, out _y2) || !BoardTouches(_x, _y, _x2, _y2))
			{
				return;
			}
			m_balance -= m_doingtrick ? 100.0 : ((m_player.X < 200.0) ? 20.0 : 10.0);
		}

		private bool BoardTouches(double _x, double _y, double _x2, double _y2)
		{
			int currentFrame = m_player.CurrentFrame;
			if (currentFrame == 4 || currentFrame == 9 || currentFrame == 108)
			{
				return false;
			}
			mg_cw_M worldMatrix = m_player.WorldMatrix;
			double num = double.MaxValue;
			double num2 = double.MaxValue;
			double num3 = double.MinValue;
			double num4 = double.MinValue;
			for (int i = 0; i < 4; i++)
			{
				double ox;
				double oy;
				worldMatrix.Apply(((i & 1) == 0) ? (-37.2) : 45.6, ((i & 2) == 0) ? (-13.9) : (-0.1), out ox, out oy);
				num = Math.Min(num, ox);
				num2 = Math.Min(num2, oy);
				num3 = Math.Max(num3, ox);
				num4 = Math.Max(num4, oy);
			}
			return num <= _x2 && num3 >= _x && num2 <= _y2 && num4 >= _y;
		}

		private void MoveDebrisAway()
		{
			ShiftUp(m_ripples.Child("debri"), -1000.0);
			ShiftUp(m_ripples.Child("debri2"), -1000.0);
		}

		private void ResetLevel()
		{
			if (m_waveOver)
			{
				m_gameplay = false;
				m_player.Remove();
				m_waveOver = false;
				m_lives++;
				m_cutscenePlaced = true;
				m_cutscene = MyGame.Attach(Sym("cutsceneendwave"), "cutscene", DEPTH_CUTSCENE);
				m_cutscene.SetPosition(380.0, 240.0);
				ShowWaveResult(m_cutscene);
			}
			else if (!m_cutscenePlaced)
			{
				m_cutscenePlaced = true;
				m_gameplay = false;
				m_player.Remove();
				m_cutscene = MyGame.Attach(Sym(HasPuffle ? "cutsceneresetpuffletrue" : "cutsceneresetpufflefalse"), "cutscene", DEPTH_CUTSCENE);
				m_cutscene.SetPosition(380.0, 240.0);
			}
			else
			{
				RestartRun();
			}
		}

		private void RestartRun()
		{
			if (m_cutscene != null)
			{
				m_cutscene.Remove();
				m_cutscene = null;
			}
			m_background.GotoAndStop("normal");
			WaveBulk("normal");
			if (m_lives > 0)
			{
				m_lives--;
			}
			ShowBoards();
			ResetRun();
			RewindSchedule();
			if (m_sharkattack && m_shark != null)
			{
				m_shark.SetPosition(-3000.0, m_water.Y + 500.0);
				m_shark.GotoAndStop("gone");
			}
			m_player = MyGame.Attach(Sym("player"), "player", DEPTH_PLAYER);
			m_player.SetPosition(480.0, 0.0);
			m_puffle.SetPosition(580.0, -300.0);
			m_puffle.GotoAndStop("air");
			m_water.SetPosition(380.0, 240.0);
			m_water.GotoAndStop("wave");
			m_waveCurl.SetPosition(m_wave.X + 1510.0, m_water.Y);
			PlaceSurfaces();
			m_surface1.GotoAndStop("normal");
			SurfaceTop("show");
			m_surface1.YScale = 100.0;
			m_wave.SetPosition(-1400.0, 240.0);
			m_wavespeed = m_defaultwavespeed;
			m_lastPlayerY = m_player.Y;
		}

		private void RewindSchedule()
		{
			if (PlayStyle == STYLE_FREESTYLE)
			{
				if (m_challenge1)
				{
					m_challengecount = 900.0;
				}
			}
			else if (PlayStyle == STYLE_COMPETITION)
			{
				double num;
				if (!m_challenge1)
				{
					num = 1000.0;
				}
				else if (!m_doneWave1)
				{
					num = 900.0;
				}
				else if (!m_challenge2)
				{
					num = 1400.0;
				}
				else if (!m_doneWave2)
				{
					num = 900.0;
				}
				else
				{
					num = m_challenge3 ? 900.0 : 1400.0;
				}
				m_challengecount = (m_challengecount > num) ? num : 0.0;
			}
			else
			{
				m_playercamera = CAMERA_FREE;
				m_ripples.Y = 0.0;
				m_debris1 = DEBRIS_OFF;
				m_debris2 = DEBRIS_OFF;
				if (m_challenge3)
				{
					m_challengecount = 10000.0;
				}
				else if (m_challenge2)
				{
					m_challengecount = (m_challengecount > 6999.0) ? 7000.0 : 5900.0;
				}
				else if (m_challenge1)
				{
					if (m_challengecount > 4500.0)
					{
						m_challengecount = 4501.0;
					}
					else if (m_challengecount > 3100.0)
					{
						m_challengecount = 3101.0;
						m_debris1 = DEBRIS_ON;
						m_debrisWarning = false;
					}
					else
					{
						m_challengecount = 2100.0;
					}
				}
				else
				{
					m_challengecount = (m_challengecount > 1000.0) ? 1001.0 : 0.0;
				}
			}
		}
	}
}
