using System;
using System.Collections.Generic;
using UnityEngine;

namespace AquaGrabber
{
	internal sealed partial class mg_ag_Game
	{
		private sealed class LoadItem
		{
			public mg_ag_Clip Clip;

			public string Lib;
		}

		public void LoadLevel(int _level)
		{
			LevelNum = _level;
			if (Mc != null)
			{
				Mc.Remove();
			}
			Mc = MyGame.CreateEmpty("mc", 1);
			TilesMc = Mc.CreateEmpty("tiles_mc", 1);
			HazardsMc = Mc.CreateEmpty("hazards_mc", 2);
			Creatures = Mc.CreateEmpty("creatures", 3);
			FgMc = Mc.CreateEmpty("fg_mc", 3001);
			BgMc = MyGame.Child("bg_mc");
			PartsFound = 0;
			if (_level == 1)
			{
				Place(Mc.CreateEmpty("kraken", -1), 1140, 1340);
				Place(Creatures.CreateEmpty("mullet", 1), 880, 1470);
				Place(Creatures.CreateEmpty("fluffy", 2), 960, 2405);
				Place(Creatures.CreateEmpty("clam_small1", 3), 424, 735);
				Place(Creatures.CreateEmpty("fluffy2", 4), 600, 1300);
				Place(Creatures.CreateEmpty("fluffy3", 5), 600, 500);
				Place(Creatures.CreateEmpty("clam_small2", 6), 637, 1227);
				Place(Creatures.CreateEmpty("clam_small3", 7), 610, 1820);
				Place(Creatures.CreateEmpty("clam_small4", 8), 1457, 814);
				Place(Creatures.CreateEmpty("clam_small5", 9), 1437, 1176);
				Place(Creatures.CreateEmpty("clam_big_back", 10), 250, 2700);
				Place(Mc.CreateEmpty("clam_big_front", 2999), 250, 2700);
				Place(Mc.CreateEmpty("shippart1", 501), 1606, 2790);
				Place(Mc.CreateEmpty("shippart2", 502), 400, 2645);
				Place(Mc.CreateEmpty("crater1", 521), 200, 1510);
				Place(Mc.CreateEmpty("crater2", 522), 910, 1790);
				Mc.CreateEmpty("bgController", 543);
				Playerx = 700.0;
				Playery = 120.0;
				m_depthFactor = 20.0;
				Shipparts = 2;
				ShippartsNeeded = 1;
				NetX = 720.0;
				NetY = 250.0;
				WhitePearlsFound = 0;
			}
			else
			{
				Place(Creatures.CreateEmpty("puffy", 1), 500, 3750);
				Place(Creatures.CreateEmpty("puffy2", 2), 300, 3950);
				Place(Creatures.CreateEmpty("puffy3", 3), 700, 3950);
				Place(Creatures.CreateEmpty("puffy4", 4), 500, 4150);
				Place(Creatures.CreateEmpty("puffy5", 5), 2050, 4160);
				Place(Creatures.CreateEmpty("puffy6", 6), 2050, 4160);
				Place(Creatures.CreateEmpty("grandpuffy", 7), 1918, 3701);
				Place(Mc.CreateEmpty("grandbubbles", 3003), 1933, 3597);
				Place(Creatures.CreateEmpty("treasurepile", 8), 2581, 2560);
				Place(Creatures.CreateEmpty("crabby", 9), 2000, 2560);
				Place(Creatures.CreateEmpty("crabbyhouse", 10), 2000, 2560);
				Place(Creatures.CreateEmpty("bait", 11), 170, 1000);
				Place(Creatures.CreateEmpty("fluffy", 12), 1235, 1620);
				Place(Creatures.CreateEmpty("mullet", 13), 2416, 1350);
				Place(Mc.CreateEmpty("door1", 508), 1750, 970);
				Place(Mc.CreateEmpty("door2", 509), 990, 1970);
				Place(Mc.CreateEmpty("door3", 510), 600, 1200);
				Place(Mc.CreateEmpty("door4", 511), 1825, 1765);
				int[,] array = new int[6, 2]
				{
					{ 587, 962 },
					{ 856, 1358 },
					{ 1064, 1178 },
					{ 1439, 1381 },
					{ 1606, 951 },
					{ 1557, 630 }
				};
				for (int i = 0; i < 6; i++)
				{
					Place(Mc.CreateEmpty("starfish" + (i + 1), 512 + i), array[i, 0], array[i, 1]);
				}
				int[,] array2 = new int[6, 2]
				{
					{ 749, 766 },
					{ 628, 1429 },
					{ 860, 1056 },
					{ 1370, 1232 },
					{ 1852, 1518 },
					{ 1917, 1022 }
				};
				for (int j = 0; j < 6; j++)
				{
					Place(Mc.CreateEmpty("shellfish" + (j + 1), 518 + j), array2[j, 0], array2[j, 1]);
				}
				int[,] array3 = new int[4, 2]
				{
					{ 1114, 1097 },
					{ 1589, 1939 },
					{ 1580, 1260 },
					{ 1595, 568 }
				};
				for (int k = 0; k < 4; k++)
				{
					Place(Mc.CreateEmpty("seaweed" + (k + 1), 524 + k), array3[k, 0], array3[k, 1]);
				}
				int[,] array4 = new int[4, 2]
				{
					{ 842, 747 },
					{ 848, 1278 },
					{ 626, 1538 },
					{ 1862, 1178 }
				};
				for (int l = 0; l < 4; l++)
				{
					Place(Mc.CreateEmpty("anemones" + (l + 1), 528 + l), array4[l, 0], array4[l, 1]);
				}
				Mc.Child("anemones3").XScale = -100.0;
				Place(Mc.CreateEmpty("coral1", 532), 1506, 860);
				Mc.Child("coral1").Rotation = -90.0;
				Place(Mc.CreateEmpty("coral2", 533), 1424, 1212);
				int[,] array5 = new int[6, 2]
				{
					{ 1737, 4139 },
					{ 1595, 4137 },
					{ 1589, 3833 },
					{ 1500, 3836 },
					{ 1463, 4142 },
					{ 1414, 4150 }
				};
				for (int m = 0; m < 6; m++)
				{
					Place(Mc.CreateEmpty("plantWindy" + (m + 1), 534 + m), array5[m, 0], array5[m, 1]);
				}
				Mc.Child("plantWindy3").YScale = -100.0;
				Mc.Child("plantWindy4").YScale = -100.0;
				Place(Mc.CreateEmpty("shippart1", 501), 1024, 1096);
				Place(Mc.CreateEmpty("shippart2", 502), 1411, 1954);
				Place(Mc.CreateEmpty("shippart3", 503), 2022, 946);
				Place(Mc.CreateEmpty("shippart4", 504), 2150, 1861);
				Place(Mc.CreateEmpty("shippart5", 505), 413, 1416);
				Place(Mc.CreateEmpty("shippart6", 506), 2368, 5188);
				Place(Mc.CreateEmpty("shippart7", 507), -1000, -1000);
				Place(Mc.CreateEmpty("crater1", 541), 340, 3360);
				Place(Mc.CreateEmpty("crater2", 542), 2262, 2161);
				Mc.CreateEmpty("bgController", 543);
				Playerx = 1100.0;
				Playery = 130.0;
				m_depthFactor = 0.0;
				Shipparts = 7;
				ShippartsNeeded = 6;
				NetX = 1195.0;
				NetY = 250.0;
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

		private static void Place(mg_ag_Clip _clip, double _x, double _y)
		{
			_clip.SetPosition(_x, _y);
		}

		private void PreloaderLoad(mg_ag_Clip _preloader, int _level)
		{
			if (Mc == null)
			{
				return;
			}
			CompleteC2 = false;
			CompleteC3 = true;
			TimeLimit = ((_level == 1) ? 1440 : 5760);
			CompleteC4 = TimeLimit;
			LoadMap(_level);
			List<LoadItem> list = new List<LoadItem>();
			if (_level == 1)
			{
				Queue(list, "crater1", "m1_crater_1");
				Queue(list, "crater2", "m1_crater_1");
				Queue(list, "bgController", "m1_bg_controller_1");
				Queue(list, "shippart1", "m1_shippartL1_1");
				Queue(list, "shippart2", "m1_shippartL1_1");
				if (Rand(20) == Rand(20))
				{
					Queue(list, "kraken", "m1_kraken_1");
				}
				Queue(list, "creatures.mullet", "m1_mullet_1");
				Queue(list, "creatures.fluffy", "m1_fluffy_2");
				Queue(list, "creatures.clam_small1", "m1_clam_small_1");
				Queue(list, "creatures.fluffy2", "m1_fluffy_2");
				Queue(list, "creatures.fluffy3", "m1_fluffy_2");
				Queue(list, "creatures.clam_big_back", "m1_clam_big_1");
				Queue(list, "clam_big_front", "m1_clam_big_1");
				Queue(list, "creatures.clam_small2", "m1_clam_small_1");
				Queue(list, "creatures.clam_small3", "m1_clam_small_1");
				Queue(list, "creatures.clam_small4", "m1_clam_small_1");
				Queue(list, "creatures.clam_small5", "m1_clam_small_1");
			}
			else
			{
				Queue(list, "crater1", "m2_crater2_1");
				Queue(list, "crater2", "m2_crater2b_1");
				Queue(list, "bgController", "m2_bg_controller_1");
				for (int i = 1; i <= 7; i++)
				{
					Queue(list, "shippart" + i, "m2_shippartL2_2");
				}
				Queue(list, "creatures.treasurepile", "m2_treasure_pile_1");
				Queue(list, "creatures.puffy", "m2_puffy_1");
				for (int j = 2; j <= 6; j++)
				{
					Queue(list, "creatures.puffy" + j, "m2_puffy_1");
				}
				Queue(list, "creatures.grandpuffy", "m2_grandpuffy_1");
				Queue(list, "grandbubbles", "m2_grandpuffy_1");
				Queue(list, "creatures.crabby", "m2_crabby_1");
				Queue(list, "creatures.crabbyhouse", "m2_crabby_1");
				Queue(list, "creatures.bait", "m2_bait_1");
				Queue(list, "creatures.fluffy", "m2_fluffy2_1");
				Queue(list, "creatures.mullet", "m2_mullet2_1");
				for (int k = 1; k <= 4; k++)
				{
					Queue(list, "door" + k, "m2_foilage_1");
				}
				string[] array = new string[5] { "starfish", "shellfish", "seaweed", "anemones", "plantWindy" };
				int[] array2 = new int[5] { 6, 6, 4, 4, 6 };
				for (int l = 0; l < array.Length; l++)
				{
					for (int m = 1; m <= array2[l]; m++)
					{
						Queue(list, array[l] + m, "m2_foilage_1");
					}
				}
				Queue(list, "coral1", "m2_foilage_1");
				Queue(list, "coral2", "m2_foilage_1");
			}
			foreach (LoadItem item in list)
			{
				if (item.Clip != null && !item.Clip.Removed)
				{
					mg_ag_Sym mg_ag_Sym = Sym(item.Lib, 0);
					if (mg_ag_Sym != null)
					{
						item.Clip.Load(mg_ag_Sym);
					}
				}
			}
			int level = _level;
			int start = Tick;
			_preloader.OnEnterFrame = delegate(mg_ag_Clip c)
			{
				if (Tick - start >= mg_ag_Constants.LOADING_TICKS)
				{
					c.OnEnterFrame = null;
					FinishedLoading(level);
					c.GotoAndStop(1);
				}
			};
		}

		private void Queue(List<LoadItem> _list, string _path, string _lib)
		{
			LoadItem loadItem = new LoadItem();
			loadItem.Clip = Mc.Find(_path);
			loadItem.Lib = _lib;
			_list.Add(loadItem);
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
			mg_ag_Sym sym = _clip.Sym;
			string name = sym.Lib.Name;
			int num = (name == "l1") ? 334 : 1320;
			if (_id == num && _frame == 3)
			{
				mg_ag_Clip mg_ag_Clip = _clip.Child("art");
				if (mg_ag_Clip != null)
				{
					mg_ag_Clip.Visible = false;
				}
			}
			else if (name == "l1" && _id == 578 && _frame == 1)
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
						if (mg_ag_Clip2 != null && mg_ag_Clip2.Sym != null)
						{
							mg_ag_Clip2.GotoAndStop("show");
						}
					}
				};
			}
			else if (sym.Lib.Sym("explode") == sym && _frame == 23)
			{
				_clip.Remove();
			}
		}
	}
}
