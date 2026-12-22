using System;

namespace AquaGrabber
{
	internal sealed partial class mg_ag_Game
	{
		public const string PF = "pf";

		public bool HasPuffle;

		private mg_ag_Clip m_puffle;

		private bool m_pufflePathfinding;

		private bool m_puffleTargetSub;

		private bool m_puffleChoiceMade;

		private bool m_puffleDestinationMet = true;

		private bool m_generateBubbles;

		private int m_puffleAir = 20;

		private string m_puffleState = "normal";

		private double m_puffleX;

		private double m_puffleY;

		private double m_gravityPuffle;

		private double m_puffleDestinationX;

		private double m_puffleDestinationY;

		private double m_spuffleDestinationX = double.NaN;

		private double m_spuffleDestinationY = double.NaN;

		private readonly double[] m_breadCrumbX = NewCrumbs();

		private readonly double[] m_breadCrumbY = NewCrumbs();

		private int m_bcN = 1;

		private int m_obcN = 1;

		private int m_bcT;

		private int m_airN = 1;

		private int m_lastClawFrame;

		private int m_currentClawFrame;

		private int m_lastN;

		private static double[] NewCrumbs()
		{
			double[] array = new double[11];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = double.NaN;
			}
			return array;
		}

		public void SetPuffle(bool _on)
		{
			HasPuffle = _on;
			if (Title != null)
			{
				Title.PuffleChanged();
			}
		}

		public bool PuffleToggleVisible()
		{
			return Title != null && Title.ToggleVisible;
		}

		private void PuffleCrumbsSetup()
		{
			m_bcN = 1;
			m_obcN = 1;
			m_breadCrumbX[m_bcN] = Playerx;
			m_breadCrumbY[m_bcN] = Playery + 30.0;
			m_airN = 1;
		}

		private void SetupPuffle()
		{
			m_puffle = Mc.Attach(Sym(PF, "puffle"), "puffle", 110);
			if (m_puffle != null)
			{
				m_puffle.SetPosition(Sub.X, Sub.Y - 10.0);
			}
			m_pufflePathfinding = false;
			m_puffleTargetSub = false;
			m_puffleChoiceMade = false;
			m_puffleDestinationMet = true;
			m_generateBubbles = false;
			m_puffleAir = 20;
			m_puffleState = "normal";
			m_puffleDestinationX = (m_puffle != null) ? m_puffle.X : 0.0;
			m_puffleDestinationY = (m_puffle != null) ? m_puffle.Y : 0.0;
			m_puffleX = 0.0;
			m_puffleY = 0.0;
			m_gravityPuffle = 0.0;
		}

		private void PuffleScript(mg_ag_Clip _clip, int _id, int _frame)
		{
			switch (_id)
			{
			case 639:
				if (_frame == 46)
				{
					PuffleHelp();
				}
				else if (_frame == 70)
				{
					m_puffleState = "concerned";
				}
				break;
			case 700:
				if (_frame == 46 || _frame == 50 || _frame == 54 || _frame == 58 || _frame == 62)
				{
					PuffleSmallBubble();
				}
				else if (_frame == 70)
				{
					PuffleStateDone();
				}
				break;
			case 648:
			case 747:
			case 759:
			case 784:
			case 821:
			case 856:
			case 870:
			case 884:
			case 897:
				if (_frame == 70)
				{
					PuffleStateDone();
				}
				break;
			case 903:
				if (_frame == 7)
				{
					PuffleStateDone();
				}
				break;
			}
		}

		private void PuffleStateDone()
		{
			m_puffleChoiceMade = false;
			m_puffleState = "normal";
		}

		private bool PuffleReady()
		{
			return m_puffle != null && !m_puffle.Removed && Mc != null && Sub != null;
		}

		private void PuffleSmallBubble()
		{
			if (!PuffleReady())
			{
				return;
			}
			if (m_puffleAir > 0)
			{
				m_puffleAir--;
			}
			if (TinyBubbleN >= 20)
			{
				TinyBubbleN = 0;
			}
			TinyBubbleN++;
			int num = TinyBubbleN + 5;
			if (num > 20)
			{
				num -= 21;
			}
			Goto(Mc.Child("tinyBubble" + num), "pop");
			mg_ag_Clip mg_ag_Clip = Mc.Attach(Sym(SG, "tinyBubble"), "tinyBubblep" + TinyBubbleN, 1000 + TinyBubbleN);
			if (mg_ag_Clip == null)
			{
				return;
			}
			mg_ag_Bubble mg_ag_Bubble = mg_ag_Clip.Data as mg_ag_Bubble;
			if (mg_ag_Bubble == null)
			{
				return;
			}
			mg_ag_Bubble.Thread = Thread;
			mg_ag_Bubble.Air = 5.0;
			if (m_puffleState == "bubbling")
			{
				mg_ag_Bubble.SpeedX = m_puffle.XScale * 0.1;
			}
			else
			{
				mg_ag_Bubble.SpeedX = (double)(Rand(3) + 1) * (m_puffle.XScale * 0.05);
			}
			mg_ag_Bubble.SpeedY = 0.0;
			double x = m_puffle.X + m_puffle.XScale * 0.5;
			if (m_puffleState == "bubbling")
			{
				x = m_puffle.X + m_puffle.XScale * 0.25;
				mg_ag_Bubble.SpeedX = 0.0;
			}
			if (m_puffleState == "pinched")
			{
				x = m_puffle.X;
				mg_ag_Bubble.SpeedX = 0.0;
				mg_ag_Bubble.SpeedY = 10.0;
			}
			mg_ag_Clip.SetPosition(x, m_puffle.Y);
		}

		private void PuffleBigBubble()
		{
			if (!PuffleReady())
			{
				return;
			}
			mg_ag_Clip mg_ag_Clip = SpawnBubble(Mc, m_puffle.X + m_puffle.XScale * 0.25, m_puffle.Y);
			mg_ag_Bubble mg_ag_Bubble = (mg_ag_Clip != null) ? (mg_ag_Clip.Data as mg_ag_Bubble) : null;
			if (mg_ag_Bubble != null)
			{
				mg_ag_Bubble.FromPuffle = true;
				mg_ag_Bubble.SpeedX = 0.0;
				mg_ag_Bubble.SpeedY = 0.0;
			}
		}

		private void PuffleHelp()
		{
			if (m_puffleAir >= 20)
			{
				m_puffleAir -= 20;
				PuffleBigBubble();
				return;
			}
			if (m_puffleAir > 0)
			{
				m_puffleAir--;
			}
			PuffleSmallBubble();
		}

		private bool PuffleHazard(double _x, double _y)
		{
			return HazardsHit(Mc.X + _x, _y + Mc.Y);
		}

		private void PinkPuffleFunctions()
		{
			if (!PuffleReady())
			{
				return;
			}
			mg_ag_Clip puffle = m_puffle;
			double x = puffle.X;
			double y = puffle.Y;
			double num = m_spuffleDestinationX;
			double num2 = m_spuffleDestinationY;
			if (Thread == 4)
			{
				double num3 = Round(Sub.X - m_breadCrumbX[m_bcN]);
				double num4 = Round(Sub.Y + 30.0 - m_breadCrumbY[m_bcN]);
				double num5 = Round(Math.Sqrt(num3 * num3 + num4 * num4));
				if (num5 > 100.0)
				{
					int num6 = (m_bcN == 1) ? 9 : (-1);
					double num7 = Round(Sub.X - m_breadCrumbX[m_bcN + num6]);
					double num8 = Round(Sub.Y + 30.0 - m_breadCrumbY[m_bcN + num6]);
					double num9 = Round(Math.Sqrt(num7 * num7 + num8 * num8));
					if (num9 < num5)
					{
						m_bcN--;
						if (m_bcN < 1)
						{
							m_bcN = 10;
						}
						if (m_bcT == m_obcN)
						{
							m_puffleDestinationMet = true;
							m_pufflePathfinding = false;
							m_puffleChoiceMade = false;
							m_puffleTargetSub = false;
						}
					}
					else
					{
						m_bcN++;
						if (m_bcN > 10)
						{
							m_bcN = 1;
						}
						if (m_obcN == m_bcN)
						{
							if (m_pufflePathfinding && m_obcN == m_bcT)
							{
								m_bcT++;
								if (m_bcT > 10)
								{
									m_bcT = 1;
								}
								num = m_breadCrumbX[m_bcT];
								num2 = m_breadCrumbY[m_bcT];
							}
							m_obcN++;
						}
						if (m_obcN > 10)
						{
							m_obcN = 1;
						}
						m_breadCrumbX[m_bcN] = Sub.X;
						m_breadCrumbY[m_bcN] = Sub.Y + 30.0;
					}
				}
			}
			double num10 = Round(Sub.X - x);
			double num11 = Round(Sub.Y - y);
			double num12 = Round(Math.Sqrt(num10 * num10 + num11 * num11));
			num10 = Round(num - x);
			num11 = Round(num2 - y);
			double num13 = Round(Math.Sqrt(num10 * num10 + num11 * num11));
			m_lastClawFrame = m_currentClawFrame;
			mg_ag_Clip mg_ag_Clip = ArmClip();
			mg_ag_Clip mg_ag_Clip2 = (mg_ag_Clip != null) ? mg_ag_Clip.Child("claw") : null;
			m_currentClawFrame = (mg_ag_Clip2 != null) ? mg_ag_Clip2.CurrentFrame : 0;
			if (m_currentClawFrame == 1 && m_lastClawFrame == 2)
			{
				if (puffle.HitTestPoint(Mc.X + ClawX(), Mc.Y + ClawY() + 50.0, true))
				{
					m_puffleY += 10.0;
					m_puffleState = "pinched";
					m_puffleChoiceMade = true;
					PuffleSmallBubble();
				}
			}
			else if (m_puffleChoiceMade)
			{
				if (!m_puffleDestinationMet)
				{
					if (num13 > 40.0)
					{
						if (x >= num)
						{
							m_puffleX -= 0.5;
						}
						else if (x < num)
						{
							m_puffleX += 0.5;
						}
						if (y >= num2)
						{
							m_puffleY -= 0.5;
						}
						else if (y < num2)
						{
							m_puffleY += 0.5;
						}
						if ((m_pufflePathfinding || m_puffleState == "concerned") && Math.Abs(m_puffleX) > Math.Abs(m_puffleY))
						{
							puffle.XScale = (m_puffleX >= 0.0) ? 100.0 : (-100.0);
						}
					}
					else if (m_pufflePathfinding)
					{
						if (m_bcT == m_bcN)
						{
							m_puffleDestinationMet = true;
							m_pufflePathfinding = false;
							m_puffleChoiceMade = false;
							m_puffleTargetSub = false;
						}
						else
						{
							m_bcT++;
							if (m_bcT > 10)
							{
								m_bcT = 1;
							}
							num = m_breadCrumbX[m_bcT];
							num2 = m_breadCrumbY[m_bcT];
						}
					}
					else if (m_puffleState == "normal" || m_puffleState == "concerned")
					{
						m_puffleDestinationMet = true;
						m_puffleChoiceMade = false;
						m_puffleTargetSub = false;
					}
				}
				else if (m_generateBubbles)
				{
					if (x >= Sub.X)
					{
						puffle.XScale = -100.0;
					}
					else if (x < Sub.X)
					{
						puffle.XScale = 100.0;
					}
					m_generateBubbles = false;
					m_puffleChoiceMade = false;
				}
			}
			else if (Thread == 4)
			{
				if (num12 > 600.0)
				{
					m_bcT = m_obcN;
					num = m_breadCrumbX[m_bcT];
					num2 = m_breadCrumbY[m_bcT];
					m_puffleDestinationMet = false;
					m_puffleChoiceMade = true;
					m_puffleTargetSub = true;
					m_pufflePathfinding = true;
				}
				else if (Flood >= 50.0)
				{
					if (m_puffleState != "bubbling")
					{
						m_puffleState = "concerned";
						if (num12 > 200.0 || y < Sub.Y + 100.0)
						{
							num = Sub.X;
							num2 = Sub.Y + 200.0;
							m_puffleChoiceMade = true;
							m_puffleDestinationMet = false;
							m_puffleTargetSub = false;
						}
						else
						{
							m_generateBubbles = true;
							m_puffleChoiceMade = true;
							m_puffleState = "bubbling";
						}
					}
				}
				else
				{
					m_puffleTargetSub = false;
					int num14 = Rand(10) + 1;
					if (Flood >= 20.0)
					{
						num14 = Rand(num14) + 1;
					}
					while (num14 == m_lastN)
					{
						num14 = Rand(10) + 1;
					}
					m_lastN = num14;
					if (num14 >= 5)
					{
						num = (double)Rand(760) - Mc.X;
						num2 = (double)Rand(480) - Mc.Y;
						if (num > x)
						{
							puffle.XScale = 100.0;
						}
						else if (num < x)
						{
							puffle.XScale = -100.0;
						}
						PuffleProbe(x, y, ref num, ref num2);
						m_puffleDestinationMet = false;
					}
					m_puffleState = "move" + num14;
					m_puffleChoiceMade = true;
				}
			}
			int col = Int(x / TileSize);
			int row = Int((y + 60.0) / TileSize);
			int num15 = TileLink(row, col);
			if (num15 > 1 && num15 < 600)
			{
				m_gravityPuffle = 0.4;
				m_puffleChoiceMade = false;
				m_puffleAir = 100;
			}
			else
			{
				m_gravityPuffle = 0.0;
			}
			m_puffleX *= 0.9;
			m_puffleY *= 0.9;
			m_puffleY += m_gravityPuffle;
			puffle.SetPosition(puffle.X + m_puffleX, puffle.Y + m_puffleY);
			puffle.GotoAndStop(m_puffleState);
			m_spuffleDestinationX = num;
			m_spuffleDestinationY = num2;
			if (m_pufflePathfinding || m_puffleState == "concerned")
			{
				Goto(puffle.Child("puffle"), ((Math.Abs(m_puffleX) + Math.Abs(m_puffleY)) * 0.5 > 2.0) ? "moving" : "still");
			}
			if (Thread != 4 || !(m_puffleState != "bubbling"))
			{
				return;
			}
			m_airN++;
			if (m_airN > 5)
			{
				m_airN = 1;
				if (m_puffleAir < 20)
				{
					m_puffleAir += 5;
				}
				else if (m_puffleAir < 100)
				{
					m_puffleAir++;
				}
			}
		}

		private void PuffleProbe(double _x, double _y, ref double _dx, ref double _dy)
		{
			double num = (_dx + _x) * 0.5;
			double num2 = (_dy + _y) * 0.5;
			double num3 = (num + _x) * 0.5;
			double num4 = (num2 + _y) * 0.5;
			double num5 = (num3 + _x) * 0.5;
			double num6 = (num4 + _y) * 0.5;
			double num7 = (num5 + _x) * 0.5;
			double num8 = (num6 + _y) * 0.5;
			if (PuffleHazard(num7, num8))
			{
				_dx = Sub.X;
				_dy = Sub.Y;
				return;
			}
			if (PuffleHazard(num5, num6))
			{
				_dx = num7;
				_dy = num8;
				return;
			}
			double num9 = (num5 + num3) * 0.5;
			double num10 = (num6 + num4) * 0.5;
			if (PuffleHazard(num9, num10))
			{
				_dx = num5;
				_dy = num6;
				return;
			}
			if (PuffleHazard(num3, num4))
			{
				_dx = num9;
				_dy = num10;
				return;
			}
			double num11 = (num + num3) * 0.5;
			double num12 = (num2 + num4) * 0.5;
			double num13 = (num11 + num3) * 0.5;
			double num14 = (num12 + num4) * 0.5;
			if (PuffleHazard(num13, num14))
			{
				_dx = num3;
				_dy = num4;
				return;
			}
			if (PuffleHazard(num11, num12))
			{
				_dx = num13;
				_dy = num14;
				return;
			}
			double num15 = (num + num11) * 0.5;
			double num16 = (num2 + num12) * 0.5;
			if (PuffleHazard(num15, num16))
			{
				_dx = num11;
				_dy = num12;
				return;
			}
			if (PuffleHazard(num, num2))
			{
				_dx = num15;
				_dy = num16;
				return;
			}
			double num17 = (num + _dx) * 0.5;
			double num18 = (num2 + _dy) * 0.5;
			double num19 = (num + num17) * 0.5;
			double num20 = (num2 + num18) * 0.5;
			double num21 = (num + num19) * 0.5;
			double num22 = (num2 + num20) * 0.5;
			if (PuffleHazard(num21, num22))
			{
				_dx = num;
				_dy = num2;
				return;
			}
			if (PuffleHazard(num19, num20))
			{
				_dx = num21;
				_dy = num22;
				return;
			}
			double num23 = (num17 + num19) * 0.5;
			double num24 = (num18 + num20) * 0.5;
			if (PuffleHazard(num23, num24))
			{
				_dx = num19;
				_dy = num20;
				return;
			}
			if (PuffleHazard(num17, num18))
			{
				_dx = num23;
				_dy = num24;
				return;
			}
			double num25 = (num17 + _dx) * 0.5;
			double num26 = (num18 + _dy) * 0.5;
			double num27 = (num17 + num25) * 0.5;
			double num28 = (num18 + num26) * 0.5;
			if (PuffleHazard(num27, num28))
			{
				_dx = num17;
				_dy = num18;
				return;
			}
			if (PuffleHazard(num25, num26))
			{
				_dx = num27;
				_dy = num28;
				return;
			}
			double num29 = (num25 + _dx) * 0.5;
			double num30 = (num26 + _dy) * 0.5;
			if (PuffleHazard(num29, num30))
			{
				_dx = num25;
				_dy = num26;
				return;
			}
			if (PuffleHazard(_dx, _dy))
			{
				_dx = num29;
				_dy = num30;
			}
		}
	}
}
