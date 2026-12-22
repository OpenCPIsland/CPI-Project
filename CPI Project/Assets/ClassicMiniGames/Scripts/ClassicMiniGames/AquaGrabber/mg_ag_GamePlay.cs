using System;
using System.Collections.Generic;
using UnityEngine;

namespace AquaGrabber
{
	internal sealed partial class mg_ag_Game
	{
		private const double PI200 = 0.015707963267948967;

		private const double DEG = 0.017453292519943295;

		private bool m_gameplayActive;

		public mg_ag_Clip Sub;

		public mg_ag_Clip TilesMc;

		public mg_ag_Clip HazardsMc;

		public mg_ag_Clip FgMc;

		public mg_ag_Clip Creatures;

		public mg_ag_Clip BgMc;

		private mg_ag_TileRef[][] m_map;

		private mg_ag_TileRef[][] m_map2;

		private mg_ag_TileRef[][] m_map3;

		private readonly List<mg_ag_TileRef> m_tilelist = new List<mg_ag_TileRef>();

		private readonly List<mg_ag_TileRef> m_tilelist2 = new List<mg_ag_TileRef>();

		private readonly List<mg_ag_TileRef> m_tilelist3 = new List<mg_ag_TileRef>();

		private int m_maxSurface = 39;

		public double TileSize = 80.0;

		public double TileSize2 = 480.0;

		private int m_vistx = 11;

		private int m_visty = 7;

		private int m_vistx2 = 3;

		private int m_visty2 = 2;

		private double m_screenx = 800.0;

		private double m_screeny = 480.0;

		private double m_halfScreenx = 400.0;

		private double m_halfScreeny = 240.0;

		public double Mapx;

		public double Mapy;

		public double Mapx2;

		public double Mapy2;

		private double m_xBountry;

		private double m_yBountry;

		private int m_currentX2 = int.MinValue;

		private int m_currentY2 = int.MinValue;

		private double m_lastx;

		private double m_lasty;

		private bool m_refreshTiles;

		public bool DepthLocked;

		public bool MainTreasureFound;

		public bool PickupSmall;

		public double SpeedBoost = 1.5;

		public bool SubAlive;

		public int Treasure;

		public bool Evacuate;

		public int BubbleN;

		public int TinyBubbleN;

		private int m_tinyBubbleCount = 4;

		public double Flood = 1.0;

		private double m_streng = 0.2;

		public double Speed;

		public double SpeedX;

		public double SpeedY;

		public double ArmGround;

		public bool ClawOpen;

		public double ArmYLimit;

		public double ArmY;

		public bool MouthOpen;

		public bool Pickup;

		private double m_subgravity;

		public double Gravity;

		private string m_steerDirection = "none";

		public double Wallspin;

		private bool m_atsurface;

		public int Thread;

		public bool CameraLocked;

		public double McMotionX;

		public double McMotionY;

		public double McXtarget;

		public double McYtarget;

		public bool PlayerInvincible;

		public bool Compressed;

		public double SubMotionX;

		public double SubMotionY;

		public bool HasSeaGround;

		public double SeaGround;

		private double m_offsetClaw;

		public int PartN;

		public int Shipparts;

		public int ShippartsNeeded;

		public double NetX;

		public double NetY;

		public double Playerx;

		public double Playery;

		private double m_depthFactor;

		public int WhitePearlsFound;

		private string m_playerState = string.Empty;

		private string m_armState = string.Empty;

		private double m_safeX;

		private double m_safeY;

		private bool m_splashPlaced;

		public int Hit1;

		public int Hit2;

		public int Hit3;

		public int Hit4;

		public int Hit5;

		public int Hit6;

		public int TotalHits;

		private double m_tinyBubbleOffsetX;

		private double m_tinyBubbleOffsetY;

		private mg_ag_Clip m_foundBubble1;

		private mg_ag_Clip m_foundBubble2;

		private mg_ag_Clip m_foundBubble3;

		private double m_lastMouseY;

		private double m_currentMouseY;

		private mg_ag_Clip m_alarmClock;

		private mg_ag_Clip m_popuptxt;

		private int m_preloadTimer = -1;

		public mg_ag_Clip Part(int _n)
		{
			if (Mc == null)
			{
				return null;
			}
			return Mc.Child("shippart" + _n);
		}

		public static mg_ag_Part PartData(mg_ag_Clip _clip)
		{
			if (_clip == null)
			{
				return null;
			}
			mg_ag_Part mg_ag_Part = _clip.Data as mg_ag_Part;
			if (mg_ag_Part == null)
			{
				mg_ag_Part = new mg_ag_Part();
				_clip.Data = mg_ag_Part;
			}
			return mg_ag_Part;
		}

		public double ClawX()
		{
			mg_ag_Clip mg_ag_Clip = Sub.Child("arm");
			mg_ag_Clip mg_ag_Clip2 = (mg_ag_Clip != null) ? mg_ag_Clip.Child("arm") : null;
			return Sub.X + ((mg_ag_Clip != null) ? mg_ag_Clip.X : 0.0) + ((mg_ag_Clip2 != null) ? mg_ag_Clip2.X : 0.0) - Sub.Rotation * 1.5;
		}

		public double ClawY()
		{
			return Sub.Y + ArmBaseY() + ArmYPos();
		}

		public double ArmBaseY()
		{
			mg_ag_Clip mg_ag_Clip = Sub.Child("arm");
			return (mg_ag_Clip != null) ? mg_ag_Clip.Y : 0.0;
		}

		public mg_ag_Clip ArmClip()
		{
			mg_ag_Clip mg_ag_Clip = Sub.Child("arm");
			return (mg_ag_Clip != null) ? mg_ag_Clip.Child("arm") : null;
		}

		public double ArmYPos()
		{
			mg_ag_Clip mg_ag_Clip = ArmClip();
			return (mg_ag_Clip != null) ? mg_ag_Clip.Y : 0.0;
		}

		private void SetArmY(double _y)
		{
			mg_ag_Clip mg_ag_Clip = ArmClip();
			if (mg_ag_Clip != null)
			{
				mg_ag_Clip.Y = _y;
			}
		}

		private mg_ag_Clip SubPart(string _path)
		{
			return (Sub != null) ? Sub.Find(_path) : null;
		}

		private void Goto(mg_ag_Clip _clip, string _label)
		{
			if (_clip != null)
			{
				_clip.GotoAndStop(_label);
			}
		}

		private void Goto(mg_ag_Clip _clip, int _frame)
		{
			if (_clip != null)
			{
				_clip.GotoAndStop(_frame);
			}
		}

		public mg_ag_Emitter Emitter(mg_ag_Clip _clip)
		{
			mg_ag_Emitter mg_ag_Emitter = _clip.Data as mg_ag_Emitter;
			if (mg_ag_Emitter == null)
			{
				mg_ag_Emitter = new mg_ag_Emitter();
				_clip.Data = mg_ag_Emitter;
			}
			return mg_ag_Emitter;
		}

		private void SetBubbleEffect(string _name, bool _value)
		{
			mg_ag_Clip mg_ag_Clip = SubPart(_name);
			if (mg_ag_Clip != null)
			{
				Emitter(mg_ag_Clip).BubbleEffect = _value;
			}
		}

		private void EmitterBubbleEnd(mg_ag_Clip _clip)
		{
			mg_ag_Clip mg_ag_Clip = (_clip.Parent != null) ? _clip.Parent.Parent : null;
			if (mg_ag_Clip == null)
			{
				return;
			}
			mg_ag_Emitter mg_ag_Emitter = Emitter(mg_ag_Clip);
			if (!mg_ag_Emitter.BubbleEffect)
			{
				if (mg_ag_Emitter.BubblesRemain > 0)
				{
					mg_ag_Emitter.BubblesRemain--;
					_clip.Stop();
				}
				else
				{
					mg_ag_Clip.GotoAndStop("hide");
				}
			}
		}

		private void JawGears(mg_ag_Clip _clip, int _frame, bool _hide)
		{
			mg_ag_Clip parent = _clip.Parent;
			if (parent == null)
			{
				return;
			}
			mg_ag_Clip mg_ag_Clip = parent.Child("gear1");
			mg_ag_Clip mg_ag_Clip2 = parent.Child("gear2");
			if (!_hide)
			{
				if (_frame == 1)
				{
					Goto(mg_ag_Clip, "show");
					Goto(mg_ag_Clip2, "show");
				}
				else if (_frame == 2 || _frame == 3)
				{
					if (mg_ag_Clip != null)
					{
						mg_ag_Clip.SetPosition(mg_ag_Clip.X - 1.0, mg_ag_Clip.Y + 1.0);
					}
					if (mg_ag_Clip2 != null)
					{
						mg_ag_Clip2.SetPosition(mg_ag_Clip2.X + 1.0, mg_ag_Clip2.Y + 1.0);
					}
				}
			}
			else if (_frame == 1)
			{
				Goto(mg_ag_Clip, "hide");
				Goto(mg_ag_Clip2, "hide");
				if (mg_ag_Clip != null)
				{
					mg_ag_Clip.SetPosition(mg_ag_Clip.X + 2.0, mg_ag_Clip.Y - 2.0);
				}
				if (mg_ag_Clip2 != null)
				{
					mg_ag_Clip2.SetPosition(mg_ag_Clip2.X - 2.0, mg_ag_Clip2.Y - 2.0);
				}
			}
		}

		private void SmallItemFrame(mg_ag_Clip _clip, int _frame)
		{
			if (_frame == 1)
			{
				PickupSmall = true;
				_clip.OnEnterFrame = delegate(mg_ag_Clip c)
				{
					if (PickupSmall && Sub != null)
					{
						c.SetPosition(ClawX(), Sub.Y + ArmBaseY() + ArmYPos() + 50.0);
					}
				};
			}
			else if (_frame == 2)
			{
				PickupSmall = false;
			}
		}

		private void SmallItemArtFrame(mg_ag_Clip _clip, int _frame)
		{
			mg_ag_SmallItem mg_ag_SmallItem = _clip.Data as mg_ag_SmallItem;
			if (mg_ag_SmallItem == null)
			{
				mg_ag_SmallItem = new mg_ag_SmallItem();
				_clip.Data = mg_ag_SmallItem;
			}
			switch (_frame)
			{
			case 2:
				mg_ag_SmallItem.Appraise = 15;
				mg_ag_SmallItem.Secret = false;
				mg_ag_SmallItem.WhitePearl = true;
				break;
			case 3:
				mg_ag_SmallItem.Appraise = 25;
				mg_ag_SmallItem.Secret = true;
				mg_ag_SmallItem.WhitePearl = false;
				break;
			case 4:
				mg_ag_SmallItem.Appraise = 10;
				mg_ag_SmallItem.Secret = false;
				break;
			case 5:
				mg_ag_SmallItem.Appraise = 75;
				mg_ag_SmallItem.Secret = true;
				break;
			}
		}

		public void AttachSmallItem(string _label)
		{
			mg_ag_Clip mg_ag_Clip = Mc.Attach(Sym(SG, "smallItem"), "smallItem", 1030);
			if (mg_ag_Clip != null)
			{
				Goto(mg_ag_Clip.Child("art"), _label);
			}
		}

		private void CabinEvacuateSetup(mg_ag_Clip _clip)
		{
			_clip.OnEnterFrame = delegate(mg_ag_Clip c)
			{
				if (!(c.Data is double[]))
				{
					c.Data = new double[2];
				}
				double[] array = (double[])c.Data;
				int num = (int)Math.Floor(c.X / TileSize);
				int num2 = (int)Math.Floor((c.Y + 100.0) / TileSize);
				int num3 = TileLink(num2, num);
				if (num3 > 1 && num3 < 600)
				{
					array[1] += 0.4;
				}
				else
				{
					array[1] -= 0.8;
				}
				array[0] *= 0.9;
				c.X += array[0];
				array[1] *= 0.9;
				c.Y += array[1];
			};
		}

		public int TileLink(int _row, int _col)
		{
			if (m_map == null || _row < 0 || _row >= m_map.Length || _col < 0 || _col >= m_map[_row].Length)
			{
				return -1;
			}
			return m_map[_row][_col].Link;
		}

		private void TinyBubbleSetup(mg_ag_Clip _clip)
		{
			mg_ag_Bubble mg_ag_Bubble = _clip.Data as mg_ag_Bubble;
			if (mg_ag_Bubble == null)
			{
				mg_ag_Bubble = new mg_ag_Bubble();
				_clip.Data = mg_ag_Bubble;
			}
			mg_ag_Bubble.Tiny = true;
			mg_ag_Bubble.HitAble = true;
			mg_ag_Bubble.Hp = 2;
			_clip.OnEnterFrame = TinyBubbleTick;
		}

		private void TinyBubbleTick(mg_ag_Clip _clip)
		{
			mg_ag_Bubble mg_ag_Bubble = (mg_ag_Bubble)_clip.Data;
			if (Mc == null || Sub == null)
			{
				return;
			}
			mg_ag_Bubble.SpeedY -= 1.0;
			mg_ag_Bubble.SpeedX *= 0.9;
			_clip.X += mg_ag_Bubble.SpeedX;
			mg_ag_Bubble.SpeedY *= 0.9;
			_clip.Y += mg_ag_Bubble.SpeedY;
			if (!mg_ag_Bubble.HitAble)
			{
				return;
			}
			double x = _clip.X;
			double y = _clip.Y;
			int col = (int)Math.Floor(x / TileSize);
			int row = (int)Math.Floor((y + 30.0) / TileSize);
			int num = TileLink(row, col);
			if (num > 1 && num < 600)
			{
				mg_ag_Bubble.HitAble = false;
				_clip.GotoAndStop("pop");
				return;
			}
			double num2 = Round(Sub.X - x);
			double num3 = Round(Sub.Y + 40.0 - y);
			double num4 = Round(Math.Sqrt(num2 * num2 + num3 * num3));
			if (num4 > 500.0)
			{
				mg_ag_Bubble.HitAble = false;
				_clip.GotoAndStop("pop");
			}
			else if (num4 < 50.0)
			{
				if (Flood > 0.0)
				{
					Flood -= mg_ag_Bubble.Air;
					if (Flood < 1.0)
					{
						Flood = 1.0;
					}
					UpdateFloodGraphics();
				}
				mg_ag_Bubble.HitAble = false;
				AddSFX("sndReplenishAir", 1, 100);
				_clip.GotoAndStop("pop");
			}
			else if (num != 1700 && HazardsHit(x + Mc.X, y + Mc.Y))
			{
				mg_ag_Bubble.SpeedY *= -1.0;
				mg_ag_Bubble.SpeedX *= -1.2;
				if (mg_ag_Bubble.Hp > 0)
				{
					mg_ag_Bubble.Hp--;
					return;
				}
				_clip.GotoAndStop("pop");
				mg_ag_Bubble.HitAble = false;
			}
		}

		private void BubbleFrame(mg_ag_Clip _clip, int _frame)
		{
			mg_ag_Bubble mg_ag_Bubble = _clip.Data as mg_ag_Bubble;
			if (mg_ag_Bubble == null)
			{
				mg_ag_Bubble = new mg_ag_Bubble();
				mg_ag_Bubble.Friction = double.NaN;
				_clip.Data = mg_ag_Bubble;
			}
			if (_frame == 1)
			{
				mg_ag_Bubble.HitAble = true;
				if (!HelperOver)
				{
					BubbleFoundAdd(_clip);
				}
				_clip.OnEnterFrame = BubbleShowTick;
			}
			else if (_frame == 3)
			{
				_clip.OnEnterFrame = BubbleHideTick;
			}
			else
			{
				_clip.OnEnterFrame = null;
			}
		}

		private void BubbleMove(mg_ag_Clip _clip, mg_ag_Bubble _b)
		{
			_b.SpeedY += 1.0;
			_b.SpeedY *= 0.9;
			_clip.Y -= _b.SpeedY;
			if (!double.IsNaN(_b.Friction))
			{
				_b.SpeedX *= _b.Friction;
				_clip.X += _b.SpeedX;
			}
			if (!_b.Timing)
			{
				return;
			}
			_b.CurrentTime++;
			if (_b.CurrentTime == _b.Timeout1)
			{
				if (Treasure < 5)
				{
					_b.SpeedY = -10.0;
					_b.SpeedX = _b.Direction1;
					_b.Timeout2 += 20;
				}
			}
			else if (_b.CurrentTime == _b.Timeout2)
			{
				_b.SpeedY = -10.0;
				_b.SpeedX = _b.Direction2;
			}
			else if (_b.CurrentTime == _b.PopTime)
			{
				_clip.GotoAndStop("pop");
				_b.HitAble = false;
			}
		}

		private void BubbleShowTick(mg_ag_Clip _clip)
		{
			mg_ag_Bubble mg_ag_Bubble = (mg_ag_Bubble)_clip.Data;
			BubbleMove(_clip, mg_ag_Bubble);
			if (_clip.CurrentFrame != 1 || !mg_ag_Bubble.HitAble || Sub == null)
			{
				return;
			}
			int col = Int(_clip.X / TileSize);
			int row = Int((_clip.Y + 30.0) / TileSize);
			double num = Round(Sub.X - _clip.X);
			double num2 = Round(Sub.Y + 40.0 - _clip.Y);
			double num3 = Round(Math.Sqrt(num * num + num2 * num2));
			if (num3 < 50.0)
			{
				mg_ag_Bubble.FromPuffle = false;
				if (Flood > 0.0)
				{
					Flood = 1.0;
					UpdateFloodGraphics();
				}
				_clip.GotoAndStop("pop");
				mg_ag_Bubble.HitAble = false;
				AddSFX("sndReplenishAir", 1, 100);
			}
			if (Sub.Y - _clip.Y > 500.0)
			{
				_clip.GotoAndStop("pop");
				mg_ag_Bubble.HitAble = false;
			}
			else if (Sub.Y - _clip.Y < -500.0)
			{
				mg_ag_Bubble.CurrentTime--;
				_clip.GotoAndStop("hide");
			}
			int num4 = TileLink(row, col);
			if (num4 > 1 && num4 < 600)
			{
				_clip.GotoAndStop("pop");
				mg_ag_Bubble.HitAble = false;
			}
		}

		private void BubbleHideTick(mg_ag_Clip _clip)
		{
			mg_ag_Bubble mg_ag_Bubble = (mg_ag_Bubble)_clip.Data;
			BubbleMove(_clip, mg_ag_Bubble);
			if (_clip.CurrentFrame == 3 && mg_ag_Bubble.Thread == Thread && Sub != null && Sub.Y - _clip.Y > -500.0 && Sub.X - _clip.X > -900.0 && Sub.X - _clip.X < 900.0)
			{
				mg_ag_Bubble.CurrentTime--;
				_clip.GotoAndStop("show");
			}
		}

		private void BubbleFoundAdd(mg_ag_Clip _bubble)
		{
			m_foundBubble3 = m_foundBubble2;
			m_foundBubble2 = m_foundBubble1;
			m_foundBubble1 = _bubble;
		}

		public mg_ag_Clip SpawnBubble(mg_ag_Clip _container, double _x, double _y)
		{
			if (BubbleN < 20)
			{
				BubbleN++;
			}
			else
			{
				BubbleN = 1;
			}
			mg_ag_Clip mg_ag_Clip = _container.Attach(Sym(SG, "bubble"), "bubble" + BubbleN, 200 + BubbleN);
			if (mg_ag_Clip != null)
			{
				mg_ag_Clip.SetPosition(_x, _y);
				((mg_ag_Bubble)mg_ag_Clip.Data).Thread = Thread;
			}
			return mg_ag_Clip;
		}

		public void UpdateFloodGraphics()
		{
			int num = (int)Round(Flood);
			Goto(SubPart("cabin.water"), num);
			Goto(SubPart("cabin.water2"), num);
		}

		private void UpdateWaterRotation()
		{
			mg_ag_Clip mg_ag_Clip = SubPart("cabin.water");
			mg_ag_Clip mg_ag_Clip2 = SubPart("cabin.water2");
			if (mg_ag_Clip != null)
			{
				mg_ag_Clip.Rotation = Sub.Rotation * -1.0;
			}
			if (mg_ag_Clip2 != null && mg_ag_Clip != null)
			{
				mg_ag_Clip2.Rotation = mg_ag_Clip.Rotation;
			}
		}

		private void LoadMap(int _level)
		{
			TextAsset textAsset = Resources.Load<TextAsset>(mg_ag_Constants.ART_ROOT + "mg_ag_l" + _level + "_map");
			if (textAsset == null)
			{
				return;
			}
			string[] array = textAsset.text.Split('\n');
			int num = 0;
			mg_ag_TileRef[][][] array2 = new mg_ag_TileRef[3][][];
			for (int i = 0; i < 3; i++)
			{
				string[] array3 = array[num++].Trim().Split(' ');
				int num2 = int.Parse(array3[1]);
				int num3 = int.Parse(array3[2]);
				mg_ag_TileRef[][] array4 = new mg_ag_TileRef[num2][];
				for (int j = 0; j < num2; j++)
				{
					string[] array5 = array[num++].Trim().Split(' ');
					array4[j] = new mg_ag_TileRef[num3];
					for (int k = 0; k < num3; k++)
					{
						mg_ag_TileRef mg_ag_TileRef = new mg_ag_TileRef();
						mg_ag_TileRef.Link = int.Parse(array5[k]);
						mg_ag_TileRef.Id = (num2 - 1 - j) * num3 + (num3 - 1 - k);
						array4[j][k] = mg_ag_TileRef;
					}
				}
				array2[i] = array4;
			}
			Resources.UnloadAsset(textAsset);
			m_map = array2[0];
			m_map2 = array2[1];
			m_map3 = array2[2];
		}

		private void BuildMaps()
		{
			int num = m_map[0].Length;
			int num2 = m_map.Length;
			Mapx = (double)num * TileSize;
			Mapy = (double)num2 * TileSize;
			m_xBountry = m_screenx - Mapx;
			m_yBountry = m_screeny - Mapy;
			m_tilelist.Clear();
			Mapx2 = (double)m_map2[0].Length * TileSize2;
			Mapy2 = (double)m_map2.Length * TileSize2;
			m_tilelist2.Clear();
			m_tilelist3.Clear();
		}

		private void UpdateMaps(double _x, double _y)
		{
			double num;
			if (!CameraLocked)
			{
				McXtarget = -20.0 - _x - SubMotionX * 20.0;
				McYtarget = 0.0 - _y - SubMotionY * 24.0;
				num = 0.9;
			}
			else
			{
				num = 0.8;
			}
			double num2 = McXtarget - Mc.X;
			double num3 = McYtarget - Mc.Y;
			if (Mc.X > McXtarget + 80.0)
			{
				McMotionX += (num2 - 80.0) / 200.0;
			}
			else if (Mc.X < McXtarget - 50.0)
			{
				McMotionX += (num2 + 80.0) / 200.0;
			}
			if (Mc.Y > McYtarget + 50.0)
			{
				McMotionY += (num3 - 50.0) / 200.0;
			}
			else if (Mc.Y < McYtarget - 50.0)
			{
				McMotionY += (num3 + 50.0) / 200.0;
			}
			McMotionX *= num;
			McMotionY *= num;
			double num4 = Mc.X + McMotionX;
			double num5 = Mc.Y + McMotionY;
			if (num4 < m_xBountry)
			{
				num4 = m_xBountry;
			}
			else if (num4 > 0.0)
			{
				num4 = 0.0;
			}
			if (num5 < m_yBountry)
			{
				num5 = m_yBountry;
			}
			else if (num5 > 0.0)
			{
				num5 = 0.0;
			}
			Mc.SetPosition(num4, num5);
			if (CameraLocked)
			{
				if (Sub.Y + Mc.Y > 580.0)
				{
					Sub.Y = 580.0 - Mc.Y;
				}
				else if (Sub.Y + Mc.Y < -100.0)
				{
					Sub.Y = -100.0 - Mc.Y;
				}
				if (Sub.X + Mc.X > 860.0)
				{
					Sub.X = 860.0 - Mc.X;
				}
				else if (Sub.X + Mc.X < -100.0)
				{
					Sub.X = -100.0 - Mc.X;
				}
			}
			double num6 = Mc.X * -1.0;
			double num7 = Mc.Y * -1.0;
			if (m_refreshTiles)
			{
				RefreshLayer(m_map, m_tilelist, TilesMc, "tile", TileSize, num6, num7, m_vistx, m_visty + 1, 100.625, true);
				int num8 = Int((num6 - 160.0) / TileSize2);
				int num9 = Int(num7 / TileSize2);
				if (num8 != m_currentX2 || num9 != m_currentY2)
				{
					foreach (mg_ag_TileRef item in m_tilelist2)
					{
						item.IsActive = false;
					}
					for (int i = num9; i < num9 + m_visty2; i++)
					{
						for (int j = num8; j < num8 + m_vistx2; j++)
						{
							m_currentY2 = num9;
							m_currentX2 = num8;
							mg_ag_TileRef mg_ag_TileRef = Cell(m_map2, i, j);
							if (mg_ag_TileRef == null)
							{
								continue;
							}
							mg_ag_TileRef.IsActive = true;
							if (mg_ag_TileRef.Mc == null || mg_ag_TileRef.Mc.Removed)
							{
								mg_ag_Clip mg_ag_Clip = HazardsMc.Attach(Sym(LevelLib, "hazard"), "t_" + i + "_" + j, mg_ag_TileRef.Id + 1);
								if (mg_ag_Clip != null)
								{
									mg_ag_TileRef.Mc = mg_ag_Clip;
									mg_ag_Clip.GotoAndStop(mg_ag_TileRef.Link);
									mg_ag_Clip.SetPosition((double)j * TileSize2 - 0.5, (double)i * TileSize2 - 0.5);
									mg_ag_Clip.SetScale(100.10415);
									m_tilelist2.Add(mg_ag_TileRef);
								}
							}
						}
					}
					for (int num10 = m_tilelist2.Count - 1; num10 >= 0; num10--)
					{
						if (!m_tilelist2[num10].IsActive)
						{
							if (m_tilelist2[num10].Mc != null)
							{
								m_tilelist2[num10].Mc.Remove();
							}
							m_tilelist2[num10].Mc = null;
							m_tilelist2.RemoveAt(num10);
						}
					}
				}
				RefreshLayer(m_map3, m_tilelist3, FgMc, "fg", TileSize, num6, num7, m_vistx, m_visty + 1, 100.625, false);
			}
		}

		private static mg_ag_TileRef Cell(mg_ag_TileRef[][] _map, int _row, int _col)
		{
			if (_map == null || _row < 0 || _row >= _map.Length || _col < 0 || _col >= _map[_row].Length)
			{
				return null;
			}
			return _map[_row][_col];
		}

		private void RefreshLayer(mg_ag_TileRef[][] _map, List<mg_ag_TileRef> _list, mg_ag_Clip _container, string _link, double _size, double _x, double _y, int _w, int _h, double _scale, bool _tiles)
		{
			int num = Int(_x / _size);
			int num2 = Int(_y / _size);
			foreach (mg_ag_TileRef item in _list)
			{
				item.IsActive = false;
			}
			for (int i = num2; i < num2 + _h; i++)
			{
				for (int j = num; j < num + _w; j++)
				{
					mg_ag_TileRef mg_ag_TileRef = Cell(_map, i, j);
					if (mg_ag_TileRef == null)
					{
						continue;
					}
					if (_tiles ? (mg_ag_TileRef.Link == 1 || mg_ag_TileRef.Link == 1400) : (mg_ag_TileRef.Link == 1))
					{
						continue;
					}
					mg_ag_TileRef.IsActive = true;
					if (mg_ag_TileRef.Mc == null || mg_ag_TileRef.Mc.Removed)
					{
						mg_ag_Clip mg_ag_Clip = _container.Attach(Sym(LevelLib, _link), "t_" + i + "_" + j, mg_ag_TileRef.Id + 1);
						if (mg_ag_Clip != null)
						{
							mg_ag_TileRef.Mc = mg_ag_Clip;
							mg_ag_Clip.GotoAndStop(mg_ag_TileRef.Link);
							mg_ag_Clip.SetPosition((double)j * _size - 0.5, (double)i * _size - 0.5);
							mg_ag_Clip.SetScale(_scale);
							_list.Add(mg_ag_TileRef);
						}
					}
				}
			}
			for (int num3 = _list.Count - 1; num3 >= 0; num3--)
			{
				if (!_list[num3].IsActive)
				{
					if (_list[num3].Mc != null)
					{
						_list[num3].Mc.Remove();
					}
					_list[num3].Mc = null;
					_list.RemoveAt(num3);
				}
			}
		}

		public string LevelLib
		{
			get
			{
				return "l" + LevelNum;
			}
		}

		public string MiscLib(string _name)
		{
			return ((LevelNum == 1) ? "m1_" : "m2_") + _name;
		}

		public bool HazardsHit(double _x, double _y)
		{
			if (HazardsMc == null)
			{
				return false;
			}
			foreach (mg_ag_Clip child in HazardsMc.Children)
			{
				if (!child.Removed && child.HitTestPoint(_x, _y, true))
				{
					return true;
				}
			}
			return false;
		}

		private bool HazardsBoundsHitSub()
		{
			if (HazardsMc == null)
			{
				return false;
			}
			int num = Int(Sub.Y / TileSize2);
			int num2 = Int(Sub.X / TileSize2);
			mg_ag_Clip mg_ag_Clip = HazardsMc.Child("t_" + num + "_" + num2);
			return mg_ag_Clip != null && mg_ag_Clip.HitTest(Sub);
		}

		private void GameSetup()
		{
			Sub = Mc.Attach(Sym(SG, "sub"), "sub", 4);
			Sub.SetPosition(Playerx, Playery);
			Mc.SetPosition(380.0 - Sub.X, 240.0 - Sub.Y);
			m_currentY2 = int.MinValue;
			m_currentX2 = int.MinValue;
			m_lastx = 0.0;
			m_lasty = 0.0;
			m_refreshTiles = true;
			DepthLocked = false;
			DisableExit = false;
			MainTreasureFound = false;
			PickupSmall = false;
			SpeedBoost = 1.5;
			SubAlive = true;
			Treasure = 0;
			Evacuate = false;
			BubbleN = 0;
			TinyBubbleN = 0;
			m_tinyBubbleCount = 4;
			Flood = 1.0;
			m_streng = 0.2;
			Speed = 0.0;
			SpeedX = 0.0;
			SpeedY = 0.0;
			ArmGround = ArmYPos();
			ClawOpen = false;
			ArmYLimit = ArmGround + 100.0;
			ArmY = 0.0;
			MouthOpen = false;
			Pickup = false;
			m_subgravity = 0.0;
			Gravity = 0.0;
			m_steerDirection = "none";
			Wallspin = 0.0;
			m_atsurface = false;
			SoundAllowed = true;
			Thread = 0;
			CameraLocked = false;
			McMotionX = 0.0;
			McMotionY = 0.0;
			PlayerInvincible = false;
			HasSeaGround = false;
			m_playerState = string.Empty;
			m_armState = string.Empty;
			m_splashPlaced = false;
			m_foundBubble1 = null;
			m_foundBubble2 = null;
			m_foundBubble3 = null;
			Compressed = ChallengeMode[LevelNum] == 5;
			if (ChallengeMode[LevelNum] == 4)
			{
				m_alarmClock = MyGame.Attach(Sym(SG, "alarm"), "alarmClock", 201);
				if (m_alarmClock != null)
				{
					m_alarmClock.SetPosition(760.0, 480.0);
				}
			}
			m_maxSurface = (LevelNum == 1) ? 39 : 64;
			BuildMaps();
			MovePlayer();
			ChangeDepth();
			if (HasPuffle)
			{
				PuffleCrumbsSetup();
				SetupPuffle();
			}
			m_gameplayActive = true;
			MyGame.OnEnterFrame = GameEnterFrame;
		}

		private void MovePlayer()
		{
			UpdateMaps(Sub.X - m_halfScreenx, Sub.Y - m_halfScreeny);
		}

		private void ChangeDepth()
		{
			double num = (Mc.Y >= -160.0) ? 0.0 : Mc.Y;
			int num2 = Int(Math.Abs(num / 480.0) * m_depthFactor) + 1;
			if (BgMc != null && BgMc.CurrentFrame != num2)
			{
				BgMc.GotoAndStop(num2);
			}
		}

		public void DeleteGameplay()
		{
			if (m_alarmClock != null)
			{
				m_alarmClock.Remove();
				m_alarmClock = null;
			}
			SubAlive = false;
			m_gameplayActive = false;
			CoinCount = Coins;
			if (Mc != null)
			{
				Mc.Remove();
				Mc = null;
			}
			Sub = null;
			m_puffle = null;
			TilesMc = null;
			HazardsMc = null;
			FgMc = null;
			Creatures = null;
			m_tilelist.Clear();
			m_tilelist2.Clear();
			m_tilelist3.Clear();
			MyGame.OnEnterFrame = null;
			StopAllSounds();
		}

		private void LoseAir()
		{
			if (m_tinyBubbleCount > 0)
			{
				m_tinyBubbleCount--;
				return;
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
			mg_ag_Clip mg_ag_Clip = Mc.Attach(Sym(SG, "tinyBubble"), "tinyBubble" + TinyBubbleN, 1000 + TinyBubbleN);
			mg_ag_Bubble mg_ag_Bubble = (mg_ag_Clip != null) ? (mg_ag_Clip.Data as mg_ag_Bubble) : null;
			if (mg_ag_Bubble == null)
			{
				mg_ag_Bubble = new mg_ag_Bubble();
			}
			mg_ag_Bubble.Thread = Thread;
			mg_ag_Bubble.Air = 1.0;
			double num2 = Compressed ? 20.0 : 5.0;
			switch (m_steerDirection)
			{
			case "left":
				mg_ag_Bubble.SpeedX = num2 + (double)Rand(10);
				mg_ag_Bubble.SpeedY = num2 + (double)Rand(10);
				Goto(SubPart("emitR_up"), "show");
				SetBubbleEffect("emitL_up", false);
				SetBubbleEffect("emitR_down", false);
				SetBubbleEffect("emitL_down", false);
				break;
			case "right":
				mg_ag_Bubble.SpeedX = 0.0 - num2 - (double)Rand(10);
				mg_ag_Bubble.SpeedY = num2 + (double)Rand(10);
				Goto(SubPart("emitL_up"), "show");
				SetBubbleEffect("emitR_up", false);
				SetBubbleEffect("emitR_down", false);
				SetBubbleEffect("emitL_down", false);
				break;
			case "up":
				if (TinyBubbleN % 2 != 0)
				{
					m_tinyBubbleOffsetX = -100.0 * Math.Cos((Sub.Rotation - 40.0) * PI200);
					m_tinyBubbleOffsetY = -100.0 * Math.Sin((Sub.Rotation - 40.0) * PI200);
					mg_ag_Bubble.SpeedX = 0.0 - num2 - (double)Rand(10);
					mg_ag_Bubble.SpeedY = num2 + (double)Rand(10);
				}
				else
				{
					m_tinyBubbleOffsetX = 100.0 * Math.Cos((Sub.Rotation + 40.0) * PI200);
					m_tinyBubbleOffsetY = 100.0 * Math.Sin((Sub.Rotation + 40.0) * PI200);
					mg_ag_Bubble.SpeedX = num2 + (double)Rand(10);
					mg_ag_Bubble.SpeedY = num2 + (double)Rand(10);
				}
				Goto(SubPart("emitR_up"), "show");
				Goto(SubPart("emitL_up"), "show");
				SetBubbleEffect("emitR_down", false);
				SetBubbleEffect("emitL_down", false);
				break;
			case "down":
				if (TinyBubbleN % 2 != 0)
				{
					mg_ag_Bubble.SpeedX = -Rand(10);
					mg_ag_Bubble.SpeedY = 0.0 - num2 - (double)Rand(10);
				}
				else
				{
					mg_ag_Bubble.SpeedX = Rand(10);
					mg_ag_Bubble.SpeedY = 0.0 - num2 - (double)Rand(10);
				}
				Goto(SubPart("emitR_down"), "show");
				Goto(SubPart("emitL_down"), "show");
				SetBubbleEffect("emitR_up", false);
				SetBubbleEffect("emitL_up", false);
				break;
			}
			m_tinyBubbleCount = 4;
			if (mg_ag_Clip != null)
			{
				mg_ag_Clip.SetPosition(Sub.X + m_tinyBubbleOffsetX, Sub.Y + m_tinyBubbleOffsetY);
			}
			Flood += 0.5;
			UpdateFloodGraphics();
		}

		public void PlayerReset()
		{
			if (Lives > 0)
			{
				Lives--;
				Evacuate = false;
				SubAlive = true;
				Flood = 1.0;
				UpdateFloodGraphics();
				Sub.GotoAndStop("normal");
				mg_ag_Clip mg_ag_Clip = Sub.Child("cabin");
				if (mg_ag_Clip != null)
				{
					mg_ag_Clip.Visible = true;
				}
				mg_ag_Clip mg_ag_Clip2 = Mc.Child("cabin");
				if (mg_ag_Clip2 != null)
				{
					mg_ag_Clip2.Remove();
				}
				Sub.Rotation = 0.0;
				Wallspin = 0.0;
				SpeedX = 0.0;
				SpeedY = 0.0;
				Speed = 0.0;
				Thread = 0;
				UpdateWaterRotation();
				Sub.SetPosition(Playerx, Playery);
				Sub.XScale = 100.0;
				Sub.YScale = 100.0;
				Sub.Visible = true;
				MouthOpen = false;
				Goto(Sub.Child("jaw"), "still");
				PlayerInvincible = false;
				CameraLocked = false;
				DisableExit = false;
				if (HasPuffle)
				{
					SetupPuffle();
				}
				CompleteC3 = false;
			}
			else if (Treasure < ShippartsNeeded)
			{
				bool ok = Treasure > 0;
				DeleteGameplay();
				DisableExit = false;
				MyGame.GotoAndStop("gameover");
				mg_ag_Clip mg_ag_Clip3 = MyGame.Child("endArt");
				if (mg_ag_Clip3 != null)
				{
					mg_ag_Clip3.GotoAndStop(ok ? "ok" : "bad");
					if (HasPuffle)
					{
						Goto(mg_ag_Clip3.Find("art.puffle"), "show");
					}
				}
			}
		}

		private void Steer()
		{
			bool left = Input.Left;
			bool up = Input.Up;
			bool right = Input.Right;
			bool down = Input.Down;
			bool space = Input.Space;
			mg_ag_Clip mg_ag_Clip = Sub.Child("flipperL");
			mg_ag_Clip mg_ag_Clip2 = Sub.Child("flipperR");
			mg_ag_Clip mg_ag_Clip3 = SubPart("cabin.pilot.penguin");
			if (up)
			{
				if (Flood < 100.0)
				{
					Goto(mg_ag_Clip, "paddleUP");
					Goto(mg_ag_Clip2, "paddleUP");
					Goto(mg_ag_Clip3, "up");
					m_steerDirection = "up";
					if (!m_atsurface)
					{
						Speed += m_streng - Gravity;
						SpeedY -= 0.05 - Gravity;
					}
					if (TinyBubbleN % 2 == 0)
					{
						m_tinyBubbleOffsetX = -100.0 * Math.Cos((Sub.Rotation - 40.0) * PI200);
						m_tinyBubbleOffsetY = -100.0 * Math.Sin((Sub.Rotation - 40.0) * PI200);
					}
					else
					{
						m_tinyBubbleOffsetX = 100.0 * Math.Cos((Sub.Rotation + 40.0) * PI200);
						m_tinyBubbleOffsetY = 100.0 * Math.Sin((Sub.Rotation + 40.0) * PI200);
					}
					LoseAir();
				}
			}
			else if (down)
			{
				if (Flood < 100.0)
				{
					Goto(mg_ag_Clip, "paddleDOWN");
					Goto(mg_ag_Clip2, "paddleDOWN");
					Goto(mg_ag_Clip3, "down");
					m_steerDirection = "down";
					Speed -= m_streng * 0.5;
					SpeedY += 0.05;
					if (TinyBubbleN % 2 == 0)
					{
						m_tinyBubbleOffsetX = -70.0 * Math.Cos((Sub.Rotation - 16.0) * PI200);
						m_tinyBubbleOffsetY = -70.0 * Math.Sin((Sub.Rotation - 16.0) * PI200);
					}
					else
					{
						m_tinyBubbleOffsetX = 70.0 * Math.Cos((Sub.Rotation + 16.0) * PI200);
						m_tinyBubbleOffsetY = 70.0 * Math.Sin((Sub.Rotation + 16.0) * PI200);
					}
					LoseAir();
				}
			}
			else
			{
				if (right)
				{
					if (Flood < 100.0)
					{
						Sub.Rotation += Speed * 0.5;
						UpdateWaterRotation();
						if (!m_atsurface)
						{
							Speed += m_streng * 0.5;
							SpeedY -= 0.025;
						}
						SpeedX += 0.2;
						Goto(mg_ag_Clip, "paddleUP");
						Goto(mg_ag_Clip3, "left");
						mg_ag_Clip3 = SubPart("cabin.pilot.penguin");
						if (mg_ag_Clip3 != null)
						{
							mg_ag_Clip3.XScale = -100.0;
						}
						if (left)
						{
							m_steerDirection = "up";
						}
						else
						{
							m_steerDirection = "right";
							m_tinyBubbleOffsetX = -100.0 * Math.Cos((Sub.Rotation - 40.0) * PI200);
							m_tinyBubbleOffsetY = -100.0 * Math.Sin((Sub.Rotation - 40.0) * PI200);
						}
						LoseAir();
					}
				}
				else
				{
					Goto(mg_ag_Clip, "still");
					Goto(mg_ag_Clip3, "still");
					if (m_steerDirection == "down" && mg_ag_Clip != null)
					{
						Goto(mg_ag_Clip.Child("flipper"), "fromDown");
					}
				}
				if (left)
				{
					if (Flood < 100.0)
					{
						Sub.Rotation -= Speed * 0.5;
						UpdateWaterRotation();
						if (!m_atsurface)
						{
							Speed += m_streng * 0.5;
							SpeedY -= 0.025;
						}
						SpeedX -= 0.2;
						Goto(mg_ag_Clip2, "paddleUP");
						mg_ag_Clip3 = SubPart("cabin.pilot.penguin");
						if (right)
						{
							Goto(mg_ag_Clip3, "up");
							m_steerDirection = "up";
						}
						else
						{
							Goto(mg_ag_Clip3, "left");
							mg_ag_Clip3 = SubPart("cabin.pilot.penguin");
							if (mg_ag_Clip3 != null)
							{
								mg_ag_Clip3.XScale = 100.0;
							}
							m_steerDirection = "left";
						}
						m_tinyBubbleOffsetX = 100.0 * Math.Cos((Sub.Rotation + 40.0) * PI200);
						m_tinyBubbleOffsetY = 100.0 * Math.Sin((Sub.Rotation + 40.0) * PI200);
						LoseAir();
					}
				}
				else
				{
					Goto(mg_ag_Clip2, "still");
					if (m_steerDirection == "down" && mg_ag_Clip2 != null)
					{
						Goto(mg_ag_Clip2.Child("flipper"), "fromDown");
					}
					if (!right && m_steerDirection != "none")
					{
						m_steerDirection = "none";
						SetBubbleEffect("emitR_up", false);
						SetBubbleEffect("emitL_up", false);
						SetBubbleEffect("emitR_down", false);
						SetBubbleEffect("emitL_down", false);
					}
				}
			}
			mg_ag_Clip mg_ag_Clip4 = Sub.Child("jaw");
			if (space && !MouthOpen && !PickupSmall)
			{
				Goto(mg_ag_Clip4, "open");
				MouthOpen = true;
			}
			if (MouthOpen)
			{
				Claw(space);
			}
			mg_ag_Clip4 = Sub.Child("jaw");
			if (ArmYPos() > ArmYLimit)
			{
				StopSFX("sndArmExtend");
				SetArmY(ArmYLimit);
			}
			else if (MouthOpen && mg_ag_Clip4 != null)
			{
				mg_ag_Clip mg_ag_Clip5 = mg_ag_Clip4.Child("gear1");
				mg_ag_Clip mg_ag_Clip6 = mg_ag_Clip4.Child("gear2");
				if (mg_ag_Clip5 != null)
				{
					mg_ag_Clip5.Rotation += ArmY * 2.0;
				}
				if (mg_ag_Clip6 != null)
				{
					mg_ag_Clip6.Rotation -= ArmY * 2.0;
				}
			}
			mg_ag_Clip mg_ag_Clip7 = SubPart("gears.gearsLeft");
			mg_ag_Clip mg_ag_Clip8 = SubPart("gears.gearsRight");
			Goto(mg_ag_Clip7, m_steerDirection);
			Goto(mg_ag_Clip8, m_steerDirection);
		}

		private void Claw(bool _space)
		{
			mg_ag_Clip mg_ag_Clip = ArmClip();
			mg_ag_Clip mg_ag_Clip2 = (mg_ag_Clip != null) ? mg_ag_Clip.Child("claw") : null;
			if (_space)
			{
				if (ArmYPos() < ArmYLimit && !PickupSmall)
				{
					ArmY += 1.0;
					StopSFX("sndArmRetract");
					if (SoundAllowed)
					{
						AddSFX("sndArmExtend", 99, 20);
					}
				}
				if (!PickupSmall)
				{
					Goto(mg_ag_Clip2, "open");
					ClawOpen = true;
				}
				if (Pickup)
				{
					Pickup = false;
					SetPartPickup(PartN, false);
					SetArmY(ArmYPos() - 20.0);
					ArmY -= 10.0;
				}
				else if (PickupSmall)
				{
					ArmY -= 2.0;
					Pickup = false;
					SetPartPickup(PartN, false);
				}
			}
			else
			{
				if (!Pickup && ClawOpen)
				{
					Goto(mg_ag_Clip2, "closed");
					ClawOpen = false;
					for (int i = 1; i <= Shipparts; i++)
					{
						mg_ag_Clip mg_ag_Clip3 = Part(i);
						if (mg_ag_Clip3 == null)
						{
							continue;
						}
						mg_ag_Part mg_ag_Part = PartData(mg_ag_Clip3);
						if (mg_ag_Part.Collected)
						{
							continue;
						}
						double num = Round(Sub.X - mg_ag_Clip3.X);
						double num2 = Round(Sub.Y - mg_ag_Clip3.Y);
						double num3 = Round(Math.Sqrt(num * num + num2 * num2));
						if (!(num3 < 300.0) || PickupSmall || Pickup)
						{
							continue;
						}
						mg_ag_Clip mg_ag_Clip4 = mg_ag_Clip3.Child("hitBox");
						double x = Mc.X + ClawX();
						double y = Mc.Y + Sub.Y + ArmBaseY() + ArmYPos() + 50.0;
						if (mg_ag_Clip4 != null && mg_ag_Clip4.HitTestPoint(x, y, true))
						{
							if (mg_ag_Part.LockedCam)
							{
								mg_ag_Part.LockedCam = false;
								CameraLocked = false;
							}
							Pickup = true;
							mg_ag_Part.Pickup = true;
							mg_ag_Part.PauseMode = false;
							Goto(mg_ag_Clip3.Child("art"), "wobble");
							m_popuptxt = MyGame.Attach(Sym(SG, "ItemFoundpopup"), "popuptxt", 3003);
							if (m_popuptxt != null)
							{
								m_popuptxt.SetPosition(7.0, 434.0);
								m_popuptxt.Data = mg_ag_Part.DisplayTxt;
								SetDeepText(m_popuptxt, "displaytxt", mg_ag_Part.DisplayTxt);
								mg_ag_Clip mg_ag_Clip5 = m_popuptxt.Child("popup");
								if (mg_ag_Clip5 != null)
								{
									ResizePopup(mg_ag_Clip5);
								}
							}
							ArmY = 0.0;
							PartN = i;
							mg_ag_Part.OffsetX = mg_ag_Clip3.X - ClawX();
							mg_ag_Part.OffsetY = mg_ag_Clip3.Y - (Sub.Y + ArmBaseY() + ArmYPos());
						}
					}
				}
				if (!Pickup)
				{
					ArmY -= 2.0;
					if (SoundAllowed)
					{
						AddSFX("sndArmRetract", 99, 20);
					}
				}
				StopSFX("sndArmExtend");
			}
			ArmY *= 0.9;
			SetArmY(ArmYPos() + ArmY);
			double num4 = ArmYPos();
			string text = (num4 > 10.0) ? "long" : ((num4 > -25.0) ? "medium" : ((num4 > -60.0) ? "short" : "hide"));
			if (m_armState != text)
			{
				Goto(ArmClip(), text);
				m_armState = text;
			}
			if (!(ArmYPos() < ArmGround))
			{
				return;
			}
			StopSFX("sndArmRetract");
			StopSFX("sndArmExtend");
			if (PickupSmall)
			{
				AddSFX("sndCowbell", 1, 80);
				mg_ag_Clip mg_ag_Clip6 = Mc.Child("smallItem");
				mg_ag_Clip mg_ag_Clip7 = (mg_ag_Clip6 != null) ? mg_ag_Clip6.Child("art") : null;
				mg_ag_SmallItem mg_ag_SmallItem = (mg_ag_Clip7 != null) ? (mg_ag_Clip7.Data as mg_ag_SmallItem) : null;
				if (mg_ag_SmallItem != null)
				{
					Coins += mg_ag_SmallItem.Appraise;
				}
				PickupSmall = false;
				Goto(mg_ag_Clip7, "collected");
				if (mg_ag_SmallItem != null)
				{
					if (mg_ag_SmallItem.Secret)
					{
						CompleteC2 = true;
					}
					else if (mg_ag_SmallItem.WhitePearl)
					{
						WhitePearlsFound++;
					}
				}
			}
			else
			{
				AddSFX("sndTrapDoor", 1, 50);
			}
			SetArmY(ArmGround);
			ArmY = 0.0;
			Goto(Sub.Child("jaw"), "close");
			MouthOpen = false;
			Pickup = false;
			if (_space)
			{
				Goto(Sub.Child("jaw"), "still");
			}
		}

		public void SetPartPickup(int _n, bool _value)
		{
			mg_ag_Clip mg_ag_Clip = Part(_n);
			if (mg_ag_Clip != null)
			{
				PartData(mg_ag_Clip).Pickup = _value;
			}
		}

		public void DropPickup()
		{
			Pickup = false;
			SetPartPickup(PartN, false);
		}

		private void GameEnterFrame(mg_ag_Clip _clip)
		{
			if (!m_gameplayActive || Mc == null || Sub == null)
			{
				return;
			}
			int thread = Thread;
			m_atsurface = false;
			double x = Sub.X - m_halfScreenx;
			double y = Sub.Y - m_halfScreeny;
			if (m_lastx + 2.0 < Mc.X)
			{
				m_lastx = Mc.X;
				m_refreshTiles = true;
			}
			else if (m_lastx - 2.0 > Mc.X)
			{
				m_lastx = Mc.X;
				m_refreshTiles = true;
			}
			else if (m_lasty + 2.0 < Mc.Y)
			{
				m_lasty = Mc.Y;
				m_refreshTiles = true;
			}
			else if (m_lasty - 2.0 > Mc.Y)
			{
				m_lasty = Mc.Y;
				m_refreshTiles = true;
			}
			UpdateMaps(x, y);
			m_refreshTiles = false;
			if (thread == 3 || thread == 0)
			{
				if (!DepthLocked)
				{
					ChangeDepth();
				}
				if (Input.HasPointer && Input.MouseY < 50.0)
				{
					m_lastMouseY = m_currentMouseY;
					m_currentMouseY = Input.MouseY;
					if (m_currentMouseY != m_lastMouseY)
					{
						HudShow();
					}
				}
			}
			CheckTile();
			if (!m_gameplayActive)
			{
				return;
			}
			if (thread > 0 && HazardsBoundsHitSub())
			{
				SubDetectBig();
			}
			if (MouthOpen)
			{
				ClawDetectBig();
			}
			if (thread < 3)
			{
				if (thread == 1)
				{
					if (Sub.X < 50.0)
					{
						Sub.X = 50.0;
						SpeedX = Math.Abs(SpeedX);
					}
				}
				else if (thread == 2 && Sub.X > Mapx2 - 50.0)
				{
					Sub.X = Mapx2 - 50.0;
					SpeedX = Math.Abs(SpeedX) * -1.0;
				}
			}
			else if (thread == 3 && Sub.Y > Mapy2 - 50.0)
			{
				Sub.Y = Mapy2 - 50.0;
				SpeedY = Math.Abs(SpeedY) * -1.0;
			}
			if (Sub.Y < 0.0)
			{
				Sub.Y = 0.0;
				SpeedY = Math.Abs(SpeedY) * 10.0;
				if (SpeedY > 30.0)
				{
					SpeedY = 30.0;
				}
			}
			double flood = Flood;
			if (flood >= 100.0)
			{
				if (!Evacuate)
				{
					Evacuate = true;
					SubAlive = false;
					SetBubbleEffect("emitR_up", false);
					SetBubbleEffect("emitL_up", false);
					SetBubbleEffect("emitR_down", false);
					SetBubbleEffect("emitL_down", false);
					Pickup = false;
					SetPartPickup(PartN, false);
					ArmY = 0.0;
					SetArmY(-60.1);
					DisableExit = true;
				}
			}
			else
			{
				string text = (flood >= 90.0) ? "evacuate" : ((flood >= 60.0) ? "freakin" : ((flood >= 40.0) ? "concerned" : "calm"));
				if (m_playerState != text)
				{
					Goto(SubPart("cabin.pilot"), text);
					m_playerState = text;
				}
			}
			if (SubAlive)
			{
				Steer();
			}
			if (Speed > 6.0)
			{
				Speed = 6.0;
			}
			if (SpeedX > 6.0)
			{
				SpeedX = 6.0;
			}
			else if (SpeedX < -6.0)
			{
				SpeedX = -6.0;
			}
			else if (SpeedY > 6.0)
			{
				SpeedY = 6.0;
			}
			else if (SpeedY < -6.0)
			{
				SpeedY = -6.0;
			}
			Speed *= 0.95;
			SpeedX *= 0.99;
			SpeedY *= 0.99;
			m_subgravity = Flood * 0.0005;
			SpeedY += m_subgravity;
			SubMotionX = Math.Sin(Sub.Rotation * PI200) * Speed + SpeedX;
			SubMotionY = Math.Cos(Sub.Rotation * PI200) * Speed * -1.2 + SpeedY;
			if (SubMotionY > 0.0)
			{
				if (HasSeaGround)
				{
					int num = 0;
					while (Sub.Y + ArmBaseY() + ArmYPos() > SeaGround + 0.1 && num < 100000)
					{
						SetArmY(ArmYPos() - 0.1);
						Sub.Y -= 0.1;
						SpeedY -= 0.02;
						SubMotionY -= 0.02;
						RotateGears(-2.0);
						num++;
					}
				}
			}
			else if (HasSeaGround && Sub.Y + ArmBaseY() + ArmYPos() > SeaGround)
			{
				SetArmY(ArmYPos() + ArmY * 0.1);
				Sub.Y -= ArmY * 0.1;
				SubMotionY = ArmY * -1.0;
				SpeedY = ArmY * -1.0;
				ArmY *= 0.9;
				RotateGears(-2.0);
			}
			if (Compressed)
			{
				SpeedBoost = 4.0;
			}
			else if (SpeedBoost > 1.5)
			{
				SpeedBoost *= 0.9;
				if (SpeedBoost < 1.5)
				{
					SpeedBoost = 1.5;
				}
			}
			SubMotionX *= SpeedBoost;
			SubMotionY *= SpeedBoost;
			Sub.SetPosition(Sub.X + SubMotionX, Sub.Y + SubMotionY);
			if (Math.Abs(Wallspin) > 0.1)
			{
				Wallspin *= 0.6;
				Sub.Rotation += Wallspin;
				UpdateWaterRotation();
			}
			if (Math.Abs(Sub.Rotation) > 30.0)
			{
				Sub.Rotation *= 0.978;
				UpdateWaterRotation();
			}
			else if (Math.Abs(Sub.Rotation) > 2.0)
			{
				Sub.Rotation *= 0.98;
				UpdateWaterRotation();
			}
			if (Pickup)
			{
				mg_ag_Clip mg_ag_Clip = Part(PartN);
				if (mg_ag_Clip != null)
				{
					mg_ag_Part mg_ag_Part = PartData(mg_ag_Clip);
					Gravity = mg_ag_Part.Gravity;
					mg_ag_Clip mg_ag_Clip2 = ArmClip();
					double num2 = (mg_ag_Clip2 != null) ? mg_ag_Clip2.YScale : 100.0;
					double num3 = num2 + (ArmYPos() - ArmGround) - ArmBaseY() + mg_ag_Part.OffsetY;
					mg_ag_Clip.SetPosition(num3 * Math.Cos((Sub.Rotation + 90.0) * DEG) + Sub.X, num3 * Math.Sin((Sub.Rotation + 90.0) * DEG) + Sub.Y);
					mg_ag_Clip.Rotation = Sub.Rotation;
				}
			}
			else
			{
				Gravity = 0.0;
			}
			if (Evacuate)
			{
				HudShow();
				mg_ag_Clip mg_ag_Clip3 = Sub.Child("cabin");
				if (mg_ag_Clip3 != null && mg_ag_Clip3.Visible)
				{
					mg_ag_Clip mg_ag_Clip4 = Mc.Attach(Sym(SG, "sub_cabin_evacuate"), "cabin", 3002);
					if (mg_ag_Clip4 != null)
					{
						mg_ag_Clip4.SetPosition(Sub.X + mg_ag_Clip3.X, Sub.Y + mg_ag_Clip3.Y);
						mg_ag_Clip4.Data = new double[2] { SpeedX, SpeedY };
					}
					Sub.GotoAndStop("flooded");
					mg_ag_Clip3 = Sub.Child("cabin");
					if (mg_ag_Clip3 != null)
					{
						mg_ag_Clip3.Visible = false;
					}
					m_steerDirection = "none";
					StopSFX("sndArmRetract");
					StopSFX("sndArmExtend");
					AddSFX("sndEjectPodAction", 1, 100);
					AddSFX("sndEjectPodAfter", 1, 100, 1500);
					Pickup = false;
				}
				SpeedY += 0.04;
				SpeedY *= 0.98;
			}
			for (int i = 1; i <= Shipparts; i++)
			{
				if (!m_gameplayActive)
				{
					return;
				}
				UpdatePart(i);
			}
			if (HasPuffle)
			{
				PinkPuffleFunctions();
			}
			if (CoinCount < Coins)
			{
				if (CoinCount + 200 < Coins)
				{
					CoinCount += 25;
				}
				else if (CoinCount + 100 < Coins)
				{
					CoinCount += 15;
				}
				else if (CoinCount + 50 < Coins)
				{
					CoinCount += 5;
				}
				else
				{
					CoinCount++;
				}
				HudShow();
			}
			Thread++;
			if (Thread > 5)
			{
				Thread = 1;
			}
			if (CompleteC4 > 0)
			{
				CompleteC4--;
				if (ChallengeMode[LevelNum] == 4 && m_alarmClock != null)
				{
					int num4 = (int)Round(100.0 * ((double)CompleteC4 / (double)TimeLimit));
					Goto(m_alarmClock.Child("art"), Mathf.Max(1, num4));
				}
			}
			Helper();
		}

		private void RotateGears(double _amount)
		{
			mg_ag_Clip mg_ag_Clip = Sub.Child("jaw");
			if (mg_ag_Clip == null)
			{
				return;
			}
			mg_ag_Clip mg_ag_Clip2 = mg_ag_Clip.Child("gear1");
			mg_ag_Clip mg_ag_Clip3 = mg_ag_Clip.Child("gear2");
			if (mg_ag_Clip2 != null)
			{
				mg_ag_Clip2.Rotation += _amount;
			}
			if (mg_ag_Clip3 != null)
			{
				mg_ag_Clip3.Rotation -= _amount;
			}
		}

		private bool HazardAt(double _x, double _y)
		{
			return HazardsHit(_x, _y);
		}

		private void UpdatePart(int _i)
		{
			mg_ag_Clip mg_ag_Clip = Part(_i);
			if (mg_ag_Clip == null)
			{
				return;
			}
			mg_ag_Part mg_ag_Part = PartData(mg_ag_Clip);
			mg_ag_Part.InSafe = false;
			int col = Int(mg_ag_Clip.X / TileSize);
			int row = Int(mg_ag_Clip.Y / TileSize);
			bool flag = false;
			double num = mg_ag_Clip.X + Mc.X;
			if (num < 900.0 && num > -140.0)
			{
				double num2 = mg_ag_Clip.Y + Mc.Y;
				if (num2 < 620.0 && num2 > -140.0)
				{
					flag = true;
				}
			}
			mg_ag_Clip mg_ag_Clip2 = mg_ag_Clip.Child("art");
			if (!flag)
			{
				if (!mg_ag_Part.Hidden)
				{
					mg_ag_Part.Hidden = true;
					Goto(mg_ag_Clip2, "hide");
				}
			}
			else if (mg_ag_Part.Hidden && !mg_ag_Part.Collected)
			{
				mg_ag_Part.Hidden = false;
				Goto(mg_ag_Clip2, "still");
			}
			if (!mg_ag_Part.PauseMode && !mg_ag_Part.Collected)
			{
				double width = mg_ag_Clip.Width;
				double height = mg_ag_Clip.Height;
				bool flag2 = HazardAt(Mc.X + mg_ag_Clip.X - width * 0.5, Mc.Y + mg_ag_Clip.Y - height * 0.5);
				bool flag3 = HazardAt(Mc.X + mg_ag_Clip.X + width * 0.5, Mc.Y + mg_ag_Clip.Y - height * 0.5);
				bool flag4 = false;
				int num3 = TileLink(row, col);
				if (HazardAt(Mc.X + mg_ag_Clip.X, Mc.Y + mg_ag_Clip.Y))
				{
					flag4 = true;
				}
				else if (num3 > 1399 && num3 < 1700)
				{
					mg_ag_Part.MotionX *= -1.0;
					mg_ag_Part.InSafe = true;
				}
				else
				{
					flag4 = false;
					if (mg_ag_Part.Pickup)
					{
						if (ArmYPos() > ArmYLimit)
						{
							SpeedY += mg_ag_Part.Gravity;
						}
						else
						{
							ArmY += mg_ag_Part.Gravity * 10.0;
						}
					}
				}
				mg_ag_Part.Collision = flag2 || flag3 || flag4;
				if (!mg_ag_Part.Pickup)
				{
					double num4 = Round(NetX - mg_ag_Clip.X);
					double num5 = Round(NetY - mg_ag_Clip.Y);
					double num6 = Round(Math.Sqrt(num4 * num4 + num5 * num5));
					if (num6 < 500.0 && !mg_ag_Part.Collected)
					{
						if (!mg_ag_Part.LockedCam)
						{
							CameraLocked = true;
							McXtarget = (mg_ag_Clip.X - 380.0) * -1.0;
							McYtarget = (mg_ag_Clip.Y - 240.0) * -1.0;
							mg_ag_Part.LockedCam = true;
						}
					}
					else if (mg_ag_Part.LockedCam)
					{
						mg_ag_Part.LockedCam = false;
						CameraLocked = false;
					}
					if (num3 > 1099 && num3 < 1200 && !mg_ag_Part.Collected)
					{
						mg_ag_TileRef mg_ag_TileRef = Cell(m_map, row, col);
						mg_ag_Clip mg_ag_Clip3 = (mg_ag_TileRef != null && mg_ag_TileRef.Mc != null && !mg_ag_TileRef.Mc.Removed) ? mg_ag_TileRef.Mc.Child("art") : null;
						if (mg_ag_Clip3 != null && mg_ag_Clip3.HitTestPoint(Mc.X + mg_ag_Clip.X, Mc.Y + mg_ag_Clip.Y, true))
						{
							if (mg_ag_Part.LockedCam)
							{
								mg_ag_Part.LockedCam = false;
								CameraLocked = false;
							}
							HitNet(mg_ag_Clip, mg_ag_Part);
							if (!m_gameplayActive)
							{
								return;
							}
							if (Treasure >= ShippartsNeeded)
							{
								mg_ag_Clip mg_ag_Clip4 = MyGame.Attach(Sym(SG, "allpartsfound"), "popuptxt2", 3004);
								DisableExit = true;
								SoundAllowed = false;
								if (mg_ag_Clip4 != null)
								{
									mg_ag_Clip4.SetPosition(380.0, 167.0);
								}
							}
						}
					}
					if (mg_ag_Part.Removed || mg_ag_Clip.Removed)
					{
						return;
					}
					if (!flag4 && !mg_ag_Part.InSafe && !mg_ag_Part.PauseMode && !mg_ag_Part.Collected)
					{
						mg_ag_Part.MotionY += 0.6;
						mg_ag_Clip.Rotation *= 0.98;
					}
					else if (flag4)
					{
						mg_ag_Part.MotionX *= 0.5;
						if (mg_ag_Part.MotionY > 1.0)
						{
							mg_ag_Part.MotionY *= mg_ag_Part.Gravity * -10.0 - 0.5;
						}
						else
						{
							mg_ag_Part.PauseMode = true;
							mg_ag_Part.Popped = false;
							mg_ag_Part.MotionY = 0.0;
							mg_ag_Part.MotionX = 0.0;
							mg_ag_Part.HasCurrentMX = false;
						}
					}
					if (flag2 && !mg_ag_Part.PauseMode && !mg_ag_Part.Collected)
					{
						mg_ag_Part.MotionX = Math.Abs(mg_ag_Part.MotionX);
					}
					else if (flag3 && !mg_ag_Part.PauseMode && !mg_ag_Part.Collected)
					{
						mg_ag_Part.MotionX = Math.Abs(mg_ag_Part.MotionX) * -1.0;
					}
					mg_ag_Part.MotionY *= 0.9;
					mg_ag_Part.MotionX *= 0.98;
					mg_ag_Clip.SetPosition(mg_ag_Clip.X + mg_ag_Part.MotionX, mg_ag_Clip.Y + mg_ag_Part.MotionY);
					return;
				}
				mg_ag_Part.MotionY = 0.0;
				mg_ag_Part.LastMX = mg_ag_Part.CurrentMX;
				mg_ag_Part.HasLastMX = mg_ag_Part.HasCurrentMX;
				mg_ag_Part.CurrentMX = mg_ag_Clip.X;
				mg_ag_Part.HasCurrentMX = true;
				if (mg_ag_Part.HasLastMX)
				{
					mg_ag_Part.MotionX = mg_ag_Part.CurrentMX - mg_ag_Part.LastMX;
					if (Math.Abs(mg_ag_Part.MotionX) > 10.0)
					{
						mg_ag_Part.MotionX = SpeedX;
					}
				}
				else
				{
					mg_ag_Part.MotionX = SpeedX;
				}
				if (flag2 && mg_ag_Part.MotionX < -2.0)
				{
					Wallspin -= 8.0;
					mg_ag_Part.MotionX = Math.Abs(mg_ag_Part.MotionX);
					if (Pickup)
					{
						Pickup = false;
						SetPartPickup(PartN, false);
						ArmY -= 10.0;
					}
				}
				else if (flag3 && mg_ag_Part.MotionX > 2.0)
				{
					Wallspin += 8.0;
					mg_ag_Part.MotionX = Math.Abs(mg_ag_Part.MotionX) * -1.0;
					if (Pickup)
					{
						Pickup = false;
						SetPartPickup(PartN, false);
						ArmY -= 10.0;
					}
				}
			}
			else
			{
				if (mg_ag_Part.Pickup || mg_ag_Part.Collected || !mg_ag_Part.PauseMode || mg_ag_Part.Popped)
				{
					return;
				}
				double num7 = Round(Sub.X - mg_ag_Clip.X);
				double num8 = Round(Sub.Y - mg_ag_Clip.Y);
				double num9 = Round(Math.Sqrt(num7 * num7 + num8 * num8));
				if (!(num9 <= 500.0))
				{
					return;
				}
				double height2 = mg_ag_Clip.Height;
				if (HazardAt(Mc.X + mg_ag_Clip.X, Mc.Y + mg_ag_Clip.Y - height2 + 10.0))
				{
					for (int j = 0; j < 4; j++)
					{
						mg_ag_Clip.Y -= height2;
						height2 = mg_ag_Clip.Height;
						if (j == 3 || !HazardAt(Mc.X + mg_ag_Clip.X, Mc.Y + mg_ag_Clip.Y - height2 + 10.0))
						{
							break;
						}
					}
				}
				else if (HazardAt(Mc.X + mg_ag_Clip.X, Mc.Y + mg_ag_Clip.Y - 20.0))
				{
					for (int k = 0; k < 3; k++)
					{
						mg_ag_Clip.Y -= 10.0;
						if (k == 2 || !HazardAt(Mc.X + mg_ag_Clip.X, Mc.Y + mg_ag_Clip.Y - 20.0))
						{
							break;
						}
					}
				}
				else if (HazardAt(Mc.X + mg_ag_Clip.X, Mc.Y + mg_ag_Clip.Y - 11.0))
				{
					mg_ag_Clip.Y -= 1.0;
					if (HazardAt(Mc.X + mg_ag_Clip.X, Mc.Y + mg_ag_Clip.Y - 11.0))
					{
						mg_ag_Clip.Y -= 1.0;
					}
				}
				else if (HazardAt(Mc.X + mg_ag_Clip.X, Mc.Y + mg_ag_Clip.Y - 10.0))
				{
					mg_ag_Clip.Y -= 0.1;
				}
				else
				{
					mg_ag_Part.Popped = true;
				}
			}
		}

		private void Helper()
		{
			if (Flood > 10.0 && !HelperOver && !HelperOn)
			{
				mg_ag_Clip mg_ag_Clip = NearestBubble(out var num);
				if (mg_ag_Clip != null && (num < 2000.0 || num >= 50.0))
				{
					HelperOn = true;
					Mc.Attach(Sym(SG, "helperArrow"), "helperArrow", 999);
				}
			}
			if (!HelperOn)
			{
				return;
			}
			double num2;
			mg_ag_Clip mg_ag_Clip2 = NearestBubble(out num2);
			mg_ag_Clip mg_ag_Clip3 = Mc.Child("helperArrow");
			if (mg_ag_Clip2 == null || mg_ag_Clip2.Removed)
			{
				if (mg_ag_Clip3 != null)
				{
					mg_ag_Clip3.Remove();
				}
				HelperOn = false;
				return;
			}
			double x = mg_ag_Clip2.X;
			double y = mg_ag_Clip2.Y;
			double x2 = Sub.X;
			double y2 = Sub.Y;
			double num3 = x - x2;
			double num4 = y - y2;
			double num5 = Round(x - x2);
			double num6 = Round(y - y2);
			double num7 = Round(Math.Sqrt(num5 * num5 + num6 * num6));
			double num8 = Round(Math.Atan2(num4, num3) / Math.PI * 180.0);
			double num9 = num5 / num7;
			double num10 = num6 / num7;
			if (num7 > 2000.0 || double.IsNaN(num7 * 0.0))
			{
				if (mg_ag_Clip3 != null)
				{
					mg_ag_Clip3.Remove();
				}
				HelperOn = false;
			}
			else if (num7 > 250.0)
			{
				num7 = 250.0;
			}
			else if (num7 < 50.0)
			{
				if (mg_ag_Clip3 != null)
				{
					mg_ag_Clip3.Remove();
				}
				HelperOn = false;
				HelperOver = true;
			}
			num5 = num9 * num7;
			num6 = num10 * num7;
			mg_ag_Clip3 = Mc.Child("helperArrow");
			if (mg_ag_Clip3 != null)
			{
				mg_ag_Clip3.Rotation = num8;
				mg_ag_Clip mg_ag_Clip4 = mg_ag_Clip3.Child("hintText");
				if (mg_ag_Clip4 != null)
				{
					mg_ag_Clip4.Rotation = num8 * -1.0;
				}
				if (!double.IsNaN(num5) && !double.IsNaN(num6))
				{
					mg_ag_Clip3.SetPosition(x2 + num5 / 2.0, y2 + 35.0 + num6 / 2.0);
				}
			}
		}

		private mg_ag_Clip NearestBubble(out double _dist)
		{
			_dist = double.MaxValue;
			mg_ag_Clip result = null;
			mg_ag_Clip[] array = new mg_ag_Clip[3] { m_foundBubble1, m_foundBubble2, m_foundBubble3 };
			foreach (mg_ag_Clip mg_ag_Clip in array)
			{
				if (mg_ag_Clip != null && !mg_ag_Clip.Removed)
				{
					double num = Math.Round(mg_ag_Clip.X - Sub.X);
					double num2 = Math.Round(mg_ag_Clip.Y - Sub.Y);
					double num3 = Math.Round(Math.Sqrt(num * num + num2 * num2));
					if (result == null || num3 < _dist)
					{
						_dist = num3;
						result = mg_ag_Clip;
					}
				}
			}
			return result;
		}

		private void CheckTile()
		{
			int num = Int(Sub.X / TileSize);
			int num2 = Int(Sub.Y / TileSize);
			int num3 = TileLink(num2, num);
			int num4 = TileLink(num2 + 1, num);
			mg_ag_TileRef mg_ag_TileRef = Cell(m_map, num2, num);
			mg_ag_TileRef mg_ag_TileRef2 = Cell(m_map, num2 + 1, num);
			mg_ag_Clip mg_ag_Clip = (mg_ag_TileRef != null) ? mg_ag_TileRef.Mc : null;
			mg_ag_Clip mg_ag_Clip2 = (mg_ag_TileRef2 != null) ? mg_ag_TileRef2.Mc : null;
			if (num3 == 1)
			{
				double num5 = (mg_ag_Clip != null) ? mg_ag_Clip.Y : double.NaN;
				double num6 = (mg_ag_Clip != null) ? mg_ag_Clip.X : double.NaN;
				m_safeX = num6 + 0.5 * TileSize;
				m_safeY = num5 + 0.5 * TileSize;
			}
			if (Thread % 2 == 0)
			{
				if (num3 >= 2)
				{
					DetectCollision(num3, mg_ag_Clip);
				}
			}
			else if (num4 >= 2)
			{
				DetectCollision(num4, mg_ag_Clip2);
			}
			if (num3 > 1 && num3 < 499)
			{
				if (!m_splashPlaced && SubMotionY < -2.0)
				{
					mg_ag_Clip mg_ag_Clip3 = Mc.Attach(Sym(SG, "splash"), "splash", 100);
					if (mg_ag_Clip3 != null)
					{
						mg_ag_Clip3.SetPosition(Sub.X, Sub.Y + 26.0);
					}
				}
				m_splashPlaced = true;
			}
			else
			{
				m_splashPlaced = false;
			}
		}

		private void DetectCollision(int _type, mg_ag_Clip _tile)
		{
			if (_tile == null || _tile.Removed)
			{
				return;
			}
			int currentFrame = _tile.CurrentFrame;
			if (currentFrame < 2 || currentFrame > m_maxSurface)
			{
				return;
			}
			mg_ag_Clip mg_ag_Clip = Sub.Child("hit");
			mg_ag_Clip mg_ag_Clip2 = _tile.Child("art");
			if (mg_ag_Clip == null || mg_ag_Clip2 == null || !mg_ag_Clip.HitTest(mg_ag_Clip2))
			{
				return;
			}
			if (_type > 1999)
			{
				HurtPlayer();
			}
			else if (_type > 1199)
			{
				_tile.GotoAndStop(1);
			}
			else if (_type > 499)
			{
				if (SpeedY > 0.0)
				{
					SpeedY *= 0.98;
				}
			}
			else if (_type > 1)
			{
				SpeedY += 0.8;
				if (Flood > 1.0)
				{
					SpeedY -= 0.2;
					Flood = 1.0;
					UpdateFloodGraphics();
				}
				m_atsurface = true;
			}
		}

		private void SubDetectBig()
		{
			double num = Sub.X + Mc.X;
			double num2 = Sub.Y + Mc.Y;
			Hit1 = 0;
			Hit2 = 0;
			Hit3 = 0;
			Hit4 = 0;
			Hit5 = 0;
			Hit6 = 0;
			if (SubMotionY < 0.0)
			{
				if (HazardAt(num - 30.0, num2 + 6.0))
				{
					Hit2 = 1;
				}
				if (HazardAt(num, num2 + 6.0))
				{
					Hit5 = 1;
				}
				if (HazardAt(num + 30.0, num2 + 6.0))
				{
					Hit1 = 1;
				}
				if (SubMotionX < 0.0)
				{
					if (HazardAt(num - 45.0, num2 + 60.0))
					{
						Hit3 = 1;
					}
				}
				else if (HazardAt(num + 45.0, num2 + 60.0))
				{
					Hit4 = 1;
				}
			}
			else
			{
				if (HazardAt(num, num2 + 60.0))
				{
					Hit6 = 1;
				}
				if (HazardAt(num - 45.0, num2 + 60.0))
				{
					Hit4 = 1;
				}
				if (HazardAt(num + 45.0, num2 + 60.0))
				{
					Hit3 = 1;
				}
				if (SubMotionX < 0.0)
				{
					if (HazardAt(num - 30.0, num2 + 6.0))
					{
						Hit2 = 1;
					}
				}
				else if (HazardAt(num + 30.0, num2 + 6.0))
				{
					Hit1 = 1;
				}
			}
			TotalHits = Hit1 + Hit2 + Hit3 + Hit4 + Hit5 + Hit6;
			if (TotalHits >= 5)
			{
				if (!double.IsNaN(m_safeX) && !double.IsNaN(m_safeY))
				{
					Sub.SetPosition(m_safeX, m_safeY);
				}
				SpeedX = 0.0;
				SpeedY = 0.0;
			}
			else if (TotalHits > 0 && !PlayerInvincible)
			{
				HurtPlayer();
			}
		}

		private void ClawDetectBig()
		{
			if (Pickup)
			{
				mg_ag_Clip mg_ag_Clip = Part(PartN);
				if (mg_ag_Clip != null)
				{
					double height = mg_ag_Clip.Height;
					m_offsetClaw = height * 0.5 - (height - (mg_ag_Clip.Y - (Sub.Y + ArmBaseY() + ArmYPos())));
				}
				else
				{
					m_offsetClaw = 0.0;
				}
			}
			else
			{
				m_offsetClaw = 0.0;
			}
			double num = Mc.X + ClawX();
			double y = Mc.Y + Sub.Y + ArmBaseY() + ArmYPos() + 40.0 + m_offsetClaw;
			if (HazardAt(num, y))
			{
				HasSeaGround = true;
				SeaGround = Sub.Y + ArmBaseY() + ArmYPos() + m_offsetClaw;
				if (SubMotionY > 0.0)
				{
					SpeedY *= -1.0;
					Speed *= -1.0;
				}
			}
			else if (HasSeaGround)
			{
				ArmY = SpeedY * -1.0;
				HasSeaGround = false;
			}
			y = Mc.Y + Sub.Y + ArmBaseY() + ArmYPos() + 30.0;
			if (SubMotionX < 0.0)
			{
				if (HazardAt(num - 20.0, y))
				{
					Wallspin -= 0.8;
					if (Pickup)
					{
						Pickup = false;
						SetPartPickup(PartN, false);
					}
				}
			}
			else if (HazardAt(num + 20.0, y))
			{
				Wallspin += 0.8;
				if (Pickup)
				{
					Pickup = false;
					SetPartPickup(PartN, false);
				}
			}
		}

		public void HurtPlayer()
		{
			if (Hit2 + Hit5 + Hit1 > 1 || Hit5 == 1)
			{
				if (SpeedY < -2.0)
				{
					AddSFX("sndCrashLoud", 1, 90);
				}
				else if (SpeedY < 0.0)
				{
					AddSFX("sndCrashSoft", 1, 80);
				}
				SpeedY = Math.Abs(SpeedY) + 0.5;
				Sub.Y += 1.0;
			}
			else if (Hit4 + Hit6 + Hit3 > 1 || Hit6 == 1)
			{
				if (Math.Abs(SpeedY) > 2.0)
				{
					AddSFX("sndCrashLoud", 1, 90);
				}
				else if (Math.Abs(SpeedY) > 0.0)
				{
					AddSFX("sndCrashSoft", 1, 80);
				}
				SpeedY = Math.Abs(SpeedY) * -1.0 - 0.5;
				Sub.Y -= 1.0;
			}
			else if (Hit1 == 1 && Hit3 == 1)
			{
				if (SpeedX > 2.0)
				{
					AddSFX("sndCrashLoud", 1, 90);
				}
				else if (SpeedX > 0.0)
				{
					AddSFX("sndCrashSoft", 1, 80);
				}
				SpeedX = Math.Abs(SpeedX) * -1.0 - 0.5;
			}
			else if (Hit2 == 1 && Hit4 == 1)
			{
				if (SpeedX < -2.0)
				{
					AddSFX("sndCrashLoud", 1, 90);
				}
				else if (SpeedX < 0.0)
				{
					AddSFX("sndCrashSoft", 1, 80);
				}
				SpeedX = Math.Abs(SpeedX) + 0.5;
			}
			else if (Hit1 == 1)
			{
				if (SpeedX > 2.0 || SpeedY < -2.0)
				{
					AddSFX("sndCrashLoud", 1, 90);
				}
				else if (SpeedX > 0.0 || SpeedY < 0.0)
				{
					AddSFX("sndCrashSoft", 1, 80);
				}
				if (Sub.Rotation < 5.0)
				{
					Wallspin = 10.0;
				}
				SpeedX = Math.Abs(SpeedX) * -1.0 - 0.5;
				SpeedY = Math.Abs(SpeedY) + 0.5;
			}
			else if (Hit2 == 1)
			{
				if (SpeedX < -2.0 || SpeedY < -2.0)
				{
					AddSFX("sndCrashLoud", 1, 90);
				}
				else if (SpeedX < 0.0 || SpeedY < 0.0)
				{
					AddSFX("sndCrashSoft", 1, 80);
				}
				if (Sub.Rotation > -5.0)
				{
					Wallspin = -10.0;
				}
				SpeedX = Math.Abs(SpeedX) + 0.5;
				SpeedY = Math.Abs(SpeedY) + 0.5;
			}
			else if (Hit3 == 1)
			{
				if (SpeedX > 2.0 || SpeedY > 2.0)
				{
					AddSFX("sndCrashLoud", 1, 90);
				}
				else if (SpeedX > 0.0 || SpeedY > 0.0)
				{
					AddSFX("sndCrashSoft", 1, 80);
				}
				if (Sub.Rotation > -5.0)
				{
					Wallspin = -10.0;
				}
				SpeedX = Math.Abs(SpeedX) * -1.0 - 0.5;
				SpeedY = Math.Abs(SpeedY) * -1.0 - 0.5;
			}
			else if (Hit4 == 1)
			{
				if (SpeedX < -2.0 || SpeedY > 2.0)
				{
					AddSFX("sndCrashLoud", 1, 90);
				}
				else if (SpeedX < 0.0 || SpeedY > 0.0)
				{
					AddSFX("sndCrashSoft", 1, 80);
				}
				if (Sub.Rotation < 5.0)
				{
					Wallspin = 10.0;
				}
				SpeedX = Math.Abs(SpeedX) + 0.5;
				SpeedY = Math.Abs(SpeedY) * -1.0 - 0.5;
			}
			if (Pickup)
			{
				Pickup = false;
				SetPartPickup(PartN, false);
				ArmY -= 10.0;
			}
			if (!(Flood < 100.0))
			{
				return;
			}
			if (Compressed)
			{
				Flood = 100.0;
			}
			else
			{
				Flood += 1.0;
			}
			UpdateFloodGraphics();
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
			mg_ag_Clip mg_ag_Clip = Mc.Attach(Sym(SG, "tinyBubble"), "tinyBubble" + TinyBubbleN, 1000 + TinyBubbleN);
			if (mg_ag_Clip != null)
			{
				mg_ag_Bubble mg_ag_Bubble = mg_ag_Clip.Data as mg_ag_Bubble;
				if (mg_ag_Bubble != null)
				{
					mg_ag_Bubble.Thread = Thread;
					mg_ag_Bubble.Air = 1.0;
					mg_ag_Bubble.SpeedX = Rand(6) - 4;
					mg_ag_Bubble.SpeedY = Rand(10) * -1;
				}
				mg_ag_Clip.SetPosition(Sub.X - 25.0 + (double)Rand(51), Sub.Y - 4.0);
			}
		}

		private void AllPartsFoundEnd(mg_ag_Clip _clip)
		{
			_clip.Stop();
			DisableExit = false;
			DeleteGameplay();
			Lives++;
			int levelNum = LevelNum;
			if (MainTreasureFound)
			{
				LevelS[levelNum, 1] = true;
				CompleteChallenge(levelNum, 1);
			}
			if (CompleteC2)
			{
				LevelS[levelNum, 2] = true;
				CompleteChallenge(levelNum, 2);
			}
			if (MainTreasureFound && CompleteC3)
			{
				LevelS[levelNum, 3] = true;
				CompleteChallenge(levelNum, 3);
			}
			if (MainTreasureFound && ChallengeMode[levelNum] == 4 && CompleteC4 > 0)
			{
				LevelS[levelNum, 4] = true;
				CompleteChallenge(levelNum, 4);
			}
			if (MainTreasureFound && ChallengeMode[levelNum] == 5)
			{
				LevelS[levelNum, 5] = true;
				CompleteChallenge(levelNum, 5);
			}
			if (LevelS[levelNum, 4])
			{
				LevelC[levelNum, 2] = true;
				LevelC[levelNum, 3] = true;
				LevelC[levelNum, 4] = true;
				LevelC[levelNum, 5] = true;
			}
			else if (LevelS[levelNum, 3])
			{
				LevelC[levelNum, 2] = true;
				LevelC[levelNum, 3] = true;
				LevelC[levelNum, 4] = true;
			}
			else if (LevelS[levelNum, 2])
			{
				LevelC[levelNum, 2] = true;
				LevelC[levelNum, 3] = true;
			}
			else if (LevelS[levelNum, 1])
			{
				LevelC[levelNum, 2] = true;
			}
			MyGame.GotoAndStop("levelSelect");
			_clip.Remove();
		}

		private void HitNet(mg_ag_Clip _clip, mg_ag_Part _part)
		{
			Coins += _part.Appraise;
			AddSFX("sndCowbell", 1, 80);
			if (LevelNum == 1)
			{
				_part.Collected = true;
				_part.PauseMode = true;
				PartsFound++;
				_part.Popped = false;
				_part.MotionY = 0.0;
				_part.MotionX = 0.0;
				Goto(_clip.Child("art"), "hide");
				Treasure++;
				if (_clip.CurrentFrame == 2)
				{
					MainTreasureFound = true;
				}
				return;
			}
			switch (_clip.CurrentFrame)
			{
			case 2:
				_part.Collected = true;
				_part.PauseMode = true;
				PartsFound++;
				_part.Popped = false;
				_part.MotionY = 0.0;
				_part.MotionX = 0.0;
				Goto(_clip.Child("art"), "hide");
				Treasure++;
				MainTreasureFound = true;
				_part.Removed = true;
				_clip.Remove();
				break;
			case 3:
				_part.PauseMode = true;
				_part.Activated = false;
				BaitHasWorm(true);
				_part.MotionY = 0.0;
				_part.MotionX = 0.0;
				_clip.SetPosition(-1000.0, -1000.0);
				Goto(_clip.Child("art"), "hide");
				break;
			case 4:
				_part.PauseMode = true;
				_part.Activated = false;
				BaitHasWorm(true);
				_part.MotionY = 0.0;
				_part.MotionX = 0.0;
				_clip.SetPosition(1235.0, 1620.0);
				Goto(_clip.Child("art"), "hide");
				break;
			case 5:
				L2S6 = true;
				_part.PauseMode = true;
				_part.Activated = false;
				_part.MotionY = 0.0;
				_part.MotionX = 0.0;
				ResetWormPart();
				RemoveCreature("bait");
				RemoveCreature("fluffy");
				RemoveCreature("mullet");
				_part.Removed = true;
				_clip.Remove();
				break;
			default:
				_part.Collected = true;
				_part.PauseMode = true;
				PartsFound++;
				_part.Popped = false;
				_part.MotionY = 0.0;
				_part.MotionX = 0.0;
				Goto(_clip.Child("art"), "hide");
				Treasure++;
				break;
			}
		}

		public void ResetWormPart()
		{
			mg_ag_Clip mg_ag_Clip = Part(7);
			if (mg_ag_Clip == null)
			{
				return;
			}
			mg_ag_Part mg_ag_Part = PartData(mg_ag_Clip);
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

		public void RemoveCreature(string _name)
		{
			if (Creatures == null)
			{
				return;
			}
			mg_ag_Clip mg_ag_Clip = Creatures.Child(_name);
			if (mg_ag_Clip != null)
			{
				mg_ag_Clip.Remove();
			}
		}

		public mg_ag_Clip Creature(string _name)
		{
			return (Creatures != null) ? Creatures.Child(_name) : null;
		}
	}

	internal sealed class mg_ag_SmallItem
	{
		public int Appraise;

		public bool Secret;

		public bool WhitePearl;
	}
}
