using System;
using System.Collections.Generic;
using UnityEngine;

namespace AquaGrabber
{
	internal sealed partial class mg_ag_Game
	{
		public mg_ag_LevelMap Level;

		public void LoadLevel(int _level)
		{
			LevelNum = _level;
			if (Mc != null)
			{
				Mc.Remove();
			}
			PartsFound = 0;
			Mc = MyGame.Attach(Prefabs.Level(_level), "mc", 1);
			Level = Mc.GetComponent<mg_ag_LevelMap>();
			TilesMc = Level.Tiles;
			HazardsMc = Level.Hazards;
			Creatures = Level.Creatures;
			FgMc = Level.Foreground;
			BgMc = MyGame.Child("bg_mc");
			Playerx = Level.PlayerStart.x;
			Playery = Level.PlayerStart.y;
			m_depthFactor = Level.DepthFactor;
			Shipparts = Level.ShipParts;
			ShippartsNeeded = Level.ShipPartsNeeded;
			NetX = Level.Net.x;
			NetY = Level.Net.y;
			if (_level == 1)
			{
				WhitePearlsFound = 0;
			}
			if (BgMc != null)
			{
				mg_ag_Clip mg_ag_Clip = BgMc.Child("seaGradient");
				if (mg_ag_Clip != null)
				{
					mg_ag_Clip.GotoAndStop(LevelNum);
					Goto(mg_ag_Clip.Child("sea"), 1);
				}
			}
			mg_ag_Clip mg_ag_Clip2 = MyGame.Child("preloader_mc");
			if (mg_ag_Clip2 != null)
			{
				mg_ag_Clip2.GotoAndStop("loadlevel" + LevelNum);
			}
		}

		private void PreloaderLoad(mg_ag_Clip _preloader, int _level)
		{
			if (Mc == null)
			{
				return;
			}
			CompleteC2 = false;
			CompleteC3 = true;
			TimeLimit = Level.TimeLimit;
			CompleteC4 = TimeLimit;
			LoadMap();
			LoadCreatures(Mc);
			LoadCreatures(Creatures);
			int start = Tick;
			_preloader.OnEnterFrame = delegate(mg_ag_Clip c)
			{
				if (Tick - start >= mg_ag_Constants.LOADING_TICKS)
				{
					c.OnEnterFrame = null;
					FinishedLoading(_level);
					c.GotoAndStop(1);
				}
			};
		}

		private void LoadCreatures(mg_ag_Clip _container)
		{
			foreach (mg_ag_Clip child in _container.Children)
			{
				if (child.Dormant && (child.Name != "kraken" || Rand(Level.KrakenChance) == 0))
				{
					child.Load();
				}
			}
		}

		private void SetupPart(int _n, int _frame)
		{
			mg_ag_Clip mg_ag_Clip = Part(_n);
			if (mg_ag_Clip != null)
			{
				mg_ag_Clip.GotoAndStop(_frame);
				mg_ag_Part mg_ag_Part = PartData(mg_ag_Clip);
				mg_ag_Part.PartN = _n;
				mg_ag_Part.Collected = false;
				mg_ag_Part.PauseMode = true;
				mg_ag_Part.Popped = false;
			}
		}

		private void SetupPlant(string _name, int _type, int _thread, int _idN)
		{
			mg_ag_Clip mg_ag_Clip = Mc.Child(_name);
			if (mg_ag_Clip != null)
			{
				mg_ag_Foilage mg_ag_Foilage = Foilage(mg_ag_Clip);
				mg_ag_Foilage.PlantType = _type;
				mg_ag_Foilage.StateN = 1;
				mg_ag_Foilage.Thread = _thread;
				mg_ag_Foilage.IdN = _idN;
				mg_ag_Clip.GotoAndStop("show");
			}
		}

		private void FinishedLoading(int _level)
		{
			if (Mc == null)
			{
				return;
			}
			StopAllSounds();
			if (_level == 1)
			{
				SetupPart(1, 1);
				SetupPart(2, 2);
				Goto(Creature("fluffy"), "show");
				mg_ag_Clip mg_ag_Clip = Creature("clam_big_back");
				if (mg_ag_Clip != null)
				{
					mg_ag_Clip.GotoAndStop("back");
				}
				Goto(Mc.Child("clam_big_front"), "front");
				int num = Rand(5) + 1;
				for (int i = 1; i <= 5; i++)
				{
					mg_ag_Clip mg_ag_Clip2 = Creature("clam_small" + i);
					if (mg_ag_Clip2 != null)
					{
						ClamSmall(mg_ag_Clip2).BlackPearl = i == num;
						mg_ag_Clip2.GotoAndStop("show");
					}
				}
				mg_ag_Clip mg_ag_Clip3 = Mc.Child("crater1");
				if (mg_ag_Clip3 != null)
				{
					Crater(mg_ag_Clip3).PopTime = 60;
				}
				StartMusic(mg_ag_Constants.MUSIC_CLAM_WATERS);
			}
			else
			{
				for (int j = 1; j <= 5; j++)
				{
					SetupPart(j, 1);
				}
				SetupPart(6, 2);
				mg_ag_Clip mg_ag_Clip4 = Part(6);
				if (mg_ag_Clip4 != null)
				{
					PartData(mg_ag_Clip4).TrapSet = false;
				}
				SetupPart(7, 3);
				mg_ag_Clip mg_ag_Clip5 = Part(7);
				if (mg_ag_Clip5 != null)
				{
					Goto(mg_ag_Clip5.Child("art"), "hide");
					PartData(mg_ag_Clip5).Definition = "worm";
				}
				SetupPlant("door1", 9, 5, 0);
				SetupPlant("door2", 6, 5, 0);
				SetupPlant("door3", 7, 5, 0);
				SetupPlant("door4", 8, 5, 0);
				for (int k = 1; k <= 6; k++)
				{
					SetupPlant("starfish" + k, 1, 1, 0);
				}
				for (int l = 1; l <= 6; l++)
				{
					SetupPlant("shellfish" + l, 2, 2, 0);
				}
				for (int m = 1; m <= 4; m++)
				{
					SetupPlant("seaweed" + m, 3, 3, 0);
				}
				SetupPlant("anemones1", 4, 4, 0);
				for (int n = 2; n <= 4; n++)
				{
					SetupPlant("anemones" + n, 10, 4, 0);
				}
				SetupPlant("coral1", 5, 5, 0);
				SetupPlant("coral2", 5, 5, 0);
				for (int num2 = 1; num2 <= 6; num2++)
				{
					SetupPlant("plantWindy" + num2, 11, 5, num2);
				}
				for (int num3 = 1; num3 <= 6; num3++)
				{
					mg_ag_Clip mg_ag_Clip6 = Creature((num3 == 1) ? "puffy" : ("puffy" + num3));
					if (mg_ag_Clip6 != null)
					{
						Puffy(mg_ag_Clip6).InOrbit = num3 >= 5;
						mg_ag_Clip6.GotoAndStop("show");
					}
				}
				Goto(Creature("grandpuffy"), "hide");
				Goto(Mc.Child("grandbubbles"), "hidebubbles");
				Goto(Creature("crabby"), "hide");
				Goto(Creature("crabbyhouse"), "househide");
				mg_ag_Clip mg_ag_Clip7 = Creature("treasurepile");
				if (mg_ag_Clip7 != null)
				{
					Goto(mg_ag_Clip7.Child("art"), 100);
				}
				StartMusic(mg_ag_Constants.MUSIC_SODA_SEAS);
			}
			if (Art != null)
			{
				Art.Remove();
				Art = null;
				Title = null;
			}
			MyGame.GotoAndStop("game");
		}

		private void LevelScript(mg_ag_Clip _clip, int _id, int _frame)
		{
			if (_clip.Library == "l1" && _id == 578 && _frame == 1)
			{
				_clip.OnEnterFrame = delegate(mg_ag_Clip c)
				{
					if (Thread != 5 || Sub == null || c.Parent == null)
					{
						return;
					}
					double num2 = Round(Sub.X - (c.Parent.X + c.X));
					double num3 = Round(Sub.Y - (c.Parent.Y + c.Y));
					double num4 = Round(Math.Sqrt(num2 * num2 + num3 * num3));
					if (num4 < 200.0 && Mc != null)
					{
						mg_ag_Clip mg_ag_Clip2 = Mc.Child("kraken");
						if (mg_ag_Clip2 != null && mg_ag_Clip2.Loaded)
						{
							mg_ag_Clip2.GotoAndStop("show");
						}
					}
				};
			}
		}
	}
}
