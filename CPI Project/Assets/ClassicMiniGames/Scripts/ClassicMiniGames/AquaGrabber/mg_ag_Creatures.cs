using System;
using UnityEngine;

namespace AquaGrabber
{
	internal sealed class mg_ag_ClamSmall
	{
		public string ClamState = "still";

		public bool Pearl = true;

		public bool PearlSafe = true;

		public bool BlackPearl;

		public int Energy = 200;

		public bool SubNear;

		public bool Interact;
	}

	internal sealed class mg_ag_Crater
	{
		public int BubbleCount;

		public int PopTime = -1;

		public int Variant = 2;
	}

	internal sealed class mg_ag_Swimmer
	{
		public bool IsAlive = true;

		public bool Pickup;

		public double OffsetX;

		public double OffsetY;

		public int DestinationN = 1;

		public int LastDestinationN = 6;

		public bool DestinationComplete = true;

		public double MotionX;

		public double MotionY;

		public double DX;

		public double DY;

		public string SwimState = "shake";

		public int StateTimer;

		public int DropTime = 100;
	}

	internal sealed class mg_ag_Puffy
	{
		public bool InOrbit;

		public bool Startled;

		public bool Inflated;

		public double MotionX;

		public double MotionY;

		public double GroundX;

		public double GroundY;

		public bool GroundSet;

		public double OffsetX = 100.0;

		public double OffsetY = 100.0;

		public double Dist;
	}

	internal sealed class mg_ag_Foilage
	{
		public int PlantType = 1;

		public int StateN = 1;

		public int NewStateN;

		public int Thread = 5;

		public int IdN;

		public bool Wobble;

		public double WobbleX;

		public double WobbleY;

		public bool Blocked = true;

		public double OffsetX;

		public double OffsetY;

		public double Dist;

		public double SubX;

		public double SubY;

		public double ThisX;

		public double ThisY;

		public bool HardEmpact;

		public string Direct = string.Empty;

		public double MyRadius;

		public string BehaviourDirect;

		public int NextPlant;
	}

	internal sealed class mg_ag_Crab
	{
		public double GroundX;

		public double GroundY;

		public double MotionX;

		public double MotionY;

		public bool Carry;

		public double TreasureX;

		public int DecisionMade = 0;

		public double CrabSpeed = 4.0;

		public string Objective = string.Empty;

		public int Gold = -1;

		public bool Finished;
	}

	internal sealed class mg_ag_Bait
	{
		public bool IsAlive = true;

		public bool HasWorm = true;

		public bool WormHasGrip = true;

		public double WormMotionY;

		public double Dist = double.MaxValue;
	}

	internal sealed class mg_ag_Grand
	{
		public double Radius;

		public bool Passed;

		public bool Blow;

		public bool BlowOutward;

		public bool HideBubbles;

		public int DotN = 1;

		public double BlowSpeed;

		public double GroundX;

		public double GroundY;
	}

	internal sealed class mg_ag_Dot
	{
		public double Z;

		public double XV;

		public double YV;

		public double OX;

		public double OY;

		public double F = 30.0;

		public double Wind;

		public double Added;
	}

	internal sealed class mg_ag_ClamBig
	{
		public bool Nearby;

		public bool Pull;

		public bool Blow;

		public bool BlowOver = true;

		public int BlowCurrent;

		public bool LimitCurrent;

		public bool TongueLocked;

		public bool Weighted;

		public bool Finished;
	}

	internal sealed class mg_ag_Treasure
	{
		public int Mass = 101;
	}

	internal sealed partial class mg_ag_Game
	{
		private static T State<T>(mg_ag_Clip _clip) where T : class, new()
		{
			T val = _clip.Data as T;
			if (val == null)
			{
				val = new T();
				_clip.Data = val;
			}
			return val;
		}

		public mg_ag_ClamSmall ClamSmall(mg_ag_Clip _clip)
		{
			return State<mg_ag_ClamSmall>(_clip);
		}

		public mg_ag_Crater Crater(mg_ag_Clip _clip)
		{
			return State<mg_ag_Crater>(_clip);
		}

		public mg_ag_Puffy Puffy(mg_ag_Clip _clip)
		{
			return State<mg_ag_Puffy>(_clip);
		}

		public mg_ag_Foilage Foilage(mg_ag_Clip _clip)
		{
			return State<mg_ag_Foilage>(_clip);
		}

		private mg_ag_Bait BaitState()
		{
			mg_ag_Clip mg_ag_Clip = Creature("bait");
			return (mg_ag_Clip != null) ? State<mg_ag_Bait>(mg_ag_Clip) : null;
		}

		public void BaitHasWorm(bool _value)
		{
			mg_ag_Bait mg_ag_Bait = BaitState();
			if (mg_ag_Bait != null)
			{
				mg_ag_Bait.HasWorm = _value;
			}
		}

		private double SubDist(double _x, double _y, double _yScale, out double _dx, out double _dy)
		{
			_dx = Round(Sub.X - _x);
			_dy = Round(Sub.Y + 30.0 - _y) * _yScale;
			return Round(Math.Sqrt(_dx * _dx + _dy * _dy));
		}

		private void SetHits(double _tx, double _ty, double _sx, double _sy)
		{
			if (_tx > _sx + 5.0)
			{
				if (_ty > _sy)
				{
					Hit3 = 1;
				}
				else
				{
					Hit1 = 1;
				}
			}
			else if (_tx < _sx - 5.0)
			{
				if (_ty > _sy)
				{
					Hit4 = 1;
				}
				else
				{
					Hit2 = 1;
				}
			}
			else if (_ty > _sy)
			{
				Hit6 = 1;
			}
			else
			{
				Hit5 = 1;
			}
		}

		private bool OnScreen(double _x, double _y, double _ox, double _oy)
		{
			double num = _x + Mc.X;
			if (num < 800.0 + _ox && num > -40.0 - _ox)
			{
				double num2 = _y + Mc.Y;
				if (num2 < 520.0 + _oy && num2 > -40.0 - _oy)
				{
					return true;
				}
			}
			return false;
		}

		private bool Ready()
		{
			return m_gameplayActive && Mc != null && Sub != null;
		}

		private void MiscScript(mg_ag_Clip _clip, string _lib, int _id, int _frame)
		{
			string text = _lib.Substring(3);
			if (_id == 0)
			{
				RootScript(_clip, text, _frame);
				return;
			}
			switch (text)
			{
			case "clam_big_1":
				ClamBigNested(_clip, _id, _frame);
				break;
			case "clam_small_1":
				ClamSmallNested(_clip, _id, _frame);
				break;
			case "crater_1":
			case "crater2_1":
				if (_id == 14)
				{
					if (_frame == 13 && _clip.Parent != null)
					{
						GenerateBubble(_clip.Parent);
					}
					else if (_frame == 20 && _clip.Parent != null)
					{
						_clip.Parent.GotoAndStop("still");
					}
				}
				break;
			case "crater2b_1":
				if (_id == 21 && _clip.Parent != null)
				{
					if ((_frame == 7 || _frame == 19) && (Mc == null || Mc.Child("bubble121") == null))
					{
						_clip.Parent.GotoAndStop("still");
					}
					else if (_frame == 29)
					{
						GenerateBubble(_clip.Parent);
					}
				}
				break;
			case "kraken_1":
				if (_id == 166)
				{
					KrakenShake(_frame);
				}
				break;
			case "mullet_1":
			case "mullet2_1":
				if (_id == 26 && _frame == 19 && _clip.Parent != null)
				{
					_clip.Stop();
					_clip.Parent.GotoAndStop("normal");
				}
				break;
			case "shippartL1_1":
				ShippartL1Nested(_clip, _id, _frame);
				break;
			case "shippartL2_2":
				ShippartL2Nested(_clip, _id, _frame);
				break;
			case "crabby_1":
				CrabNested(_clip, _id, _frame);
				break;
			case "fluffy2_1":
				if (_id == 16 && _frame == 18 && _clip.Parent != null && _clip.Parent.Parent != null)
				{
					mg_ag_Clip parent = _clip.Parent.Parent;
					parent.XScale *= -1.0;
				}
				break;
			case "foilage_1":
				FoilageNested(_clip, _id, _frame);
				break;
			case "grandpuffy_1":
				GrandNested(_clip, _id, _frame);
				break;
			case "puffy_1":
				PuffyNested(_clip, _id, _frame);
				break;
			}
		}

		private void RootScript(mg_ag_Clip _clip, string _name, int _frame)
		{
			switch (_name)
			{
			case "bg_controller_1":
				_clip.OnEnterFrame = (LevelNum == 1) ? new Action<mg_ag_Clip>(BgController1) : new Action<mg_ag_Clip>(BgController2);
				break;
			case "clam_small_1":
				ClamSmallRoot(_clip, _frame);
				break;
			case "crater_1":
			case "crater2_1":
			case "crater2b_1":
				CraterRoot(_clip, _name, _frame);
				break;
			case "fluffy_2":
				FluffyRoot(_clip, _frame);
				break;
			case "kraken_1":
				if (_frame == 1)
				{
					_clip.OnEnterFrame = KrakenWait;
				}
				else if (_frame == 2)
				{
					_clip.OnEnterFrame = null;
				}
				break;
			case "mullet_1":
				MulletRoot(_clip, _frame);
				break;
			case "shippartL1_1":
				ShippartL1Root(_clip, _frame);
				break;
			case "clam_big_1":
				ClamBigRoot(_clip, _frame);
				break;
			case "bait_1":
				BaitRoot(_clip, _frame);
				break;
			case "crabby_1":
				CrabRoot(_clip, _frame);
				break;
			case "fluffy2_1":
				Fluffy2Root(_clip, _frame);
				break;
			case "foilage_1":
				FoilageRoot(_clip, _frame);
				break;
			case "grandpuffy_1":
				GrandRoot(_clip, _frame);
				break;
			case "mullet2_1":
				Mullet2Root(_clip, _frame);
				break;
			case "puffy_1":
				PuffyRoot(_clip, _frame);
				break;
			case "shippartL2_2":
				ShippartL2Root(_clip, _frame);
				break;
			case "treasure_pile_1":
				TreasureRoot(_clip, _frame);
				break;
			}
		}

		private void BgController1(mg_ag_Clip _clip)
		{
			if (Mc == null || BgMc == null)
			{
				return;
			}
			mg_ag_Clip mg_ag_Clip = BgMc.Find("seaGradient.sea");
			if (Mc.Y < -1908.0)
			{
				Goto(mg_ag_Clip, "underground");
				BgMc.GotoAndStop(1);
				DepthLocked = true;
				_clip.Data = true;
			}
			else if (_clip.Data is bool && (bool)_clip.Data)
			{
				Goto(mg_ag_Clip, "water");
				BgMc.GotoAndStop(100);
				DepthLocked = false;
				_clip.Data = false;
			}
		}

		private void BgController2(mg_ag_Clip _clip)
		{
			if (Mc == null || BgMc == null)
			{
				return;
			}
			mg_ag_Clip mg_ag_Clip = BgMc.Find("seaGradient.sea");
			double y = Mc.Y;
			double x = Mc.X;
			if (y < -2885.0 && y > -4650.0 && x < -850.0)
			{
				Goto(mg_ag_Clip, "underground");
				_clip.Data = true;
			}
			else if (y < -2150.0 && y > -3530.0 && x > -1144.0)
			{
				Goto(mg_ag_Clip, "undergroundlight");
				_clip.Data = true;
			}
			else if (y < -1912.0 && y > -2592.0 && x < -1280.0)
			{
				Goto(mg_ag_Clip, "undergrounddark");
				_clip.Data = true;
			}
			else if (_clip.Data is bool && (bool)_clip.Data)
			{
				Goto(mg_ag_Clip, PartsFound + 1);
				_clip.Data = false;
			}
		}

		private void ClamSmallRoot(mg_ag_Clip _clip, int _frame)
		{
			mg_ag_ClamSmall s = ClamSmall(_clip);
			if (_frame == 1)
			{
				s.ClamState = "still";
				s.Pearl = true;
				s.PearlSafe = true;
				s.Energy = 200;
			}
			else if (_frame == 2)
			{
				mg_ag_Clip mg_ag_Clip = _clip.Child("clam");
				if (s.Pearl)
				{
					if (s.BlackPearl && mg_ag_Clip != null)
					{
						Goto(mg_ag_Clip.Child("pearl"), "black");
					}
				}
				else if (mg_ag_Clip != null)
				{
					Goto(mg_ag_Clip.Child("pearl"), "gone");
				}
				if (Rand(2) == 1 && mg_ag_Clip != null)
				{
					mg_ag_Clip.XScale = -100.0;
				}
				ClamUpdateGraphics(_clip, s);
				s.SubNear = false;
				_clip.OnEnterFrame = ClamSmallShow;
			}
			else if (_frame == 3)
			{
				_clip.OnEnterFrame = delegate(mg_ag_Clip c)
				{
					double _dx;
					double _dy;
					if (Ready() && Thread == 5 && SubDist(c.X, c.Y, 1.0, out _dx, out _dy) < 600.0)
					{
						c.GotoAndStop("show");
					}
				};
			}
		}

		private void ClamUpdateGraphics(mg_ag_Clip _clip, mg_ag_ClamSmall _s)
		{
			Goto(_clip.Child("clam"), _s.ClamState);
			Goto(_clip.Child("zzz"), _s.ClamState);
		}

		private void ClamSmallShow(mg_ag_Clip _clip)
		{
			if (!Ready())
			{
				return;
			}
			mg_ag_ClamSmall mg_ag_ClamSmall = ClamSmall(_clip);
			mg_ag_ClamSmall.Interact = mg_ag_ClamSmall.SubNear || Thread == 5;
			double num = Sub.X;
			double num2 = Sub.Y + 30.0;
			double x = _clip.X;
			double y = _clip.Y;
			double num3 = Round(num - x);
			double num4 = Round(num2 - y);
			double num5 = Round(Math.Sqrt(num3 * num3 + num4 * num4));
			if (num5 > 600.0)
			{
				_clip.GotoAndStop("hide");
			}
			if (!mg_ag_ClamSmall.Pearl || !mg_ag_ClamSmall.Interact)
			{
				return;
			}
			if (num5 < 600.0)
			{
				mg_ag_ClamSmall.SubNear = true;
				if (num5 < 250.0 && Sub.Y < _clip.Y)
				{
					if (mg_ag_ClamSmall.ClamState == "still")
					{
						mg_ag_Clip mg_ag_Clip = _clip.Child("clam");
						if (mg_ag_Clip != null)
						{
							if (Sub.X > _clip.X)
							{
								mg_ag_Clip.XScale = -100.0;
							}
							else if (Sub.X < _clip.X)
							{
								mg_ag_Clip.XScale = 100.0;
							}
						}
						if (mg_ag_ClamSmall.Energy > 0)
						{
							mg_ag_ClamSmall.Energy--;
						}
						else
						{
							mg_ag_ClamSmall.ClamState = "sleep";
							mg_ag_ClamSmall.Energy = 200;
							ClamUpdateGraphics(_clip, mg_ag_ClamSmall);
						}
					}
				}
				else if (mg_ag_ClamSmall.Energy > 0)
				{
					mg_ag_ClamSmall.Energy--;
				}
				else
				{
					mg_ag_ClamSmall.ClamState = "sleep";
					mg_ag_ClamSmall.Energy = 200;
					ClamUpdateGraphics(_clip, mg_ag_ClamSmall);
				}
				if (!(mg_ag_ClamSmall.ClamState == "sleep"))
				{
					return;
				}
				if (num5 < 60.0)
				{
					mg_ag_ClamSmall.ClamState = "startled";
					mg_ag_ClamSmall.Energy = 200;
					ClamUpdateGraphics(_clip, mg_ag_ClamSmall);
				}
				if (ArmYPos() > ArmGround)
				{
					double num6 = num + (Sub.Child("arm") != null ? Sub.Child("arm").X : 0.0) + (ArmClip() != null ? ArmClip().X : 0.0) - Sub.Rotation * 1.5;
					double num7 = num2 + ArmBaseY() + ArmYPos();
					double num8 = Round(num6 - x) * 2.0;
					double num9 = Round(num7 - y);
					double num10 = Round(Math.Sqrt(num8 * num8 + num9 * num9));
					if (mg_ag_ClamSmall.PearlSafe)
					{
						if (num10 < 50.0)
						{
							mg_ag_ClamSmall.ClamState = "startled";
							mg_ag_ClamSmall.Energy = 200;
							ClamUpdateGraphics(_clip, mg_ag_ClamSmall);
						}
					}
					else if (!Pickup && !ClawOpen && num10 < 40.0)
					{
						mg_ag_ClamSmall.Pearl = false;
						mg_ag_Clip mg_ag_Clip2 = _clip.Child("clam");
						if (mg_ag_Clip2 != null)
						{
							Goto(mg_ag_Clip2.Child("pearl"), "gone");
						}
						AttachSmallItem(mg_ag_ClamSmall.BlackPearl ? "pearl_black" : "pearl_white");
					}
				}
				if (TotalHits > 0)
				{
					mg_ag_ClamSmall.ClamState = "startled";
					mg_ag_ClamSmall.Energy = 200;
					ClamUpdateGraphics(_clip, mg_ag_ClamSmall);
				}
			}
			else
			{
				mg_ag_ClamSmall.SubNear = false;
				if (mg_ag_ClamSmall.ClamState == "sleep")
				{
					mg_ag_ClamSmall.ClamState = "still";
					mg_ag_ClamSmall.Energy = 200;
					ClamUpdateGraphics(_clip, mg_ag_ClamSmall);
				}
			}
		}

		private mg_ag_Clip ClamRoot(mg_ag_Clip _clip, int _levels)
		{
			mg_ag_Clip mg_ag_Clip = _clip;
			for (int i = 0; i < _levels; i++)
			{
				if (mg_ag_Clip == null)
				{
					return null;
				}
				mg_ag_Clip = mg_ag_Clip.Parent;
			}
			return mg_ag_Clip;
		}

		private void ClamSmallNested(mg_ag_Clip _clip, int _id, int _frame)
		{
			if (_id == 39)
			{
				mg_ag_Clip mg_ag_Clip = ClamRoot(_clip, 2);
				if (mg_ag_Clip != null && mg_ag_Clip.Data is mg_ag_ClamSmall)
				{
					mg_ag_ClamSmall mg_ag_ClamSmall = (mg_ag_ClamSmall)mg_ag_Clip.Data;
					if (_frame == 1 || _frame == 187 || _frame == 316)
					{
						mg_ag_ClamSmall.PearlSafe = true;
					}
					else if (_frame == 125 || _frame == 269)
					{
						mg_ag_ClamSmall.PearlSafe = false;
					}
				}
			}
			else if (_id == 53)
			{
				mg_ag_Clip parent = _clip.Parent;
				if (parent != null && parent.Data is mg_ag_ClamSmall)
				{
					mg_ag_ClamSmall mg_ag_ClamSmall2 = (mg_ag_ClamSmall)parent.Data;
					if (_frame == 1 && mg_ag_ClamSmall2.Pearl && mg_ag_ClamSmall2.BlackPearl)
					{
						Goto(_clip.Child("pearl"), "black");
					}
					if (_frame == 1 || _frame == 3)
					{
						mg_ag_ClamSmall2.PearlSafe = true;
					}
				}
			}
			else if (_id == 52 && _frame == 25)
			{
				mg_ag_Clip mg_ag_Clip2 = ClamRoot(_clip, 2);
				if (mg_ag_Clip2 != null && mg_ag_Clip2.Data is mg_ag_ClamSmall)
				{
					mg_ag_ClamSmall mg_ag_ClamSmall3 = (mg_ag_ClamSmall)mg_ag_Clip2.Data;
					mg_ag_ClamSmall3.ClamState = "still";
					ClamUpdateGraphics(mg_ag_Clip2, mg_ag_ClamSmall3);
				}
			}
		}

		private void CraterRoot(mg_ag_Clip _clip, string _name, int _frame)
		{
			mg_ag_Crater c = Crater(_clip);
			if (_frame == 1)
			{
				c.BubbleCount = 0;
			}
			else if (_frame == 2)
			{
				c.Variant = 2;
				_clip.OnEnterFrame = delegate(mg_ag_Clip cl)
				{
					if (!Ready())
					{
						return;
					}
					double _dx;
					double _dy;
					if (_name == "crater2b_1")
					{
						if (Thread == 5 && SubDist(cl.X, cl.Y, 1.0, out _dx, out _dy) > 900.0)
						{
							cl.GotoAndStop("hide");
						}
						if (c.BubbleCount < 240)
						{
							c.BubbleCount++;
							return;
						}
						cl.GotoAndStop("bubble");
						mg_ag_Clip mg_ag_Clip = cl.Child("art");
						if (mg_ag_Clip != null)
						{
							mg_ag_Clip.GotoAndPlay("newBubble");
						}
						return;
					}
					if (Thread == 5 && SubDist(cl.X, cl.Y, 1.0, out _dx, out _dy) > 600.0)
					{
						cl.GotoAndStop("hide");
					}
					if (c.BubbleCount < 240)
					{
						c.BubbleCount++;
						return;
					}
					cl.GotoAndStop("bubble");
				};
			}
			else if (_frame == 3)
			{
				if (_name == "crater2b_1")
				{
					_clip.OnEnterFrame = null;
				}
			}
			else if (_frame == 4)
			{
				c.Variant = 4;
				c.BubbleCount = 0;
				_clip.OnEnterFrame = delegate(mg_ag_Clip cl)
				{
					if (!Ready())
					{
						return;
					}
					double _dx;
					double _dy;
					double num = (_name == "crater2b_1") ? 900.0 : 600.0;
					if (Thread == 5 && SubDist(cl.X, cl.Y, 1.0, out _dx, out _dy) < num)
					{
						cl.GotoAndStop("still");
					}
					if (_name == "crater2b_1")
					{
						return;
					}
					if (c.BubbleCount < 240)
					{
						c.BubbleCount++;
						return;
					}
					GenerateBubble(cl);
				};
			}
		}

		private void GenerateBubble(mg_ag_Clip _crater)
		{
			if (Mc == null)
			{
				return;
			}
			mg_ag_Crater mg_ag_Crater = Crater(_crater);
			string text = _crater.Sym.Lib.Name.Substring(3);
			if (text == "crater2b_1")
			{
				mg_ag_Clip mg_ag_Clip = Mc.Attach(Sym(SG, "bubble"), "bubble121", 121);
				if (mg_ag_Clip != null)
				{
					mg_ag_Clip.SetPosition(_crater.X, _crater.Y + 100.0);
					mg_ag_Bubble mg_ag_Bubble = (mg_ag_Bubble)mg_ag_Clip.Data;
					mg_ag_Bubble.SpeedY = -18.0;
					mg_ag_Bubble.Thread = Thread;
				}
				mg_ag_Crater.BubbleCount = 0;
				return;
			}
			if (BubbleN < 20)
			{
				BubbleN++;
			}
			else
			{
				BubbleN = 1;
			}
			mg_ag_Clip mg_ag_Clip2 = Mc.Attach(Sym(SG, "bubble"), "bubble" + BubbleN, 200 + BubbleN);
			if (mg_ag_Clip2 == null)
			{
				return;
			}
			mg_ag_Bubble mg_ag_Bubble2 = (mg_ag_Bubble)mg_ag_Clip2.Data;
			if (text == "crater2_1")
			{
				mg_ag_Clip2.SetPosition(_crater.X + 100.0, _crater.Y);
				mg_ag_Bubble2.SpeedX = 24.0;
				mg_ag_Bubble2.Friction = 0.96;
				mg_ag_Bubble2.Timing = true;
				mg_ag_Bubble2.CurrentTime = 0;
				mg_ag_Bubble2.Timeout1 = 155;
				mg_ag_Bubble2.Direction1 = 0.0;
				mg_ag_Bubble2.Timeout2 = (mg_ag_Crater.Variant == 4) ? 230 : 240;
				mg_ag_Bubble2.Direction2 = 10.0;
			}
			else
			{
				if (mg_ag_Crater.PopTime >= 0)
				{
					mg_ag_Bubble2.CurrentTime = 0;
					mg_ag_Bubble2.Timing = true;
					mg_ag_Bubble2.PopTime = mg_ag_Crater.PopTime;
				}
				if (mg_ag_Crater.Variant == 4)
				{
					mg_ag_Bubble2.SpeedX = 0.0;
				}
				mg_ag_Clip2.SetPosition(_crater.X, _crater.Y - 100.0);
			}
			mg_ag_Bubble2.Thread = Thread;
			mg_ag_Crater.BubbleCount = 0;
		}

		private void FluffyRoot(mg_ag_Clip _clip, int _frame)
		{
			if (_frame == 2)
			{
				_clip.OnEnterFrame = delegate(mg_ag_Clip c)
				{
					if (!Ready() || Thread != 5)
					{
						return;
					}
					mg_ag_Clip mg_ag_Clip = c.Child("fluffy");
					mg_ag_Clip mg_ag_Clip2 = (mg_ag_Clip != null) ? mg_ag_Clip.Child("fluffy") : null;
					double num = c.X + ((mg_ag_Clip != null) ? mg_ag_Clip.X : 0.0) + ((mg_ag_Clip2 != null) ? mg_ag_Clip2.X : 0.0);
					double num2 = c.Y + ((mg_ag_Clip != null) ? mg_ag_Clip.Y : 0.0) + ((mg_ag_Clip2 != null) ? mg_ag_Clip2.Y : 0.0);
					EnemyContact(c, num, num2, 1000.0, 200.0, 450.0, 60.0, 50.0, null);
				};
			}
			else if (_frame == 3)
			{
				_clip.OnEnterFrame = delegate(mg_ag_Clip c)
				{
					if (Ready() && Thread == 5)
					{
						mg_ag_Clip mg_ag_Clip = c.Child("fluffy");
						double num = c.X + ((mg_ag_Clip != null) ? mg_ag_Clip.X : 0.0);
						double num2 = c.Y + ((mg_ag_Clip != null) ? mg_ag_Clip.Y : 0.0);
						double _dx;
						double _dy;
						if (SubDist(num, num2, 2.0, out _dx, out _dy) < 1000.0)
						{
							c.GotoAndStop("show");
						}
					}
				};
			}
		}

		private bool EnemyContact(mg_ag_Clip _clip, double _x, double _y, double _hideDist, double _xRange, double _yRange, double _hurtDist, double _grabDist, Action _hurt)
		{
			double num = Sub.X;
			double num2 = Sub.Y + 30.0;
			double num3 = Round(num - _x);
			double num4 = Round(num2 - _y) * 2.0;
			double num5 = Round(Math.Sqrt(num3 * num3 + num4 * num4));
			if (num5 > _hideDist)
			{
				_clip.GotoAndStop("hide");
				return false;
			}
			if (Math.Abs(num3) < _xRange && Math.Abs(num4) < 450.0)
			{
				if (num5 < _hurtDist)
				{
					SetHits(_x, _y, num, num2);
					HurtPlayer();
					if (_hurt != null)
					{
						_hurt();
					}
				}
				if (Pickup)
				{
					double num6 = num + (Sub.Child("arm") != null ? Sub.Child("arm").X : 0.0) + (ArmClip() != null ? ArmClip().X : 0.0) - Sub.Rotation * 1.5;
					double num7 = num2 + ArmBaseY() + ArmYPos();
					double num8 = Round(num6 - _x);
					double num9 = Round(num7 - _y);
					if (Round(Math.Sqrt(num8 * num8 + num9 * num9)) < _grabDist)
					{
						DropPickup();
					}
				}
			}
			return true;
		}

		private void KrakenWait(mg_ag_Clip _clip)
		{
			if (Ready() && Thread == 5)
			{
				double num = Round(Sub.X - 1020.0);
				double num2 = Round(Sub.Y - 1530.0);
				if (Round(Math.Sqrt(num * num + num2 * num2)) < 200.0)
				{
					_clip.GotoAndStop("show");
				}
			}
		}

		private void KrakenShake(int _frame)
		{
			switch (_frame)
			{
			case 1:
			case 21:
			case 25:
			case 29:
			case 33:
			case 166:
			case 170:
			case 176:
			case 180:
				McMotionX += 4.0;
				break;
			case 19:
			case 23:
			case 27:
			case 31:
			case 35:
			case 43:
			case 47:
			case 164:
			case 168:
			case 172:
			case 174:
			case 178:
				McMotionX -= 4.0;
				break;
			case 41:
			case 45:
				McMotionX += 4.0;
				break;
			case 37:
				McMotionX += 6.0;
				break;
			case 39:
				McMotionX -= 6.0;
				break;
			case 49:
			case 53:
				McMotionY += 4.0;
				break;
			case 51:
			case 55:
				McMotionY -= 4.0;
				break;
			case 123:
			case 127:
			case 131:
			case 135:
			case 139:
			case 143:
			case 147:
			case 151:
			case 155:
			case 159:
				McMotionX -= 2.0;
				break;
			case 125:
			case 129:
			case 133:
			case 137:
			case 141:
			case 145:
			case 149:
			case 153:
			case 157:
			case 161:
				McMotionX += 2.0;
				break;
			case 186:
				McMotionX -= 20.0;
				McMotionY -= 20.0;
				break;
			}
		}

		private void MulletRoot(mg_ag_Clip _clip, int _frame)
		{
			if (_frame == 2)
			{
				_clip.OnEnterFrame = delegate(mg_ag_Clip c)
				{
					if (!Ready() || Thread != 5)
					{
						return;
					}
					mg_ag_Clip mg_ag_Clip = c.Child("mullet");
					mg_ag_Clip mg_ag_Clip2 = (mg_ag_Clip != null) ? mg_ag_Clip.Child("mullet") : null;
					double num = c.X + ((mg_ag_Clip != null) ? mg_ag_Clip.X : 0.0) + ((mg_ag_Clip2 != null) ? mg_ag_Clip2.X : 0.0);
					double num2 = c.Y + ((mg_ag_Clip != null) ? mg_ag_Clip.Y : 0.0) + ((mg_ag_Clip2 != null) ? mg_ag_Clip2.Y : 0.0);
					EnemyContact(c, num, num2, 1000.0, 450.0, 450.0, 100.0, 80.0, delegate
					{
						Goto((mg_ag_Clip2 != null) ? mg_ag_Clip2.Find("head.eye") : null, "hit");
					});
				};
			}
			else if (_frame == 3)
			{
				_clip.OnEnterFrame = delegate(mg_ag_Clip c)
				{
					if (Ready() && Thread == 5)
					{
						mg_ag_Clip mg_ag_Clip = c.Child("mullet");
						double num = c.X + ((mg_ag_Clip != null) ? mg_ag_Clip.X : 0.0);
						double num2 = c.Y + ((mg_ag_Clip != null) ? mg_ag_Clip.Y : 0.0);
						double _dx;
						double _dy;
						if (SubDist(num, num2, 2.0, out _dx, out _dy) < 1000.0)
						{
							c.GotoAndStop("show");
						}
					}
				};
			}
		}

		private void ShippartL1Root(mg_ag_Clip _clip, int _frame)
		{
			mg_ag_Part mg_ag_Part = PartData(_clip);
			if (_frame == 1)
			{
				mg_ag_Part.DisplayTxt = Text("pickup_pearlshapedrock");
				mg_ag_Part.Appraise = 1;
				mg_ag_Part.Gravity = 0.02;
			}
			else
			{
				mg_ag_Part.DisplayTxt = Text("pickup_grandpearl");
				mg_ag_Part.Appraise = 50;
				mg_ag_Part.Gravity = 0.01;
			}
			mg_ag_Part.Pickup = false;
			mg_ag_Part.MotionY = 0.0;
			mg_ag_Part.MotionX = 0.0;
			mg_ag_Part.OffsetX = 0.0;
			mg_ag_Part.OffsetY = 0.0;
		}

		private void ShippartL1Nested(mg_ag_Clip _clip, int _id, int _frame)
		{
			if ((_id == 4 || _id == 16) && _frame == 7 && _clip.Parent != null)
			{
				_clip.Parent.GotoAndStop("still");
			}
			else if (_id == 7 && _frame == 1)
			{
				_clip.Visible = false;
			}
			else if (_id == 5 && _frame == 1)
			{
				mg_ag_Clip part = _clip.Parent;
				_clip.OnEnterFrame = delegate
				{
					if (!Ready() || part == null)
					{
						return;
					}
					mg_ag_Clip mg_ag_Clip = Mc.Child("clam_big_front");
					mg_ag_ClamBig mg_ag_ClamBig = (mg_ag_Clip != null) ? (mg_ag_Clip.Data as mg_ag_ClamBig) : null;
					if (!Pickup && (mg_ag_ClamBig == null || mg_ag_ClamBig.BlowCurrent == 0))
					{
						double _dx;
						double _dy;
						if (SubDist(part.X, part.Y, 1.0, out _dx, out _dy) < 360.0)
						{
							CameraLocked = true;
							McXtarget = (part.X - 380.0) * -1.0;
							McYtarget = (part.Y - 240.0) * -1.0;
						}
						else
						{
							CameraLocked = false;
						}
					}
					else
					{
						CameraLocked = false;
					}
				};
			}
			else if (_id == 17 && _frame == 2)
			{
				_clip.Stop();
				mg_ag_Clip mg_ag_Clip2 = Part(1);
				if (mg_ag_Clip2 != null && PartData(mg_ag_Clip2).Collected)
				{
					Goto(Creature("mullet"), "show");
					Goto(Creature("fluffy2"), "show");
					Goto(Creature("fluffy3"), "show");
				}
			}
		}

		private mg_ag_ClamBig ClamBigState()
		{
			mg_ag_Clip mg_ag_Clip = (Mc != null) ? Mc.Child("clam_big_front") : null;
			return (mg_ag_Clip != null) ? State<mg_ag_ClamBig>(mg_ag_Clip) : null;
		}

		private void ClamBigRoot(mg_ag_Clip _clip, int _frame)
		{
			if (_frame == 1)
			{
				_clip.Data = new mg_ag_ClamBig();
			}
			else if (_frame == 2)
			{
				State<mg_ag_ClamBig>(_clip).Weighted = false;
			}
			else if (_frame == 3)
			{
				mg_ag_ClamBig mg_ag_ClamBig = State<mg_ag_ClamBig>(_clip);
				mg_ag_ClamBig.BlowCurrent = 0;
				_clip.OnEnterFrame = ClamBigFront;
			}
		}

		private void ClamBigFront(mg_ag_Clip _clip)
		{
			if (!Ready())
			{
				return;
			}
			mg_ag_ClamBig mg_ag_ClamBig = State<mg_ag_ClamBig>(_clip);
			mg_ag_Clip mg_ag_Clip = Creature("clam_big_back");
			mg_ag_ClamBig mg_ag_ClamBig2 = (mg_ag_Clip != null) ? State<mg_ag_ClamBig>(mg_ag_Clip) : new mg_ag_ClamBig();
			mg_ag_Clip mg_ag_Clip2 = (mg_ag_Clip != null) ? mg_ag_Clip.Child("throat") : null;
			mg_ag_Clip mg_ag_Clip3 = (mg_ag_Clip != null) ? mg_ag_Clip.Child("tongue") : null;
			mg_ag_Clip mg_ag_Clip4 = _clip.Child("clam");
			if (Evacuate)
			{
				mg_ag_ClamBig.LimitCurrent = true;
			}
			else if (mg_ag_ClamBig.LimitCurrent)
			{
				mg_ag_ClamBig.LimitCurrent = false;
				mg_ag_ClamBig.Pull = false;
				mg_ag_ClamBig.Blow = false;
				mg_ag_ClamBig.BlowOver = true;
				if (mg_ag_Clip2 != null && mg_ag_Clip2.Child("art") != null)
				{
					mg_ag_Clip2.Child("art").Stop();
				}
				if (mg_ag_Clip3 != null && mg_ag_Clip3.Child("art") != null)
				{
					mg_ag_Clip3.Child("art").Stop();
				}
				if (mg_ag_Clip4 != null && mg_ag_Clip4.Child("art") != null)
				{
					mg_ag_Clip4.Child("art").Stop();
				}
			}
			if (mg_ag_ClamBig.Pull)
			{
				Thread = 0;
				PlayerInvincible = true;
				if (!mg_ag_ClamBig.BlowOver)
				{
					if (mg_ag_ClamBig.BlowCurrent < 30)
					{
						mg_ag_ClamBig.BlowCurrent++;
						PullSub(mg_ag_ClamBig.BlowCurrent);
					}
					else
					{
						mg_ag_ClamBig.BlowOver = true;
					}
				}
				else if (mg_ag_ClamBig.BlowCurrent > 0)
				{
					mg_ag_ClamBig.BlowCurrent--;
					PullSub(mg_ag_ClamBig.BlowCurrent);
				}
				else
				{
					mg_ag_ClamBig.Pull = false;
				}
			}
			else if (mg_ag_ClamBig.Blow)
			{
				if (!mg_ag_ClamBig.BlowOver)
				{
					if (mg_ag_ClamBig.BlowCurrent < 37)
					{
						mg_ag_ClamBig.BlowCurrent++;
						McMotionX -= (double)mg_ag_ClamBig.BlowCurrent / 20.0;
						Wallspin += (double)mg_ag_ClamBig.BlowCurrent * 1.5;
						SpeedX = 0.0;
						Sub.X += mg_ag_ClamBig.BlowCurrent;
						if (Sub.Y > 2750.0)
						{
							Sub.Y -= mg_ag_ClamBig.BlowCurrent;
						}
						if (Sub.Y < 2650.0)
						{
							Sub.Y += mg_ag_ClamBig.BlowCurrent;
						}
					}
					else
					{
						mg_ag_ClamBig.BlowOver = true;
					}
					if (Sub.X > 1500.0)
					{
						mg_ag_ClamBig.BlowOver = true;
					}
				}
				else if (mg_ag_ClamBig.BlowCurrent > 0)
				{
					mg_ag_ClamBig.BlowCurrent--;
					Wallspin += (double)mg_ag_ClamBig.BlowCurrent * 0.5;
					SpeedX = 0.0;
					Sub.X += mg_ag_ClamBig.BlowCurrent;
					if (Sub.Y > 2700.0)
					{
						Sub.Y -= mg_ag_ClamBig.BlowCurrent;
					}
					if (Sub.Y < 2600.0)
					{
						Sub.Y += mg_ag_ClamBig.BlowCurrent;
					}
				}
				else
				{
					mg_ag_ClamBig.Blow = false;
					PlayerInvincible = false;
				}
				Thread = 0;
			}
			mg_ag_Clip mg_ag_Clip5 = Part(1);
			mg_ag_Clip mg_ag_Clip6 = Part(2);
			mg_ag_Part mg_ag_Part = (mg_ag_Clip5 != null) ? PartData(mg_ag_Clip5) : null;
			mg_ag_Part mg_ag_Part2 = (mg_ag_Clip6 != null) ? PartData(mg_ag_Clip6) : null;
			if (mg_ag_ClamBig.Nearby)
			{
				if (mg_ag_Part != null && mg_ag_Part.Collected)
				{
					Goto(mg_ag_Clip5.Child("art"), "still");
				}
				if (mg_ag_Part != null && !mg_ag_Part.Pickup && mg_ag_Clip5.Y < 2700.0 && mg_ag_Clip5.Y > 2600.0)
				{
					if (mg_ag_Clip5.X < 520.0 && mg_ag_Clip5.X > 180.0)
					{
						if (mg_ag_Part.MotionY <= 0.0)
						{
							if (!mg_ag_ClamBig.TongueLocked)
							{
								mg_ag_ClamBig.TongueLocked = true;
								mg_ag_ClamBig2.TongueLocked = true;
								Goto(mg_ag_Clip3, "wobble");
								mg_ag_Part.Collected = true;
								mg_ag_Part.PauseMode = true;
								mg_ag_Part.Popped = false;
								mg_ag_Part.MotionY = 0.0;
								mg_ag_Part.MotionX = 0.0;
								Goto(mg_ag_Clip5.Child("art"), "wobble");
								AddSFX("sndCowbell", 1, 80);
								mg_ag_ClamBig.Finished = true;
							}
							if (mg_ag_Clip5.X > 401.0)
							{
								mg_ag_Clip5.X -= 1.0;
							}
							else if (mg_ag_Clip5.X < 400.0)
							{
								mg_ag_Clip5.X += 1.0;
							}
						}
					}
					else
					{
						mg_ag_ClamBig.TongueLocked = false;
					}
				}
				else
				{
					mg_ag_ClamBig.TongueLocked = false;
				}
				if (!mg_ag_ClamBig.TongueLocked)
				{
					if (mg_ag_Part2 != null && !mg_ag_Part2.Pickup && mg_ag_Clip6.Y > 2600.0)
					{
						if (mg_ag_Clip6.X < 630.0)
						{
							if (mg_ag_Part2.MotionY <= 0.0 && !mg_ag_ClamBig2.Weighted)
							{
								mg_ag_ClamBig2.Weighted = true;
							}
						}
						else if (mg_ag_ClamBig2.Weighted)
						{
							mg_ag_ClamBig2.Weighted = false;
						}
					}
					else if (mg_ag_ClamBig2.Weighted)
					{
						mg_ag_ClamBig2.Weighted = false;
						ClamStartled(mg_ag_Clip4, mg_ag_Clip3, mg_ag_Clip2);
					}
					double _dx;
					double _dy;
					double num = SubDist(_clip.X, _clip.Y, 1.0, out _dx, out _dy);
					if (num < 300.0)
					{
						if (num < 100.0)
						{
							ClamStartled(mg_ag_Clip4, mg_ag_Clip3, mg_ag_Clip2);
						}
						else if (TotalHits > 0)
						{
							ClamStartled(mg_ag_Clip4, mg_ag_Clip3, mg_ag_Clip2);
						}
					}
				}
				if (Sub.Y < 2200.0 || Sub.X > 1100.0)
				{
					mg_ag_ClamBig.Nearby = false;
					mg_ag_ClamBig2.Nearby = false;
				}
			}
			else
			{
				if (Thread != 5)
				{
					return;
				}
				if (Sub.Y > 2200.0 && Sub.X < 1100.0)
				{
					mg_ag_ClamBig.Nearby = true;
					mg_ag_ClamBig2.Nearby = true;
					Goto(_clip.Child("clam"), "still");
					Goto(mg_ag_Clip2, "still");
					Goto(mg_ag_Clip3, "still");
					return;
				}
				Goto(_clip.Child("clam"), "hide");
				Goto(mg_ag_Clip2, "hide");
				Goto(mg_ag_Clip3, "hide");
				if (mg_ag_Part != null && mg_ag_Part.Collected)
				{
					Goto(mg_ag_Clip5.Child("art"), "hide");
				}
			}
		}

		private void ClamStartled(mg_ag_Clip _clam, mg_ag_Clip _tongue, mg_ag_Clip _throat)
		{
			Goto(_clam, "startled");
			Goto(_tongue, "startled");
			Goto(_throat, "absorb");
		}

		private void PullSub(int _amount)
		{
			SpeedX = 0.0;
			SpeedY = 0.0;
			if (Sub.Y > 2640.0)
			{
				Sub.Y -= _amount;
			}
			if (Sub.Y < 2630.0)
			{
				Sub.Y += _amount;
			}
			if (Sub.X > 285.0)
			{
				Sub.X -= _amount;
			}
			if (Sub.X < 275.0)
			{
				Sub.X += _amount;
			}
		}

		private void ClamBigNested(mg_ag_Clip _clip, int _id, int _frame)
		{
			if (_id == 402)
			{
				mg_ag_ClamBig mg_ag_ClamBig = ClamBigState();
				mg_ag_Clip mg_ag_Clip = Part(2);
				mg_ag_Part mg_ag_Part = (mg_ag_Clip != null) ? PartData(mg_ag_Clip) : null;
				switch (_frame)
				{
				case 4:
					StopAllSounds();
					break;
				case 8:
					if (mg_ag_ClamBig != null)
					{
						mg_ag_ClamBig.Pull = true;
						mg_ag_ClamBig.BlowCurrent = 1;
						mg_ag_ClamBig.BlowOver = false;
					}
					Pickup = false;
					if (mg_ag_Part != null)
					{
						mg_ag_Part.Pickup = false;
					}
					break;
				case 35:
					Pickup = false;
					if (mg_ag_Part != null)
					{
						mg_ag_Part.Pickup = false;
						mg_ag_Clip.SetPosition(400.0, 2645.0);
						mg_ag_Part.MotionX = 0.0;
						mg_ag_Part.MotionY = 0.0;
						mg_ag_Part.PauseMode = true;
						Goto(mg_ag_Clip.Child("art"), "hide");
					}
					Flood += 50.0;
					UpdateFloodGraphics();
					if (Sub != null)
					{
						Sub.Visible = false;
					}
					break;
				case 74:
					if (mg_ag_ClamBig != null)
					{
						mg_ag_ClamBig.Pull = false;
						mg_ag_ClamBig.Blow = true;
						mg_ag_ClamBig.BlowCurrent = 1;
						mg_ag_ClamBig.BlowOver = false;
					}
					break;
				case 97:
					if (Sub != null)
					{
						Sub.Visible = true;
						Sub.SetScale(50.0);
						Sub.Rotation = 0.0;
					}
					break;
				case 98:
					if (Sub != null)
					{
						Sub.SetScale(60.0);
					}
					break;
				case 99:
					if (Sub != null)
					{
						Sub.SetScale(70.0);
					}
					break;
				case 100:
					if (Sub != null)
					{
						Sub.SetScale(80.0);
					}
					break;
				case 101:
					if (Sub != null)
					{
						Sub.SetScale(100.0);
					}
					break;
				case 140:
					if (_clip.Parent != null)
					{
						_clip.Parent.GotoAndStop("hide");
						if (mg_ag_Clip != null)
						{
							Goto(mg_ag_Clip.Child("art"), "still");
						}
						_clip.Parent.GotoAndStop("still");
					}
					break;
				}
			}
			else if ((_id >= 3 && _id <= 10) && _frame == 13)
			{
				EmitterBubbleEnd(_clip);
			}
			else if (_id == 12 && _frame == 2)
			{
				mg_ag_Emitter mg_ag_Emitter = Emitter(_clip);
				mg_ag_Emitter.BubbleEffect = true;
				mg_ag_Emitter.BubblesRemain = 7;
			}
			else if (_id == 22)
			{
				JawGears(_clip, _frame, false);
			}
			else if (_id == 23)
			{
				JawGears(_clip, _frame, true);
			}
		}

		private void Fluffy2Root(mg_ag_Clip _clip, int _frame)
		{
			mg_ag_Swimmer s = State<mg_ag_Swimmer>(_clip);
			if (_frame == 2)
			{
				_clip.OnEnterFrame = delegate(mg_ag_Clip c)
				{
					if (Ready())
					{
						Fluffy2Show(c, s);
					}
				};
			}
			else if (_frame == 3)
			{
				CameraLocked = false;
				s.DropTime = 100;
				_clip.OnEnterFrame = delegate(mg_ag_Clip c)
				{
					if (Ready())
					{
						SwimmerHidden(c, s, "fluffy", 48, 50, 0.1, false);
					}
				};
			}
		}

		private void Fluffy2Show(mg_ag_Clip _clip, mg_ag_Swimmer _s)
		{
			mg_ag_Clip mg_ag_Clip = Part(7);
			mg_ag_Part mg_ag_Part = (mg_ag_Clip != null) ? PartData(mg_ag_Clip) : null;
			if (_s.Pickup)
			{
				if (mg_ag_Clip != null)
				{
					mg_ag_Clip.GotoAndStop("fluffy");
				}
				_s.SwimState = "shake";
				_s.StateTimer = 48;
				_clip.GotoAndStop("hide");
				return;
			}
			if (Thread == 5 && !OnScreen(_clip.X, _clip.Y, _s.OffsetX, _s.OffsetY))
			{
				_clip.GotoAndStop("hide");
			}
			double num = Sub.X;
			double num2 = Sub.Y + 30.0;
			double x = _clip.X;
			double y = _clip.Y;
			double num3 = Round(num - x);
			double num4 = Round(num2 - y) * 2.0;
			double num5 = Round(Math.Sqrt(num3 * num3 + num4 * num4));
			if (num5 < 500.0 && mg_ag_Part != null && mg_ag_Part.Pickup)
			{
				CameraLocked = true;
				McXtarget = (_clip.X - 380.0) * -1.0;
				McYtarget = (_clip.Y - 240.0) * -1.0;
			}
			else
			{
				CameraLocked = false;
			}
			if (Math.Abs(num3) < 200.0 && Math.Abs(num4) < 450.0)
			{
				if (num5 < 60.0)
				{
					SetHits(x, y, num, num2);
					HurtPlayer();
				}
				if (Pickup)
				{
					double num6 = num + (Sub.Child("arm") != null ? Sub.Child("arm").X : 0.0) + (ArmClip() != null ? ArmClip().X : 0.0) - Sub.Rotation * 1.5;
					double num7 = num2 + ArmBaseY() + ArmYPos() + 20.0;
					double num8 = Round(num6 - x);
					double num9 = Round(num7 - y);
					if (Round(Math.Sqrt(num8 * num8 + num9 * num9)) < 20.0)
					{
						mg_ag_Clip mg_ag_Clip2 = Part(PartN);
						if (mg_ag_Clip2 != null && PartData(mg_ag_Clip2).Definition == "worm" && mg_ag_Clip != null)
						{
							mg_ag_Part.Definition = "fluffy";
							mg_ag_Clip.XScale = _clip.XScale;
							_s.Pickup = true;
							_clip.XScale = 100.0;
							Goto(_clip.Child("fluffy"), "still");
						}
						else
						{
							DropPickup();
						}
					}
				}
			}
			Pathfinding(_clip, _s);
		}

		private void SwimmerHidden(mg_ag_Clip _clip, mg_ag_Swimmer _s, string _child, int _shake, int _swim, double _force, bool _mullet)
		{
			if (!_s.IsAlive && !_mullet)
			{
				return;
			}
			mg_ag_Clip mg_ag_Clip = Part(7);
			mg_ag_Part mg_ag_Part = (mg_ag_Clip != null) ? PartData(mg_ag_Clip) : null;
			if (_s.Pickup)
			{
				if (_s.StateTimer > 0)
				{
					_s.StateTimer--;
				}
				else
				{
					if (_s.SwimState == "shake")
					{
						switch (Rand(4))
						{
						case 0:
							_s.SwimState = "up";
							break;
						case 1:
							_s.SwimState = "down";
							break;
						case 2:
							_s.SwimState = "left";
							break;
						default:
							_s.SwimState = "right";
							break;
						}
						_s.StateTimer = _swim;
					}
					else
					{
						_s.SwimState = "shake";
						_s.StateTimer = _shake;
					}
					if (mg_ag_Clip != null)
					{
						Goto(mg_ag_Clip.Child(_child), _s.SwimState);
					}
				}
				switch (_s.SwimState)
				{
				case "up":
					SpeedY -= _force;
					break;
				case "down":
					SpeedY += _force;
					break;
				case "left":
					SpeedX -= _force;
					Wallspin += _force;
					break;
				case "right":
					SpeedX += _force;
					Wallspin -= _force;
					break;
				}
				if (mg_ag_Part == null || mg_ag_Part.Pickup)
				{
					return;
				}
				if (mg_ag_Part.Collision)
				{
					_s.DropTime = 0;
				}
				if (_s.DropTime > 0)
				{
					_s.DropTime--;
					Goto(mg_ag_Clip.Child(_child), "fall");
					_s.StateTimer = 50;
					return;
				}
				_clip.SetPosition(mg_ag_Clip.X, mg_ag_Clip.Y);
				_clip.GotoAndStop(_mullet ? "runAway" : "show");
				_s.Pickup = false;
				mg_ag_Part.Definition = "worm";
				mg_ag_Part.PauseMode = true;
				mg_ag_Part.Activated = false;
				BaitHasWorm(true);
				mg_ag_Part.MotionY = 0.0;
				mg_ag_Part.MotionX = 0.0;
				mg_ag_Clip.SetPosition(-1000.0, -1000.0);
				mg_ag_Clip.GotoAndStop("worm");
				Goto(mg_ag_Clip.Child("art"), "hide");
			}
			else if (_mullet)
			{
				if (Thread == 5 && OnScreen(_clip.X, _clip.Y, _s.OffsetX, _s.OffsetY))
				{
					_clip.GotoAndStop("show");
				}
			}
			else
			{
				double num = _clip.X + Mc.X;
				if (num < 800.0 + _s.OffsetX && num > -40.0 - _s.OffsetX)
				{
					double num2 = _clip.Y + Mc.Y;
					if (num2 < 520.0 + _s.OffsetY && num2 > -40.0 - _s.OffsetY)
					{
						_clip.GotoAndStop("show");
					}
				}
				Pathfinding(_clip, _s);
			}
		}

		private void Pathfinding(mg_ag_Clip _clip, mg_ag_Swimmer _s)
		{
			if (_s.DestinationComplete)
			{
				_s.DestinationComplete = false;
				int lastDestinationN = _s.LastDestinationN;
				int destinationN = _s.DestinationN;
				_s.LastDestinationN = _s.DestinationN;
				int num = -1;
				switch (lastDestinationN * 10 + destinationN)
				{
				case 12:
					num = 3;
					break;
				case 16:
					num = 5;
					break;
				case 17:
					num = 4;
					break;
				case 21:
					num = ((Rand(2) == 1) ? 6 : 7);
					break;
				case 23:
					num = 4;
					break;
				case 32:
					num = 1;
					break;
				case 34:
					num = ((Rand(2) == 1) ? 5 : 7);
					break;
				case 43:
					num = 2;
					break;
				case 45:
					num = 6;
					break;
				case 47:
					num = 1;
					break;
				case 54:
					num = 3;
					break;
				case 56:
					num = 1;
					break;
				case 65:
					num = 4;
					break;
				case 61:
					num = ((Rand(2) == 1) ? 2 : 7);
					break;
				case 71:
					num = ((Rand(2) == 1) ? 2 : 6);
					break;
				case 74:
					num = ((Rand(2) == 1) ? 3 : 5);
					break;
				}
				if (num < 0)
				{
					_s.LastDestinationN = lastDestinationN;
				}
				else
				{
					_s.DestinationN = num;
				}
				switch (_s.DestinationN)
				{
				case 1:
					_s.DX = 1235.0;
					_s.DY = 1650.0;
					break;
				case 2:
					_s.DX = 1685.0;
					_s.DY = 1720.0;
					break;
				case 3:
					_s.DX = 1754.0;
					_s.DY = 1165.0;
					break;
				case 4:
					_s.DX = 1335.0;
					_s.DY = 1058.0;
					break;
				case 5:
					_s.DX = 790.0;
					_s.DY = 854.0;
					break;
				case 6:
					_s.DX = 755.0;
					_s.DY = 1798.0;
					break;
				case 7:
					_s.DX = 1240.0;
					_s.DY = 1198.0;
					break;
				}
			}
			else
			{
				double num2 = Round(_s.DX - _clip.X);
				double num3 = Round(_s.DY - _clip.Y);
				double num4 = Round(Math.Sqrt(num2 * num2 + num3 * num3));
				if (num4 < 100.0)
				{
					_s.DestinationComplete = true;
				}
				else
				{
					if (_clip.X > _s.DX)
					{
						_s.MotionX -= 0.6;
						if (_s.MotionX < -2.0 && _clip.XScale == 100.0)
						{
							Goto(_clip.Child("fluffy"), "turn");
						}
					}
					else
					{
						_s.MotionX += 0.6;
						if (_s.MotionX > 2.0 && _clip.XScale == -100.0)
						{
							Goto(_clip.Child("fluffy"), "turn");
						}
					}
					if (_clip.Y > _s.DY)
					{
						_s.MotionY -= 0.6;
					}
					else
					{
						_s.MotionY += 0.6;
					}
				}
			}
			_s.MotionX *= 0.9;
			_s.MotionY *= 0.9;
			_clip.SetPosition(_clip.X + _s.MotionX, _clip.Y + _s.MotionY);
			_clip.Rotation = _s.MotionY * 2.0;
		}

		private void Mullet2Root(mg_ag_Clip _clip, int _frame)
		{
			mg_ag_Swimmer s = State<mg_ag_Swimmer>(_clip);
			if (_frame == 1)
			{
				s.OffsetX = 100.0;
				s.OffsetY = 100.0;
				s.Pickup = false;
			}
			else if (_frame == 2)
			{
				_clip.OnEnterFrame = delegate(mg_ag_Clip c)
				{
					if (Ready())
					{
						Mullet2Show(c, s);
					}
				};
			}
			else if (_frame == 3)
			{
				s.DropTime = 100;
				_clip.OnEnterFrame = delegate(mg_ag_Clip c)
				{
					if (Ready())
					{
						SwimmerHidden(c, s, "mullet", 80, 25, 0.25, true);
					}
				};
			}
			else if (_frame == 4)
			{
				_clip.OnEnterFrame = delegate(mg_ag_Clip c)
				{
					if (!Ready())
					{
						return;
					}
					c.X -= 20.0;
					if (Thread == 5 && !OnScreen(c.X, c.Y, s.OffsetX, s.OffsetY))
					{
						RemoveCreature("bait");
						RemoveCreature("fluffy");
						mg_ag_Clip mg_ag_Clip = Part(7);
						if (mg_ag_Clip != null)
						{
							PartData(mg_ag_Clip).Removed = true;
							mg_ag_Clip.Remove();
						}
						c.Remove();
					}
				};
			}
		}

		private void Mullet2Show(mg_ag_Clip _clip, mg_ag_Swimmer _s)
		{
			mg_ag_Clip mg_ag_Clip = Part(7);
			if (_s.Pickup)
			{
				if (mg_ag_Clip != null)
				{
					mg_ag_Clip.GotoAndStop("mullet");
				}
				_s.SwimState = "shake";
				_s.StateTimer = 48;
				_clip.GotoAndStop("hide");
				return;
			}
			mg_ag_Clip mg_ag_Clip2 = _clip.Child("mullet");
			mg_ag_Clip mg_ag_Clip3 = (mg_ag_Clip2 != null) ? mg_ag_Clip2.Child("mullet") : null;
			double num = (mg_ag_Clip3 != null) ? mg_ag_Clip3.X : 0.0;
			double num2 = (mg_ag_Clip3 != null) ? mg_ag_Clip3.Y : 0.0;
			if (Thread == 5 && !OnScreen(_clip.X + num, _clip.Y + num2, _s.OffsetX, _s.OffsetY))
			{
				_clip.GotoAndStop("hide");
			}
			double num3 = Sub.X;
			double num4 = Sub.Y + 30.0;
			double num5 = _clip.X + num;
			double num6 = _clip.Y + num2;
			double num7 = Round(num3 - num5);
			double num8 = Round(num4 - num6) * 2.0;
			double num9 = Round(Math.Sqrt(num7 * num7 + num8 * num8));
			if (!(Math.Abs(num7) < 200.0) || !(Math.Abs(num8) < 450.0))
			{
				return;
			}
			if (num9 < 100.0)
			{
				SetHits(num5, num6, num3, num4);
				HurtPlayer();
			}
			if (!Pickup)
			{
				return;
			}
			double num10 = num3 + (Sub.Child("arm") != null ? Sub.Child("arm").X : 0.0) + (ArmClip() != null ? ArmClip().X : 0.0) - Sub.Rotation * 1.5;
			double num11 = num4 + ArmBaseY() + ArmYPos();
			double num12 = Round(num10 - num5);
			double num13 = Round(num11 - num6);
			if (Round(Math.Sqrt(num12 * num12 + num13 * num13)) < 100.0)
			{
				mg_ag_Clip mg_ag_Clip4 = Part(PartN);
				if (mg_ag_Clip4 != null && PartData(mg_ag_Clip4).Definition == "fluffy")
				{
					_s.Pickup = true;
					mg_ag_Clip mg_ag_Clip5 = Creature("bait");
					if (mg_ag_Clip5 != null)
					{
						State<mg_ag_Bait>(mg_ag_Clip5).IsAlive = false;
					}
					mg_ag_Clip mg_ag_Clip6 = Creature("fluffy");
					if (mg_ag_Clip6 != null)
					{
						State<mg_ag_Swimmer>(mg_ag_Clip6).IsAlive = false;
					}
				}
				else
				{
					DropPickup();
				}
			}
		}

		private void ShippartL2Root(mg_ag_Clip _clip, int _frame)
		{
			mg_ag_Part mg_ag_Part = PartData(_clip);
			switch (_frame)
			{
			case 1:
				mg_ag_Part.DisplayTxt = Text("pickup_creamsoda");
				mg_ag_Part.Appraise = 25;
				mg_ag_Part.Gravity = 0.02;
				ResetPartMotion(mg_ag_Part);
				_clip.OnEnterFrame = CreamSodaTick;
				break;
			case 2:
				mg_ag_Part.DisplayTxt = Text("pickup_amethyst");
				mg_ag_Part.Appraise = 50;
				mg_ag_Part.Gravity = 0.01;
				ResetPartMotion(mg_ag_Part);
				break;
			case 3:
				mg_ag_Part.DisplayTxt = Text("pickup_bait");
				mg_ag_Part.Appraise = 1;
				mg_ag_Part.Gravity = 0.001;
				ResetPartMotion(mg_ag_Part);
				_clip.OnEnterFrame = delegate(mg_ag_Clip c)
				{
					mg_ag_Part mg_ag_Part2 = PartData(c);
					if (!mg_ag_Part2.PauseMode)
					{
						mg_ag_Part2.Activated = true;
					}
					else if (mg_ag_Part2.Activated)
					{
						mg_ag_Part2.Activated = false;
						Goto(c.Child("art"), "reset");
						BaitHasWorm(true);
					}
				};
				break;
			case 4:
				mg_ag_Part.Appraise = 35;
				break;
			case 5:
				mg_ag_Part.Appraise = 100;
				break;
			}
		}

		private static void ResetPartMotion(mg_ag_Part _part)
		{
			_part.Pickup = false;
			_part.MotionY = 0.0;
			_part.MotionX = 0.0;
			_part.OffsetX = 0.0;
			_part.OffsetY = 0.0;
		}

		private void CreamSodaTick(mg_ag_Clip _clip)
		{
			if (!Ready() || Thread != 5)
			{
				return;
			}
			mg_ag_Part mg_ag_Part = PartData(_clip);
			if (mg_ag_Part.MotionX > 0.0)
			{
				mg_ag_Clip mg_ag_Clip = Mc.Child("door1");
				if (mg_ag_Clip != null && Foilage(mg_ag_Clip).Blocked && _clip.X > 1815.0)
				{
					double num = Round(1825.0 - _clip.X);
					double num2 = Round(1765.0 - _clip.Y);
					if (Round(Math.Sqrt(num * num + num2 * num2)) < 140.0)
					{
						mg_ag_Part.MotionX = Math.Abs(mg_ag_Part.MotionX) * -1.0;
						mg_ag_Part.Pickup = false;
					}
				}
			}
			else if (mg_ag_Part.MotionX < 0.0)
			{
				mg_ag_Clip mg_ag_Clip2 = Mc.Child("door4");
				if (mg_ag_Clip2 != null && Foilage(mg_ag_Clip2).Blocked && _clip.X < 610.0)
				{
					double num3 = Round(600.0 - _clip.X);
					double num4 = Round(1200.0 - _clip.Y);
					if (Round(Math.Sqrt(num3 * num3 + num4 * num4)) < 140.0)
					{
						mg_ag_Part.MotionX = Math.Abs(mg_ag_Part.MotionX) * 2.0;
						mg_ag_Part.Pickup = false;
					}
				}
			}
			if (mg_ag_Part.MotionY > 0.0)
			{
				mg_ag_Clip mg_ag_Clip3 = Mc.Child("door2");
				if (mg_ag_Clip3 != null && Foilage(mg_ag_Clip3).Blocked && _clip.Y > 1970.0)
				{
					double num5 = Round(990.0 - _clip.X);
					double num6 = Round(1970.0 - _clip.Y);
					if (Round(Math.Sqrt(num5 * num5 + num6 * num6)) < 300.0)
					{
						mg_ag_Part.MotionY = Math.Abs(mg_ag_Part.MotionX) * -2.0;
						mg_ag_Part.MotionX += Rand(6) - 3;
						mg_ag_Part.Pickup = false;
					}
				}
			}
		}

		private void ShippartL2Nested(mg_ag_Clip _clip, int _id, int _frame)
		{
			mg_ag_Clip parent = _clip.Parent;
			switch (_id)
			{
			case 56:
				if (_frame == 25 && parent != null && parent.Parent != null)
				{
					parent.Parent.XScale = 100.0;
					parent.GotoAndStop("shake");
				}
				break;
			case 154:
				if (_frame == 29 && parent != null && parent.Parent != null)
				{
					parent.Parent.XScale = 100.0;
					parent.GotoAndStop("shake");
				}
				break;
			case 123:
				if (_frame == 19 && parent != null)
				{
					_clip.Stop();
					parent.GotoAndStop("normal");
				}
				break;
			case 31:
				if (_frame == 7 && parent != null)
				{
					parent.GotoAndStop("still");
				}
				break;
			case 17:
				if (_frame == 17 && parent != null)
				{
					parent.GotoAndStop("still");
				}
				break;
			case 36:
				if (_frame == 7 && parent != null)
				{
					parent.GotoAndStop("show");
				}
				break;
			case 20:
				if (_frame == 1)
				{
					_clip.Visible = false;
				}
				break;
			case 18:
				if (_frame == 3)
				{
					_clip.Stop();
					if (parent != null && PartData(parent).Collected)
					{
						ShipPartCollectedState();
						PartData(parent).Removed = true;
						parent.Remove();
					}
				}
				break;
			case 32:
				if (_frame == 2)
				{
					_clip.Stop();
					if (parent != null)
					{
						mg_ag_Part mg_ag_Part = PartData(parent);
						if (!mg_ag_Part.TrapSet)
						{
							mg_ag_Part.TrapSet = true;
							mg_ag_Clip mg_ag_Clip = Creature("grandpuffy");
							if (mg_ag_Clip != null)
							{
								State<mg_ag_Grand>(mg_ag_Clip).Passed = true;
							}
						}
					}
				}
				break;
			case 45:
				if (_frame == 5)
				{
					_clip.Stop();
					if (parent != null)
					{
						parent.SetPosition(-1000.0, -1000.0);
						mg_ag_Part mg_ag_Part2 = PartData(parent);
						mg_ag_Part2.MotionY = 0.0;
						mg_ag_Part2.MotionX = 0.0;
						mg_ag_Part2.Activated = false;
						mg_ag_Part2.PauseMode = true;
					}
					mg_ag_Bait mg_ag_Bait = BaitState();
					if (mg_ag_Bait != null)
					{
						mg_ag_Bait.HasWorm = true;
						mg_ag_Bait.WormHasGrip = true;
					}
				}
				else if (_frame == 3)
				{
					_clip.Stop();
					mg_ag_Clip mg_ag_Clip2 = Creature("bait");
					if (mg_ag_Clip2 != null)
					{
						mg_ag_Bait mg_ag_Bait2 = State<mg_ag_Bait>(mg_ag_Clip2);
						mg_ag_Clip mg_ag_Clip3 = mg_ag_Clip2.Child("worm");
						if (mg_ag_Clip3 != null)
						{
							mg_ag_Clip3.Y = 0.0;
							mg_ag_Clip3.GotoAndStop("climb");
						}
						mg_ag_Bait2.WormHasGrip = true;
					}
				}
				break;
			case 44:
				if (_frame == 11)
				{
					_clip.Stop();
					mg_ag_Clip mg_ag_Clip4 = (parent != null) ? parent.Parent : null;
					if (mg_ag_Clip4 != null)
					{
						mg_ag_Clip4.SetPosition(-1000.0, -1000.0);
					}
				}
				break;
			}
		}

		private void ShipPartCollectedState()
		{
			Goto(BgMc != null ? BgMc.Find("seaGradient.sea") : null, PartsFound + 1);
			string[] array = new string[30]
			{
				"door1", "door2", "door3", "door4", "starfish1", "starfish2", "starfish3", "starfish4", "starfish5", "starfish6",
				"shellfish1", "shellfish2", "shellfish3", "shellfish4", "shellfish5", "shellfish6", "seaweed1", "seaweed2", "seaweed3", "seaweed4",
				"anemones1", "anemones2", "anemones3", "anemones4", "coral1", "coral2", null, null, null, null
			};
			foreach (string text in array)
			{
				if (text != null)
				{
					mg_ag_Clip mg_ag_Clip = Mc.Child(text);
					if (mg_ag_Clip != null)
					{
						mg_ag_Foilage mg_ag_Foilage = Foilage(mg_ag_Clip);
						mg_ag_Foilage.NewStateN = PartsFound + 1;
						mg_ag_Foilage.StateN = PartsFound;
					}
				}
			}
		}

		private void BaitRoot(mg_ag_Clip _clip, int _frame)
		{
			mg_ag_Bait b = State<mg_ag_Bait>(_clip);
			if (_frame == 2)
			{
				_clip.OnEnterFrame = delegate(mg_ag_Clip c)
				{
					if (Ready())
					{
						BaitShow(c, b);
					}
				};
			}
			else if (_frame == 3)
			{
				_clip.OnEnterFrame = delegate(mg_ag_Clip c)
				{
					if (Ready() && b.IsAlive && Thread == 5 && OnScreen(c.X, c.Y, 0.0, 0.0))
					{
						c.GotoAndStop("show");
					}
				};
			}
		}

		private void BaitShow(mg_ag_Clip _clip, mg_ag_Bait _b)
		{
			mg_ag_Clip mg_ag_Clip = _clip.Child("worm");
			double num = (mg_ag_Clip != null) ? mg_ag_Clip.X : 0.0;
			double num2 = (mg_ag_Clip != null) ? mg_ag_Clip.Y : 0.0;
			if (Thread == 5)
			{
				bool flag = OnScreen(_clip.X, _clip.Y, 0.0, 0.0) || OnScreen(_clip.X + num + 100.0, _clip.Y + num2, 0.0, 0.0);
				if (!flag)
				{
					_clip.GotoAndStop("hide");
				}
				else
				{
					double num3 = Round(Sub.X - (_clip.X + num));
					double num4 = Round(Sub.Y + 30.0 - (_clip.Y + num2));
					_b.Dist = Round(Math.Sqrt(num3 * num3 + num4 * num4));
				}
			}
			mg_ag_Clip = _clip.Child("worm");
			if (mg_ag_Clip == null)
			{
				return;
			}
			if (_b.HasWorm)
			{
				if (_b.WormHasGrip)
				{
					if (_b.Dist < 300.0 && TotalHits > 0)
					{
						_b.WormMotionY += 10.0;
					}
					if (mg_ag_Clip.Y > 75.0)
					{
						_b.WormHasGrip = false;
						mg_ag_Clip.GotoAndStop("fall");
					}
					else if (mg_ag_Clip.Y > 0.0)
					{
						_b.WormMotionY -= 0.4;
						mg_ag_Clip.GotoAndStop("climb");
					}
				}
				else
				{
					_b.WormMotionY += 2.0;
				}
				_b.WormMotionY *= 0.8;
				mg_ag_Clip.Y += _b.WormMotionY;
				if (mg_ag_Clip.Y < 0.0)
				{
					mg_ag_Clip.Y = 0.0;
				}
				else if (mg_ag_Clip.Y > 400.0)
				{
					_b.WormMotionY = 0.0;
					_b.HasWorm = false;
				}
			}
			if (!_b.HasWorm && !_b.WormHasGrip)
			{
				mg_ag_Clip.GotoAndStop("walk");
				mg_ag_Clip.Y = 400.0;
				mg_ag_Clip mg_ag_Clip2 = Part(7);
				mg_ag_Clip mg_ag_Clip3 = mg_ag_Clip.Find("art.art");
				if (mg_ag_Clip2 != null)
				{
					mg_ag_Clip2.SetPosition(_clip.X + mg_ag_Clip.X + ((mg_ag_Clip3 != null) ? mg_ag_Clip3.X : 0.0), _clip.Y + mg_ag_Clip.Y + ((mg_ag_Clip3 != null) ? mg_ag_Clip3.Y : 0.0));
				}
			}
		}

		private void CrabRoot(mg_ag_Clip _clip, int _frame)
		{
			if (_clip.Name == "crabbyhouse")
			{
				return;
			}
			mg_ag_Crab c = State<mg_ag_Crab>(_clip);
			if (_frame == 1)
			{
				c.GroundX = _clip.X;
				c.GroundY = _clip.Y;
				c.MotionX = 0.0;
				c.MotionY = 0.0;
				c.Carry = false;
				mg_ag_Clip mg_ag_Clip = Creature("treasurepile");
				c.TreasureX = (mg_ag_Clip != null) ? mg_ag_Clip.X : 0.0;
				c.DecisionMade = 0;
				c.CrabSpeed = 4.0;
			}
			else if (_frame == 4)
			{
				_clip.OnEnterFrame = delegate(mg_ag_Clip cl)
				{
					if (Ready())
					{
						CrabShow(cl, c);
					}
				};
			}
			else if (_frame == 5)
			{
				CameraLocked = false;
				_clip.OnEnterFrame = delegate(mg_ag_Clip cl)
				{
					if (!Ready())
					{
						return;
					}
					if (Thread == 5 && Sub.Y > 2000.0)
					{
						double _dx;
						double _dy;
						if (SubDist(cl.X, cl.Y, 1.0, out _dx, out _dy) < 900.0)
						{
							Goto(Creature("crabbyhouse"), "house");
							cl.GotoAndStop("show");
						}
					}
					if (c.DecisionMade == -1)
					{
						RemoveCreature("crabbyhouse");
						cl.Remove();
					}
				};
			}
		}

		private void CrabShow(mg_ag_Clip _clip, mg_ag_Crab _c)
		{
			mg_ag_Clip mg_ag_Clip = _clip.Child("crabby");
			mg_ag_Clip mg_ag_Clip2 = Creature("treasurepile");
			mg_ag_Treasure mg_ag_Treasure = (mg_ag_Clip2 != null) ? State<mg_ag_Treasure>(mg_ag_Clip2) : null;
			if (Thread == 5)
			{
				double _dx;
				double _dy;
				double num = SubDist(_clip.X, _clip.Y, 1.0, out _dx, out _dy);
				if (num > 900.0)
				{
					if (_c.DecisionMade == 1)
					{
						_c.DecisionMade = 0;
					}
					_c.Objective = "chill";
					_clip.X = _c.GroundX;
					if (_c.Carry)
					{
						_c.Carry = false;
						_c.Gold = (_c.Gold < 0) ? 10 : (_c.Gold + 10);
					}
					Goto(mg_ag_Clip, "still");
					Goto(Creature("crabbyhouse"), "househide");
					_clip.GotoAndStop("hide");
					return;
				}
				if (Sub.Y > 2300.0 && _c.DecisionMade != -1)
				{
					CameraLocked = true;
					McXtarget = (_clip.X - 180.0) * -1.0;
					McYtarget = (_clip.Y - 240.0) * -1.0;
				}
				else
				{
					CameraLocked = false;
				}
				if (_c.DecisionMade == 0)
				{
					if (mg_ag_Treasure != null && mg_ag_Treasure.Mass > 1)
					{
						_c.Objective = (_clip.X >= _c.TreasureX) ? "pickuptreasure" : "walktotreasure";
						_c.DecisionMade = 1;
					}
					else if (_c.Objective == "walktotreasure")
					{
						_c.Objective = "shocked";
						_c.DecisionMade = 1;
					}
					else if (_c.Gold >= 100)
					{
						_clip.X = _c.GroundX;
						_c.Objective = "win";
						_c.DecisionMade = 1;
					}
					else
					{
						_clip.X = _c.GroundX;
						_c.Objective = "fail";
						_c.DecisionMade = 1;
					}
				}
			}
			if (_c.DecisionMade == 1)
			{
				switch (_c.Objective)
				{
				case "walktotreasure":
					if (_clip.X < _c.TreasureX)
					{
						if (_c.MotionX < _c.CrabSpeed)
						{
							_c.MotionX += _c.CrabSpeed / 4.0;
						}
						Goto(mg_ag_Clip, "walk");
					}
					else
					{
						_c.DecisionMade = 0;
					}
					break;
				case "pickuptreasure":
					Goto(mg_ag_Clip, "pickup");
					break;
				case "carrytreasure":
					if (_clip.X > _c.GroundX)
					{
						if (_c.MotionX > _c.CrabSpeed * -1.0)
						{
							_c.MotionX -= _c.CrabSpeed / 4.0;
						}
						Goto(mg_ag_Clip, "carry");
					}
					else
					{
						Goto(mg_ag_Clip, "still");
						_c.DecisionMade = 0;
						_c.Carry = false;
						_c.CrabSpeed += 1.0;
						_c.Gold = (_c.Gold < 0) ? 10 : (_c.Gold + 10);
					}
					break;
				case "shocked":
					Goto(mg_ag_Clip, "shocked");
					break;
				case "startled":
					Goto(mg_ag_Clip, "startled");
					break;
				case "run":
					if (_clip.X > _c.GroundX)
					{
						if (_c.MotionX > -8.0)
						{
							_c.MotionX -= 2.0;
						}
						Goto(mg_ag_Clip, "run");
					}
					else
					{
						Goto(mg_ag_Clip, "still");
						_c.DecisionMade = 0;
					}
					break;
				case "gohome":
					if (_clip.X > _c.GroundX)
					{
						if (_c.MotionX > -4.0)
						{
							_c.MotionX -= 1.0;
						}
						Goto(mg_ag_Clip, "walk");
					}
					else
					{
						Goto(mg_ag_Clip, "still");
						_c.DecisionMade = 0;
					}
					break;
				case "done":
					Goto(mg_ag_Clip, "done");
					break;
				case "fail":
					Goto(mg_ag_Clip, "fail");
					_c.DecisionMade = 1;
					break;
				case "win":
					Goto(mg_ag_Clip, "win");
					_c.DecisionMade = 1;
					break;
				}
			}
			if (_clip.Removed)
			{
				return;
			}
			if (_clip.X < _c.GroundX)
			{
				_clip.X = _c.GroundX;
			}
			_c.MotionX *= 0.8;
			_c.MotionY *= 0.8;
			_clip.SetPosition(_clip.X + _c.MotionX, _clip.Y + _c.MotionY);
			if (!_c.Carry || Pickup || PickupSmall || !(ArmYPos() > ArmGround) || ClawOpen)
			{
				return;
			}
			double num2 = ClawX();
			double num3 = Sub.Y + 30.0 + ArmBaseY() + ArmYPos();
			double num4 = (_c.Objective == "win") ? (_clip.X + 170.0) : _clip.X;
			double num5 = _clip.Y - 60.0;
			double num6 = Round(num2 - num4);
			double num7 = Round(num3 - num5);
			if (Round(Math.Sqrt(num6 * num6 + num7 * num7)) < 20.0)
			{
				if (_c.Objective == "win")
				{
					AttachSmallItem("emerald");
					_c.Carry = false;
					_c.Objective = "done";
					_c.DecisionMade = 1;
					_c.Finished = true;
				}
				else
				{
					AttachSmallItem("change");
					_c.Carry = false;
					_c.Objective = "startled";
					_c.DecisionMade = 1;
					_c.CrabSpeed += 1.0;
				}
			}
		}

		private mg_ag_Crab CrabFromNested(mg_ag_Clip _clip)
		{
			mg_ag_Clip mg_ag_Clip = ClamRoot(_clip, 2);
			return (mg_ag_Clip != null) ? (mg_ag_Clip.Data as mg_ag_Crab) : null;
		}

		private void CrabNested(mg_ag_Clip _clip, int _id, int _frame)
		{
			mg_ag_Crab mg_ag_Crab = CrabFromNested(_clip);
			if (mg_ag_Crab == null)
			{
				return;
			}
			switch (_id)
			{
			case 127:
				if (_frame == 115)
				{
					_clip.Stop();
					mg_ag_Crab.Carry = true;
				}
				break;
			case 139:
			case 66:
				if ((_id == 139 && _frame == 32) || (_id == 66 && _frame == 99))
				{
					_clip.Stop();
					mg_ag_Crab.DecisionMade = -1;
				}
				break;
			case 133:
			case 60:
				if ((_id == 133 && _frame == 80) || (_id == 60 && _frame == 126))
				{
					_clip.Stop();
					mg_ag_Crab.Objective = "run";
					mg_ag_Crab.DecisionMade = 1;
				}
				break;
			case 50:
				if (_frame == 20)
				{
					_clip.Stop();
					mg_ag_Crab.Objective = "carrytreasure";
					mg_ag_Crab.DecisionMade = 1;
				}
				else if (_frame == 11)
				{
					mg_ag_Clip mg_ag_Clip = Creature("treasurepile");
					mg_ag_Treasure mg_ag_Treasure = (mg_ag_Clip != null) ? State<mg_ag_Treasure>(mg_ag_Clip) : null;
					if (mg_ag_Treasure != null && mg_ag_Treasure.Mass > 1)
					{
						mg_ag_Treasure.Mass -= 10;
						Goto(mg_ag_Clip.Child("art"), mg_ag_Treasure.Mass);
						mg_ag_Crab.Carry = true;
					}
					else
					{
						_clip.Stop();
						mg_ag_Crab.Objective = "shocked";
						mg_ag_Crab.DecisionMade = 1;
					}
				}
				break;
			}
		}

		private void FoilageRoot(mg_ag_Clip _clip, int _frame)
		{
			mg_ag_Foilage f = Foilage(_clip);
			if (_frame == 1)
			{
				f.Wobble = false;
				f.Blocked = true;
			}
			else if (_frame == 2)
			{
				mg_ag_Clip mg_ag_Clip = _clip.Child("art");
				if (mg_ag_Clip != null)
				{
					mg_ag_Clip.GotoAndStop(f.PlantType);
					f.OffsetX = mg_ag_Clip.Width;
					f.OffsetY = mg_ag_Clip.Height;
					ApplyPlantBehaviour(mg_ag_Clip, f);
					mg_ag_Clip mg_ag_Clip2 = mg_ag_Clip.Child("art");
					if (mg_ag_Clip2 != null)
					{
						mg_ag_Clip2.GotoAndStop(f.StateN);
						mg_ag_Clip2 = mg_ag_Clip.Child("art");
						if (mg_ag_Clip2 != null)
						{
							Goto(mg_ag_Clip2.Child("art"), "end");
							Goto(mg_ag_Clip2.Child("art2"), "end");
							Goto(mg_ag_Clip2.Child("art3"), "end");
							Goto(mg_ag_Clip2.Child("art4"), "end");
						}
					}
				}
				_clip.OnEnterFrame = delegate(mg_ag_Clip c)
				{
					if (Ready())
					{
						FoilageShow(c, f);
					}
				};
			}
			else if (_frame == 3)
			{
				_clip.OnEnterFrame = delegate(mg_ag_Clip c)
				{
					if (Ready() && Thread == f.Thread && OnScreen(c.X + (c.Parent != null ? 0.0 : 0.0), c.Y, f.OffsetX, f.OffsetY))
					{
						c.GotoAndStop("show");
					}
				};
			}
		}

		private void ApplyPlantBehaviour(mg_ag_Clip _art, mg_ag_Foilage _f)
		{
			_f.BehaviourDirect = null;
			switch (_f.PlantType)
			{
			case 6:
				_f.MyRadius = 100.0;
				_f.BehaviourDirect = "up";
				break;
			case 7:
				_f.MyRadius = 180.0;
				_f.BehaviourDirect = "right";
				break;
			case 8:
				_f.MyRadius = 140.0;
				_f.BehaviourDirect = "left";
				break;
			case 9:
				_f.MyRadius = 200.0;
				_f.BehaviourDirect = "down";
				break;
			case 11:
				_f.OffsetX = 1000.0;
				_f.OffsetY = 1000.0;
				break;
			}
		}

		private void FoilageShow(mg_ag_Clip _clip, mg_ag_Foilage _f)
		{
			if (Thread == _f.Thread)
			{
				bool flag = OnScreen(_clip.X, _clip.Y, _f.OffsetX, _f.OffsetY);
				double num = _clip.X + Mc.X;
				double num2 = _clip.Y + Mc.Y;
				if (!flag)
				{
					_clip.GotoAndStop("hide");
					return;
				}
				if (num < 700.0 && num > 90.0 && num2 < 420.0 && num2 > 90.0)
				{
					_f.SubX = Sub.X;
					_f.SubY = Sub.Y + 30.0;
					_f.ThisX = _clip.X;
					_f.ThisY = _clip.Y;
					double num3 = Round(_f.SubX - _f.ThisX);
					double num4 = Round(_f.SubY - _f.ThisY);
					_f.Dist = Round(Math.Sqrt(num3 * num3 + num4 * num4));
					if (_f.StateN < _f.NewStateN)
					{
						_f.StateN = _f.NewStateN;
					}
					SpecificBehaviour(_clip, _f);
					mg_ag_Clip mg_ag_Clip = _clip.Find("art.art");
					if (mg_ag_Clip != null)
					{
						mg_ag_Clip.GotoAndStop(_f.StateN);
					}
				}
			}
			if (!_f.Wobble)
			{
				return;
			}
			if (_clip.XScale > 101.0)
			{
				_f.WobbleX -= 2.0;
			}
			else if (_clip.XScale < 99.0)
			{
				_f.WobbleX += 2.0;
			}
			else
			{
				_f.WobbleX = 0.0;
				_clip.XScale = 100.0;
			}
			if (_clip.YScale > 101.0)
			{
				_f.WobbleY -= 2.0;
			}
			else if (_clip.YScale < 99.0)
			{
				_f.WobbleY += 2.0;
			}
			else
			{
				_f.WobbleY = 0.0;
				_clip.YScale = 100.0;
			}
			if (_clip.YScale == 100.0 && _clip.XScale == 100.0)
			{
				_f.Wobble = false;
				return;
			}
			_f.WobbleX *= 0.9;
			_f.WobbleY *= 0.9;
			_clip.XScale += _f.WobbleX;
			_clip.YScale += _f.WobbleY;
		}

		private void SpecificBehaviour(mg_ag_Clip _clip, mg_ag_Foilage _f)
		{
			if (_f.BehaviourDirect == null || !(_f.Dist < _f.MyRadius) || !_f.Blocked)
			{
				return;
			}
			switch (_f.BehaviourDirect)
			{
			case "up":
				if (Sub.Y > _clip.Y - 50.0)
				{
					_f.HardEmpact = SpeedY > 1.0;
					_f.Direct = "up";
					Bounce(_clip, _f);
				}
				break;
			case "right":
				if (Sub.X < _clip.X + 100.0)
				{
					_f.HardEmpact = SpeedX < -1.0;
					_f.Direct = "right";
					Bounce(_clip, _f);
				}
				break;
			case "left":
				if (Sub.X > _clip.X - 50.0)
				{
					_f.HardEmpact = SpeedX > 1.0;
					_f.Direct = "left";
					Bounce(_clip, _f);
				}
				break;
			case "down":
				if (Sub.Y < _clip.Y - 20.0)
				{
					_f.HardEmpact = SpeedY < -1.0;
					_f.Direct = "down";
					Bounce(_clip, _f);
					Sub.Y += 10.0;
				}
				break;
			}
		}

		private void Bounce(mg_ag_Clip _clip, mg_ag_Foilage _f)
		{
			double y = _f.SubY - _f.ThisY;
			double x = _f.SubX - _f.ThisX;
			double num = Round(Math.Atan2(y, x) / Math.PI * 180.0);
			switch (_f.Direct)
			{
			case "up":
				SpeedY = Math.Sin(num * DEG) * 7.0;
				if (SpeedY > -5.0)
				{
					SpeedY = -5.0;
				}
				break;
			case "down":
				SpeedY = Math.Sin(num * DEG) * 7.0;
				if (SpeedY < 5.0)
				{
					SpeedY = 5.0;
				}
				break;
			case "left":
				SpeedX = Math.Cos(num * DEG) * 7.0;
				if (SpeedX > -5.0)
				{
					SpeedX = -5.0;
				}
				break;
			case "right":
				SpeedX = Math.Cos(num * DEG) * 7.0;
				if (SpeedX < 5.0)
				{
					SpeedX = 5.0;
				}
				break;
			default:
				SpeedX = Math.Cos(num * DEG) * 7.0;
				SpeedY = Math.Sin(num * DEG) * 7.0;
				break;
			}
			if (!_f.Wobble && _f.HardEmpact)
			{
				_f.Wobble = true;
				_f.WobbleX = Math.Abs(SpeedY);
				_f.WobbleY = Math.Abs(SpeedX);
				if (_f.WobbleX > _f.WobbleY)
				{
					_f.WobbleY *= -1.0;
				}
				else if (_f.WobbleY > _f.WobbleX)
				{
					_f.WobbleX *= -1.0;
				}
				_clip.XScale += _f.WobbleX;
				_clip.YScale += _f.WobbleY;
			}
		}

		private mg_ag_Clip PlantRoot(mg_ag_Clip _clip, int _levels)
		{
			return ClamRoot(_clip, _levels);
		}

		private void FoilageNested(mg_ag_Clip _clip, int _id, int _frame)
		{
			switch (_id)
			{
			case 356:
			case 313:
			case 397:
			case 378:
			{
				int num = (_id == 356) ? 5 : ((_id == 313) ? 6 : ((_id == 397) ? 3 : 4));
				if (_frame == num)
				{
					mg_ag_Clip mg_ag_Clip = PlantRoot(_clip, 2);
					if (mg_ag_Clip != null && mg_ag_Clip.Data is mg_ag_Foilage)
					{
						((mg_ag_Foilage)mg_ag_Clip.Data).Blocked = false;
					}
				}
				break;
			}
			case 498:
			{
				mg_ag_Clip mg_ag_Clip2 = PlantRoot(_clip, 3);
				mg_ag_Foilage mg_ag_Foilage = (mg_ag_Clip2 != null) ? (mg_ag_Clip2.Data as mg_ag_Foilage) : null;
				if (mg_ag_Foilage == null)
				{
					break;
				}
				if (_frame == 1)
				{
					mg_ag_Foilage.NextPlant = Rand(3) + 1;
				}
				else if ((_frame == 3 && mg_ag_Foilage.NextPlant == 1) || (_frame == 5 && mg_ag_Foilage.NextPlant == 2) || (_frame == 7 && mg_ag_Foilage.NextPlant == 3))
				{
					WindyPlant(mg_ag_Foilage.IdN + 1, "movein");
				}
				else if (_frame == 85 && _clip.Parent != null)
				{
					_clip.Parent.GotoAndStop("still");
				}
				break;
			}
			case 466:
			{
				mg_ag_Clip mg_ag_Clip3 = PlantRoot(_clip, 3);
				mg_ag_Foilage mg_ag_Foilage2 = (mg_ag_Clip3 != null) ? (mg_ag_Clip3.Data as mg_ag_Foilage) : null;
				if (_frame == 3 && mg_ag_Foilage2 != null)
				{
					WindyPlant(mg_ag_Foilage2.IdN + 1, "moveout");
				}
				else if (_frame == 74 && _clip.Parent != null)
				{
					_clip.Parent.GotoAndStop("still");
				}
				break;
			}
			}
		}

		private void WindyPlant(int _n, string _label)
		{
			if (Mc == null)
			{
				return;
			}
			mg_ag_Clip mg_ag_Clip = Mc.Child("plantWindy" + _n);
			if (mg_ag_Clip != null)
			{
				Goto(mg_ag_Clip.Find("art.art"), _label);
			}
		}

		private void GrandRoot(mg_ag_Clip _clip, int _frame)
		{
			mg_ag_Grand g = State<mg_ag_Grand>(_clip);
			switch (_frame)
			{
			case 1:
				g.GroundX = _clip.X;
				g.GroundY = _clip.Y;
				break;
			case 2:
				g.Radius = 0.0;
				if (!g.Passed)
				{
					PlacePuffies(_clip, true);
				}
				_clip.OnEnterFrame = delegate(mg_ag_Clip c)
				{
					if (Ready())
					{
						GrandShow(c, g);
					}
				};
				break;
			case 3:
				g.HideBubbles = false;
				g.DotN = 1;
				_clip.OnEnterFrame = delegate(mg_ag_Clip c)
				{
					if (Ready())
					{
						GrandBubbles(c, g);
					}
				};
				break;
			case 4:
				g.HideBubbles = true;
				break;
			case 5:
				_clip.OnEnterFrame = delegate(mg_ag_Clip c)
				{
					if (!Ready() || Thread != 5)
					{
						return;
					}
					double _dx;
					double _dy;
					if (SubDist(c.X + 380.0, c.Y + 240.0, 1.0, out _dx, out _dy) < 1000.0)
					{
						if (!g.Passed)
						{
							Goto(Creature("puffy5"), "show");
							Goto(Creature("puffy6"), "show");
						}
						c.GotoAndStop("show");
					}
				};
				break;
			}
		}

		private void PlacePuffies(mg_ag_Clip _clip, bool _position)
		{
			mg_ag_Clip mg_ag_Clip = _clip.Find("art.puffy1");
			mg_ag_Clip mg_ag_Clip2 = _clip.Find("art.puffy2");
			mg_ag_Clip mg_ag_Clip3 = Creature("puffy5");
			mg_ag_Clip mg_ag_Clip4 = Creature("puffy6");
			if (mg_ag_Clip != null && mg_ag_Clip3 != null)
			{
				double num = mg_ag_Clip.X + 380.0 + _clip.X;
				double num2 = mg_ag_Clip.Y + 240.0 + _clip.Y;
				mg_ag_Puffy mg_ag_Puffy = Puffy(mg_ag_Clip3);
				mg_ag_Puffy.GroundX = num;
				mg_ag_Puffy.GroundY = num2;
				mg_ag_Puffy.GroundSet = true;
				if (_position)
				{
					mg_ag_Clip3.SetPosition(num, num2);
				}
			}
			if (mg_ag_Clip2 != null && mg_ag_Clip4 != null)
			{
				double num3 = mg_ag_Clip2.X + 380.0 + _clip.X;
				double num4 = mg_ag_Clip2.Y + 240.0 + _clip.Y;
				mg_ag_Puffy mg_ag_Puffy2 = Puffy(mg_ag_Clip4);
				mg_ag_Puffy2.GroundX = num3;
				mg_ag_Puffy2.GroundY = num4;
				mg_ag_Puffy2.GroundSet = true;
				if (_position)
				{
					mg_ag_Clip4.SetPosition(num3, num4);
				}
			}
		}

		private void GrandShow(mg_ag_Clip _clip, mg_ag_Grand _g)
		{
			if (Thread == 5)
			{
				double num = Round(Sub.X - (_clip.X + 380.0));
				double num2 = Round(Sub.Y + 30.0 - (_clip.Y + 240.0));
				double num3 = Round(Math.Sqrt(num * num + num2 * num2));
				if (num3 < 360.0)
				{
					CameraLocked = true;
					McXtarget = (_clip.X + num / 2.0) * -1.0;
					McYtarget = (_clip.Y + num2 / 2.0) * -1.0;
				}
				else
				{
					CameraLocked = false;
				}
				if (num3 >= 1000.0)
				{
					if (!_g.Passed)
					{
						Goto(Creature("puffy5"), "hide");
						Goto(Creature("puffy6"), "hide");
					}
					Goto(Mc.Child("grandbubbles"), "hidebubbles");
					_clip.GotoAndStop("hide");
					return;
				}
			}
			if (!_g.Passed)
			{
				PlacePuffies(_clip, false);
			}
			if (!SubAlive)
			{
				return;
			}
			double num4 = Sub.X;
			double num5 = Sub.Y + 30.0;
			double num6 = _clip.X + 380.0;
			double num7 = _clip.Y + 240.0;
			double num8 = Round(num4 - num6);
			double num9 = Round(num5 - num7);
			double num10 = Round(Math.Sqrt(num8 * num8 + num9 * num9));
			mg_ag_Clip mg_ag_Clip = _clip.Find("art.body");
			double num11 = (mg_ag_Clip != null) ? mg_ag_Clip.Width : 0.0;
			if (num10 < num11 / 2.0)
			{
				double num12 = Round(Math.Atan2(num5 - num7, num4 - num6) / Math.PI * 180.0);
				SpeedX = Math.Cos(num12 * DEG) * 4.0;
				SpeedY = Math.Sin(num12 * DEG) * 4.0;
				AddSFX("SNDbump", 1, 100);
				SpeedBoost += 1.0;
				SetHits(num6, num7, num4, num5);
				HurtPlayer();
				DropPickup();
			}
		}

		private void GrandBubbles(mg_ag_Clip _clip, mg_ag_Grand _g)
		{
			if (_g.Blow)
			{
				_g.BlowSpeed = _g.BlowOutward ? 5.0 : (-5.0);
				if (_g.DotN < 100)
				{
					_g.DotN++;
					mg_ag_Clip mg_ag_Clip = _clip.Attach(Sym(MiscLib("grandpuffy_1"), "dot"), "dot" + _g.DotN, -_g.DotN);
					if (mg_ag_Clip != null)
					{
						mg_ag_Dot mg_ag_Dot = new mg_ag_Dot();
						mg_ag_Dot.Z = _g.BlowOutward ? 200.0 : (-30.0);
						mg_ag_Dot.XV = Rand(500) - Rand(500);
						mg_ag_Dot.YV = Rand(500) - Rand(500);
						mg_ag_Dot.OX = 380.0;
						mg_ag_Dot.OY = 240.0;
						mg_ag_Clip.Data = mg_ag_Dot;
						double num = 30.0 / (30.0 + mg_ag_Dot.Z);
						double num2 = Input.HasPointer ? (Input.MouseX - 380.0) : 0.0;
						double num3 = Input.HasPointer ? (Input.MouseY - 240.0) : 0.0;
						if (!double.IsInfinity(num) && !double.IsNaN(num))
						{
							mg_ag_Clip.SetPosition(mg_ag_Dot.OX + num * (mg_ag_Dot.XV - num2), mg_ag_Dot.OY + num * (mg_ag_Dot.YV - num3));
							mg_ag_Clip.SetScale(100.0 * num);
						}
						else
						{
							mg_ag_Clip.Visible = false;
						}
						mg_ag_Grand g = _g;
						mg_ag_Clip.OnEnterFrame = delegate(mg_ag_Clip c)
						{
							DotTick(c, g.BlowSpeed, g.HideBubbles);
						};
					}
				}
				else
				{
					_g.DotN = 1;
				}
			}
			if (!_g.Blow)
			{
				return;
			}
			double num4 = Sub.X;
			double num5 = Sub.Y + 30.0;
			double num6 = _clip.X + 380.0;
			double num7 = _clip.Y + 240.0;
			double num8 = Round(num4 - num6);
			double num9 = Round(num5 - num7);
			double num10 = Round(Math.Sqrt(num8 * num8 + num9 * num9));
			if (num10 < 1000.0 && num10 > 60.0)
			{
				double num11 = 1000.0 / num10;
				if (num11 > 1.5)
				{
					num11 = 1.5;
				}
				double num12 = Round(Math.Atan2(num5 - num7, num4 - num6) / Math.PI * 180.0);
				if (_g.BlowOutward)
				{
					SpeedX += Math.Cos(num12 * DEG) * num11 / 20.0;
					SpeedY += Math.Sin(num12 * DEG) * num11 / 20.0;
				}
				else
				{
					SpeedX -= Math.Cos(num12 * DEG) * num11 / 20.0;
					SpeedY -= Math.Sin(num12 * DEG) * num11 / 20.0;
				}
			}
		}

		private void DotTick(mg_ag_Clip _clip, double _blowSpeed, bool _hide)
		{
			mg_ag_Dot mg_ag_Dot = _clip.Data as mg_ag_Dot;
			if (mg_ag_Dot == null)
			{
				return;
			}
			mg_ag_Dot.Z -= _blowSpeed;
			if (mg_ag_Dot.Z < -30.0 || mg_ag_Dot.Z > 200.0 || _hide)
			{
				_clip.GotoAndStop("hide");
			}
			double num = mg_ag_Dot.F / (mg_ag_Dot.F + mg_ag_Dot.Z);
			mg_ag_Dot.Added += mg_ag_Dot.Wind;
			if (double.IsInfinity(num) || double.IsNaN(num))
			{
				_clip.Visible = false;
				return;
			}
			_clip.Visible = true;
			_clip.SetPosition(mg_ag_Dot.OX + num * mg_ag_Dot.XV + mg_ag_Dot.Added, mg_ag_Dot.OY + num * mg_ag_Dot.YV);
			_clip.SetScale(100.0 * num);
		}

		private void GrandNested(mg_ag_Clip _clip, int _id, int _frame)
		{
			if (_id == 5)
			{
				return;
			}
			if (_id != 109)
			{
				return;
			}
			mg_ag_Clip mg_ag_Clip = (Mc != null) ? Mc.Child("grandbubbles") : null;
			mg_ag_Grand mg_ag_Grand = (mg_ag_Clip != null) ? State<mg_ag_Grand>(mg_ag_Clip) : null;
			mg_ag_Clip parent = _clip.Parent;
			mg_ag_Grand mg_ag_Grand2 = (parent != null) ? State<mg_ag_Grand>(parent) : null;
			switch (_frame)
			{
			case 1:
				if (mg_ag_Grand != null)
				{
					mg_ag_Grand.Blow = false;
				}
				if (mg_ag_Grand2 != null)
				{
					mg_ag_Grand2.Radius = 80.0;
				}
				break;
			case 15:
				if (mg_ag_Clip != null)
				{
					mg_ag_Clip.GotoAndStop("showbubbles");
					mg_ag_Grand.Blow = true;
					mg_ag_Grand.BlowOutward = false;
					mg_ag_Clip.Y = 3597.0;
				}
				WindyPlant(1, "movein");
				if (mg_ag_Grand2 != null)
				{
					mg_ag_Grand2.Radius = 100.0;
				}
				break;
			case 36:
				if (mg_ag_Grand2 != null)
				{
					mg_ag_Grand2.Radius = 260.0;
				}
				break;
			case 191:
			case 351:
				if (mg_ag_Grand != null)
				{
					mg_ag_Grand.Blow = false;
				}
				break;
			case 218:
				if (mg_ag_Clip != null)
				{
					mg_ag_Clip.GotoAndStop("hidebubbles");
				}
				break;
			case 280:
				if (mg_ag_Clip != null)
				{
					mg_ag_Clip.GotoAndStop("showbubbles");
					mg_ag_Grand.Blow = true;
					mg_ag_Grand.BlowOutward = true;
					mg_ag_Clip.Y = 3658.0;
				}
				WindyPlant(1, "moveout");
				if (mg_ag_Grand2 != null)
				{
					mg_ag_Grand2.Radius = 100.0;
				}
				break;
			}
		}

		private void PuffyRoot(mg_ag_Clip _clip, int _frame)
		{
			mg_ag_Puffy p = Puffy(_clip);
			if (_frame == 1)
			{
				if (!p.GroundSet)
				{
					p.GroundX = _clip.X;
					p.GroundY = _clip.Y;
					p.GroundSet = true;
				}
				p.OffsetX = 100.0;
				p.OffsetY = 100.0;
			}
			else if (_frame == 2)
			{
				p.Startled = false;
				p.Inflated = false;
				p.MotionX = 0.0;
				p.MotionY = 0.0;
				_clip.SetPosition(p.GroundX, p.GroundY);
				if (p.InOrbit)
				{
					Goto(_clip.Child("puffy"), "orbit");
				}
				_clip.OnEnterFrame = delegate(mg_ag_Clip c)
				{
					if (Ready())
					{
						PuffyShow(c, p);
					}
				};
			}
			else if (_frame == 3)
			{
				_clip.OnEnterFrame = delegate(mg_ag_Clip c)
				{
					if (Ready() && !p.InOrbit && Thread == 5 && OnScreen(c.X, c.Y, p.OffsetX, p.OffsetY) && OnScreen(p.GroundX, p.GroundY, p.OffsetX, p.OffsetY))
					{
						c.GotoAndStop("show");
					}
				};
			}
		}

		private void PuffyShow(mg_ag_Clip _clip, mg_ag_Puffy _p)
		{
			mg_ag_Clip mg_ag_Clip = _clip.Child("puffy");
			if (Thread == 5)
			{
				double num = Round(Sub.X - _clip.X);
				double num2 = Round(Sub.Y + 30.0 - _clip.Y);
				_p.Dist = Round(Math.Sqrt(num * num + num2 * num2));
				bool flag = OnScreen(_clip.X, _clip.Y, _p.OffsetX, _p.OffsetY);
				if (!_p.InOrbit)
				{
					if (!flag)
					{
						_clip.GotoAndStop("hide");
						return;
					}
					if (!_p.Startled)
					{
						if (_p.Dist > 250.0)
						{
							Goto(mg_ag_Clip, "still");
						}
						else if (_p.Dist > 150.0)
						{
							Goto(mg_ag_Clip, "near");
							FacePuffy(_clip);
						}
						else
						{
							Goto(mg_ag_Clip, "startled");
							FacePuffy(_clip);
							_p.Startled = true;
						}
					}
					else if (_p.Inflated)
					{
						if (_p.Dist > 250.0)
						{
							Goto(mg_ag_Clip, "deflate");
						}
						else if (_p.Dist < 100.0)
						{
							PuffyBounce(_clip, _p);
						}
					}
				}
				else
				{
					Goto(mg_ag_Clip, "orbit");
					if (_p.Dist < 100.0)
					{
						PuffyBounce(_clip, _p);
					}
				}
			}
			_p.MotionX *= 0.9;
			_p.MotionY *= 0.9;
			double num3 = _clip.X + _p.MotionX;
			double num4 = _clip.Y + _p.MotionY;
			_clip.SetPosition(num3, num4);
			if (num3 > _p.GroundX)
			{
				_p.MotionX -= Math.Abs(num3 - _p.GroundX) * 0.01;
			}
			else if (num3 < _p.GroundX)
			{
				_p.MotionX += Math.Abs(num3 - _p.GroundX) * 0.01;
			}
			if (num4 > _p.GroundY)
			{
				_p.MotionY -= Math.Abs(num4 - _p.GroundY) * 0.01;
			}
			else if (num4 < _p.GroundY)
			{
				_p.MotionY += Math.Abs(num4 - _p.GroundY) * 0.01;
			}
		}

		private void FacePuffy(mg_ag_Clip _clip)
		{
			if (Sub.X > _clip.X)
			{
				_clip.XScale = 100.0;
			}
			else if (Sub.X < _clip.X)
			{
				_clip.XScale = -100.0;
			}
		}

		private void PuffyBounce(mg_ag_Clip _clip, mg_ag_Puffy _p)
		{
			AddSFX("SNDbump", 1, 100);
			double num = Sub.X;
			double num2 = Sub.Y + 30.0;
			double x = _clip.X;
			double y = _clip.Y;
			double num3 = Round(num - x);
			double num4 = Round(num2 - y);
			double num5 = Round(Math.Sqrt(num3 * num3 + num4 * num4));
			_p.Dist = num5;
			if (num5 < 100.0)
			{
				double num6 = Round(Math.Atan2(num2 - y, num - x) / Math.PI * 180.0);
				SpeedX = Math.Cos(num6 * DEG) * 10.0;
				SpeedY = Math.Sin(num6 * DEG) * 10.0;
				SpeedBoost += 1.0;
				SetHits(x, y, num, num2);
				HurtPlayer();
				DropPickup();
				_p.MotionX -= Math.Cos(num6 * DEG) * 20.0;
				_p.MotionY -= Math.Sin(num6 * DEG) * 20.0;
			}
		}

		private void PuffyNested(mg_ag_Clip _clip, int _id, int _frame)
		{
			mg_ag_Clip mg_ag_Clip = ClamRoot(_clip, 2);
			mg_ag_Puffy mg_ag_Puffy = (mg_ag_Clip != null) ? (mg_ag_Clip.Data as mg_ag_Puffy) : null;
			if (_id == 76)
			{
				if (_frame == 4 && mg_ag_Puffy != null)
				{
					PuffyBounce(mg_ag_Clip, mg_ag_Puffy);
				}
				else if (_frame == 11)
				{
					_clip.Stop();
					if (mg_ag_Puffy != null)
					{
						mg_ag_Puffy.Inflated = true;
					}
				}
			}
			else if (_id == 102)
			{
				if (_frame == 2 && mg_ag_Puffy != null)
				{
					mg_ag_Puffy.Inflated = false;
				}
				else if (_frame == 34)
				{
					_clip.Stop();
					if (mg_ag_Puffy != null)
					{
						mg_ag_Puffy.Startled = false;
					}
				}
			}
			else if (_id == 45 && _frame == 23 && _clip.Parent != null)
			{
				_clip.Parent.GotoAndStop("puff");
			}
		}

		private void TreasureRoot(mg_ag_Clip _clip, int _frame)
		{
			mg_ag_Treasure t = State<mg_ag_Treasure>(_clip);
			if (_frame == 2)
			{
				Goto(_clip.Child("art"), t.Mass);
				_clip.OnEnterFrame = delegate(mg_ag_Clip c)
				{
					if (!Ready())
					{
						return;
					}
					double _dx;
					double _dy;
					double num = SubDist(c.X, c.Y, 1.0, out _dx, out _dy);
					if (num > 600.0)
					{
						c.GotoAndStop("hide");
					}
					else if (t.Mass > 1 && !Pickup && !PickupSmall && ArmYPos() > ArmGround && !ClawOpen)
					{
						double num2 = ClawX();
						double num3 = Sub.Y + 30.0 + ArmBaseY() + ArmYPos();
						double num4 = Round(num2 - c.X);
						double num5 = Round(num3 - c.Y);
						double num6 = Round(Math.Sqrt(num4 * num4 + num5 * num5));
						if (num6 < 100.0 + (double)(t.Mass - 80))
						{
							t.Mass -= 10;
							AttachSmallItem("change");
							Goto(c.Child("art"), t.Mass);
							mg_ag_Clip mg_ag_Clip = Creature("crabby");
							if (mg_ag_Clip != null)
							{
								State<mg_ag_Crab>(mg_ag_Clip).CrabSpeed += 1.0;
							}
						}
					}
				};
			}
			else if (_frame == 3)
			{
				_clip.OnEnterFrame = delegate(mg_ag_Clip c)
				{
					if (!Ready())
					{
						return;
					}
					if (t.Mass > 1)
					{
						double _dx;
						double _dy;
						if (Thread == 5 && SubDist(c.X, c.Y, 1.0, out _dx, out _dy) < 600.0)
						{
							c.GotoAndStop("show");
						}
					}
					else
					{
						c.Remove();
					}
				};
			}
		}
	}
}
