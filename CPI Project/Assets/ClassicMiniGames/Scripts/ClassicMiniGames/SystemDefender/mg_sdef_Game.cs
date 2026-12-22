using System.Collections.Generic;
using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace SystemDefender
{
	internal class mg_sdef_Game
	{
		private class Tower
		{
			public int Type;

			public int Upgrades;

			public Vector2 Pos;

			public bool Placed;

			public bool Dropped;

			public float CreatedMs;

			public float ResumeMs = -1f;

			public float LastShotMs = float.NaN;

			public bool RangeShown;

			public bool Counted;

			public RectTransform Node;

			public mg_sdef_Clip Body;

			public RectTransform Inner;

			public mg_sdef_Clip Range;

			public mg_sdef_Clip RangeBox;

			public mg_sdef_Clip Glow;

			public int GlowState;

			public List<mg_sdef_Clip> Shots = new List<mg_sdef_Clip>();
		}

		private class Enemy
		{
			public mg_sdef_EnemyDef Def;

			public float Health;

			public float InitialHealth;

			public Vector2 Pos;

			public Vector2 Last;

			public int Next;

			public bool AtWaypoint = true;

			public bool Moving;

			public bool Started;

			public bool Finished;

			public string Direction;

			public RectTransform Node;

			public mg_sdef_Clip Anim;

			public RectTransform HealthNode;

			public RectTransform HealthBar;

			public float RemoveMs = -1f;
		}

		private class Pickup
		{
			public bool Energy;

			public bool FromMenu;

			public bool Active;

			public bool Used;

			public mg_sdef_Clip Clip;

			public mg_sdef_Clip NoDrop;

			public TMP_Text Amount;

			public TMP_Text Shadow;
		}

		private class ElementState
		{
			public mg_sdef_Element Data;

			public int Id;

			public bool Running;

			public bool SpawnedNext;

			public bool Completed;

			public float StartMs;

			public float LastMs;

			public float EndDelayMs;

			public int Spawned;

			public List<mg_sdef_EnemyDef> Queue;
		}

		private class RadarIcon
		{
			public float TargetMs;

			public mg_sdef_Clip Clip;

			public int Bucket;

			public bool Done;
		}

		private class BossAlert
		{
			public int Bucket;

			public float OffMs;

			public bool Fired;
		}

		public const float STEP_MS = 40f;

		public const int LASER = 0;

		public const int ROCKET = 1;

		public const int SNOWBALL = 2;

		public const int UPGRADE = 3;

		public static readonly int[] COSTS = new int[4]
		{
			50,
			125,
			200,
			500
		};

		private static readonly float[][] DAMAGES = new float[3][]
		{
			new float[3]
			{
				1f,
				4f,
				8f
			},
			new float[3]
			{
				8f,
				10f,
				12f
			},
			new float[3]
			{
				40f,
				70f,
				90f
			}
		};

		private static readonly float[][] RANGES = new float[3][]
		{
			new float[3]
			{
				72f,
				84f,
				96f
			},
			new float[3]
			{
				180f,
				200f,
				220f
			},
			new float[3]
			{
				72f,
				72f,
				72f
			}
		};

		private static readonly float[][] RATES = new float[3][]
		{
			new float[3]
			{
				500f,
				500f,
				500f
			},
			new float[3]
			{
				2500f,
				1750f,
				1000f
			},
			new float[3]
			{
				4000f,
				3500f,
				3000f
			}
		};

		private static readonly string[] TOWER_TAGS = new string[3]
		{
			"tw_l",
			"tw_r",
			"tw_s"
		};

		private static readonly string[] SHOT_TAGS = new string[3]
		{
			"sh_l",
			"sh_r",
			"sh_s"
		};

		private static readonly float[][] TOWER_INNER = new float[9][]
		{
			new float[4]
			{
				-26.6f,
				-18.15f,
				0.9997f,
				1f
			},
			new float[4]
			{
				-26.9f,
				-16.85f,
				0.9997f,
				1.0583f
			},
			new float[4]
			{
				-26.1f,
				-20f,
				0.9997f,
				1.0583f
			},
			new float[4]
			{
				-26.6f,
				-20.7f,
				0.9997f,
				1f
			},
			new float[4]
			{
				-26f,
				-20.6f,
				0.9997f,
				1.0583f
			},
			new float[4]
			{
				-26.6f,
				-18.4f,
				0.9997f,
				1.0583f
			},
			new float[4]
			{
				-13.85f,
				-13.25f,
				0.5399f,
				0.54f
			},
			new float[4]
			{
				-13.7f,
				-14.2f,
				0.54f,
				0.54f
			},
			new float[4]
			{
				-13.55f,
				-14.15f,
				0.54f,
				0.54f
			}
		};

		[NoAutoStaticsCleanup]
		private static readonly Dictionary<string, int[]> ENEMY_FRAMES = new Dictionary<string, int[]>
		{
			{
				"en_r",
				new int[16] { 1, 19, 27, 47, 55, 75, 83, 103, 125, 144, 145, 165, 166, 186, 187, 206 }
			},
			{
				"en_y",
				new int[16] { 28, 40, 1, 16, 78, 88, 52, 66, 121, 144, 100, 120, 171, 192, 145, 170 }
			},
			{
				"en_p",
				new int[16] { 1, 16, 24, 38, 46, 60, 68, 82, 85, 103, 104, 125, 126, 147, 148, 165 }
			}
		};

		private static readonly string[] ENEMY_TAGS = new string[6]
		{
			"en_r",
			"en_y",
			"en_p",
			"en_r",
			"en_y",
			"en_p"
		};

		private static readonly float[][] ENEMY_ANIM = new float[6][]
		{
			new float[4]
			{
				-28.5f,
				-21.35f,
				0.5788f,
				0.5764f
			},
			new float[4]
			{
				-14.3f,
				-20.65f,
				0.4991f,
				0.5014f
			},
			new float[4]
			{
				0.75f,
				-3.1f,
				0.5603f,
				0.5399f
			},
			new float[4]
			{
				-46.5f,
				-32.8f,
				0.9416f,
				0.9407f
			},
			new float[4]
			{
				-22.5f,
				-44.6f,
				0.7902f,
				0.8946f
			},
			new float[4]
			{
				1.1f,
				-7.9f,
				0.9951f,
				1.0713f
			}
		};

		private static readonly float[][] ENEMY_HEALTH = new float[6][]
		{
			new float[3]
			{
				-10f,
				-23f,
				1f
			},
			new float[3]
			{
				-10f,
				-23f,
				1f
			},
			new float[3]
			{
				-10f,
				-23f,
				1f
			},
			new float[3]
			{
				-18f,
				-32.9f,
				1.8333f
			},
			new float[3]
			{
				-18f,
				-46.9f,
				1.8333f
			},
			new float[3]
			{
				-18f,
				-46.9f,
				1.8333f
			}
		};

		private static readonly string[] RADAR_TAGS = new string[6]
		{
			"rd_r",
			"rd_y",
			"rd_p",
			"rd_rb",
			"rd_yb",
			"rd_pb"
		};

		[NoAutoStaticsCleanup]
		private static readonly Dictionary<string, int> AVATAR_FRAMES = new Dictionary<string, int>
		{
			{
				"none",
				1
			},
			{
				"dot_calm",
				2
			},
			{
				"dot_cocky",
				3
			},
			{
				"dot_steely",
				4
			},
			{
				"dot_suprised",
				5
			},
			{
				"dot_worried",
				6
			},
			{
				"gary_calm",
				8
			},
			{
				"gary_happy",
				9
			},
			{
				"gary_steely",
				10
			},
			{
				"gary_suprised",
				11
			},
			{
				"herbert_calm",
				13
			},
			{
				"herbert_confident",
				14
			},
			{
				"herbert_angry",
				15
			},
			{
				"herbert_suprised",
				16
			},
			{
				"herbert_worried",
				17
			},
			{
				"jetbot_calm",
				19
			},
			{
				"jetbot_mal",
				20
			},
			{
				"jetpack_cocky",
				22
			},
			{
				"jetpack_neutral",
				23
			},
			{
				"jetpack_steely",
				24
			},
			{
				"jetpack_suprised",
				25
			},
			{
				"klutzy_calm",
				27
			},
			{
				"klutzy_suprised",
				28
			},
			{
				"klutzy_worried",
				29
			},
			{
				"mysterybot",
				31
			},
			{
				"orangebug",
				33
			},
			{
				"protobot_calm",
				35
			},
			{
				"protobot_mal",
				36
			},
			{
				"purplebug",
				38
			},
			{
				"redbug",
				40
			},
			{
				"rookie_cocky",
				42
			},
			{
				"rookie_steely",
				43
			},
			{
				"rookie_suprised",
				44
			},
			{
				"rookie_neutral",
				45
			},
			{
				"snowbot_calm",
				47
			},
			{
				"snowbot_mal",
				48
			},
			{
				"director",
				50
			},
			{
				"wheelbot_calm",
				52
			},
			{
				"wheelbot_mal",
				53
			}
		};

		[NoAutoStaticsCleanup]
		private static readonly Dictionary<string, float[]> AVATAR_TALK = new Dictionary<string, float[]>
		{
			{
				"dot_calm",
				new float[4]
				{
					-0.75f,
					0.75f,
					0.2797f,
					0.2792f
				}
			},
			{
				"dot_cocky",
				new float[4]
				{
					-0.75f,
					0.75f,
					0.2797f,
					0.2792f
				}
			},
			{
				"dot_steely",
				new float[4]
				{
					-0.75f,
					0.75f,
					0.2797f,
					0.2792f
				}
			},
			{
				"dot_suprised",
				new float[4]
				{
					-0.75f,
					0.75f,
					0.2797f,
					0.2792f
				}
			},
			{
				"dot_worried",
				new float[4]
				{
					-0.75f,
					0.75f,
					0.2797f,
					0.2792f
				}
			},
			{
				"gary_calm",
				new float[4]
				{
					0.4f,
					4.95f,
					0.2408f,
					0.24f
				}
			},
			{
				"gary_happy",
				new float[4]
				{
					0.45f,
					5.05f,
					0.24f,
					0.2392f
				}
			},
			{
				"gary_steely",
				new float[4]
				{
					0.45f,
					5.05f,
					0.24f,
					0.2392f
				}
			},
			{
				"gary_suprised",
				new float[4]
				{
					0.4f,
					4.95f,
					0.2408f,
					0.24f
				}
			},
			{
				"herbert_calm",
				new float[4]
				{
					-7.35f,
					6.5f,
					0.3309f,
					0.3295f
				}
			},
			{
				"herbert_confident",
				new float[4]
				{
					-7.35f,
					6.5f,
					0.3309f,
					0.3295f
				}
			},
			{
				"herbert_angry",
				new float[4]
				{
					-7.35f,
					6.5f,
					0.3309f,
					0.3295f
				}
			},
			{
				"herbert_suprised",
				new float[4]
				{
					-7.35f,
					6.5f,
					0.3309f,
					0.3295f
				}
			},
			{
				"herbert_worried",
				new float[4]
				{
					-7.35f,
					6.5f,
					0.3309f,
					0.3295f
				}
			},
			{
				"jetbot_calm",
				new float[4]
				{
					-6.6f,
					6.8f,
					0.8239f,
					0.8224f
				}
			},
			{
				"jetbot_mal",
				new float[4]
				{
					-6.6f,
					6.8f,
					0.8239f,
					0.8224f
				}
			},
			{
				"jetpack_cocky",
				new float[4]
				{
					1.15f,
					4.9f,
					0.2151f,
					0.2151f
				}
			},
			{
				"jetpack_neutral",
				new float[4]
				{
					1.15f,
					4.9f,
					0.2151f,
					0.2151f
				}
			},
			{
				"jetpack_steely",
				new float[4]
				{
					1.15f,
					4.9f,
					0.2151f,
					0.2151f
				}
			},
			{
				"jetpack_suprised",
				new float[4]
				{
					1.15f,
					4.9f,
					0.2151f,
					0.2151f
				}
			},
			{
				"klutzy_calm",
				new float[4]
				{
					-35.95f,
					-34.55f,
					0.42f,
					0.4195f
				}
			},
			{
				"klutzy_suprised",
				new float[4]
				{
					-35.95f,
					-34.55f,
					0.42f,
					0.4195f
				}
			},
			{
				"klutzy_worried",
				new float[4]
				{
					-35.95f,
					-34.55f,
					0.42f,
					0.4195f
				}
			},
			{
				"mysterybot",
				new float[4]
				{
					-9.9f,
					-21.1f,
					0.8424f,
					0.8424f
				}
			},
			{
				"orangebug",
				new float[4]
				{
					2.1f,
					4.65f,
					1.0f,
					1.0f
				}
			},
			{
				"protobot_calm",
				new float[4]
				{
					1.35f,
					1.35f,
					0.9537f,
					0.9543f
				}
			},
			{
				"protobot_mal",
				new float[4]
				{
					1.35f,
					1.35f,
					0.9537f,
					0.9543f
				}
			},
			{
				"purplebug",
				new float[4]
				{
					-3.45f,
					1.8f,
					0.7422f,
					0.7422f
				}
			},
			{
				"redbug",
				new float[4]
				{
					-5.85f,
					-18.75f,
					0.7422f,
					0.7422f
				}
			},
			{
				"rookie_cocky",
				new float[4]
				{
					-1.9f,
					11.35f,
					0.2317f,
					0.2318f
				}
			},
			{
				"rookie_steely",
				new float[4]
				{
					-1.9f,
					11.35f,
					0.2317f,
					0.2318f
				}
			},
			{
				"rookie_suprised",
				new float[4]
				{
					-1.9f,
					11.35f,
					0.2317f,
					0.2318f
				}
			},
			{
				"rookie_neutral",
				new float[4]
				{
					-1.9f,
					11.35f,
					0.2317f,
					0.2318f
				}
			},
			{
				"snowbot_calm",
				new float[4]
				{
					1.6f,
					4.05f,
					0.8603f,
					0.8593f
				}
			},
			{
				"snowbot_mal",
				new float[4]
				{
					1.6f,
					4.05f,
					0.8603f,
					0.8593f
				}
			},
			{
				"director",
				new float[4]
				{
					-6.0f,
					4.1f,
					0.257f,
					0.2567f
				}
			},
			{
				"wheelbot_calm",
				new float[4]
				{
					4.6f,
					-1.85f,
					1.0638f,
					1.0638f
				}
			},
			{
				"wheelbot_mal",
				new float[4]
				{
					4.65f,
					-0.45f,
					1.0271f,
					1.0259f
				}
			}
		};

		private mg_sdef_Clip m_avatarTalk;

		private readonly mg_sdef_GameScreen m_screen;

		private readonly RectTransform m_root;

		private RectTransform m_bgLayer;

		private RectTransform m_glowLayer;

		private RectTransform m_towerLayer;

		private RectTransform m_enemyLayer;

		private RectTransform m_upgradeLayer;

		private RectTransform m_hudLayer;

		private RectTransform m_radarLayer;

		private mg_sdef_Layout m_layout;

		private mg_sdef_LevelData m_data;

		private readonly List<Tower> m_towers = new List<Tower>();

		private readonly List<Enemy> m_enemies = new List<Enemy>();

		private readonly List<Enemy> m_dying = new List<Enemy>();

		private readonly List<Pickup> m_pickups = new List<Pickup>();

		private readonly List<ElementState> m_elements = new List<ElementState>();

		private readonly List<RadarIcon> m_radar = new List<RadarIcon>();

		private readonly List<BossAlert> m_bossAlerts = new List<BossAlert>();

		private mg_sdef_Clip m_alert;

		private mg_sdef_Clip m_alertMc;

		private float m_alertOffMs = -1f;

		private readonly HashSet<long> m_placeable = new HashSet<long>();

		private readonly List<mg_sdef_Clip> m_cells = new List<mg_sdef_Clip>();

		private mg_sdef_Clip m_cpu;

		private RectTransform m_cpuBar;

		private mg_sdef_Clip m_cpuOver;

		private int m_cpuHits;

		private readonly bool[] m_damageStates = new bool[4];

		private mg_sdef_Clip m_avatar;

		private RectTransform m_avatarMask;

		private RectTransform m_speech;

		private mg_sdef_Clip m_speechClip;

		private TMP_Text m_speechName;

		private TMP_Text m_speechBody;

		private readonly mg_sdef_Clip[] m_buttons = new mg_sdef_Clip[4];

		private readonly mg_sdef_Clip[] m_buttonsOff = new mg_sdef_Clip[4];

		private readonly bool[] m_buttonShown = new bool[4];

		private readonly bool[] m_buttonHover = new bool[4];

		private TMP_Text m_energyText;

		private mg_sdef_Clip m_noEnergy;

		private Tower m_dragTower;

		private Pickup m_heldUpgrade;

		private bool m_haveTower;

		private bool m_fromMenuActive;

		private int m_score;

		private float m_clock;

		private float m_accumulator;

		private float m_startMs;

		private bool m_running;

		private int m_energyFullChanceHigh;

		private int m_pressButton = -1;

		public int Level
		{
			get;
			private set;
		}

		public int Kills
		{
			get;
			private set;
		}

		public int TowerCount
		{
			get;
			private set;
		}

		public float ElapsedMs
		{
			get
			{
				return m_clock - m_startMs;
			}
		}

		public bool Finished
		{
			get;
			private set;
		}

		public mg_sdef_Game(mg_sdef_GameScreen screen, RectTransform root, int level)
		{
			m_screen = screen;
			m_root = root;
			Level = level;
			m_layout = mg_sdef_Art.Layout(level);
			m_data = mg_sdef_Art.Level(level);
			Build();
			m_score = (m_data != null) ? m_data.StartEnergy : 200;
			SetEnergy(m_score);
			SetMenuClickable();
			m_startMs = m_clock;
			m_running = true;
			if (m_elements.Count > 0)
			{
				StartElement(0);
			}
		}

		private RectTransform Layer(string name)
		{
			return mg_sdef_Clip.Node(name, m_root, 0f, 0f);
		}

		private void Build()
		{
			m_bgLayer = Layer("background");
			m_glowLayer = Layer("glow");
			m_towerLayer = Layer("towers");
			m_enemyLayer = Layer("enemies");
			m_upgradeLayer = Layer("upgrades");
			m_hudLayer = Layer("hud");
			string tag = (Level == -1) ? "lvT" : ("lv" + ((Level == 0) ? 6 : Level));
			mg_sdef_Clip.Create(tag, m_bgLayer, 0f, 0f);
			if (m_layout != null)
			{
				string tag2 = m_layout.AltCell ? "dz6" : "dz";
				foreach (Vector2 cell in m_layout.Cells)
				{
					m_cells.Add(mg_sdef_Clip.Create(tag2, m_bgLayer, cell.x, cell.y));
				}
				foreach (Vector2 drop in m_layout.Drops)
				{
					m_placeable.Add(Key(Mathf.Round(drop.x / 42f) * 42f + 21f, Mathf.Round(drop.y / 42f) * 42f + 21f));
				}
				m_cpu = mg_sdef_Clip.Create("cpuUnder", m_bgLayer, m_layout.Cpu.x, m_layout.Cpu.y);
				RectTransform rectTransform = mg_sdef_Clip.Node("healthBar", m_bgLayer, m_layout.Cpu.x + 32.4f, m_layout.Cpu.y + 53.8f);
				rectTransform.localScale = new Vector3(2.82f, 7.3f, 1f);
				mg_sdef_Clip.Create("cpuHpBg", rectTransform, 0f, 0f);
				m_cpuBar = mg_sdef_Clip.Create("cpuHpBar", rectTransform, 0f, 0f).Rect;
				m_cpuOver = mg_sdef_Clip.Create("cpuOver", m_bgLayer, m_layout.Cpu.x, m_layout.Cpu.y);
			}
			mg_sdef_Clip.Create("hud", m_hudLayer, 0f, 0f);
			m_radarLayer = mg_sdef_Clip.Node("radar", m_hudLayer, 0f, 0f);
			RectTransform parent = mg_sdef_Clip.Create("dlg", m_hudLayer, 13f, 410f).Rect;
			m_avatar = mg_sdef_Clip.Create("avatarBase", parent, 7f, 7f, 2);
			m_avatarMask = mg_sdef_Clip.Node("avatarMask", m_avatar.Rect, 3f, 3f);
			m_avatarMask.sizeDelta = new Vector2(40f, 40f);
			m_avatarMask.gameObject.AddComponent<UnityEngine.UI.RectMask2D>();
			m_avatar.SetVisible(false);
			m_speechClip = mg_sdef_Clip.Create("speech", parent, 42.2f, -47.8f);
			m_speech = m_speechClip.Rect;
			m_speechBody = mg_sdef_Text.Field(m_speech, 25f, 22.7f, -40f, -40f, 3471f, 2280f, 15f, Color.white, 0, true, null, 35);
			m_speechName = mg_sdef_Text.Field(m_speech, 25.5f, 3.6f, -40f, -40f, 3430f, 736f, 15.5f, mg_sdef_Text.PALE, 0, false, null, 35);
			m_speech.gameObject.SetActive(false);
			m_alert = mg_sdef_Clip.Create("alert", m_hudLayer, 685.6f, 409.3f);
			m_alertMc = mg_sdef_Clip.Create("alertMc", m_alert.Rect, 17.4f, 15.45f);
			m_alertMc.SetScale(1.2018f, 1.2024f);
			m_alertMc.SetVisible(false);
			RectTransform rect = mg_sdef_Clip.Node("towers", m_hudLayer, 97.9f, 9.2f);
			string[] array = new string[4]
			{
				"L",
				"R",
				"S",
				"U"
			};
			float[] array2 = new float[4]
			{
				7.9f,
				75.3f,
				142.6f,
				210.1f
			};
			float[] array3 = new float[4]
			{
				36.9f,
				104.7f,
				172.1f,
				239.3f
			};
			int[] array4 = new int[4]
			{
				LASER,
				ROCKET,
				SNOWBALL,
				UPGRADE
			};
			for (int i = 0; i < 4; i++)
			{
				int num = array4[i];
				m_buttonsOff[num] = mg_sdef_Clip.Create("btn" + array[i] + "off", rect, array2[i], 37.2f, 2);
				m_buttons[num] = mg_sdef_Clip.Create("ic" + array[i], rect, array2[i], 5.9f);
				TMP_Text tMP_Text = mg_sdef_Text.Field(rect, array3[i], 50.5f, -67f, -40f, 603f, 360f, 16f, mg_sdef_Text.PALE, 2, false, null, 35);
				tMP_Text.text = COSTS[num].ToString();
			}
			RectTransform rect2 = mg_sdef_Clip.Create("energy", m_hudLayer, 6.3f, -39f).Rect;
			m_energyText = mg_sdef_Text.Field(rect2, 24.5f + 9.5f, 59.3f + 2.3f, -40f, -40f, 1145f, 1032f, 21f, mg_sdef_Text.PALE, 0, false, null, 35);
			BuildElements();
		}

		private void BuildElements()
		{
			if (m_data == null)
			{
				return;
			}
			float num = 0f;
			float num2 = -1f;
			for (int i = 0; i < m_data.Elements.Count; i++)
			{
				mg_sdef_Element element = m_data.Elements[i];
				m_elements.Add(new ElementState
				{
					Data = element,
					Id = i
				});
				if (!element.IsWave)
				{
					num += (float)element.Next;
					continue;
				}
				for (int j = 0; j < element.Enemies.Count; j++)
				{
					RadarIcon radarIcon = new RadarIcon();
					radarIcon.TargetMs = num + (float)(element.Delay * j);
					radarIcon.Bucket = Mathf.FloorToInt(radarIcon.TargetMs / 10000f);
					radarIcon.Clip = mg_sdef_Clip.Create(RADAR_TAGS[element.Enemies[j].Type], m_radarLayer, -10f, 440f);
					m_radar.Add(radarIcon);
					if (num2 < 0f)
					{
						num2 = radarIcon.TargetMs;
					}
					if (element.Enemies[j].Type >= 3)
					{
						m_bossAlerts.Add(new BossAlert
						{
							Bucket = radarIcon.Bucket,
							OffMs = num2
						});
					}
				}
				num += (float)element.Next;
			}
		}

		private static long Key(float x, float y)
		{
			return ((long)Mathf.RoundToInt(x) << 32) ^ (Mathf.RoundToInt(y) & 0xFFFFFFFFu);
		}

		private static Vector2 Snap(Vector2 p)
		{
			return new Vector2(Mathf.Round((p.x - 21f) / 42f) * 42f + 21f, Mathf.Round((p.y - 21f) / 42f) * 42f + 21f);
		}

		public void Destroy()
		{
			m_running = false;
			if (m_root != null)
			{
				for (int num = m_root.childCount - 1; num >= 0; num--)
				{
					Object.Destroy(m_root.GetChild(num).gameObject);
				}
			}
		}

		public void Update(float dt, mg_sdef_Pointer pointer, bool inputEnabled)
		{
			if (inputEnabled && m_running)
			{
				HandleInput(pointer);
			}
			if (!m_running)
			{
				return;
			}
			m_accumulator += dt * 1000f;
			if (m_accumulator > 400f)
			{
				m_accumulator = 400f;
			}
			while (m_accumulator >= STEP_MS && m_running)
			{
				m_accumulator -= STEP_MS;
				m_clock += STEP_MS;
				GameLoop();
			}
			UpdateRadar();
		}

		private void GameLoop()
		{
			for (int i = 0; i < m_elements.Count && m_running; i++)
			{
				UpdateElement(m_elements[i]);
			}
			if (!m_running)
			{
				return;
			}
			for (int j = 0; j < m_enemies.Count; j++)
			{
				if (m_enemies[j].Finished)
				{
					Enemy enemy = m_enemies[j];
					m_enemies.RemoveAt(j);
					j--;
					HitCpu(enemy);
					if (!m_running)
					{
						return;
					}
				}
			}
			for (int k = 0; k < m_enemies.Count; k++)
			{
				MoveEnemy(m_enemies[k]);
			}
			FireTowers();
			for (int l = 0; l < m_towers.Count; l++)
			{
				Tower tower = m_towers[l];
				if (tower.Placed && !tower.Dropped && tower.ResumeMs >= 0f && m_clock >= tower.ResumeMs)
				{
					bool flag = tower.Upgrades == 0;
					tower.Dropped = true;
					tower.ResumeMs = -1f;
					if (flag && !tower.Counted)
					{
						tower.Counted = true;
						TowerCount++;
					}
				}
			}
			for (int m = 0; m < m_dying.Count; m++)
			{
				if (m_clock >= m_dying[m].RemoveMs)
				{
					m_dying[m].Node.gameObject.SetActive(false);
					Object.Destroy(m_dying[m].Node.gameObject);
					m_dying.RemoveAt(m);
					m--;
				}
			}
		}

		private void StartElement(int index)
		{
			if (index >= m_elements.Count)
			{
				LevelComplete();
				return;
			}
			ElementState elementState = m_elements[index];
			elementState.Running = true;
			elementState.StartMs = m_clock;
			if (elementState.Data.IsWave)
			{
				elementState.Queue = new List<mg_sdef_EnemyDef>(elementState.Data.Enemies);
				elementState.LastMs = m_clock - (float)elementState.Data.Delay;
			}
			else
			{
				string speech = mg_sdef_Text.Get(elementState.Data.LocaleID);
				if (!string.IsNullOrEmpty(speech))
				{
					ShowDialogue(elementState.Data.Avatar, speech);
				}
			}
		}

		private void SkipDialogue()
		{
			for (int i = 0; i < m_elements.Count; i++)
			{
				ElementState elementState = m_elements[i];
				if (elementState.Running && !elementState.Data.IsWave && !elementState.Completed)
				{
					float num = (float)elementState.Data.Duration - (m_clock - elementState.StartMs);
					elementState.StartMs -= num;
					m_startMs -= num;
				}
			}
		}

		private void SpawnNext(ElementState el)
		{
			el.SpawnedNext = true;
			StartElement(el.Id + 1);
		}

		private void UpdateElement(ElementState el)
		{
			if (!el.Running)
			{
				return;
			}
			if (!el.Data.IsWave)
			{
				float num = m_clock - el.StartMs;
				if (!el.SpawnedNext && num >= (float)el.Data.Next)
				{
					SpawnNext(el);
				}
				if (!el.Completed && num >= (float)el.Data.Duration)
				{
					el.Completed = true;
					HideDialogue();
				}
				if (el.Completed && el.SpawnedNext)
				{
					el.Running = false;
				}
				return;
			}
			if (m_clock > el.LastMs + (float)el.Data.Delay)
			{
				if (el.Queue.Count > 0)
				{
					mg_sdef_EnemyDef def = el.Queue[0];
					el.Queue.RemoveAt(0);
					SpawnEnemy(def);
					el.Spawned++;
					if (el.Queue.Count == 0)
					{
						el.EndDelayMs = m_clock;
					}
				}
				el.LastMs = m_clock;
			}
			if (!el.SpawnedNext && m_clock >= el.StartMs + (float)el.Data.Next)
			{
				SpawnNext(el);
			}
			if (el.Queue.Count == 0 && el.SpawnedNext)
			{
				el.Running = false;
			}
		}

		private void ShowDialogue(string avatar, string speech)
		{
			if (m_avatarTalk != null)
			{
				Object.Destroy(m_avatarTalk.gameObject);
				m_avatarTalk = null;
			}
			float[] value;
			if (AVATAR_TALK.TryGetValue(avatar, out value))
			{
				m_avatar.SetVisible(true);
				m_avatar.GotoAndStop(2);
				m_avatarTalk = mg_sdef_Clip.Create("av_" + avatar, m_avatarMask, value[0] - 3f, value[1] - 3f);
				m_avatarTalk.SetScale(value[2], value[3]);
				m_avatarTalk.Play(1, m_avatarTalk.FrameCount, true);
			}
			else
			{
				m_avatar.SetVisible(false);
			}
			string text = avatar;
			int num = avatar.IndexOf('_');
			if (num >= 0)
			{
				text = avatar.Substring(0, num);
			}
			string id;
			switch (text)
			{
			case "orangebug":
				id = "orange_name";
				break;
			case "purplebug":
				id = "purple_name";
				break;
			case "redbug":
				id = "red_name";
				break;
			default:
				id = text + "_name";
				break;
			}
			m_speechName.text = mg_sdef_Text.Get(id);
			m_speechBody.text = speech;
			m_speech.gameObject.SetActive(true);
			m_screen.PlaySfx(mg_sdef_Constants.SFX_TEXT_POPUP);
		}

		private void HideDialogue()
		{
			if (m_avatarTalk != null)
			{
				Object.Destroy(m_avatarTalk.gameObject);
				m_avatarTalk = null;
			}
			m_avatar.SetVisible(false);
			m_speech.gameObject.SetActive(false);
		}

		private void UpdateRadar()
		{
			float num = ElapsedMs;
			int num2 = Mathf.FloorToInt(num / 10000f) - 1;
			for (int i = 0; i < m_radar.Count; i++)
			{
				RadarIcon radarIcon = m_radar[i];
				if (!radarIcon.Done && radarIcon.Bucket >= num2 && radarIcon.Bucket < num2 + 3)
				{
					float num3 = (260f - 700f) * ((radarIcon.TargetMs - num) / 10000f);
					if (num3 > 0f)
					{
						radarIcon.Done = true;
						radarIcon.Clip.SetVisible(false);
						continue;
					}
					radarIcon.Clip.SetPosition(700f + num3, 440f);
				}
			}
			bool flag = false;
			for (int j = 0; j < m_bossAlerts.Count; j++)
			{
				BossAlert bossAlert = m_bossAlerts[j];
				if (!bossAlert.Fired && bossAlert.Bucket >= num2 && bossAlert.Bucket < num2 + 3)
				{
					bossAlert.Fired = true;
					flag = true;
					m_alertOffMs = Mathf.Max(m_alertOffMs, bossAlert.OffMs);
				}
			}
			if (flag)
			{
				m_screen.PlaySfx(mg_sdef_Constants.SFX_BOSS_APPROACH);
				m_alert.GotoAndStop(2);
				m_alertMc.SetVisible(true);
				m_alertMc.Play(1, 11, true);
			}
			if (m_alertOffMs >= 0f && num > m_alertOffMs)
			{
				m_alertOffMs = -1f;
				m_alert.GotoAndStop(1);
				m_alertMc.SetVisible(false);
			}
		}

		private void SpawnEnemy(mg_sdef_EnemyDef def)
		{
			if (m_layout == null || m_layout.Path.Count == 0)
			{
				return;
			}
			Enemy enemy = new Enemy();
			enemy.Def = def;
			enemy.Health = def.Health;
			enemy.InitialHealth = def.Health;
			enemy.Node = mg_sdef_Clip.Node("enemy", m_enemyLayer, 0f, 0f);
			float[] array = ENEMY_ANIM[def.Type];
			enemy.Anim = mg_sdef_Clip.Create(ENEMY_TAGS[def.Type], enemy.Node, array[0], array[1]);
			enemy.Anim.SetScale(array[2], array[3]);
			enemy.Direction = "forward";
			PlayEnemy(enemy, 0, true);
			float[] array2 = ENEMY_HEALTH[def.Type];
			enemy.HealthNode = mg_sdef_Clip.Node("healthBar", enemy.Node, array2[0], array2[1]);
			enemy.HealthNode.localScale = new Vector3(array2[2], 1f, 1f);
			mg_sdef_Clip.Create("hpBg", enemy.HealthNode, 0f, 0f);
			enemy.HealthBar = mg_sdef_Clip.Create("hpBar", enemy.HealthNode, 0f, 0f).Rect;
			enemy.Next = 0;
			enemy.Last = m_layout.Path[0];
			enemy.Pos = Vector2.zero;
			m_enemies.Add(enemy);
			SetEnemyPos(enemy, enemy.Pos);
		}

		private void SetEnemyPos(Enemy e, Vector2 p)
		{
			e.Pos = p;
			e.Node.anchoredPosition = new Vector2(p.x, 0f - p.y);
		}

		private void Animate(Enemy e, string dir)
		{
			e.Direction = dir;
			PlayEnemy(e, 0, true);
		}

		private void PlayEnemy(Enemy e, int set, bool loop)
		{
			int[] array = ENEMY_FRAMES[ENEMY_TAGS[e.Def.Type]];
			int num;
			switch (e.Direction)
			{
			case "right":
				num = 2;
				break;
			case "back":
				num = 4;
				break;
			case "left":
				num = 6;
				break;
			default:
				num = 0;
				break;
			}
			num += set;
			e.Anim.Play(array[num], array[num + 1], loop);
		}

		private void MoveEnemy(Enemy e)
		{
			if (e.Finished)
			{
				return;
			}
			List<Vector2> path = m_layout.Path;
			Vector2 vector = (e.Started && e.Next < path.Count) ? path[e.Next] : e.Last;
			if (e.Started && !e.Moving)
			{
				if (e.Last.x > vector.x && Mathf.Abs(e.Last.y - vector.y) < 2f)
				{
					Animate(e, "left");
					e.Moving = true;
				}
				if (e.Last.y > vector.y && Mathf.Abs(e.Last.x - vector.x) < 2f)
				{
					Animate(e, "back");
					e.Moving = true;
				}
				if (e.Last.x < vector.x && Mathf.Abs(e.Last.y - vector.y) < 2f)
				{
					Animate(e, "right");
					e.Moving = true;
				}
				if (e.Last.y < vector.y && Mathf.Abs(e.Last.x - vector.x) < 2f)
				{
					Animate(e, "forward");
					e.Moving = true;
				}
			}
			if (e.AtWaypoint)
			{
				e.Moving = false;
				if (!e.Started)
				{
					e.Started = true;
					e.Last = path[0];
					SetEnemyPos(e, path[0]);
					e.Next = 1;
				}
				else
				{
					e.Last = vector;
					SetEnemyPos(e, vector);
					e.Next++;
				}
				if (e.Next >= path.Count)
				{
					e.Finished = true;
					e.Node.gameObject.SetActive(false);
					return;
				}
				e.AtWaypoint = false;
			}
			Vector2 vector2 = path[e.Next] - e.Pos;
			if (vector2.magnitude < 7f)
			{
				e.AtWaypoint = true;
			}
			float f = Mathf.Atan2(vector2.y, vector2.x);
			SetEnemyPos(e, e.Pos + new Vector2(e.Def.Speed * Mathf.Cos(f), e.Def.Speed * Mathf.Sin(f)));
		}

		private void HitCpu(Enemy e)
		{
			m_screen.PlaySfx(mg_sdef_Constants.SFX_ENEMY_HIT_CPU);
			Object.Destroy(e.Node.gameObject);
			m_cpuHits += (e.Def.Type >= 3) ? 5 : 1;
			if (m_cpuBar != null)
			{
				m_cpuBar.localScale = new Vector3(Mathf.Max(0f, (15f - (float)m_cpuHits) / 15f), 1f, 1f);
			}
			if (m_cpu != null)
			{
				if (m_cpuHits >= 2 && m_cpuHits < 5 && !m_damageStates[0])
				{
					m_damageStates[0] = true;
					m_screen.PlaySfx(mg_sdef_Constants.SFX_CPU_DAMAGE);
					m_cpu.Play(2, 21, false);
					m_cpuOver.Play(2, 21, false);
				}
				else if (m_cpuHits >= 5 && m_cpuHits < 8 && !m_damageStates[1])
				{
					m_damageStates[1] = true;
					m_screen.PlaySfx(mg_sdef_Constants.SFX_CPU_DAMAGE);
					m_cpu.Play(22, 41, false);
					m_cpuOver.Play(22, 41, false);
				}
				else if (m_cpuHits >= 8 && m_cpuHits < 12 && !m_damageStates[2])
				{
					m_damageStates[2] = true;
					m_screen.PlaySfx(mg_sdef_Constants.SFX_CPU_DAMAGE);
					m_cpu.Play(42, 60, false);
					m_cpuOver.Play(42, 60, false);
				}
				else if (m_cpuHits >= 12 && m_cpuHits < 15 && !m_damageStates[3])
				{
					m_damageStates[3] = true;
					m_screen.PlaySfx(mg_sdef_Constants.SFX_CPU_DAMAGE);
					m_cpu.Play(61, 85, false);
					m_cpuOver.Play(61, 85, false);
				}
			}
			if (m_cpuHits >= 15)
			{
				Fail();
			}
		}

		private void FireTowers()
		{
			for (int i = 0; i < m_towers.Count; i++)
			{
				Tower tower = m_towers[i];
				if (!tower.Dropped)
				{
					continue;
				}
				Enemy enemy = null;
				float num = RANGES[tower.Type][tower.Upgrades];
				for (int j = 0; j < m_enemies.Count; j++)
				{
					if (!m_enemies[j].Finished && Vector2.Distance(tower.Pos, m_enemies[j].Pos) <= num)
					{
						enemy = m_enemies[j];
						break;
					}
				}
				if (enemy == null)
				{
					continue;
				}
				Rotate(tower, enemy);
				float num2 = RATES[tower.Type][tower.Upgrades];
				if (float.IsNaN(tower.LastShotMs))
				{
					tower.LastShotMs = m_clock - num2;
				}
				if (m_clock - tower.LastShotMs >= num2)
				{
					tower.LastShotMs = m_clock;
					Shoot(tower);
					Damage(enemy, DAMAGES[tower.Type][tower.Upgrades]);
				}
			}
		}

		private void Rotate(Tower t, Enemy e)
		{
			float num = Mathf.Atan2(e.Pos.x - t.Pos.x, e.Pos.y - t.Pos.y) * 180f / Mathf.PI;
			num -= 90f;
			if (num < 0f)
			{
				num += 360f;
			}
			int frame = Mathf.RoundToInt(50f + num / 22.5f % 16f);
			if (t.Body.Frame != frame)
			{
				t.Body.GotoAndStop(frame);
				UpdateShotNodes(t);
			}
		}

		private void UpdateShotNodes(Tower t)
		{
			List<float[]> list = mg_sdef_Art.Shots(TOWER_TAGS[t.Type] + t.Upgrades, t.Body.Frame);
			while (t.Shots.Count < list.Count)
			{
				mg_sdef_Clip clip = mg_sdef_Clip.Create(SHOT_TAGS[t.Type], t.Inner, 0f, 0f, 1);
				clip.GotoAndStop(clip.FrameCount);
				t.Shots.Add(clip);
			}
			for (int i = 0; i < t.Shots.Count; i++)
			{
				mg_sdef_Clip clip2 = t.Shots[i];
				if (i >= list.Count)
				{
					clip2.SetVisible(false);
					continue;
				}
				clip2.SetVisible(true);
				float[] array = list[i];
				float num = array[2];
				float num2 = array[3];
				float num3 = array[4];
				float num4 = array[5];
				float num5 = Mathf.Sqrt(num * num + num3 * num3);
				float num6 = Mathf.Atan2(0f - num3, num) * 57.29578f;
				float num7 = (num5 > 0.0001f) ? ((num * num2 - num4 * num3) / num5) : 0f;
				clip2.SetPosition(array[0], array[1]);
				clip2.Rect.localRotation = Quaternion.Euler(0f, 0f, num6);
				clip2.Rect.localScale = new Vector3(num5, num7, 1f);
			}
		}

		private void Shoot(Tower t)
		{
			UpdateShotNodes(t);
			for (int i = 0; i < t.Shots.Count; i++)
			{
				if (t.Shots[i].gameObject.activeSelf)
				{
					mg_sdef_Clip clip = t.Shots[i];
					clip.Play(1, clip.FrameCount, false);
				}
			}
			m_screen.PlaySfx((t.Type == LASER) ? mg_sdef_Constants.SFX_LASER : ((t.Type == ROCKET) ? mg_sdef_Constants.SFX_ROCKET : mg_sdef_Constants.SFX_SNOWBALL));
		}

		private void Damage(Enemy e, float amount)
		{
			for (int num = m_enemies.Count - 1; num >= 0; num--)
			{
				Enemy enemy = m_enemies[num];
				if (enemy == e || enemy.Pos == e.Pos)
				{
					enemy.Health -= amount;
					if (enemy.Health <= 0f)
					{
						Kill(enemy);
					}
					else
					{
						enemy.HealthBar.localScale = new Vector3(enemy.Health / enemy.InitialHealth, 1f, 1f);
					}
				}
			}
		}

		private void Kill(Enemy e)
		{
			if (e.Def.Drop)
			{
				CreatePickup(false, e.Pos, false);
			}
			m_enemies.Remove(e);
			Kills++;
			AddEnergy(m_data != null ? m_data.EnergyPerKill : 10);
			e.Health = 0f;
			int num = Mathf.CeilToInt(Random.value * 100f);
			if (num >= 0 && num <= m_energyFullChanceHigh)
			{
				CreatePickup(true, e.Pos, false);
				m_energyFullChanceHigh = 0;
			}
			else if (num >= 50 && num < 55)
			{
				CreatePickup(true, e.Pos, false);
				m_energyFullChanceHigh += 5;
			}
			e.HealthNode.gameObject.SetActive(false);
			PlayEnemy(e, 8, false);
			e.RemoveMs = m_clock + 1900f;
			m_dying.Add(e);
		}

		private void CreatePickup(bool energy, Vector2 pos, bool fromMenu)
		{
			Pickup pickup = new Pickup();
			pickup.Energy = energy;
			pickup.FromMenu = fromMenu;
			pickup.Clip = mg_sdef_Clip.Create(energy ? "energyPick" : "upg", m_upgradeLayer, pos.x, pos.y);
			if (energy)
			{
				RectTransform rectTransform = mg_sdef_Clip.Node("amountText", pickup.Clip.Rect, -20.3f, -11.5f);
				pickup.Shadow = mg_sdef_Text.Create(rectTransform, 0f, 0f, 48f, 22f, 18f, mg_sdef_Text.DARK, 0, false, 21);
				pickup.Amount = mg_sdef_Text.Create(rectTransform, -1f, -1f, 48f, 22f, 18f, mg_sdef_Text.PALE, 0, false, 21);
				rectTransform.gameObject.SetActive(false);
			}
			else
			{
				pickup.NoDrop = mg_sdef_Clip.Create("rangeBox", pickup.Clip.Rect, 0f, 0f, 1);
				pickup.NoDrop.SetVisible(false);
				if (fromMenu)
				{
					ActivateUpgrade(pickup);
				}
			}
			m_pickups.Add(pickup);
		}

		private void ActivateUpgrade(Pickup p)
		{
			p.Active = true;
			p.Clip.GotoAndStop(2);
			p.NoDrop.SetVisible(true);
			m_heldUpgrade = p;
			for (int i = 0; i < m_towers.Count; i++)
			{
				if (m_towers[i].Placed && m_towers[i].Upgrades < 2)
				{
					GlowIn(m_towers[i]);
				}
			}
		}

		private void GlowIn(Tower t)
		{
			if (t.GlowState == 1)
			{
				return;
			}
			t.GlowState = 1;
			t.Glow.Play(2, 8, false);
		}

		private void GlowOut(Tower t)
		{
			if (t.GlowState != 1)
			{
				return;
			}
			t.GlowState = 0;
			t.Glow.Play(9, 16, false, delegate
			{
				t.Glow.GotoAndStop(1);
			});
		}

		private void GlowAllOut()
		{
			for (int i = 0; i < m_towers.Count; i++)
			{
				GlowOut(m_towers[i]);
			}
		}

		private void SetEnergy(int value)
		{
			m_score = value;
			m_energyText.text = value.ToString();
		}

		private void AddEnergy(int amount)
		{
			SetEnergy(m_score + amount);
			UpdateScore();
		}

		private void DecreaseScore(int cost)
		{
			if (m_score - cost >= 0)
			{
				SetEnergy(m_score - cost);
				m_haveTower = false;
			}
		}

		private void UpdateScore()
		{
			if (!m_haveTower)
			{
				SetMenuClickable();
			}
		}

		private void SetMenuClickable()
		{
			for (int i = 0; i < 4; i++)
			{
				SetButtonShown(i, m_score >= COSTS[i]);
			}
		}

		private void HideMenu()
		{
			for (int i = 0; i < 4; i++)
			{
				SetButtonShown(i, false);
			}
		}

		private void SetButtonShown(int i, bool shown)
		{
			m_buttonShown[i] = shown;
			m_buttons[i].SetVisible(shown);
			m_buttonsOff[i].SetVisible(!shown);
			if (!shown)
			{
				m_buttonHover[i] = false;
				m_buttons[i].GotoAndStop(1);
			}
		}

		private void FadeCells(bool show)
		{
			foreach (mg_sdef_Clip cell in m_cells)
			{
				if (show)
				{
					cell.Play(2, 11, false);
				}
				else if (cell.Frame > 1)
				{
					cell.Play(12, 20, false);
				}
			}
		}

		private void HandleInput(mg_sdef_Pointer pointer)
		{
			if (!pointer.Valid)
			{
				return;
			}
			RectTransform stage = m_screen.StageRoot;
			Vector2 stage2 = pointer.Stage;
			bool flag = mg_sdef_Input.HoverAllowed(pointer);
			for (int i = 0; i < 4; i++)
			{
				bool flag2 = flag && m_buttonShown[i] && m_buttons[i].HitTest(stage, stage2);
				if (flag2 != m_buttonHover[i])
				{
					m_buttonHover[i] = flag2;
					m_buttons[i].GotoAndStop(flag2 ? 2 : 1);
				}
			}
			if (m_dragTower != null)
			{
				UpdateDrag(stage2);
			}
			if (m_heldUpgrade != null)
			{
				UpdateHeldUpgrade(stage2);
			}
			if (pointer.Down && m_dragTower == null && m_heldUpgrade == null && m_speech.gameObject.activeInHierarchy && m_speechClip.HitTest(stage, stage2))
			{
				SkipDialogue();
				return;
			}
			if (pointer.Down)
			{
				m_pressButton = -1;
				if (m_dragTower == null && m_heldUpgrade == null)
				{
					for (int j = 0; j < 4; j++)
					{
						if (m_buttonShown[j] && m_buttons[j].HitTest(stage, stage2))
						{
							m_pressButton = j;
							SelectTower(j, stage2);
							return;
						}
					}
				}
				m_pressPickup = PickupAt(stage, stage2);
				m_pressTower = TowerAt(stage2);
			}
			if (!pointer.Up)
			{
				return;
			}
			if (m_dragTower != null)
			{
				ReleaseDrag(stage, stage2);
				return;
			}
			if (m_heldUpgrade != null)
			{
				if (m_pressPickup == m_heldUpgrade || m_pressPickup == null)
				{
					ApplyUpgrade(m_heldUpgrade);
				}
				m_pressPickup = null;
				return;
			}
			Pickup pickup = PickupAt(stage, stage2);
			if (pickup != null && pickup == m_pressPickup)
			{
				ClickPickup(pickup);
				m_pressPickup = null;
				return;
			}
			m_pressPickup = null;
			Tower tower = TowerAt(stage2);
			for (int k = 0; k < m_towers.Count; k++)
			{
				Tower tower2 = m_towers[k];
				if (!tower2.Placed)
				{
					continue;
				}
				if (tower2 == tower && tower == m_pressTower)
				{
					tower2.RangeShown = !tower2.RangeShown;
				}
				else
				{
					tower2.RangeShown = false;
				}
				tower2.Range.SetVisible(tower2.RangeShown);
			}
			m_pressTower = null;
		}

		private Pickup m_pressPickup;

		private Tower m_pressTower;

		private Pickup PickupAt(RectTransform stage, Vector2 p)
		{
			for (int num = m_pickups.Count - 1; num >= 0; num--)
			{
				Pickup pickup = m_pickups[num];
				if (!pickup.Used && pickup.Clip.HitTest(stage, p))
				{
					return pickup;
				}
			}
			return null;
		}

		private Tower TowerAt(Vector2 p)
		{
			Vector2 vector = Snap(p);
			for (int i = 0; i < m_towers.Count; i++)
			{
				if (m_towers[i].Placed && m_towers[i].Pos == vector)
				{
					return m_towers[i];
				}
			}
			return null;
		}

		private void SelectTower(int type, Vector2 p)
		{
			m_screen.PlaySfx(mg_sdef_Constants.SFX_TOWER_SELECT);
			HideMenu();
			m_haveTower = true;
			FadeCells(true);
			if (type == UPGRADE)
			{
				m_fromMenuActive = true;
				CreatePickup(false, Snap(p), true);
				return;
			}
			Tower tower = new Tower();
			tower.Type = type;
			tower.CreatedMs = Time.realtimeSinceStartup * 1000f;
			tower.Glow = mg_sdef_Clip.Create("glow", m_glowLayer, -100f, -100f, 1);
			tower.Node = mg_sdef_Clip.Node("tower", m_towerLayer, -100f, -100f);
			tower.Range = mg_sdef_Clip.Create("range", tower.Node, 0f, 0f);
			tower.RangeBox = mg_sdef_Clip.Create("rangeBox", tower.Node, 0f, 0f, 1);
			BuildTowerBody(tower);
			SetRangeScale(tower);
			m_dragTower = tower;
			m_towers.Add(tower);
			UpdateDrag(p);
		}

		private void BuildTowerBody(Tower t)
		{
			if (t.Inner != null)
			{
				Object.Destroy(t.Inner.gameObject);
			}
			t.Shots.Clear();
			float[] array = TOWER_INNER[t.Type * 3 + t.Upgrades];
			t.Inner = mg_sdef_Clip.Node("inner", t.Node, array[0], array[1]);
			t.Inner.localScale = new Vector3(array[2], array[3], 1f);
			t.Body = mg_sdef_Clip.Create(TOWER_TAGS[t.Type] + t.Upgrades, t.Inner, 0f, 0f, 1);
			t.Range.Rect.SetAsLastSibling();
			t.RangeBox.Rect.SetAsLastSibling();
		}

		private void SetRangeScale(Tower t)
		{
			float num = RANGES[t.Type][t.Upgrades] * 2f / 201f;
			t.Range.SetScale(num, num);
		}

		private void UpdateDrag(Vector2 p)
		{
			Tower dragTower = m_dragTower;
			dragTower.Pos = Snap(p);
			dragTower.Node.anchoredPosition = new Vector2(dragTower.Pos.x, 0f - dragTower.Pos.y);
			dragTower.RangeBox.GotoAndStop(m_placeable.Contains(Key(dragTower.Pos.x, dragTower.Pos.y)) ? 2 : 1);
		}

		private void ReleaseDrag(RectTransform stage, Vector2 p)
		{
			Tower dragTower = m_dragTower;
			if (Time.realtimeSinceStartup * 1000f - dragTower.CreatedMs <= 500f)
			{
				return;
			}
			int type = dragTower.Type;
			if (m_buttons[type].HitTest(stage, p) || m_buttonsOff[type].HitTest(stage, p))
			{
				return;
			}
			m_dragTower = null;
			if (!m_placeable.Contains(Key(dragTower.Pos.x, dragTower.Pos.y)))
			{
				m_towers.Remove(dragTower);
				Object.Destroy(dragTower.Node.gameObject);
				Object.Destroy(dragTower.Glow.gameObject);
				DecreaseScore(0);
				FadeCells(false);
				SetMenuClickable();
				UpdateScore();
				return;
			}
			m_placeable.Remove(Key(dragTower.Pos.x, dragTower.Pos.y));
			m_screen.PlaySfx(mg_sdef_Constants.SFX_TOWER_DROP);
			dragTower.Placed = true;
			dragTower.RangeBox.SetVisible(false);
			dragTower.Range.SetVisible(false);
			dragTower.Glow.SetPosition(dragTower.Pos.x - 21f, dragTower.Pos.y - 21f);
			dragTower.Body.Play(1, 49, false);
			dragTower.ResumeMs = m_clock + 1900f;
			DecreaseScore(COSTS[type]);
			FadeCells(false);
			SetMenuClickable();
			UpdateScore();
		}

		private void UpdateHeldUpgrade(Vector2 p)
		{
			Pickup heldUpgrade = m_heldUpgrade;
			Vector2 vector = Snap(p);
			heldUpgrade.Clip.SetPosition(vector.x, vector.y);
			bool flag = false;
			for (int i = 0; i < m_towers.Count; i++)
			{
				if (m_towers[i].Placed && m_towers[i].Pos == vector && m_towers[i].Upgrades < 2)
				{
					flag = true;
				}
			}
			heldUpgrade.NoDrop.SetVisible(!flag);
			heldUpgrade.Clip.Rect.anchoredPosition = new Vector2(vector.x, 0f - vector.y);
		}

		private void ClickPickup(Pickup p)
		{
			if (p.Energy)
			{
				p.Used = true;
				int num = Mathf.FloorToInt(Random.value * (float)((m_data != null) ? m_data.MaxEnergyDrop : 50));
				num = Mathf.RoundToInt((float)num / 5f) * 5;
				if (num == 0)
				{
					num += 5;
				}
				AddEnergy(num);
				m_screen.PlaySfx(mg_sdef_Constants.SFX_ENERGY_PICKUP);
				p.Amount.text = "+" + num;
				p.Shadow.text = "+" + num;
				p.Amount.transform.parent.parent.gameObject.SetActive(true);
				p.Clip.Play(2, 37, false, delegate
				{
					RemovePickup(p);
				});
			}
			else if (!p.Active)
			{
				ActivateUpgrade(p);
			}
		}

		private void ApplyUpgrade(Pickup p)
		{
			Vector2 vector = new Vector2(p.Clip.Rect.anchoredPosition.x, 0f - p.Clip.Rect.anchoredPosition.y);
			for (int i = 0; i < m_towers.Count; i++)
			{
				Tower tower = m_towers[i];
				if (!tower.Placed || !(tower.Pos == vector))
				{
					continue;
				}
				if (tower.Upgrades >= 2)
				{
					return;
				}
				UpgradeTower(tower);
				if (m_fromMenuActive && p.FromMenu)
				{
					DecreaseScore(COSTS[UPGRADE]);
					m_fromMenuActive = false;
				}
				SetMenuClickable();
				UpdateScore();
				GlowAllOut();
				break;
			}
			GlowAllOut();
			m_heldUpgrade = null;
			if (p.FromMenu)
			{
				m_fromMenuActive = false;
				m_haveTower = false;
			}
			FadeCells(false);
			SetMenuClickable();
			UpdateScore();
			RemovePickup(p);
		}

		private void UpgradeTower(Tower t)
		{
			m_screen.PlaySfx(mg_sdef_Constants.SFX_TOWER_UPGRADE);
			t.Dropped = false;
			t.Upgrades++;
			BuildTowerBody(t);
			SetRangeScale(t);
			t.Body.Play(1, 49, false);
			t.RangeShown = false;
			t.Range.SetVisible(false);
			t.ResumeMs = m_clock + 1900f;
			if (t.Upgrades >= 2)
			{
				GlowOut(t);
			}
		}

		private void RemovePickup(Pickup p)
		{
			p.Used = true;
			m_pickups.Remove(p);
			if (p.Clip != null)
			{
				Object.Destroy(p.Clip.gameObject);
			}
		}

		public void ShowNotEnoughEnergy()
		{
			if (m_noEnergy == null)
			{
				m_noEnergy = mg_sdef_Clip.Create("noEnergy", m_hudLayer, 105f, 95f);
			}
			m_noEnergy.Play(1, 21, false);
		}

		private void Fail()
		{
			m_running = false;
			Finished = true;
			ClearEnemies();
			HideMenu();
			m_screen.OnGameEnded(false);
		}

		private void LevelComplete()
		{
			m_running = false;
			Finished = true;
			ClearEnemies();
			HideMenu();
			m_screen.OnGameEnded(true);
		}

		private void ClearEnemies()
		{
			foreach (Enemy enemy in m_enemies)
			{
				Object.Destroy(enemy.Node.gameObject);
			}
			m_enemies.Clear();
			foreach (Pickup pickup in m_pickups)
			{
				if (pickup.Clip != null)
				{
					Object.Destroy(pickup.Clip.gameObject);
				}
			}
			m_pickups.Clear();
			m_heldUpgrade = null;
			if (m_dragTower != null)
			{
				Object.Destroy(m_dragTower.Node.gameObject);
				m_towers.Remove(m_dragTower);
				m_dragTower = null;
			}
		}
	}
}
