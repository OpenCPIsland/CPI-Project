using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace PuffleRescue
{
	internal partial class mg_pres_GameLogic
	{
		private partial class Tile
		{
			public bool Wall;

			public bool Water;

			public int Gravity;

			public bool Finish;

			public mg_pres_SpriteAnim Art;

			public mg_pres_SpriteAnim Overlay;

			public int PlankTimer = -1;

			public bool Hidden;

			public Turret Turret;
		}

		private partial class Floe
		{
			public float Speed;
		}

		private class Lit
		{
			public Transform Root;

			public SpriteRenderer[] Renderers;

			public float Light = -1f;

			public float Alpha = 1f;

			public float Shown = -1f;
		}

		private class Print
		{
			public mg_pres_SpriteAnim Anim;

			public Tile Tile;

			public Lit Lit;

			public int Tick;
		}

		private class Entity
		{
			public float X;

			public float Y;

			public Vector3 Prev;

			public Transform Root;

			public bool Dead;
		}

		private class CoinBag : Entity
		{
			public bool Collected;

			public mg_pres_SpriteAnim Anim;
		}

		private class Pipe
		{
			public int Col;

			public int Row;

			public int Kind;

			public string Flow = "left";

			public bool HasWater;

			public float Wait;

			public int Tick = -1;

			public bool Blasting;

			public mg_pres_SpriteAnim Anim;

			public mg_pres_SpriteAnim Steam;
		}

		private class Turret : Entity
		{
			public float Rotation;

			public float LastAngle;

			public bool Looking;

			public bool Activated;

			public bool Half;

			public bool Full;

			public int Damage;

			public int ChargeTick = -1;

			public int ShootTick = -1;

			public bool Exploded;

			public bool Gone;

			public mg_pres_SpriteAnim Anim;

			public Tile Tile;
		}

		private class Ball : Entity
		{
			public float MX;

			public float MY;

			public float Z = 100f;

			public float MZ = 10f;

			public float Rotation;

			public bool Alive = true;

			public Turret Boss;

			public mg_pres_SpriteAnim Anim;
		}

		private class Giant : Entity
		{
			public string State = "still";

			public float Speed;

			public mg_pres_SpriteAnim Anim;
		}

		private class Bat : Entity
		{
			public float MX;

			public float MY;

			public float GoalX;

			public float GoalY;

			public float OtherX;

			public float OtherY;

			public bool Roaming = true;

			public bool TargetPlayer = true;

			public bool Grab;

			public bool IgnorePlayer;

			public bool ReadyToGrab = true;

			public bool BeenUsed;

			public float SpeedBoost;

			public int DiveTick = -1;

			public string Lean = "Idle";

			public mg_pres_SpriteAnim Anim;

			public mg_pres_SpriteAnim Penguin;
		}

		private class Octopus : Entity
		{
			public mg_pres_Direction Dir = mg_pres_Direction.RIGHT;

			public string State = "idle";

			public float Speed;

			public bool FacingLeft;

			public mg_pres_SpriteAnim Anim;

			public mg_pres_SpriteAnim Eyes;
		}

		private class Bubble : Entity
		{
			public float Z = -50f;

			public float MZ;

			public bool Popped;

			public bool Continuous;

			public Entity Master;

			public mg_pres_SpriteAnim Anim;
		}

		private class BubbleSpawner : Entity
		{
			public int Wait;

			public bool Started;
		}

		private class BubblePuffle : Entity
		{
			public float StartX;

			public float StartY;

			public float GoalX;

			public float GoalY;

			public float MX;

			public float MY;

			public float Speed;

			public bool Collected;
		}

		private class Kraken : Entity
		{
			public float PartX;

			public float PartY;

			public bool Activated;

			public bool Gone;

			public int FrameCount;

			public mg_pres_SpriteAnim Anim;
		}

		private const int G_DOWN = 0;

		private const int G_UP = 1;

		private const int G_WEAKUP = 2;

		private const int G_STILL = 3;

		private const int G_CLOUD = 4;

		private const int ORDER_BG = -20;

		private const int ORDER_DEEP = -5;

		private const int ORDER_TILE = 0;

		private const int ORDER_OVERLAY = 1;

		private const int ORDER_PART = 3;

		private const int ORDER_PLAYER = 10;

		private const int ORDER_UPPER = 20;

		private const int ORDER_ABOVE = 30;

		private const float OCTO_CHARGE_SPEED = 0.66f;

		private const float OCTO_ZAP_SPEED = 0.8f;

		private const int TELEPORT_MOVE_TICK = 41;

		private const int TELEPORT_TICKS = 96;

		private const int PRINT_HOLD_TICKS = 60;

		private const int PRINT_FADE_TICKS = 240;

		[NoAutoStaticsCleanup]
		private static readonly Dictionary<int, int> CAVE_TILE_ART = new Dictionary<int, int>
		{
			{ 1, 0 }, { 3, 2 }, { 5, 3 }, { 14, 4 }, { 16, 6 }, { 27, 7 }, { 28, 8 }, { 30, 9 },
			{ 31, 10 }, { 32, 11 }, { 33, 12 }, { 34, 13 }, { 35, 14 }, { 36, 15 }, { 37, 16 }, { 38, 17 },
			{ 40, 19 }, { 41, 20 }, { 42, 21 }, { 43, 22 }, { 45, 23 }, { 46, 24 },
			{ 48, 25 }, { 49, 26 }, { 50, 27 }, { 51, 28 }, { 52, 29 }, { 53, 31 }, { 54, 32 },
			{ 55, 33 }, { 56, 34 }, { 57, 35 }, { 58, 36 }, { 59, 37 }, { 60, 38 }, { 61, 39 }, { 62, 40 }, { 63, 41 }
		};

		[NoAutoStaticsCleanup]
		private static readonly Dictionary<int, int> SEA_TILE_ART = new Dictionary<int, int>
		{
			{ 3, 5 }, { 4, 6 }, { 10, 0 }, { 11, 1 }, { 12, 2 }, { 13, 3 }, { 16, 4 }, { 17, 10 }
		};

		[NoAutoStaticsCleanup]
		private static readonly Dictionary<int, string> SEA_TILE_OVERLAY = new Dictionary<int, string>
		{
			{ 5, "fan" }, { 6, "border2" }, { 7, "border3" }, { 8, "border4" }, { 9, "border1" }, { 17, "stairs" }
		};

		private bool IsSnow
		{
			get
			{
				return m_theme == mg_pres_Constants.THEME_SNOW;
			}
		}

		private bool IsCave
		{
			get
			{
				return m_theme == mg_pres_Constants.THEME_CAVE;
			}
		}

		private bool IsSea
		{
			get
			{
				return m_theme == mg_pres_Constants.THEME_VOLCANO;
			}
		}

		private int PointsFactor
		{
			get
			{
				return IsCave ? 10 : 3;
			}
		}

		private readonly mg_pres_SpriteAnim[] m_playerArt = new mg_pres_SpriteAnim[4];

		private readonly List<Lit> m_lits = new List<Lit>();

		private readonly List<CoinBag> m_bags = new List<CoinBag>();

		private readonly List<Print> m_prints = new List<Print>();

		private readonly List<Pipe> m_pipes = new List<Pipe>();

		private readonly List<Turret> m_turrets = new List<Turret>();

		private readonly List<Ball> m_balls = new List<Ball>();

		private readonly List<Giant> m_giants = new List<Giant>();

		private readonly List<Bat> m_bats = new List<Bat>();

		private readonly List<Octopus> m_octopi = new List<Octopus>();

		private readonly List<Bubble> m_bubbles = new List<Bubble>();

		private readonly List<BubbleSpawner> m_spawners = new List<BubbleSpawner>();

		private readonly List<BubblePuffle> m_bubblePuffles = new List<BubblePuffle>();

		private readonly List<Kraken> m_krakens = new List<Kraken>();

		private readonly List<Vector2> m_launchpads = new List<Vector2>();

		private Dictionary<int, Pipe> m_pipeAt = new Dictionary<int, Pipe>();

		private Transform m_bg;

		private float m_bgCover = 1f;

		private const float BG_COVER_W = 1100f / 66f;

		private const float FLASHLIGHT_MIN = 0.15f;

		private Transform m_parts;

		private bool m_launchpadActive;

		private Giant m_heldBy;

		private Bat m_carriedBy;

		private float m_flashLight = -0.15f;

		private bool m_bump;

		private int m_stateEndTicks;

		private float m_posZ = 100f;

		private float m_motionZ;

		private bool m_hasFlew;

		private bool m_playerAbove;

		private float m_camZoom = 120f;

		private float m_baseOrtho = -1f;

		private int m_specialCheckX = -1;

		private int m_specialCheckY = -1;

		private void BuildClimate(int[,] _levelMap, int[,] _partsMap)
		{
			mg_pres_ThemeArt.Load(m_theme);
			GameObject instancedResource = m_minigame.Resources.GetInstancedResource(mg_pres_EResourceList.GAME_ASSET_TILE);
			if (instancedResource != null)
			{
				SpriteRenderer componentInChildren = instancedResource.GetComponentInChildren<SpriteRenderer>();
				if (componentInChildren != null)
				{
					mg_pres_ThemeArt.SetMaterial(componentInChildren.sharedMaterial);
				}
				Object.Destroy(instancedResource);
			}
			if (mg_pres_ThemeArt.GetClip("bg") == null)
			{
				Debug.LogWarning("Puffle Rescue: art for climate " + m_theme + " is missing");
			}
			m_lits.Clear();
			m_bags.Clear();
			m_prints.Clear();
			m_pipes.Clear();
			m_pipeAt.Clear();
			m_turrets.Clear();
			m_balls.Clear();
			m_giants.Clear();
			m_bats.Clear();
			m_octopi.Clear();
			m_bubbles.Clear();
			m_spawners.Clear();
			m_bubblePuffles.Clear();
			m_krakens.Clear();
			m_launchpads.Clear();
			m_heldBy = null;
			m_carriedBy = null;
			m_launchpadActive = false;
			m_flashLight = -0.3f;
			m_specialCheckX = -1;
			m_specialCheckY = -1;
			Camera mainCamera = m_minigame.MainCamera;
			if (mainCamera != null)
			{
				if (m_baseOrtho < 0f)
				{
					m_baseOrtho = mainCamera.orthographicSize;
				}
				mainCamera.orthographicSize = m_baseOrtho;
			}
			m_camZoom = 120f;
			mg_pres_SpriteAnim mg_pres_SpriteAnim = mg_pres_ThemeArt.Create(m_world.transform, "mg_pres_bg", ORDER_BG);
			mg_pres_SpriteAnim.Play("bg");
			m_bg = mg_pres_SpriteAnim.transform;
			m_bgCover = 1f;
			Sprite sprite = mg_pres_SpriteAnim.Renderer.sprite;
			if (sprite != null && sprite.bounds.size.x > 0f)
			{
				m_bgCover = Mathf.Max(1f, BG_COVER_W / sprite.bounds.size.x);
			}
			m_bg.localScale = new Vector3(m_bgCover, m_bgCover, 1f);
			m_parts = new GameObject("mg_pres_Parts").transform;
			m_parts.SetParent(m_world.transform, false);
			for (int i = 0; i < m_cols; i++)
			{
				for (int j = 0; j < m_rows; j++)
				{
					Tile tile = new Tile();
					tile.Col = i;
					tile.Row = j;
					m_tiles[i, j] = tile;
					SetupClimateTile(tile, _levelMap[j, i]);
				}
			}
			for (int k = 0; k < m_cols; k++)
			{
				for (int l = 0; l < m_rows; l++)
				{
					if (IsCave)
					{
						BuildCavePart(_partsMap[l, k], k, l, false);
						BuildCavePart(m_partsMap2[l, k], k, l, true);
					}
					else
					{
						BuildSeaPart(_partsMap[l, k], k, l, false);
						BuildSeaPart(m_partsMap2[l, k], k, l, true);
					}
				}
			}
			BuildClimatePlayer();
		}

		private void SetupClimateTile(Tile _tile, int _frame)
		{
			_tile.Frame = _frame;
			_tile.Ground = true;
			_tile.Wall = false;
			_tile.Water = false;
			_tile.Checkpoint = false;
			_tile.Finish = false;
			_tile.Gravity = G_DOWN;
			float x = _tile.Col * TS;
			float y = _tile.Row * TS;
			if (IsCave)
			{
				switch (_frame)
				{
				case 2:
				case 4:
				case 6:
				case 7:
				case 8:
				case 9:
				case 10:
				case 11:
				case 12:
				case 13:
				case 14:
				case 44:
					_tile.Ground = false;
					_tile.Wall = true;
					break;
				case 5:
				case 18:
				case 19:
				case 20:
				case 21:
				case 22:
				case 23:
				case 24:
				case 25:
				case 26:
				case 29:
				case 30:
					_tile.Ground = false;
					_tile.Water = true;
					break;
				case 3:
				case 16:
					_tile.Checkpoint = true;
					break;
				case 59:
					m_launchpads.Add(new Vector2(x + 25f, y + 25f));
					break;
				}
				int value;
				if (_frame == 15)
				{
					_tile.Art = TileSprite(_tile, "plank_Still", ORDER_OVERLAY);
					_tile.Art.transform.localRotation = Quaternion.Euler(0f, 0f, 90 * Random.Range(0, 4));
				}
				else if (_frame == 39)
				{
					_tile.Art = TileSprite(_tile, "vortex", ORDER_TILE);
				}
				else if (CAVE_TILE_ART.TryGetValue(_frame, out value))
				{
					_tile.Art = TileSprite(_tile, "tile_" + value.ToString("00"), ORDER_TILE);
					if (_frame == 45 || _frame == 30)
					{
						_tile.Art.transform.localRotation = Quaternion.Euler(0f, 0f, 90 * Random.Range(0, 4));
					}
					if (_frame == 52)
					{
						_tile.Hidden = true;
						_tile.Art.Renderer.enabled = false;
					}
				}
				if (_tile.Art != null)
				{
					AddLit(_tile.Art.transform, _tile.Art.Renderer);
				}
				return;
			}
			switch (_frame)
			{
			case 2:
			case 10:
			case 11:
			case 12:
			case 13:
				_tile.Gravity = G_DOWN;
				break;
			case 3:
				_tile.Gravity = G_STILL;
				_tile.Checkpoint = true;
				_tile.Finish = true;
				break;
			case 4:
				_tile.Gravity = G_STILL;
				break;
			case 5:
				_tile.Gravity = G_UP;
				break;
			case 6:
			case 7:
			case 8:
			case 9:
				_tile.Gravity = G_WEAKUP;
				break;
			case 14:
				_tile.Ground = false;
				_tile.Wall = true;
				_tile.Gravity = G_CLOUD;
				break;
			case 16:
				_tile.Gravity = G_STILL;
				_tile.Checkpoint = true;
				break;
			case 17:
				_tile.Gravity = G_STILL;
				_tile.Checkpoint = true;
				_tile.Finish = true;
				break;
			}
			int value2;
			if (SEA_TILE_ART.TryGetValue(_frame, out value2))
			{
				_tile.Art = TileSprite(_tile, "tile_" + value2.ToString("00"), ORDER_TILE);
			}
			string value3;
			if (SEA_TILE_OVERLAY.TryGetValue(_frame, out value3))
			{
				_tile.Overlay = TileSprite(_tile, value3, ORDER_OVERLAY);
			}
		}

		private mg_pres_SpriteAnim TileSprite(Tile _tile, string _clip, int _order)
		{
			mg_pres_SpriteAnim mg_pres_SpriteAnim = mg_pres_ThemeArt.Create(m_world.transform, "t_" + _tile.Col + "_" + _tile.Row, _order);
			mg_pres_SpriteAnim.transform.localPosition = ToWorld(_tile.Col * TS, _tile.Row * TS);
			mg_pres_SpriteAnim.Play(_clip, Random.value);
			return mg_pres_SpriteAnim;
		}

		private mg_pres_SpriteAnim PartSprite(string _name, float _x, float _y, string _clip, int _order)
		{
			mg_pres_SpriteAnim mg_pres_SpriteAnim = mg_pres_ThemeArt.Create(m_parts, _name, _order);
			mg_pres_SpriteAnim.transform.localPosition = ToWorld(_x, _y);
			mg_pres_SpriteAnim.Play(_clip);
			return mg_pres_SpriteAnim;
		}

		private void AddLit(Transform _root, params SpriteRenderer[] _renderers)
		{
			if (!IsCave)
			{
				return;
			}
			Lit lit = new Lit();
			lit.Root = _root;
			lit.Renderers = _renderers;
			m_lits.Add(lit);
		}

		private void BuildCavePart(int _part, int _col, int _row, bool _upper)
		{
			float num = _col * TS;
			float num2 = _row * TS;
			switch (_part)
			{
			case 7:
			case 8:
			{
				Floe floe = new Floe();
				floe.X = num;
				floe.Y = num2;
				floe.Dir = (_part == 7) ? (-1) : 1;
				floe.Solid = false;
				floe.Speed = m_platformSpeed[m_levelN] + Random.Range(0, 10);
				mg_pres_SpriteAnim mg_pres_SpriteAnim = PartSprite("cart", num, num2, "cart", 2);
				floe.Root = mg_pres_SpriteAnim.transform;
				floe.Prev = ToWorld(floe.X, floe.Y);
				m_floes.Add(floe);
				AddLit(floe.Root, mg_pres_SpriteAnim.Renderer);
				break;
			}
			case 40:
			{
				Puffle puffle = new Puffle();
				puffle.X = num;
				puffle.Y = num2;
				mg_pres_SpriteAnim mg_pres_SpriteAnim2 = PartSprite("puffle", num, num2, "puffle_Body", ORDER_PART);
				mg_pres_SpriteAnim mg_pres_SpriteAnim3 = mg_pres_ThemeArt.Create(mg_pres_SpriteAnim2.transform, "eyes", ORDER_PART + 1);
				mg_pres_SpriteAnim3.Play("puffle_Eyes", Random.value);
				mg_pres_SpriteAnim3.transform.localPosition = new Vector3(6f / TS, -9f / TS, 0f);
				puffle.Root = mg_pres_SpriteAnim2.gameObject;
				m_puffles.Add(puffle);
				AddLit(mg_pres_SpriteAnim2.transform, mg_pres_SpriteAnim2.Renderer, mg_pres_SpriteAnim3.Renderer);
				break;
			}
			case 27:
			{
				CoinBag coinBag = new CoinBag();
				coinBag.X = num;
				coinBag.Y = num2;
				coinBag.Anim = PartSprite("coinbag", num, num2, "gold_Still", ORDER_PART);
				coinBag.Root = coinBag.Anim.transform;
				coinBag.Prev = ToWorld(num, num2);
				m_bags.Add(coinBag);
				AddLit(coinBag.Root, coinBag.Anim.Renderer);
				break;
			}
			case 25:
			{
				Turret turret = new Turret();
				turret.X = num;
				turret.Y = num2;
				turret.Anim = PartSprite("turret", num, num2, "turret_Still", ORDER_PART + 1);
				turret.Root = turret.Anim.transform;
				turret.Prev = ToWorld(num, num2);
				turret.Tile = GetTile(_col, _row);
				if (turret.Tile != null)
				{
					turret.Tile.Turret = turret;
				}
				m_turrets.Add(turret);
				AddLit(turret.Root, turret.Anim.Renderer);
				break;
			}
			case 2:
			{
				Giant giant = new Giant();
				giant.X = num;
				giant.Y = num2;
				giant.Anim = PartSprite("giantball", num, num2, "giant_Roll", ORDER_UPPER - 2);
				giant.Anim.Speed = 0f;
				giant.Root = giant.Anim.transform;
				giant.Prev = ToWorld(num, num2);
				m_giants.Add(giant);
				AddLit(giant.Root, giant.Anim.Renderer);
				break;
			}
			default:
				if (_part >= 14 && _part <= 24)
				{
					Pipe pipe = new Pipe();
					pipe.Col = _col;
					pipe.Row = _row;
					pipe.Kind = _part;
					pipe.HasWater = _part == 22;
					pipe.Anim = PartSprite("pipe", num, num2, PipeClip(_part, "Still"), ORDER_UPPER);
					m_pipes.Add(pipe);
					m_pipeAt[_col + _row * 1000] = pipe;
					AddLit(pipe.Anim.transform, pipe.Anim.Renderer);
				}
				break;
			}
		}

		private static string PipeClip(int _kind, string _state)
		{
			return "pipe" + (_kind - 13).ToString("00") + "_" + _state;
		}

		private void BuildSeaPart(int _part, int _col, int _row, bool _upper)
		{
			float num = _col * TS;
			float num2 = _row * TS;
			if (_part >= 15 && _part <= 29)
			{
				int num3 = (_part <= 24) ? (_part - 4) : ((_part == 25) ? 25 : (_part - 5));
				if (_part == 25 && Random.Range(0, 100) < 20)
				{
					num3 = Random.Range(26, 36);
				}
				PartSprite("sand", num, num2, "tile_" + num3.ToString("00"), ORDER_UPPER - 1);
				return;
			}
			switch (_part)
			{
			case 31:
			case 32:
			case 33:
			case 34:
				m_markers[_col + _row * 1000] = (_part == 31) ? mg_pres_Direction.UP : ((_part == 32) ? mg_pres_Direction.DOWN : ((_part == 33) ? mg_pres_Direction.LEFT : mg_pres_Direction.RIGHT));
				break;
			case 40:
			{
				Puffle puffle = new Puffle();
				puffle.X = num;
				puffle.Y = num2;
				mg_pres_SpriteAnim mg_pres_SpriteAnim = PartSprite("puffle", num, num2, "tile_36", ORDER_PART);
				mg_pres_ThemeArt.Create(mg_pres_SpriteAnim.transform, "eyes", ORDER_PART + 1).Play("pbubble_Eyes", Random.value);
				puffle.Root = mg_pres_SpriteAnim.gameObject;
				m_puffles.Add(puffle);
				break;
			}
			case 39:
			{
				BubblePuffle bubblePuffle = new BubblePuffle();
				bubblePuffle.X = (bubblePuffle.StartX = (bubblePuffle.GoalX = num));
				bubblePuffle.Y = (bubblePuffle.StartY = (bubblePuffle.GoalY = num2));
				bubblePuffle.Speed = (float)m_platformSpeed[m_levelN] / 20f;
				mg_pres_SpriteAnim mg_pres_SpriteAnim2 = PartSprite("bubblepuffle", num - 25f, num2 - 25f, "tile_36", ORDER_ABOVE - 1);
				mg_pres_ThemeArt.Create(mg_pres_SpriteAnim2.transform, "eyes", ORDER_ABOVE).Play("pbubble_Eyes", Random.value);
				bubblePuffle.Root = mg_pres_SpriteAnim2.transform;
				bubblePuffle.Prev = mg_pres_SpriteAnim2.transform.localPosition;
				m_bubblePuffles.Add(bubblePuffle);
				break;
			}
			case 38:
				m_specialCheckX = _col;
				m_specialCheckY = _row;
				break;
			case 2:
			{
				Octopus octopus = new Octopus();
				octopus.X = num;
				octopus.Y = num2;
				octopus.Speed = m_platformSpeed[m_levelN];
				octopus.Anim = PartSprite("octopus", num, num2, "octo_Passive", ORDER_UPPER + 1);
				octopus.Eyes = mg_pres_ThemeArt.Create(octopus.Anim.transform, "eyes", ORDER_UPPER + 2);
				octopus.Root = octopus.Anim.transform;
				octopus.Prev = octopus.Root.localPosition;
				m_octopi.Add(octopus);
				break;
			}
			case 3:
			{
				BubbleSpawner bubbleSpawner = new BubbleSpawner();
				bubbleSpawner.X = num;
				bubbleSpawner.Y = num2;
				bubbleSpawner.Wait = Random.Range(0, 100);
				m_spawners.Add(bubbleSpawner);
				break;
			}
			case 4:
			{
				Kraken kraken = new Kraken();
				kraken.PartX = num;
				kraken.PartY = num2;
				m_krakens.Add(kraken);
				break;
			}
			}
		}

		private void BuildClimatePlayer()
		{
			GameObject gameObject = new GameObject("mg_pres_Player");
			gameObject.transform.SetParent(m_world.transform, false);
			m_player = gameObject.transform;
			GameObject gameObject2 = new GameObject("Body");
			gameObject2.transform.SetParent(m_player, false);
			m_playerBody = gameObject2.transform;
			for (int i = 0; i < 4; i++)
			{
				m_playerArt[i] = mg_pres_ThemeArt.Create(m_playerBody, (i == 0) ? "Penguin" : ("Puffle" + i), ORDER_PLAYER + i);
			}
		}

		private void ResetClimatePlayer()
		{
			m_launchpadActive = false;
			m_heldBy = null;
			m_carriedBy = null;
			m_hasFlew = false;
			m_posZ = 100f;
			m_motionZ = 0f;
			m_playerAbove = false;
			m_bump = false;
		}

		private bool ClimateMove(int _dx, int _dy, Tile _info)
		{
			if (IsSnow)
			{
				return false;
			}
			if (IsSea)
			{
				if (_info == null)
				{
					if (_dy < 0 && m_px == m_homeX * TS && m_py == m_homeY * TS)
					{
						Bump(_dx, _dy);
						return true;
					}
					EnterGround(_dx, _dy);
					return true;
				}
				if (_info.Wall)
				{
					if (m_posZ >= 110f)
					{
						EnterGround(_dx, _dy);
					}
					else
					{
						Bump(_dx, _dy);
					}
					return true;
				}
				return false;
			}
			if (_info == null || _info.Wall)
			{
				Bump(_dx, _dy);
				return true;
			}
			return false;
		}

		private void Bump(int _dx, int _dy)
		{
			m_playerReady = false;
			if (_dx != 0)
			{
				m_facingLeft = _dx < 0;
			}
			m_direction = (_dy < 0) ? mg_pres_Direction.UP : ((_dy > 0) ? mg_pres_Direction.DOWN : ((_dx < 0) ? mg_pres_Direction.LEFT : mg_pres_Direction.RIGHT));
			SetState(PlayerState.LAND);
			m_bump = IsSea;
			m_artState = null;
			UpdatePlayerArt();
			if (IsCave && (_dy != 0 || !m_playerRiding))
			{
				Tile info = GetInfo(0, 0);
				if (info != null && info.Water && !info.Occupied)
				{
					StartFall();
					m_platformPause = true;
					m_playerRiding = false;
				}
			}
		}

		private bool CanCheckpoint()
		{
			return !IsSea || m_posZ < 110f;
		}

		private bool HomeAllowed()
		{
			return !IsSea || (m_posZ > 99f && m_posZ < 110f);
		}

		private void OnClimateEnterTile(Tile _info)
		{
			if (IsSea)
			{
				m_hasFlew = !CanCheckpoint() || !_info.Checkpoint;
				return;
			}
			float x = _info.Col * TS;
			float y = _info.Row * TS;
			int frame = _info.Frame;
			if (frame == 1)
			{
				SpawnFootprint(_info, x, y);
				mg_pres_SpriteAnim mg_pres_SpriteAnim = PartSprite("mud", x, y, "mud", ORDER_OVERLAY + 1);
				Object.Destroy(mg_pres_SpriteAnim.gameObject, Mathf.Max(0.1f, mg_pres_ThemeArt.Length("mud")));
			}
			else if (frame == 15)
			{
				CrackPlank(_info);
			}
			else if (frame == 39)
			{
				m_playerReady = false;
				SetState(PlayerState.TELEPORT);
			}
			else if (frame == 52 && _info.Hidden)
			{
				_info.Hidden = false;
				_info.Art.Renderer.enabled = true;
			}
			else if (frame == 59)
			{
				m_launchpadActive = true;
				SpawnBat(x + 50f, y - 300f);
			}
			else if (frame >= 55 && frame <= 63)
			{
				m_launchpadActive = false;
			}
		}

		private void CrackPlank(Tile _tile)
		{
			if (_tile.PlankTimer < 0)
			{
				_tile.PlankTimer = 0;
				if (_tile.Art != null)
				{
					_tile.Art.Play("plank_Crack");
				}
				m_minigame.PlaySFX(mg_pres_Constants.SFX_ICE_CRACK);
			}
		}

		private int ClimateFallTicks()
		{
			return IsCave ? 36 : 30;
		}

		private int EarlyLateTicks()
		{
			if (IsSnow || m_stateEndTicks <= 0)
			{
				return LAND_EARLY_LATE_TICKS;
			}
			return Mathf.Max(LAND_READY_TICKS + 2, m_stateEndTicks);
		}

		private bool UpdateClimateState()
		{
			if (m_state == PlayerState.TELEPORT)
			{
				if (m_stateTick == TELEPORT_MOVE_TICK)
				{
					m_px = m_homeX * TS;
					m_py = m_homeY * TS - TS;
					m_playerPrev = ToWorld(m_px, m_py);
				}
				if (m_stateTick >= TELEPORT_TICKS)
				{
					if (!m_levelDone)
					{
						m_playerReady = true;
					}
					SetState(PlayerState.STILL);
				}
				return true;
			}
			if (m_state == PlayerState.HELD)
			{
				return true;
			}
			if (m_state == PlayerState.FALL && IsCave && m_playerArt[0] != null && m_playerArt[0].IsDone && m_playerArt[0].Renderer.sprite != null)
			{
				for (int i = 0; i < 4; i++)
				{
					m_playerArt[i].Hide();
				}
			}
			return false;
		}

		private void ClimateDieReset()
		{
			m_heldBy = null;
			foreach (Bat bat in m_bats)
			{
				if (bat.Grab)
				{
					ReleaseFromBat(bat);
				}
			}
			m_carriedBy = null;
			m_bump = false;
			if (IsSea)
			{
				m_hasFlew = false;
				m_motionZ = 0f;
				m_posZ = 100f;
			}
		}

		private void UpdateClimatePlayerArt()
		{
			if (m_player == null || m_playerArt[0] == null)
			{
				return;
			}
			string text = (m_direction == mg_pres_Direction.UP) ? "Up" : ((m_direction == mg_pres_Direction.DOWN) ? "Down" : "Right");
			string text2 = (m_direction == mg_pres_Direction.UP) ? "Up" : "Down";
			string text3;
			bool flag = true;
			switch (m_state)
			{
			case PlayerState.LAND:
				text3 = (m_bump ? "Bump" : "Land") + text;
				break;
			case PlayerState.LAND_EARLY:
				text3 = "Early" + text2;
				break;
			case PlayerState.LAND_LATE:
				text3 = "Late" + text2;
				break;
			case PlayerState.FALL:
				text3 = IsSea ? "Fall" : ("Fall" + text);
				flag = false;
				break;
			case PlayerState.TELEPORT:
				text3 = "Teleport";
				break;
			case PlayerState.HELD:
				text3 = "Hidden";
				flag = false;
				break;
			default:
				text3 = "Idle" + text;
				break;
			}
			int num = flag ? m_carryN : 0;
			if (text3 == m_artState && num == m_artCarry)
			{
				return;
			}
			float normalizedTime = 0f;
			if (text3 == m_artState)
			{
				normalizedTime = m_playerArt[0].NormalizedTime;
			}
			m_artState = text3;
			m_artCarry = num;
			string text4 = "pen_" + text3;
			if (text3 == "Hidden")
			{
				m_playerArt[0].Hide();
			}
			else
			{
				if (!mg_pres_ThemeArt.HasClip(text4))
				{
					text4 = "pen_Idle" + text;
				}
				m_playerArt[0].Play(text4, normalizedTime);
			}
			if (m_state == PlayerState.LAND_EARLY || m_state == PlayerState.LAND_LATE)
			{
				m_stateEndTicks = Mathf.CeilToInt(mg_pres_ThemeArt.Length(text4) * 24f);
			}
			string text5 = m_bump ? ("Land" + text) : text3;
			for (int i = 1; i <= 3; i++)
			{
				string text6 = "p" + i + "_" + text5;
				if (num >= i && mg_pres_ThemeArt.HasClip(text6))
				{
					m_playerArt[i].Play(text6, normalizedTime);
				}
				else
				{
					m_playerArt[i].Hide();
				}
			}
		}

		private void UpdateClimate()
		{
			if (IsCave)
			{
				UpdatePlanks();
				UpdatePrints();
				UpdatePipes();
				UpdateTurrets();
				UpdateBalls();
				UpdateGiants();
				UpdateBats();
				UpdateBags();
			}
			else
			{
				UpdateKrakens();
				UpdateSpawners();
				UpdateBubbles();
				UpdateBubblePuffles();
				UpdateOctopi();
			}
		}

		private void UpdateClimateLate()
		{
			if (IsCave)
			{
				m_flashLight = Mathf.Max(-1f, m_flashLight - 0.002f);
				Tile info = GetInfo(0, 0);
				if (info != null && info.Checkpoint && m_px == info.Col * TS && m_py == info.Row * TS)
				{
					m_flashLight = -0.3f;
				}
				UpdateLighting();
			}
			else
			{
				UpdateZ();
			}
		}

		private void UpdatePlanks()
		{
			for (int i = 0; i < m_cols; i++)
			{
				for (int j = 0; j < m_rows; j++)
				{
					Tile tile = m_tiles[i, j];
					if (tile.PlankTimer < 0)
					{
						continue;
					}
					tile.PlankTimer++;
					if (tile.PlankTimer == 14)
					{
						tile.Ground = false;
						tile.Water = true;
					}
					else if (tile.PlankTimer == 101)
					{
						tile.Ground = true;
						tile.Water = false;
						if (tile.Art != null)
						{
							tile.Art.Play("plank_Regrow");
						}
					}
					else if (tile.PlankTimer >= 109)
					{
						tile.PlankTimer = -1;
						if (tile.Art != null)
						{
							tile.Art.Play("plank_Still");
						}
						if (m_px == tile.Col * TS && m_py == tile.Row * TS && m_state != PlayerState.FALL)
						{
							CrackPlank(tile);
						}
					}
				}
			}
		}

		private void SpawnFootprint(Tile _tile, float _x, float _y)
		{
			for (int num = m_prints.Count - 1; num >= 0; num--)
			{
				Print print = m_prints[num];
				if (print.Tile == _tile)
				{
					if (print.Anim != null)
					{
						Object.Destroy(print.Anim.gameObject);
					}
					m_lits.Remove(print.Lit);
					m_prints.RemoveAt(num);
				}
			}
			int num2 = (m_direction == mg_pres_Direction.RIGHT) ? 1 : ((m_direction == mg_pres_Direction.DOWN) ? 2 : ((m_direction == mg_pres_Direction.LEFT) ? 3 : 0));
			mg_pres_SpriteAnim mg_pres_SpriteAnim = PartSprite("footprint", _x, _y, "tile_01", ORDER_OVERLAY);
			mg_pres_SpriteAnim.transform.localRotation = Quaternion.Euler(0f, 0f, -90f * num2);
			Print print2 = new Print();
			print2.Anim = mg_pres_SpriteAnim;
			print2.Tile = _tile;
			AddLit(mg_pres_SpriteAnim.transform, mg_pres_SpriteAnim.Renderer);
			print2.Lit = m_lits[m_lits.Count - 1];
			m_prints.Add(print2);
		}

		private void UpdatePrints()
		{
			for (int num = m_prints.Count - 1; num >= 0; num--)
			{
				Print print = m_prints[num];
				if (print.Anim == null)
				{
					m_lits.Remove(print.Lit);
					m_prints.RemoveAt(num);
					continue;
				}
				print.Tick++;
				if (print.Tick > PRINT_HOLD_TICKS)
				{
					print.Lit.Alpha = Mathf.Clamp01(1f - (float)(print.Tick - PRINT_HOLD_TICKS) / PRINT_FADE_TICKS);
				}
				if (print.Tick >= PRINT_HOLD_TICKS + PRINT_FADE_TICKS)
				{
					Object.Destroy(print.Anim.gameObject);
					m_lits.Remove(print.Lit);
					m_prints.RemoveAt(num);
				}
			}
		}

		private void UpdateLighting()
		{
			Vector3 vector = ToWorld(m_px, m_py);
			foreach (Lit lit in m_lits)
			{
				if (lit.Root == null)
				{
					continue;
				}
				float num = (lit.Root.localPosition - vector).magnitude * TS;
				float num4 = (num < 0.5f) ? 0f : ((num < 300f) ? (num * m_flashLight) : (-255f));
				float num2 = 1f - Mathf.Clamp01(0f - num4 / 255f) * (1f - FLASHLIGHT_MIN);
				float num5 = (lit.Light < 0f) ? 0f : lit.Light;
				float num3 = Mathf.MoveTowards(num5, num2, (num2 > num5) ? (20f / 255f) : (9f / 255f));
				if (num3 != lit.Light || lit.Alpha != lit.Shown)
				{
					lit.Light = num3;
					lit.Shown = lit.Alpha;
					Color color = new Color(num3, num3, num3, lit.Alpha);
					SpriteRenderer[] renderers = lit.Renderers;
					foreach (SpriteRenderer spriteRenderer in renderers)
					{
						if (spriteRenderer != null)
						{
							spriteRenderer.color = color;
						}
					}
				}
			}
		}

		private void UpdateBags()
		{
			for (int num = m_bags.Count - 1; num >= 0; num--)
			{
				CoinBag coinBag = m_bags[num];
				if (coinBag.Collected)
				{
					if (coinBag.Anim == null || coinBag.Anim.IsDone)
					{
						if (coinBag.Root != null)
						{
							Object.Destroy(coinBag.Root.gameObject);
						}
						m_bags.RemoveAt(num);
					}
				}
				else if (Distance(coinBag.X, coinBag.Y, m_px, m_py) < 10f)
				{
					coinBag.Collected = true;
					coinBag.Anim.Play("gold_Capture");
					m_scoreN += 200;
					m_minigame.PlaySFX(mg_pres_Constants.SFX_COINS);
					UpdateCoins();
				}
			}
		}

        private void UpdatePipes()
        {
            foreach (Pipe pipe in m_pipes)
            {
                if (pipe.Kind == 22)
                {
                    if (!pipe.HasWater)
                    {
                        if (pipe.Wait > 0f)
                        {
                            pipe.Wait -= 1f + (float)(m_platformSpeed[m_levelN] - 2) / 4f;
                        }
                        else
                        {
                            pipe.HasWater = true;
                        }
                    }
                    else
                    {
                        StartBulge(pipe);
                        pipe.HasWater = false;
                        pipe.Wait = 100f;
                    }
                }
                if (pipe.Steam != null && !pipe.Blasting && pipe.Steam.IsDone && pipe.Steam.ClipName != null)
                {
                    pipe.Steam.Hide();
                }
                if (pipe.Tick < 0)
                {
                    continue;
                }
                int tick = pipe.Tick;
                pipe.Tick += Mathf.Max(1, m_platformSpeed[m_levelN]);
                if (pipe.Kind == 23 || pipe.Kind == 24)
                {
                    if (tick < 28 && pipe.Tick >= 28 && Distance(pipe.Col * TS, pipe.Row * TS + ((pipe.Kind == 23) ? 100f : (-100f)), m_px, m_py) < 300f)
                    {
                        m_minigame.PlaySFX(mg_pres_Constants.SFX_STEAM);
                    }
                    if (tick < 36 && pipe.Tick >= 36)
                    {
                        pipe.Blasting = true;
                        SetSteam(pipe, "start");
                    }
                    if (tick < 92 && pipe.Tick >= 92)
                    {
                        pipe.Blasting = false;
                        SetSteam(pipe, "end");
                    }
                    if (pipe.Tick >= 104)
                    {
                        pipe.Tick = -1;
                        SendWater(pipe);
                    }
                    if (pipe.Steam != null && pipe.Blasting && pipe.Steam.IsDone)
                    {
                        pipe.Steam.Play("steam_" + ((pipe.Kind == 23) ? "down" : "up") + "_loop");
                    }
                    if (pipe.Blasting)
                    {
                        Spray(pipe);
                    }
                }
                else if (pipe.Tick >= ((pipe.Kind == 22) ? 45 : 16))
                {
                    pipe.Tick = -1;
                    SendWater(pipe);
                }
            }
        }

        private void StartBulge(Pipe _pipe)
		{
			_pipe.Tick = 0;
			_pipe.Blasting = false;
			if (_pipe.Anim != null)
			{
				string clip = PipeClip(_pipe.Kind, "Bulge");
				float frames = (_pipe.Kind == 22) ? 62f : ((_pipe.Kind == 23 || _pipe.Kind == 24) ? 145f : 33f);
				_pipe.Anim.Play(clip);
				_pipe.Anim.Speed = mg_pres_ThemeArt.Length(clip) * 24f * Mathf.Max(1, m_platformSpeed[m_levelN]) / frames;
			}
		}

        private void SetSteam(Pipe _pipe, string _part)
        {
            if (_pipe.Steam == null)
            {
                bool down = _pipe.Kind == 23;
                _pipe.Steam = PartSprite("steam", _pipe.Col * TS + (down ? 3f : 0f), _pipe.Row * TS + (down ? 4f : 0f), null, ORDER_UPPER + 1);
                AddLit(_pipe.Steam.transform, _pipe.Steam.Renderer);
            }
            _pipe.Steam.Play("steam_" + ((_pipe.Kind == 23) ? "down" : "up") + "_" + _part);
        }

        private void SendWater(Pipe _pipe)
		{
			int num = _pipe.Col;
			int num2 = _pipe.Row;
			switch (_pipe.Kind)
			{
			case 14:
			case 20:
			case 23:
			case 24:
				num += ((_pipe.Flow == "left") ? (-1) : ((_pipe.Flow == "right") ? 1 : 0));
				break;
			case 15:
			case 21:
				num2 += ((_pipe.Flow == "up") ? (-1) : ((_pipe.Flow == "down") ? 1 : 0));
				break;
			case 16:
				if (_pipe.Flow == "right")
				{
					_pipe.Flow = "up";
					num2--;
				}
				else if (_pipe.Flow == "down")
				{
					_pipe.Flow = "left";
					num--;
				}
				break;
			case 17:
				if (_pipe.Flow == "right")
				{
					_pipe.Flow = "down";
					num2++;
				}
				else if (_pipe.Flow == "up")
				{
					_pipe.Flow = "left";
					num--;
				}
				break;
			case 18:
				if (_pipe.Flow == "up")
				{
					_pipe.Flow = "right";
					num++;
				}
				else if (_pipe.Flow == "left")
				{
					_pipe.Flow = "down";
					num2++;
				}
				break;
			case 19:
				if (_pipe.Flow == "left")
				{
					_pipe.Flow = "up";
					num2--;
				}
				else if (_pipe.Flow == "down")
				{
					_pipe.Flow = "right";
					num++;
				}
				break;
			case 22:
				_pipe.Flow = "left";
				num--;
				break;
			}
			if (num == _pipe.Col && num2 == _pipe.Row)
			{
				return;
			}
			Pipe value;
			if (m_pipeAt.TryGetValue(num + num2 * 1000, out value))
			{
				value.HasWater = true;
				value.Flow = _pipe.Flow;
				StartBulge(value);
			}
		}

		private void Spray(Pipe _pipe)
		{
			float num = _pipe.Col * TS;
			float num2 = _pipe.Row * TS;
			bool flag = _pipe.Kind == 23;
			if (m_state != PlayerState.FALL && m_state != PlayerState.HELD && Mathf.Abs(m_px - num) < 30f)
			{
				float num3 = m_py - num2;
				if ((flag && num3 > 0f && num3 < 180f) || (!flag && num3 < 0f && num3 > -180f))
				{
					m_py += flag ? TS : (0f - TS);
					m_playerReady = false;
					m_playerRiding = false;
					StartFall();
				}
			}
			if (!flag)
			{
				return;
			}
			foreach (CoinBag bag in m_bags)
			{
				if (!bag.Collected && Mathf.Abs(bag.X - num) < 30f && bag.Y - num2 > 0f && bag.Y - num2 < 180f)
				{
					bag.Y += TS;
					bag.Collected = true;
					bag.Root.localPosition = ToWorld(bag.X, bag.Y);
					bag.Anim.Play("gold_Fall");
				}
			}
		}

		private static float FindAngle(float _fromX, float _fromY, float _toX, float _toY)
		{
			return Mathf.Round(Mathf.Atan2(_toY - _fromY, _toX - _fromX) * 57.29578f);
		}

		private static float NormalizeAngle(float _angle)
		{
			_angle %= 360f;
			if (_angle > 180f)
			{
				_angle -= 360f;
			}
			else if (_angle < -180f)
			{
				_angle += 360f;
			}
			return _angle;
		}

		private bool PlayerStill()
		{
			return m_state == PlayerState.STILL || m_state == PlayerState.LAND;
		}

		private void UpdateTurrets()
		{
			float num = (float)m_platformSpeed[m_levelN] * 0.8f;
			foreach (Turret turret in m_turrets)
			{
				if (turret.Damage < 3)
				{
					float num2 = Distance(turret.X, turret.Y, m_px, m_py);
					if (!turret.Activated)
					{
						if (num2 <= 200f)
						{
							turret.LastAngle = FindAngle(turret.X, turret.Y, m_px, m_py);
							if (!turret.Looking && Mathf.Abs(Mathf.DeltaAngle(turret.Rotation, turret.LastAngle)) < 8f)
							{
								turret.Looking = true;
							}
						}
						else
						{
							turret.Looking = false;
						}
					}
					if (turret.Looking)
					{
						if (!turret.Activated)
						{
							turret.Activated = true;
							turret.Rotation = turret.LastAngle;
						}
						if (!turret.Half)
						{
							turret.Rotation = FindAngle(turret.X, turret.Y, m_px, m_py);
						}
						if (PlayerStill())
						{
							if (!turret.Full)
							{
								if (turret.ChargeTick < 0)
								{
									turret.ChargeTick = 0;
									turret.Anim.Play("turret_Charge");
								}
							}
							else if (turret.ShootTick < 0)
							{
								turret.ShootTick = 0;
								turret.Anim.Play("turret_Shoot");
							}
						}
					}
					else if (!turret.Activated)
					{
						turret.Rotation = NormalizeAngle(turret.Rotation + num);
						turret.Full = false;
						turret.Half = false;
						turret.ChargeTick = -1;
						turret.ShootTick = -1;
						turret.Anim.PlayIfNew("turret_Still");
					}
					if (turret.ChargeTick >= 0)
					{
						turret.ChargeTick++;
						if (turret.ChargeTick == 36)
						{
							turret.Half = true;
						}
						if (turret.ChargeTick >= 61)
						{
							turret.Full = true;
							turret.ChargeTick = -1;
						}
					}
					if (turret.ShootTick >= 0)
					{
						turret.ShootTick++;
						if (turret.ShootTick == 5)
						{
							FireBall(turret, num);
						}
						if (turret.ShootTick >= 25)
						{
							turret.ShootTick = -1;
							turret.Looking = false;
							turret.Activated = false;
							turret.Full = false;
							turret.Half = false;
							turret.Anim.Play("turret_Still");
						}
					}
				}
				else if (!turret.Exploded)
				{
					turret.Exploded = true;
					turret.Anim.Play("turret_Explode");
					m_scoreN += 50;
					ShowPoints(50, turret.X, turret.Y);
				}
				else if (!turret.Gone && turret.Anim.IsDone)
				{
					turret.Gone = true;
					turret.Anim.Hide();
				}
				if (turret.Tile != null)
				{
					bool flag = turret.Damage < 3;
					turret.Tile.Wall = flag;
					turret.Tile.Ground = !flag && !turret.Tile.Water;
				}
				turret.Root.localRotation = Quaternion.Euler(0f, 0f, 0f - turret.Rotation);
			}
		}

		private void FireBall(Turret _turret, float _speedBoost)
		{
			Ball ball = new Ball();
			float num = _turret.Rotation * 0.017453292f;
			ball.Rotation = _turret.Rotation;
			ball.X = _turret.X + 25f + Mathf.Cos(num) * 30f;
			ball.Y = _turret.Y + 25f + Mathf.Sin(num) * 30f;
			ball.MX = Mathf.Cos(num) * (3f + _speedBoost);
			ball.MY = Mathf.Sin(num) * (3f + _speedBoost);
			ball.Boss = _turret;
			ball.Anim = PartSprite("snowball", ball.X - 25f, ball.Y - 25f, "ball_Fly", ORDER_UPPER + 3);
			ball.Root = ball.Anim.transform;
			ball.Root.localRotation = Quaternion.Euler(0f, 0f, 0f - ball.Rotation);
			ball.Prev = ball.Root.localPosition;
			m_balls.Add(ball);
		}

		private void UpdateBalls()
		{
			for (int num = m_balls.Count - 1; num >= 0; num--)
			{
				Ball ball = m_balls[num];
				int col = Mathf.FloorToInt(ball.X / TS);
				int row = Mathf.FloorToInt(ball.Y / TS);
				Tile tile = GetTile(col, row);
				if (ball.Alive)
				{
					if (tile != null && tile.Frame == 14)
					{
						SplatBall(ball);
					}
					if (ball.Z < 100f && tile != null && tile.Ground)
					{
						ball.Z = 100f;
						ball.MZ = Mathf.Abs(ball.MZ) * 1.2f;
					}
					if (ball.Alive && PlayerStill() && Distance(ball.X, ball.Y, m_px + 25f, m_py + 25f) < 25f)
					{
						SplatBall(ball);
						float num2 = ball.Rotation * 0.017453292f;
						float num3 = Mathf.Cos(num2) * 50f;
						float num4 = Mathf.Sin(num2) * 50f;
						Tile tile2 = GetTile(Mathf.FloorToInt((m_px + num3 + 25f) / TS), Mathf.FloorToInt((m_py + num4 + 25f) / TS));
						if (tile2 == null || !tile2.Wall)
						{
							m_px += num3;
							m_py += num4;
							CenterOnTile();
						}
						m_playerReady = false;
						m_playerRiding = false;
						SetState(PlayerState.LAND);
						WaterCheck();
					}
					if (ball.Alive && tile != null && tile.Turret != null && tile.Turret != ball.Boss && tile.Turret.Damage < 3)
					{
						tile.Turret.Damage += 3;
						tile.Turret.Anim.Play("turret_Shudder");
						SplatBall(ball);
					}
				}
				else if (ball.Anim == null || ball.Anim.IsDone)
				{
					ball.Dead = true;
				}
				if (ball.Alive)
				{
					ball.MZ *= 0.98f;
					ball.MZ -= ((ball.Z > 100f) ? 0.2f : 0.02f);
					ball.X += ball.MX;
					ball.Y += ball.MY;
					ball.Z += ball.MZ;
					if (ball.Z < 10f)
					{
						ball.Dead = true;
					}
				}
				if (ball.Dead)
				{
					if (ball.Root != null)
					{
						Object.Destroy(ball.Root.gameObject);
					}
					m_balls.RemoveAt(num);
				}
			}
		}

		private void SplatBall(Ball _ball)
		{
			_ball.Alive = false;
			_ball.Anim.Play("ball_Splat");
			_ball.Root.localRotation = Quaternion.identity;
		}

		private void UpdateGiants()
		{
			foreach (Giant giant in m_giants)
			{
				if (giant.State == "still")
				{
					if (Distance(giant.X, giant.Y, m_px, m_py) < 150f)
					{
						giant.State = "roll";
						giant.Anim.Speed = 1f;
					}
				}
				else if (giant.State == "roll" || giant.State == "attack")
				{
					giant.Speed += 0.6f;
					if (giant.State == "roll" && m_state != PlayerState.FALL && Distance(giant.X, giant.Y, m_px, m_py) < 51f)
					{
						giant.State = "attack";
						giant.Anim.Play("giant_Hit");
						m_heldBy = giant;
						m_playerRiding = false;
						m_playerReady = false;
						SetState(PlayerState.HELD);
					}
					Tile tile = GetTile(Mathf.FloorToInt(giant.X / TS), Mathf.FloorToInt(giant.Y / TS));
					if ((tile != null && tile.Water) || giant.Y > m_rows * TS)
					{
						if (giant.State == "attack" && m_heldBy == giant)
						{
							m_heldBy = null;
							StartFall();
						}
						giant.State = "sink";
						giant.Anim.Play("giant_Sink");
					}
					if (giant.State == "attack" && giant.Anim.IsDone)
					{
						giant.Anim.Play("giant_Roll");
					}
				}
				giant.Speed *= 0.9f;
				if (giant.State != "sink")
				{
					giant.Y += giant.Speed;
				}
				if (m_heldBy == giant)
				{
					m_px = giant.X;
					m_py = giant.Y;
				}
			}
		}

		private void SpawnBat(float _x, float _y)
		{
			Bat bat = new Bat();
			bat.X = _x;
			bat.Y = _y;
			bat.GoalX = m_px;
			bat.GoalY = m_py;
			bat.SpeedBoost = (float)m_platformSpeed[m_levelN] / 2f;
			bat.Anim = PartSprite("bat", _x, _y, "bat_Flap", ORDER_ABOVE + 5);
			bat.Penguin = mg_pres_ThemeArt.Create(bat.Anim.transform, "carried", ORDER_ABOVE + 4);
			bat.Root = bat.Anim.transform;
			bat.Prev = bat.Root.localPosition;
			m_bats.Add(bat);
		}

		private void DetectGoal(Bat _bat)
		{
			if (m_launchpads.Count < 2)
			{
				_bat.GoalX = (_bat.OtherX = m_homeX * TS + 25f);
				_bat.GoalY = (_bat.OtherY = m_homeY * TS + 25f);
				return;
			}
			Vector2 vector = m_launchpads[0];
			Vector2 vector2 = m_launchpads[1];
			if (Distance(_bat.X, _bat.Y, vector.x, vector.y) > Distance(_bat.X, _bat.Y, vector2.x, vector2.y))
			{
				_bat.GoalX = vector.x;
				_bat.GoalY = vector.y;
				_bat.OtherX = vector2.x;
				_bat.OtherY = vector2.y;
			}
			else
			{
				_bat.GoalX = vector2.x;
				_bat.GoalY = vector2.y;
				_bat.OtherX = vector.x;
				_bat.OtherY = vector.y;
			}
		}

		private void Push(Bat _bat, float _fromX, float _fromY, float _toX, float _toY, float _strength)
		{
			float num = FindAngle(_fromX, _fromY, _toX, _toY) * 0.017453292f;
			_bat.MX += Mathf.Cos(num) * _strength;
			_bat.MY += Mathf.Sin(num) * _strength;
		}

		private void ReleaseFromBat(Bat _bat)
		{
			_bat.Grab = false;
			if (m_carriedBy == _bat)
			{
				m_carriedBy = null;
			}
			_bat.Penguin.Hide();
		}

		private void UpdateBats()
		{
			for (int num = m_bats.Count - 1; num >= 0; num--)
			{
				Bat bat = m_bats[num];
				bool flag = m_carriedBy != null;
				if (bat.DiveTick >= 0)
				{
					bat.DiveTick++;
					if (bat.DiveTick >= 10)
					{
						bat.DiveTick = -1;
						BatAttack(bat);
						bat.Roaming = true;
					}
				}
				if (bat.Roaming)
				{
					float num2 = Distance(bat.GoalX, bat.GoalY, bat.X + 25f, bat.Y + 25f);
					if (num2 < 80f)
					{
						DetectGoal(bat);
						bat.IgnorePlayer = false;
						if (bat.Grab)
						{
							bat.Anim.Play("bat_Bump");
							ReleaseFromBat(bat);
							m_px = Mathf.Floor(bat.OtherX / TS) * TS;
							m_py = Mathf.Floor(bat.OtherY / TS) * TS;
							m_playerPrev = ToWorld(m_px, m_py);
							LandFromBat();
							bat.IgnorePlayer = true;
						}
					}
					else
					{
						if (!bat.TargetPlayer)
						{
							if (!bat.IgnorePlayer && num2 < 500f && m_launchpadActive && !flag && !m_levelDone && !bat.BeenUsed)
							{
								bat.TargetPlayer = true;
							}
						}
						else if (!m_launchpadActive || flag || m_levelDone)
						{
							bat.TargetPlayer = false;
						}
						if (!bat.TargetPlayer)
						{
							Push(bat, bat.X + 25f, bat.Y + 25f, bat.GoalX, bat.GoalY, 0.1f);
						}
						else
						{
							Push(bat, bat.X, bat.Y, m_px + 25f, m_py, 0.1f);
						}
					}
				}
				if (!bat.Grab && bat.ReadyToGrab && !flag && !m_levelDone && !bat.IgnorePlayer && bat.DiveTick < 0)
				{
					float num3 = Distance(bat.X, bat.Y, m_px, m_py);
					if (num3 < 30f)
					{
						if (m_launchpadActive && !bat.BeenUsed)
						{
							bat.Anim.Play("bat_Attack");
							bat.MX *= 0.2f;
							bat.MY *= 0.2f;
							bat.Roaming = false;
							bat.DiveTick = 0;
						}
					}
					else if (num3 > 500f && m_playerReady)
					{
						bat.Dead = true;
					}
				}
				if (bat.Grab)
				{
					m_px = bat.X;
					m_py = bat.Y;
					int num5;
					int num6;
					mg_pres_Input.KeyboardAxes(out num5, out num6);
					if (num5 == 0 && num6 == 0)
					{
						switch (mg_pres_Input.PointerDirection(m_minigame.MainCamera, m_player.position))
						{
						case mg_pres_Direction.LEFT:
							num5 = -1;
							break;
						case mg_pres_Direction.RIGHT:
							num5 = 1;
							break;
						case mg_pres_Direction.UP:
							num6 = -1;
							break;
						case mg_pres_Direction.DOWN:
							num6 = 1;
							break;
						}
					}
					if (num5 < 0)
					{
						bat.MX -= 0.4f;
						SetBatLean(bat, "Left");
					}
					else if (num5 > 0)
					{
						bat.MX += 0.4f;
						SetBatLean(bat, "Right");
					}
					if (num6 < 0)
					{
						bat.MY -= 0.1f;
					}
					else if (num6 > 0)
					{
						bat.MY += 0.1f;
					}
					BatCheckWall(bat, Mathf.FloorToInt((bat.X + 15f) / TS), Mathf.FloorToInt((bat.Y + 15f) / TS));
					if (bat.Grab)
					{
						BatCheckWall(bat, Mathf.FloorToInt((bat.X - 15f) / TS), Mathf.FloorToInt((bat.Y + 15f) / TS));
					}
				}
				float num4 = 0.98f - bat.SpeedBoost / 100f;
				bat.MX *= num4;
				bat.MY *= num4;
				bat.X += bat.MX * bat.SpeedBoost;
				bat.Y += bat.MY * bat.SpeedBoost;
				if (!bat.Grab && bat.Anim.IsDone)
				{
					bat.Anim.Play("bat_Flap");
				}
				if (bat.Dead)
				{
					if (m_carriedBy == bat)
					{
						m_carriedBy = null;
					}
					if (bat.Root != null)
					{
						Object.Destroy(bat.Root.gameObject);
					}
					m_bats.RemoveAt(num);
				}
			}
		}

		private void SetBatLean(Bat _bat, string _lean)
		{
			if (_bat.Lean != _lean)
			{
				_bat.Lean = _lean;
				_bat.Penguin.Play("batpen_" + _lean);
			}
		}

		private void BatAttack(Bat _bat)
		{
			if (_bat.IgnorePlayer || m_carriedBy != null || m_levelDone || !m_launchpadActive)
			{
				return;
			}
			if (Distance(_bat.X, _bat.Y, m_px + 25f, m_py) < 60f)
			{
				_bat.Anim.Play("bat_Carry");
				_bat.Lean = "";
				SetBatLean(_bat, "Idle");
				m_playerReady = false;
				_bat.Grab = true;
				m_carriedBy = _bat;
				_bat.ReadyToGrab = false;
				m_launchpadActive = false;
				m_playerRiding = false;
				_bat.MX = 0f;
				_bat.MY = 0f;
				SetState(PlayerState.HELD);
				DetectGoal(_bat);
				_bat.BeenUsed = true;
			}
		}

		private void LandFromBat()
		{
			m_playerReady = false;
			SetState(PlayerState.LAND);
			Tile info = GetInfo(0, 0);
			if (info != null && info.Water && !info.Occupied)
			{
				StartFall();
			}
		}

		private bool BatWall(int _col, int _row)
		{
			Tile tile = GetTile(_col, _row);
			return tile != null && tile.Wall;
		}

		private void BatCheckWall(Bat _bat, int _col, int _row)
		{
			bool flag = m_puffleGoal == 3 && _bat.X < 330f && _bat.Y < 600f;
			if (!BatWall(_col, _row) && !flag)
			{
				return;
			}
			_bat.Anim.Play("bat_Bump");
			m_px -= _bat.MX;
			m_py -= _bat.MY;
			float mX = _bat.MX;
			float mY = _bat.MY;
			_bat.MX *= -2f;
			_bat.MY *= -2f;
			ReleaseFromBat(_bat);
			CenterOnTile();
			int num = Mathf.FloorToInt((m_px + 25f) / TS);
			int num2 = Mathf.FloorToInt((m_py + 25f) / TS);
			Tile tile = GetTile(num, num2);
			if (tile != null && tile.Wall)
			{
				int[] array;
				if (Mathf.Abs(mX) > Mathf.Abs(mY))
				{
					array = ((mX > 0f) ? new int[4] { 2, 0, 1, 3 } : new int[4] { 3, 0, 1, 2 });
				}
				else
				{
					array = ((mY > 0f) ? new int[4] { 0, 2, 3, 1 } : new int[4] { 1, 2, 3, 0 });
				}
				int[] array2 = array;
				foreach (int num3 in array2)
				{
					int num4 = (num3 == 2) ? (-1) : ((num3 == 3) ? 1 : 0);
					int num5 = (num3 == 0) ? (-1) : ((num3 == 1) ? 1 : 0);
					if (!BatWall(num + num4, num2 + num5))
					{
						m_px += num4 * TS;
						m_py += num5 * TS;
						break;
					}
				}
			}
			m_playerPrev = ToWorld(m_px, m_py);
			LandFromBat();
		}

		private void UpdateZ()
		{
			Tile info = GetInfo(0, 0);
			int num = (info != null) ? info.Gravity : G_DOWN;
			float num2 = 0.01f + 0.01f * m_carryN;
			switch (num)
			{
			case G_DOWN:
				m_motionZ -= num2;
				break;
			case G_UP:
				if (m_posZ < 100f)
				{
					m_motionZ = 0f;
					m_posZ = 100f;
				}
				m_motionZ += 0.4f;
				break;
			case G_WEAKUP:
				if (m_posZ < 100f)
				{
					m_posZ += (100f - m_posZ) / 10f;
				}
				m_motionZ -= num2;
				break;
			case G_STILL:
				if (m_posZ < 100f)
				{
					m_motionZ = 0f;
					m_posZ = 100f;
				}
				else
				{
					m_motionZ -= 0.04f;
				}
				break;
			case G_CLOUD:
				if (m_posZ < 115f)
				{
					m_motionZ = 0f;
					m_posZ = 115f;
				}
				else
				{
					m_motionZ -= 0.04f;
				}
				break;
			}
			m_motionZ *= 0.98f;
			m_posZ += m_motionZ;
			if (m_posZ < 20f)
			{
				m_posZ = 100f;
				m_motionZ = 0f;
				if (m_state != PlayerState.FALL)
				{
					m_playerReady = false;
					m_direction = mg_pres_Direction.UP;
					StartFall();
					m_platformPause = true;
					m_playerRiding = false;
				}
			}
			else if (m_posZ > 140f)
			{
				m_posZ = 140f;
				m_motionZ = 0f;
			}
			if (!m_playerAbove && m_posZ >= 110f)
			{
				m_playerAbove = true;
			}
			else if (m_playerAbove && m_posZ < 110f)
			{
				m_playerAbove = false;
			}
			float num3 = 220f - m_posZ;
			if (Mathf.Abs(num3 - m_camZoom) > 1f)
			{
				m_camZoom += (num3 - m_camZoom) / 6f;
			}
		}

		private void CheckpointCheck()
		{
			Tile info = GetInfo(0, 0);
			if (info == null || !info.Checkpoint || m_posZ >= 110f)
			{
				return;
			}
			m_checkPointX = Mathf.FloorToInt(m_px / TS);
			m_checkPointY = Mathf.FloorToInt(m_py / TS);
			SpawnGlow(m_px, m_py);
			if (info.Finish)
			{
				OnEnterHome(info);
			}
			m_hasFlew = false;
		}

		private void UpdateKrakens()
		{
			foreach (Kraken kraken in m_krakens)
			{
				if (!kraken.Activated)
				{
					if (m_pufflePoints == 1)
					{
						kraken.Activated = true;
						kraken.X = kraken.PartX;
						kraken.Y = kraken.PartY;
						kraken.Anim = PartSprite("kraken", kraken.X, kraken.Y, "kraken", ORDER_DEEP);
						kraken.Root = kraken.Anim.transform;
						kraken.Prev = kraken.Root.localPosition;
					}
				}
				else
				{
					if (kraken.Gone)
					{
						continue;
					}
					kraken.Y -= 3f;
					if (kraken.Y <= 100f)
					{
						kraken.Gone = true;
						kraken.Anim.Hide();
						continue;
					}
					float num = Mathf.Round(kraken.Y / 10f) / 100f;
					kraken.Root.localScale = new Vector3(num, num, 1f);
					kraken.FrameCount++;
					if (kraken.FrameCount >= 50)
					{
						kraken.FrameCount = 0;
						Entity entity = new Entity();
						entity.X = kraken.X;
						entity.Y = kraken.Y;
						SpawnBubble(entity, false);
					}
				}
			}
		}

		private void UpdateSpawners()
		{
			foreach (BubbleSpawner spawner in m_spawners)
			{
				if (!spawner.Started)
				{
					if (spawner.Wait > 0)
					{
						spawner.Wait--;
						continue;
					}
					spawner.Started = true;
					SpawnBubble(spawner, true);
				}
			}
		}

		private void SpawnBubble(Entity _master, bool _continuous)
		{
			Bubble bubble = new Bubble();
			bubble.Master = _master;
			bubble.Continuous = _continuous;
			bubble.X = _master.X + 25f;
			bubble.Y = _master.Y + 25f;
			int num = Random.Range(0, 101);
			if (num < 80)
			{
				int num2 = num / 10;
				int[] array = new int[8] { 0, 0, -1, 1, -1, 1, -1, 1 };
				int[] array2 = new int[8] { -1, 1, 0, 0, -1, -1, 1, 1 };
				bubble.X += array[num2] * 50;
				bubble.Y += array2[num2] * 50;
			}
			bubble.Anim = PartSprite("bubble", bubble.X - 25f, bubble.Y - 25f, "bubble", ORDER_UPPER - 2);
			bubble.Root = bubble.Anim.transform;
			bubble.Root.localScale = Vector3.zero;
			bubble.Prev = bubble.Root.localPosition;
			m_bubbles.Add(bubble);
		}

		private void UpdateBubbles()
		{
			for (int num = m_bubbles.Count - 1; num >= 0; num--)
			{
				Bubble bubble = m_bubbles[num];
				bubble.MZ += 0.04f;
				bubble.MZ *= 0.98f;
				bubble.Z += bubble.MZ;
				if (!bubble.Popped)
				{
					if (bubble.Z > 140f && Random.Range(0, 2) == 0)
					{
						PopBubble(bubble);
					}
					else if (m_posZ >= bubble.Z && m_posZ - bubble.Z < 5f && Distance(bubble.X, bubble.Y, m_px + 25f, m_py + 25f) < 10f)
					{
						m_motionZ = 10f;
						PopBubble(bubble);
					}
				}
				else if (bubble.Anim.IsDone)
				{
					bubble.Dead = true;
				}
				float num2 = Mathf.Max(0f, bubble.Z + 50f) / 100f * (bubble.Popped ? 0.6f : 0.35f);
				bubble.Root.localScale = new Vector3(num2, num2, 1f);
				bubble.Anim.Renderer.sortingOrder = ((bubble.Z > m_posZ) ? (ORDER_ABOVE + 3) : (ORDER_PLAYER - 1));
				if (bubble.Dead)
				{
					Object.Destroy(bubble.Root.gameObject);
					m_bubbles.RemoveAt(num);
					if (bubble.Continuous)
					{
						SpawnBubble(bubble.Master, true);
					}
				}
			}
		}

		private void PopBubble(Bubble _bubble)
		{
			_bubble.Popped = true;
			_bubble.Anim.Play("bubble_Pop");
			if (!mg_pres_ThemeArt.HasClip("bubble_Pop"))
			{
				_bubble.Dead = true;
			}
		}

		private void UpdateBubblePuffles()
		{
			foreach (BubblePuffle bubblePuffle in m_bubblePuffles)
			{
				if (bubblePuffle.Collected)
				{
					continue;
				}
				if (Distance(bubblePuffle.X, bubblePuffle.Y, bubblePuffle.GoalX, bubblePuffle.GoalY) > 100f)
				{
					float num = FindAngle(bubblePuffle.X, bubblePuffle.Y, bubblePuffle.GoalX, bubblePuffle.GoalY) * 0.017453292f;
					bubblePuffle.MX += Mathf.Cos(num) * bubblePuffle.Speed;
					bubblePuffle.MY += Mathf.Sin(num) * bubblePuffle.Speed;
				}
				else
				{
					bubblePuffle.GoalX = bubblePuffle.StartX + Random.Range(0, 1001) - 500f;
					bubblePuffle.GoalY = bubblePuffle.StartY + Random.Range(0, 1001) - 500f;
				}
				bubblePuffle.MX *= 0.9f;
				bubblePuffle.MY *= 0.9f;
				bubblePuffle.X += bubblePuffle.MX;
				bubblePuffle.Y += bubblePuffle.MY;
				if (m_posZ > 109f && m_posZ < 115f && Distance(bubblePuffle.X, bubblePuffle.Y, m_px + 25f, m_py + 25f) < 80f)
				{
					m_motionZ = 10f;
					bubblePuffle.Collected = true;
					if (m_specialCheckX >= 0)
					{
						m_checkPointX = m_specialCheckX;
						m_checkPointY = m_specialCheckY;
					}
					CollectPuffle();
					bubblePuffle.Root.gameObject.SetActive(false);
				}
			}
		}

		private void UpdateOctopi()
		{
			foreach (Octopus octopus in m_octopi)
			{
				int col;
				int row;
				switch (octopus.Dir)
				{
				case mg_pres_Direction.UP:
					col = Mathf.FloorToInt((octopus.X + 25f) / TS);
					row = Mathf.FloorToInt((octopus.Y + 50f) / TS);
					break;
				case mg_pres_Direction.DOWN:
					col = Mathf.FloorToInt((octopus.X + 25f) / TS);
					row = Mathf.FloorToInt(octopus.Y / TS);
					break;
				case mg_pres_Direction.LEFT:
					col = Mathf.FloorToInt((octopus.X + 50f) / TS);
					row = Mathf.FloorToInt((octopus.Y + 25f) / TS);
					break;
				default:
					col = Mathf.FloorToInt(octopus.X / TS);
					row = Mathf.FloorToInt((octopus.Y + 25f) / TS);
					break;
				}
				mg_pres_Direction value;
				if (m_markers.TryGetValue(col + row * 1000, out value) && value != octopus.Dir)
				{
					octopus.X = col * TS;
					octopus.Y = row * TS;
					octopus.Dir = value;
				}
				switch (octopus.Dir)
				{
				case mg_pres_Direction.UP:
					octopus.Y -= octopus.Speed;
					break;
				case mg_pres_Direction.DOWN:
					octopus.Y += octopus.Speed;
					break;
				case mg_pres_Direction.RIGHT:
					octopus.X += octopus.Speed;
					if (octopus.State != "attack")
					{
						octopus.FacingLeft = false;
					}
					break;
				case mg_pres_Direction.LEFT:
					octopus.X -= octopus.Speed;
					if (octopus.State != "attack")
					{
						octopus.FacingLeft = true;
					}
					break;
				}
				float num = Distance(m_px + 25f, m_py + 25f, octopus.X + 25f, octopus.Y + 25f);
				if (num < 80f)
				{
					if (!m_playerAbove && !m_platformPause && m_state != PlayerState.FALL)
					{
						m_posZ = 100f;
						m_motionZ = 0f;
						m_playerReady = false;
						m_direction = mg_pres_Direction.UP;
						StartFall();
						m_platformPause = true;
						m_playerRiding = false;
						octopus.State = "attack";
						octopus.FacingLeft = octopus.X > m_px;
						octopus.Anim.Speed = OCTO_ZAP_SPEED;
						octopus.Anim.Play("octo_Zap");
						octopus.Eyes.Hide();
					}
				}
				else if (num < 160f)
				{
					if (!m_playerAbove && !m_platformPause && octopus.State != "charging")
					{
						octopus.State = "charging";
						octopus.Anim.Speed = OCTO_CHARGE_SPEED;
						octopus.Eyes.Speed = 0f;
						octopus.Anim.Play("octo_Charge");
						octopus.Eyes.Play("octo_Eyes");
					}
				}
				else if (octopus.State == "charging" || (octopus.State == "attack" && octopus.Anim.IsDone))
				{
					octopus.State = "idle";
					octopus.Anim.Speed = 1f;
					octopus.Anim.Play("octo_Passive");
					octopus.Eyes.Hide();
				}
				Vector3 localScale = octopus.Root.localScale;
				localScale.x = octopus.FacingLeft ? (-1f) : 1f;
				octopus.Root.localScale = localScale;
				if (octopus.State == "charging")
				{
					LookAtPlayer(octopus);
				}
			}
		}

		private void LookAtPlayer(Octopus _octopus)
		{
			float num = FindAngle(_octopus.X + 25f, _octopus.Y + 25f, m_px + 25f, m_py + 25f);
			bool flag = !_octopus.FacingLeft;
			int num2;
			if (num > 0f)
			{
				num2 = ((num < 23f) ? (flag ? 2 : 6) : ((num < 68f) ? (flag ? 3 : 5) : ((num < 113f) ? 4 : ((num < 158f) ? (flag ? 5 : 3) : (flag ? 6 : 2)))));
			}
			else
			{
				num2 = ((num > -23f) ? (flag ? 2 : 6) : ((num > -68f) ? (flag ? 1 : 7) : ((num > -113f) ? 0 : ((num > -158f) ? (flag ? 7 : 1) : (flag ? 6 : 2)))));
			}
			_octopus.Eyes.Speed = 0f;
			_octopus.Eyes.Play("octo_Eyes", ((float)num2 + 0.5f) / 8f);
		}

		private void ShowPoints(int _points)
		{
			ShowPoints(_points, m_px, m_py);
		}

		private void ShowPoints(int _points, float _x, float _y)
		{
			if (m_screen != null && m_world != null)
			{
				m_screen.ShowPoints(_points, m_world.transform.TransformPoint(ToWorld(_x, _y)), m_minigame.MainCamera);
			}
		}

		private void CollectPuffle()
		{
			m_carryN++;
			m_scoreN += (10 + m_pufflePoints) * PointsFactor;
			ShowPoints((10 + m_pufflePoints) * PointsFactor);
			m_pufflesSaved++;
			m_pufflePoints++;
			m_minigame.PlaySFX(mg_pres_Constants.SFX_PUFFLE_PICKUP);
			m_artState = null;
			UpdateHud();
			UpdateCoins();
		}

		private void StorePrevClimate()
		{
			StorePrev(m_bats);
			StorePrev(m_balls);
			StorePrev(m_giants);
			StorePrev(m_octopi);
			StorePrev(m_bubbles);
			StorePrev(m_bubblePuffles);
			StorePrev(m_krakens);
		}

		private static void StorePrev<T>(List<T> _list) where T : Entity
		{
			foreach (T item in _list)
			{
				if (item.Root != null)
				{
					item.Prev = item.Root.localPosition;
				}
			}
		}

		private static void Render<T>(List<T> _list, float _alpha, float _offset) where T : Entity
		{
			foreach (T item in _list)
			{
				if (item.Root != null)
				{
					item.Root.localPosition = Interpolate(item.Prev, ToWorld(item.X - _offset, item.Y - _offset), _alpha);
				}
			}
		}

		private void RenderClimate(float _alpha)
		{
			Render(m_bats, _alpha, 0f);
			Render(m_balls, _alpha, 25f);
			Render(m_giants, _alpha, 0f);
			Render(m_octopi, _alpha, 0f);
			Render(m_bubbles, _alpha, 25f);
			Render(m_bubblePuffles, _alpha, 25f);
			Render(m_krakens, _alpha, 0f);
			if (m_player != null)
			{
				bool flag = m_state == PlayerState.HELD || m_carriedBy != null;
				if (m_playerBody.gameObject.activeSelf == flag)
				{
					m_playerBody.gameObject.SetActive(!flag);
				}
			}
			float num = 1f;
			if (IsSea)
			{
				num = m_camZoom / 120f;
				float num2 = m_posZ / 100f / num;
				m_playerBody.localScale = new Vector3(m_facingLeft ? (0f - num2) : num2, num2, 1f);
				int num3 = m_playerAbove ? ORDER_ABOVE : ORDER_PLAYER;
				for (int i = 0; i < 4; i++)
				{
					m_playerArt[i].Renderer.sortingOrder = num3 + i;
				}
			}
			Camera mainCamera = m_minigame.MainCamera;
			if (mainCamera != null)
			{
				if (m_baseOrtho > 0f)
				{
					mainCamera.orthographicSize = m_baseOrtho / num;
				}
				if (m_bg != null)
				{
					Vector3 position = mainCamera.transform.position;
					m_bg.position = new Vector3(position.x, position.y, m_bg.position.z);
					m_bg.localScale = new Vector3(m_bgCover / num, m_bgCover / num, 1f);
				}
			}
		}

		private void RestoreCamera()
		{
			Camera camera = (m_minigame != null) ? m_minigame.MainCamera : null;
			if (camera != null && m_baseOrtho > 0f)
			{
				camera.orthographicSize = m_baseOrtho;
			}
		}
	}
}
