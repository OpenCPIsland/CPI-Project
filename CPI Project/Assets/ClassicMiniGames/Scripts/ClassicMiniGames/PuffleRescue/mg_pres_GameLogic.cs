using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace PuffleRescue
{
	internal partial class mg_pres_GameLogic
	{
		private const string BUNDLE = "classicminigames/mg-pufflerescue.sa.unity3d.txt";

		private static T LoadFromBundle<T>(string _path) where T : UnityEngine.Object
		{
			AsyncOperationHandle<IList<IResourceLocation>> locations = Addressables.LoadResourceLocationsAsync(new List<object> { _path, BUNDLE }, Addressables.MergeMode.Intersection, typeof(T));
			IList<IResourceLocation> found = locations.WaitForCompletion();
			T asset = (found != null && found.Count > 0) ? Addressables.LoadAssetAsync<T>(found[0]).WaitForCompletion() : null;
			Addressables.Release(locations);
			return asset;
		}

		private partial class Tile
		{
			public int Col;

			public int Row;

			public int Frame;

			public bool Ground;

			public bool Unstable;

			public bool Checkpoint;

			public bool Sharkbait;

			public bool Occupied;

			public bool OccupieLine;

			public Floe Occupee;

			public Floe NextOccupee;

			public Shark Shark;

			public int CountN;

			public int CrackTimer = -1;

			public int RegrowTimer = -1;

			public Animator Anim;

			public string AnimState;
		}

		private partial class Floe
		{
			public float X;

			public float Y;

			public int Dir;

			public bool Solid;

			public string Art;

			public bool Hidden;

			public Vector3 Prev;

			public Transform Root;

			public Animator Anim;
		}

		private class Buoy
		{
			public float X;

			public float Y;

			public bool PushRight = true;

			public Animator Anim;
		}

		private class Shark
		{
			public float X;

			public float Y;

			public mg_pres_Direction Dir = mg_pres_Direction.RIGHT;

			public bool Swim = true;

			public int EatenN;

			public Tile Target;

			public int EatTick;

			public Vector3 Prev;

			public Transform Root;

			public Animator Anim;
		}

		private class Puffle
		{
			public float X;

			public float Y;

			public GameObject Root;
		}

		private enum PlayerState
		{
			STILL,
			LAND,
			LAND_EARLY,
			LAND_LATE,
			FALL,
			TELEPORT,
			HELD
		}

		private const float TICK = 1f / 24f;

		private const float TS = 50f;

		private const float VIEW_W = 1024f / 66f;

		private const float VIEW_H = 768f / 66f;

		private const float HUD_H = 71f / 66f;

		private const int LAND_READY_TICKS = 6;

		private const int LAND_EARLY_LATE_TICKS = 46;

		private const int FALL_SPLASH_TICKS = 10;

		private const int FALL_TICKS = 30;

		private const int CRACK_TICKS = 17;

		private const int REGROW_TICKS = 10;

		private const int STAGE_COMPLETE_WAIT_TICKS = 24;

		private const int MAX_LIVES = 5;

		private const float PLAYER_LIFT = 20f;

		private string m_theme = mg_pres_Constants.THEME_SNOW;

		[NoAutoStaticsCleanup]
		private static readonly Dictionary<int, string> FLOE_ART = new Dictionary<int, string>
		{
			{ 2, "Ice0" },
			{ 3, "Ice1" },
			{ 10, "Ice8" },
			{ 5, "Ice3" },
			{ 7, "Ice5" },
			{ 11, "Ice9" },
			{ 6, "Ice4" },
			{ 8, "Ice6" }
		};

		[NoAutoStaticsCleanup]
		private static readonly Dictionary<int, string> EDGE_ART = new Dictionary<int, string>
		{
			{ 4, "Edge1" },
			{ 6, "Edge2" },
			{ 7, "Edge3" },
			{ 8, "Edge4" },
			{ 17, "Edge5" },
			{ 18, "Edge6" },
			{ 19, "Edge7" },
			{ 20, "Edge8" }
		};

		private mg_PuffleRescue m_minigame;

		private mg_pres_GameScreen m_screen;

		private GameObject m_world;

		private Tile[,] m_tiles;

		private int m_cols;

		private int m_rows;

		private int m_homeX;

		private int m_homeY;

		private int[,] m_partsMap2;

		private List<Floe> m_floes = new List<Floe>();

		private List<Buoy> m_buoys = new List<Buoy>();

		private List<Shark> m_sharks = new List<Shark>();

		private List<Puffle> m_puffles = new List<Puffle>();

		private Dictionary<int, mg_pres_Direction> m_markers = new Dictionary<int, mg_pres_Direction>();

		private Transform m_player;

		private Transform m_playerBody;

		private Animator[] m_playerAnims = new Animator[4];

		private float m_px;

		private float m_py;

		private Vector3 m_playerPrev;

		private bool m_playerReady;

		private bool m_playerRiding;

		private Floe m_playerTarget;

		private float m_offsetX;

		private mg_pres_Direction m_direction = mg_pres_Direction.UP;

		private bool m_facingLeft;

		private PlayerState m_state;

		private int m_stateTick;

		private string m_artState;

		private int m_artCarry = -1;

		private Floe m_tileBalanced;

		private bool m_platformPause;

		private int m_checkPointX;

		private int m_checkPointY;

		private int m_carryN;

		private int m_levelN = 1;

		private int m_stageN = 1;

		private int[] m_platformSpeed = new int[4];

		private int[] m_platformSpeedOnLevelStart = new int[4];

		private int[] m_puffleSavedGoal = new int[4];

		private int m_puffleGoal;

		private int m_pufflesSaved;

		private int m_lives = MAX_LIVES;

		private int m_scoreN;

		private int m_scoreD;

		private int m_pufflePoints;

		private int m_totalPuffles;

		private bool m_levelDone;

		private int m_levelDoneTick;

		private bool m_gameOver;

		private int m_thread2N = 1;

		private float m_camLeft;

		private float m_camTop;

		private float m_camVX;

		private float m_camVY;

		private Vector2 m_camPrev;

		private float m_accumulator;

		internal int TotalPuffles
		{
			get
			{
				return m_totalPuffles;
			}
		}

		internal int Score
		{
			get
			{
				return m_scoreN;
			}
		}

		internal int Coins
		{
			get
			{
				return Mathf.RoundToInt(m_scoreN / 10f);
			}
		}

		public mg_pres_GameLogic(mg_PuffleRescue _minigame, mg_pres_GameScreen _screen)
		{
			m_minigame = _minigame;
			m_screen = _screen;
			if (_minigame != null && !string.IsNullOrEmpty(_minigame.Theme))
			{
				m_theme = _minigame.Theme;
			}
		}

		public void StartGame()
		{
			for (int i = 1; i <= 3; i++)
			{
				m_platformSpeed[i] = 2;
				m_platformSpeedOnLevelStart[i] = 2;
				m_puffleSavedGoal[i] = 1;
			}
			m_lives = MAX_LIVES;
			m_levelN = 1;
			m_stageN = 1;
			m_scoreN = 0;
			m_scoreD = 0;
			m_pufflePoints = 0;
			m_totalPuffles = 0;
			m_gameOver = false;
			m_minigame.CoinsEarned = 0;
			BuildLevel();
		}

		public void Destroy()
		{
			RestoreCamera();
			if (m_world != null)
			{
				Object.Destroy(m_world);
				m_world = null;
			}
		}

		public void MinigameUpdate(float _deltaTime)
		{
			if (m_world == null)
			{
				return;
			}
			if (!m_gameOver)
			{
				m_accumulator += Mathf.Min(_deltaTime, 0.25f);
				while (m_accumulator >= TICK)
				{
					m_accumulator -= TICK;
					Tick();
					if (m_gameOver || m_world == null)
					{
						m_accumulator = 0f;
						break;
					}
				}
				if (m_levelDone && m_levelDoneTick >= STAGE_COMPLETE_WAIT_TICKS && mg_pres_Input.AnyPressed())
				{
					BuildNextLevel();
				}
			}
			if (m_world != null)
			{
				Render(m_gameOver ? 1f : (m_accumulator / TICK));
			}
		}

		private static readonly int[] BUOY_FALL_FRAMES = new int[34]
		{
			1, 1, 3, 4, 5, 6, 7, 7, 9, 10,
			11, 12, 12, 14, 15, 16, 17, 18, 19, 19,
			21, 21, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0
		};

		private SpriteRenderer m_buoyFall;

		private int m_buoyFallTick = -1;

		private bool m_buoyFallRight;

		private float m_buoyFallX;

		private float m_buoyFallY;

		private float m_buoyFallMX;

		private float m_buoyFallMY;

		private float m_buoyFallMR;

		private float m_buoyFallR;

		private float m_buoyFallOriginX;

		private float m_buoyFallOriginY;

		private void StartBuoyFall(bool _right)
		{
			EndBuoyFall();
			SetState(PlayerState.FALL);
			m_buoyFallTick = 0;
			m_buoyFallRight = _right;
			m_buoyFallX = 0f;
			m_buoyFallY = 0f;
			m_buoyFallMX = -10f;
			m_buoyFallMY = -20f;
			m_buoyFallMR = -55f;
			m_buoyFallR = 0f;
			m_buoyFallOriginX = m_px + (_right ? 28.7f : 23.3f);
			m_buoyFallOriginY = m_py - 15.55f;
			GameObject gameObject = new GameObject("mg_pres_BuoyFall");
			gameObject.transform.SetParent(m_world.transform, false);
			m_buoyFall = gameObject.AddComponent<SpriteRenderer>();
			SpriteRenderer spriteRenderer = (m_playerAnims[0] != null) ? m_playerAnims[0].GetComponentInChildren<SpriteRenderer>() : null;
			if (spriteRenderer != null)
			{
				m_buoyFall.sharedMaterial = spriteRenderer.sharedMaterial;
				m_buoyFall.sortingLayerID = spriteRenderer.sortingLayerID;
				m_buoyFall.sortingOrder = spriteRenderer.sortingOrder;
			}
			if (m_playerBody != null)
			{
				m_playerBody.gameObject.SetActive(false);
			}
			UpdateBuoyFall();
		}

		private void UpdateBuoyFall()
		{
			m_buoyFallTick++;
			if (m_buoyFallTick > 1)
			{
				if (m_buoyFallTick >= 14)
				{
					m_buoyFallMR = 0f;
				}
				m_buoyFallMY += 6f;
				m_buoyFallMR *= 0.9f;
				m_buoyFallMX *= 0.98f;
				m_buoyFallR += m_buoyFallMR;
				m_buoyFallX += m_buoyFallMX;
				m_buoyFallY += m_buoyFallMY;
				if (m_buoyFallY > 25f)
				{
					m_buoyFallY = 25f;
				}
			}
			if (m_buoyFallTick == 3)
			{
				m_minigame.PlaySFX(mg_pres_Constants.SFX_BUOY_FALL);
			}
			if (m_buoyFallTick >= BUOY_FALL_FRAMES.Length)
			{
				EndBuoyFall();
				DieReset();
				return;
			}
			if (m_buoyFall == null)
			{
				return;
			}
			int num = BUOY_FALL_FRAMES[m_buoyFallTick - 1];
			m_buoyFall.sprite = (num > 0) ? LoadFromBundle<Sprite>("PuffleRescue/BuoyFall/mg_pres_buoyfall_" + num.ToString("00")) : null;
			m_buoyFall.flipX = m_buoyFallRight;
			float num2 = m_buoyFallOriginX + (m_buoyFallRight ? (0f - m_buoyFallX) : m_buoyFallX);
			float num3 = m_buoyFallOriginY + m_buoyFallY;
			m_buoyFall.transform.localPosition = new Vector3(num2 / TS, 0f - num3 / TS, 0f);
			m_buoyFall.transform.localRotation = Quaternion.Euler(0f, 0f, m_buoyFallRight ? m_buoyFallR : (0f - m_buoyFallR));
		}

		private void EndBuoyFall()
		{
			m_buoyFallTick = -1;
			if (m_buoyFall != null)
			{
				Object.Destroy(m_buoyFall.gameObject);
				m_buoyFall = null;
			}
			if (m_playerBody != null && !m_playerBody.gameObject.activeSelf)
			{
				m_playerBody.gameObject.SetActive(true);
			}
		}

		private void BuildLevel()
		{
			EndBuoyFall();
			Destroy();
			m_levelDone = false;
			m_pufflesSaved = 0;
			m_puffleGoal = m_puffleSavedGoal[m_levelN];
			string text = mg_pres_Levels.Get(m_theme, m_levelN, Mathf.Clamp(m_puffleGoal, 1, 3));
			string[] array = text.Split('|');
			string[] array2 = array[0].Split(',');
			m_homeX = int.Parse(array2[0]);
			m_homeY = int.Parse(array2[1]);
			string[] array3 = array[1].Split(':');
			string[] array4 = array3[0].Split(',');
			m_cols = int.Parse(array4[0]);
			m_rows = int.Parse(array4[1]);
			int[,] levelMap = ParseMap(array3[1]);
			int[,] partsMap = ParseMap(array[2]);
			if (m_theme == mg_pres_Constants.THEME_CAVE && m_levelN == 2)
			{
				AddCaveBags(partsMap, m_puffleGoal);
			}
			m_partsMap2 = ParseMap(array[3]);
			m_world = new GameObject("mg_pres_World");
			m_tiles = new Tile[m_cols, m_rows];
			m_floes.Clear();
			m_buoys.Clear();
			m_sharks.Clear();
			m_puffles.Clear();
			m_markers.Clear();
			m_screen.ApplyTheme(m_theme);
			if (!IsSnow)
			{
				BuildClimate(levelMap, partsMap);
				ResetPlayer();
				ResetCam();
				UpdateHud();
				return;
			}
			for (int i = 0; i < m_cols; i++)
			{
				for (int j = 0; j < m_rows; j++)
				{
					Tile tile = new Tile();
					tile.Col = i;
					tile.Row = j;
					m_tiles[i, j] = tile;
					SetTileFrame(tile, levelMap[j, i]);
					string value;
					if (EDGE_ART.TryGetValue(levelMap[j, i], out value))
					{
						GameObject gameObject = Spawn(mg_pres_EResourceList.GAME_ASSET_EDGE, i * TS, j * TS);
						gameObject.GetComponentInChildren<Animator>().Play(value, 0, 0f);
					}
				}
			}
			for (int num3 = 0; num3 < m_rows; num3++)
			{
				SpawnEndCap(levelMap[num3, 0], -1, num3, true);
				SpawnEndCap(levelMap[num3, m_cols - 1], m_cols, num3, false);
			}
			for (int num4 = 0; num4 < m_cols; num4++)
			{
				if (IsShelf(levelMap[0, num4]))
				{
					SpawnEdge(4, num4, -1);
				}
				if (IsShelf(levelMap[m_rows - 1, num4]))
				{
					SpawnEdge(6, num4, m_rows);
				}
			}
			if (IsShelf(levelMap[0, 0]))
			{
				SpawnEdge(20, -1, -1);
			}
			if (IsShelf(levelMap[0, m_cols - 1]))
			{
				SpawnEdge(17, m_cols, -1);
			}
			if (IsShelf(levelMap[m_rows - 1, 0]))
			{
				SpawnEdge(19, -1, m_rows);
			}
			if (IsShelf(levelMap[m_rows - 1, m_cols - 1]))
			{
				SpawnEdge(18, m_cols, m_rows);
			}
			for (int k = 0; k < m_cols; k++)
			{
				for (int l = 0; l < m_rows; l++)
				{
					int num = partsMap[l, k];
					string value2;
					if (FLOE_ART.TryGetValue(num, out value2))
					{
						Floe floe = new Floe();
						floe.X = k * TS;
						floe.Y = l * TS;
						floe.Dir = ((num == 2 || num == 10 || num == 5 || num == 7) ? 1 : (-1));
						floe.Solid = (num != 2 && num != 3);
						floe.Art = value2;
						GameObject gameObject2 = Spawn(mg_pres_EResourceList.GAME_ASSET_FLOE, floe.X, floe.Y);
						floe.Root = gameObject2.transform;
						floe.Anim = gameObject2.GetComponentInChildren<Animator>();
						floe.Anim.Play(floe.Art, 0, 0f);
						floe.Prev = ToWorld(floe.X, floe.Y);
						m_floes.Add(floe);
					}
					else if (num == 30)
					{
						Shark shark = new Shark();
						shark.X = k * TS;
						shark.Y = l * TS;
						GameObject gameObject3 = Spawn(mg_pres_EResourceList.GAME_ASSET_SHARK, shark.X, shark.Y);
						shark.Root = gameObject3.transform;
						shark.Anim = gameObject3.GetComponentInChildren<Animator>();
						shark.Anim.Play("SwimRight", 0, 0f);
						shark.Prev = ToWorld(shark.X, shark.Y);
						Tile tile2 = GetTile(Mathf.FloorToInt((shark.X + 25f) / TS), Mathf.FloorToInt((shark.Y + 25f) / TS));
						if (tile2 != null && tile2.Ground)
						{
							SetTileFrame(tile2, 14);
							tile2.Shark = shark;
							tile2.CountN = shark.EatenN;
						}
						m_sharks.Add(shark);
					}
					else if (num == 40)
					{
						Puffle puffle = new Puffle();
						puffle.X = k * TS;
						puffle.Y = l * TS;
						puffle.Root = Spawn(mg_pres_EResourceList.GAME_ASSET_PUFFLE, puffle.X, puffle.Y);
						m_puffles.Add(puffle);
					}
					int num2 = m_partsMap2[l, k];
					if (num2 == 4)
					{
						Buoy buoy = new Buoy();
						buoy.X = k * TS;
						buoy.Y = l * TS;
						buoy.Anim = Spawn(mg_pres_EResourceList.GAME_ASSET_BUOY, buoy.X, buoy.Y).GetComponentInChildren<Animator>();
						m_buoys.Add(buoy);
					}
					else if (num2 >= 31 && num2 <= 34)
					{
						m_markers[k + l * 1000] = ((num2 == 31) ? mg_pres_Direction.UP : ((num2 == 32) ? mg_pres_Direction.DOWN : ((num2 == 33) ? mg_pres_Direction.LEFT : mg_pres_Direction.RIGHT)));
					}
				}
			}
			GameObject gameObject4 = Spawn(mg_pres_EResourceList.GAME_ASSET_PENGUIN, 0f, 0f);
			m_player = gameObject4.transform;
			m_playerBody = m_player.Find("Body");
			m_playerAnims[0] = m_playerBody.Find("Penguin").GetComponent<Animator>();
			m_playerAnims[1] = m_playerBody.Find("Puffle1").GetComponent<Animator>();
			m_playerAnims[2] = m_playerBody.Find("Puffle2").GetComponent<Animator>();
			m_playerAnims[3] = m_playerBody.Find("Puffle3").GetComponent<Animator>();
			ResetPlayer();
			ResetCam();
			UpdateHud();
		}

		private void BuildNextLevel()
		{
			m_platformSpeedOnLevelStart[m_levelN] = m_platformSpeed[m_levelN];
			if (m_lives < MAX_LIVES)
			{
				m_lives++;
			}
			m_levelN++;
			if (m_levelN > 3)
			{
				m_levelN = 1;
			}
			m_stageN++;
			m_screen.ShowStageComplete(false, 0);
			BuildLevel();
		}

		private void ResetPlayer()
		{
			m_carryN = 0;
			m_checkPointX = m_homeX;
			m_checkPointY = m_homeY;
			m_px = m_checkPointX * TS;
			m_py = m_checkPointY * TS;
			m_playerReady = true;
			m_playerRiding = false;
			m_playerTarget = null;
			m_offsetX = 0f;
			m_platformPause = false;
			m_tileBalanced = null;
			m_direction = mg_pres_Direction.UP;
			m_facingLeft = false;
			ResetClimatePlayer();
			SetState(PlayerState.STILL);
			m_playerPrev = ToWorld(m_px, m_py);
			if (m_playerBody != null)
			{
				m_playerBody.localPosition = new Vector3(0f, PLAYER_LIFT / TS, 0f);
			}
		}

		private const float PLATFORM_LIFT = 9f;

		private static readonly float[] DIR_LIFT = new float[3]
		{
			29f,
			23f,
			24f
		};

		[NoAutoStaticsCleanup]
		private static readonly Dictionary<string, Vector3> PUFFLE_DROP = new Dictionary<string, Vector3>
		{
			{ "IdleUp", new Vector3(25.6f, 29.9f, -18.2f) },
			{ "IdleDown", new Vector3(24.9f, 24.9f, -28.1f) },
			{ "IdleRight", new Vector3(35f, 39.4f, -28.1f) },
			{ "IdlePlatUp", new Vector3(3.6f, 7.9f, -40.2f) },
			{ "IdlePlatDown", new Vector3(0.6f, -0.8f, -47.8f) },
			{ "LandUp", new Vector3(15f, 16.2f, -16.3f) },
			{ "LandDown", new Vector3(21.8f, 21.1f, -28.1f) },
			{ "LandRight", new Vector3(15.7f, 28.5f, -30.4f) },
			{ "EarlyUp", new Vector3(-2.8f, -1.2f, -36f) },
			{ "EarlyDown", new Vector3(7.8f, 7.5f, -22f) },
			{ "LateUp", new Vector3(35.8f, 34.8f, 2.3f) },
			{ "LateDown", new Vector3(29.8f, 27.6f, -28.1f) }
		};

		private void PlaceSnowBody(string _state, bool _platform)
		{
			if (m_playerBody == null)
			{
				return;
			}
			int num = _state.EndsWith("Up") ? 0 : (_state.EndsWith("Down") ? 1 : 2);
			float num2 = _platform ? PLATFORM_LIFT : DIR_LIFT[num];
			m_playerBody.localPosition = new Vector3(0f, num2 / TS, 0f);
			Vector3 value;
			if (!PUFFLE_DROP.TryGetValue(_state, out value))
			{
				value = PUFFLE_DROP[(num == 0) ? "IdleUp" : ((num == 1) ? "IdleDown" : "IdleRight")];
			}
			for (int i = 1; i <= 3; i++)
			{
				if (m_playerAnims[i] != null)
				{
					m_playerAnims[i].transform.localPosition = new Vector3(0f, (0f - value[i - 1]) / TS, 0f);
				}
			}
		}

		private void ResetCam()
		{
			Vector2 vector = CamTarget();
			m_camLeft = vector.x;
			m_camTop = vector.y;
			ClampCam();
			m_camVX = 0f;
			m_camVY = 0f;
			m_camPrev = new Vector2(m_camLeft, m_camTop);
		}

		private void Tick()
		{
			StorePrev();
			if (m_levelDone)
			{
				m_levelDoneTick++;
			}
			if (IsSnow)
			{
				UpdateTiles();
			}
			UpdateFloes();
			UpdateBuoys();
			UpdateSharks();
			UpdatePuffles();
			if (!IsSnow)
			{
				UpdateClimate();
			}
			m_thread2N++;
			if (m_thread2N > 5)
			{
				m_thread2N = 1;
			}
			if (m_playerReady && !m_gameOver)
			{
				HandleInput();
			}
			if (m_playerRiding && m_playerTarget != null)
			{
				m_px = m_playerTarget.X + m_offsetX;
				m_py = m_playerTarget.Y;
			}
			UpdateCam();
			UpdateScoreDisplay();
			if (!IsSnow)
			{
				UpdateClimateLate();
			}
			UpdatePlayerState();
			UpdatePlayerArt();
		}

		private void HandleInput()
		{
			mg_pres_Direction direction = mg_pres_Input.KeyboardDirection();
			if (direction == mg_pres_Direction.NONE)
			{
				direction = mg_pres_Input.PointerDirection(m_minigame.MainCamera, m_player.position);
			}
			switch (direction)
			{
			case mg_pres_Direction.UP:
				MoveVertical(-1);
				break;
			case mg_pres_Direction.DOWN:
				MoveVertical(1);
				break;
			case mg_pres_Direction.LEFT:
				MoveHorizontal(-1);
				break;
			case mg_pres_Direction.RIGHT:
				MoveHorizontal(1);
				break;
			default:
				if (m_thread2N == 5)
				{
					WaterCheck();
					if (IsSea && m_hasFlew)
					{
						CheckpointCheck();
					}
				}
				break;
			}
		}

		private void MoveVertical(int _dy)
		{
			mg_pres_Direction direction = (_dy < 0) ? mg_pres_Direction.UP : mg_pres_Direction.DOWN;
			Tile info = GetInfo(0, _dy);
			if (info != null && info.Ground)
			{
				EnterGround(0, _dy);
				return;
			}
			if (ClimateMove(0, _dy, info))
			{
				return;
			}
			if (info != null && info.Ground)
			{
				EnterGround(0, _dy);
				return;
			}
			if (info == null)
			{
				m_playerReady = false;
				m_direction = direction;
				SetState(PlayerState.LAND);
				return;
			}
			if (!info.Occupied)
			{
				bool flag = false;
				if (m_playerRiding)
				{
					Tile info2 = GetInfo(-1, _dy);
					Tile info3 = GetInfo(1, _dy);
					bool flag2 = info2 != null && info2.Ground;
					bool flag3 = info3 != null && info3.Ground;
					if (flag2 && !flag3)
					{
						m_px -= TS;
						EnterGround(0, _dy);
						flag = true;
					}
					else if (!flag2 && flag3)
					{
						m_px += TS;
						EnterGround(0, _dy);
						flag = true;
					}
				}
				if (!flag)
				{
					m_playerReady = false;
					m_py += _dy * TS;
					CenterOnTile();
					m_direction = direction;
					StartFall();
					m_platformPause = true;
					m_playerRiding = false;
				}
				return;
			}
			PlayerState state = PlayerState.LAND;
			int num = (m_playerTarget != null) ? m_playerTarget.Dir : 0;
			m_playerTarget = info.Occupee;
			if (m_playerTarget == null)
			{
				m_playerTarget = info.NextOccupee;
			}
			if (m_playerTarget == null)
			{
				m_playerReady = false;
				m_py += _dy * TS;
				CenterOnTile();
				m_direction = direction;
				StartFall();
				m_platformPause = true;
				m_playerRiding = false;
				return;
			}
			if (m_playerRiding && num == m_playerTarget.Dir)
			{
				m_py += _dy * TS;
				m_offsetX = m_px - m_playerTarget.X;
			}
			else
			{
				if (info.OccupieLine && info.NextOccupee != null && Distance(m_px, m_py, info.NextOccupee.X, info.NextOccupee.Y) < Distance(m_px, m_py, m_playerTarget.X, m_playerTarget.Y))
				{
					m_playerTarget = info.NextOccupee;
				}
				Tile info4 = GetInfo((m_playerTarget.Dir < 0) ? 1 : (-1), _dy);
				Floe floe = (info4 != null) ? info4.Occupee : null;
				if (floe == m_playerTarget || floe == null)
				{
					float num2 = m_px - m_playerTarget.X;
					if (!m_playerTarget.Solid)
					{
						if (m_playerTarget.Dir < 0)
						{
							if (num2 > 35f)
							{
								state = PlayerState.LAND_LATE;
							}
							else if (num2 < -35f)
							{
								state = PlayerState.LAND_EARLY;
							}
						}
						else if (num2 > 35f)
						{
							state = PlayerState.LAND_EARLY;
						}
						else if (num2 < -35f)
						{
							state = PlayerState.LAND_LATE;
						}
					}
				}
				m_px = m_playerTarget.X;
				m_py = m_playerTarget.Y;
				m_offsetX = 0f;
				m_playerRiding = true;
			}
			m_playerReady = false;
			m_direction = direction;
			SetState(state);
			m_minigame.PlaySFX((state == PlayerState.LAND) ? mg_pres_Constants.SFX_FOOTSTEP : mg_pres_Constants.SFX_CLOSE_CALL);
		}

		private void MoveHorizontal(int _dx)
		{
			mg_pres_Direction direction = (_dx < 0) ? mg_pres_Direction.LEFT : mg_pres_Direction.RIGHT;
			Tile info = GetInfo(_dx, 0);
			if (info != null && info.Ground)
			{
				EnterGround(_dx, 0);
				return;
			}
			if (ClimateMove(_dx, 0, info))
			{
				return;
			}
			if (info != null && info.Ground)
			{
				EnterGround(_dx, 0);
				return;
			}
			if (info == null)
			{
				m_playerReady = false;
				m_facingLeft = _dx < 0;
				m_direction = direction;
				SetState(PlayerState.LAND);
				return;
			}
			bool flag = info.Occupied;
			if (m_playerRiding && m_playerTarget != null && !m_playerTarget.Solid)
			{
				flag = false;
			}
			if (!flag || (info.Occupee == null && info.NextOccupee == null))
			{
				m_playerReady = false;
				m_px += _dx * TS;
				m_facingLeft = _dx < 0;
				m_direction = direction;
				StartFall();
				m_platformPause = true;
				m_playerRiding = false;
				return;
			}
			bool flag2 = m_playerTarget != null;
			m_playerTarget = info.Occupee ?? info.NextOccupee;
			if (m_playerRiding && flag2)
			{
				m_px += _dx * TS;
				m_offsetX = m_px - m_playerTarget.X;
			}
			else
			{
				if (info.OccupieLine && info.NextOccupee != null && Distance(m_px, m_py, info.NextOccupee.X, info.NextOccupee.Y) < Distance(m_px, m_py, m_playerTarget.X, m_playerTarget.Y))
				{
					m_playerTarget = info.NextOccupee;
				}
				m_px = m_playerTarget.X;
				m_py = m_playerTarget.Y;
				m_offsetX = 0f;
				m_playerRiding = true;
			}
			m_playerReady = false;
			m_facingLeft = _dx < 0;
			m_direction = direction;
			SetState(PlayerState.LAND);
			m_minigame.PlaySFX(mg_pres_Constants.SFX_FOOTSTEP);
		}

		private void EnterGround(int _dx, int _dy)
		{
			if (m_launchpadActive)
			{
				return;
			}
			m_playerReady = false;
			m_px += _dx * TS;
			m_py += _dy * TS;
			if (_dx <= 0 || !m_playerRiding)
			{
				CenterOnTile();
			}
			if (_dx != 0)
			{
				m_facingLeft = _dx < 0;
			}
			m_direction = (_dy < 0) ? mg_pres_Direction.UP : ((_dy > 0) ? mg_pres_Direction.DOWN : ((_dx < 0) ? mg_pres_Direction.LEFT : mg_pres_Direction.RIGHT));
			m_playerRiding = false;
			SetState(PlayerState.LAND);
			m_minigame.PlaySFX(mg_pres_Constants.SFX_FOOTSTEP);
			Tile info = GetInfo(0, 0);
			if (info == null)
			{
				return;
			}
			if (info.Unstable && info.CrackTimer < 0 && info.Frame == 15)
			{
				info.CrackTimer = 0;
				PlayTile(info, "Crack");
				m_minigame.PlaySFX(mg_pres_Constants.SFX_ICE_CRACK);
			}
			if (info.Checkpoint && CanCheckpoint())
			{
				m_checkPointX = Mathf.FloorToInt(m_px / TS);
				m_checkPointY = Mathf.FloorToInt(m_py / TS);
				SpawnGlow(m_px, m_py);
			}
			if (!IsSnow)
			{
				OnClimateEnterTile(info);
			}
			if (info.Frame == 3 || (IsSea && info.Frame == 17))
			{
				OnEnterHome(info);
			}
		}

		private void OnEnterHome(Tile _tile)
		{
			float num2 = (_tile.Frame == 17) ? (_tile.Col * TS) : (m_homeX * TS);
			float num3 = (_tile.Frame == 17) ? (_tile.Row * TS) : (m_homeY * TS);
			if (m_carryN <= 0 || m_px != num2 || m_py != num3 || !HomeAllowed())
			{
				return;
			}
			int carryN = m_carryN;
			m_carryN = 0;
			m_totalPuffles += carryN;
			m_checkPointX = Mathf.FloorToInt(m_px / TS);
			m_checkPointY = Mathf.FloorToInt(m_py / TS);
			m_pufflePoints += carryN;
			m_scoreN += (10 + m_pufflePoints) * PointsFactor * carryN;
			ShowPoints((10 + m_pufflePoints) * PointsFactor * carryN);
			m_platformSpeed[m_levelN] += carryN;
			m_minigame.PlaySFX(mg_pres_Constants.SFX_START_PAD);
			if (m_pufflesSaved == m_puffleGoal)
			{
				m_levelDone = true;
				m_levelDoneTick = 0;
				m_platformSpeed[m_levelN]--;
				if (m_puffleSavedGoal[m_levelN] < 3)
				{
					m_puffleSavedGoal[m_levelN]++;
				}
				m_minigame.PlaySFX(mg_pres_Constants.SFX_PUFFLE_PICKUP);
				m_screen.ShowStageComplete(true, m_pufflesSaved);
			}
			UpdateCoins();
		}

		private void CenterOnTile()
		{
			m_px = Mathf.Floor((m_px + TS / 2f) / TS) * TS;
			m_py = Mathf.Floor((m_py + TS / 2f) / TS) * TS;
			m_offsetX = 0f;
		}

		private void WaterCheck()
		{
			Tile info = GetInfo(0, 0);
			if (info != null && (IsSnow ? (!info.Ground) : info.Water) && !info.Occupied)
			{
				m_playerReady = false;
				CenterOnTile();
				StartFall();
				m_platformPause = true;
				m_playerRiding = false;
			}
		}

		private void StartFall()
		{
			SetState(PlayerState.FALL);
			m_minigame.PlaySFX(mg_pres_Constants.SFX_FALL_WATER);
		}

		private void DieReset()
		{
			EndBuoyFall();
			if (m_lives > 0)
			{
				m_lives--;
				m_direction = mg_pres_Direction.UP;
				m_px = m_checkPointX * TS;
				m_py = m_checkPointY * TS;
				m_playerReady = true;
				m_playerRiding = false;
				m_offsetX = 0f;
				m_platformPause = false;
				ClimateDieReset();
				SetState(PlayerState.STILL);
				m_playerPrev = ToWorld(m_px, m_py);
				SpawnGlow(m_px, m_py);
				UpdateHud();
			}
			else
			{
				GameOver();
			}
		}

		private void GameOver()
		{
			m_gameOver = true;
			m_playerReady = false;
			UpdateCoins();
			m_scoreD = m_scoreN;
			UpdateHud();
			m_minigame.PlaySFX(mg_pres_Constants.SFX_GAME_OVER);
			UIManager.Instance.OpenScreen("mg_pres_EndScreen", false, null, null);
		}

		private void UpdateCoins()
		{
			m_minigame.CoinsEarned = Coins;
		}

		private void SetState(PlayerState _state)
		{
			m_state = _state;
			m_stateTick = 0;
			m_bump = false;
			m_artState = null;
			UpdatePlayerArt();
		}

		private void UpdatePlayerState()
		{
			m_stateTick++;
			if (UpdateClimateState())
			{
				return;
			}
			switch (m_state)
			{
			case PlayerState.LAND:
				if (m_stateTick == LAND_READY_TICKS)
				{
					if (!m_levelDone)
					{
						m_playerReady = true;
					}
					SetState(PlayerState.STILL);
				}
				break;
			case PlayerState.LAND_EARLY:
			case PlayerState.LAND_LATE:
				if (m_stateTick == LAND_READY_TICKS && !m_levelDone)
				{
					m_playerReady = true;
				}
				if (m_stateTick >= EarlyLateTicks())
				{
					SetState(PlayerState.STILL);
				}
				break;
			case PlayerState.FALL:
				if (m_buoyFallTick >= 0)
				{
					UpdateBuoyFall();
					break;
				}
				if (IsSnow && m_stateTick == FALL_SPLASH_TICKS)
				{
					Spawn(mg_pres_EResourceList.GAME_ASSET_SPLASH, m_px, m_py, 3f).GetComponentInChildren<Animator>().Play("Play", 0, 0f);
				}
				if (m_stateTick >= (IsSnow ? FALL_TICKS : ClimateFallTicks()))
				{
					DieReset();
				}
				break;
			}
		}

		private void UpdatePlayerArt()
		{
			if (!IsSnow)
			{
				UpdateClimatePlayerArt();
				return;
			}
			if (m_player == null)
			{
				return;
			}
			Floe floe = null;
			string text;
			string text2 = (m_direction == mg_pres_Direction.UP) ? "Up" : ((m_direction == mg_pres_Direction.DOWN) ? "Down" : "Right");
			string text3 = (m_direction == mg_pres_Direction.UP) ? "Up" : "Down";
			switch (m_state)
			{
			case PlayerState.LAND:
				text = "Land" + text2;
				break;
			case PlayerState.LAND_EARLY:
				text = "Early" + text3;
				if (m_playerRiding)
				{
					floe = m_playerTarget;
				}
				break;
			case PlayerState.LAND_LATE:
				text = "Late" + text3;
				if (m_playerRiding)
				{
					floe = m_playerTarget;
				}
				break;
			case PlayerState.FALL:
				text = "Fall" + text2;
				break;
			default:
				if (m_playerRiding && m_playerTarget != null && !m_playerTarget.Solid)
				{
					floe = m_playerTarget;
					text = "IdlePlat" + text3;
				}
				else
				{
					text = "Idle" + text2;
				}
				break;
			}
			if (m_tileBalanced != floe)
			{
				if (m_tileBalanced != null)
				{
					SetFloeHidden(m_tileBalanced, false);
				}
				m_tileBalanced = floe;
				if (m_tileBalanced != null)
				{
					SetFloeHidden(m_tileBalanced, true);
				}
			}
			PlaceSnowBody(text, m_tileBalanced != null);
			int num = (m_state == PlayerState.FALL) ? 0 : m_carryN;
			if (text == m_artState && num == m_artCarry)
			{
				return;
			}
			float normalizedTime = 0f;
			if (text == m_artState)
			{
				normalizedTime = m_playerAnims[0].GetCurrentAnimatorStateInfo(0).normalizedTime;
			}
			m_artState = text;
			m_artCarry = num;
			m_playerAnims[0].Play(text, 0, normalizedTime);
			for (int i = 1; i <= 3; i++)
			{
				m_playerAnims[i].Play((num >= i) ? text : "Hidden", 0, normalizedTime);
			}
		}

		private void SetFloeHidden(Floe _floe, bool _hidden)
		{
			_floe.Hidden = _hidden;
			_floe.Anim.Play(_hidden ? "Hidden" : _floe.Art, 0, 0f);
		}

		private void UpdateTiles()
		{
			for (int i = 0; i < m_cols; i++)
			{
				for (int j = 0; j < m_rows; j++)
				{
					Tile tile = m_tiles[i, j];
					if (tile.CrackTimer >= 0)
					{
						tile.CrackTimer++;
						if (tile.CrackTimer >= CRACK_TICKS)
						{
							tile.CrackTimer = -1;
							SetTileFrame(tile, 2);
						}
					}
					if (tile.Frame == 14)
					{
						if (tile.RegrowTimer < 0)
						{
							if (tile.Shark != null && tile.Shark.EatenN > tile.CountN + 5)
							{
								tile.Ground = true;
								tile.RegrowTimer = 0;
								PlayTile(tile, "Regrow");
							}
						}
						else
						{
							tile.RegrowTimer++;
							if (tile.RegrowTimer >= REGROW_TICKS)
							{
								tile.RegrowTimer = -1;
								SetTileFrame(tile, 13);
							}
						}
					}
				}
			}
		}

		private void UpdateFloes()
		{
			float num = m_platformSpeed[m_levelN];
			foreach (Floe floe in m_floes)
			{
				if (!m_platformPause)
				{
					floe.X += ((floe.Speed > 0f) ? floe.Speed : num) * floe.Dir;
				}
				int num2 = Mathf.FloorToInt(floe.X / TS);
				int row = Mathf.FloorToInt(floe.Y / TS);
				if (floe.Dir > 0)
				{
					num2++;
				}
				Tile tile = GetTile(num2, row);
				if (tile != null)
				{
					if (!tile.Occupied)
					{
						tile.Occupied = true;
						tile.Occupee = floe;
					}
					else if (tile.Occupee != floe && !tile.OccupieLine)
					{
						tile.NextOccupee = floe;
						tile.OccupieLine = true;
					}
				}
				if (floe.Dir > 0)
				{
					num2 -= 2;
				}
				else
				{
					num2 += 2;
					if (num2 > m_cols)
					{
						num2 -= m_cols + 1;
					}
				}
				Tile tile2 = GetTile(num2, row);
				if (tile2 != null && tile2.Occupee == floe)
				{
					if (tile2.OccupieLine)
					{
						tile2.Occupee = tile2.NextOccupee;
						tile2.OccupieLine = false;
					}
					else
					{
						tile2.Occupied = false;
						tile2.Occupee = null;
					}
				}
				if (floe.Dir > 0 && floe.X > m_cols * TS)
				{
					floe.X -= m_cols * TS + TS;
					if (floe.Speed > 0f)
					{
						floe.Speed = m_platformSpeed[m_levelN] + Random.Range(0, 10);
					}
					if (floe.Solid && m_playerTarget == floe)
					{
						ForceSide(1);
					}
				}
				else if (floe.Dir < 0 && floe.X < 0f - TS)
				{
					floe.X += m_cols * TS + TS;
					if (floe.Speed > 0f)
					{
						floe.Speed = m_platformSpeed[m_levelN] + Random.Range(0, 10);
					}
					if (floe.Solid && m_playerTarget == floe)
					{
						ForceSide(-1);
					}
				}
			}
		}

		private void ForceSide(int _side)
		{
			int col = Mathf.FloorToInt((m_px + TS / 2f) / TS + 2 * _side);
			int row = Mathf.FloorToInt((m_py + TS / 2f) / TS);
			bool flag = PartsMap2(col, row) == 4;
			if (!flag)
			{
				col = Mathf.FloorToInt((m_px + TS / 2f) / TS + _side);
				flag = PartsMap2(col, row) == 4;
			}
			if (!flag)
			{
				return;
			}
			foreach (Buoy buoy in m_buoys)
			{
				if (Mathf.FloorToInt(buoy.X / TS) == col && Mathf.FloorToInt(buoy.Y / TS) == row)
				{
					BumpBuoy(buoy);
				}
			}
			int num = -_side;
			Tile info = GetInfo(num, 0);
			if (info == null || info.Ground)
			{
				return;
			}
			if (!info.Occupied)
			{
				m_playerReady = false;
				m_px += num * TS;
				CenterOnTile();
				StartFall();
				m_playerRiding = false;
				return;
			}
			bool flag2 = m_playerTarget != null;
			m_playerTarget = info.Occupee ?? info.NextOccupee;
			if (m_playerTarget == null)
			{
				return;
			}
			if (m_playerRiding && flag2)
			{
				m_px += num * TS;
				m_offsetX = m_px - m_playerTarget.X;
				return;
			}
			if (info.OccupieLine && info.NextOccupee != null && Distance(m_px, m_py, info.NextOccupee.X, info.NextOccupee.Y) < Distance(m_px, m_py, m_playerTarget.X, m_playerTarget.Y))
			{
				m_playerTarget = info.NextOccupee;
			}
			m_px = m_playerTarget.X;
			m_py = m_playerTarget.Y;
			m_offsetX = 0f;
			m_playerRiding = true;
		}

		private void UpdateBuoys()
		{
			foreach (Buoy buoy in m_buoys)
			{
				float num = Distance(buoy.X, buoy.Y, m_px, m_py);
				if (num > 100f || m_py != buoy.Y)
				{
					if (buoy.X < m_px)
					{
						buoy.PushRight = true;
					}
					else if (buoy.X > m_px)
					{
						buoy.PushRight = false;
					}
				}
				if (num < 40f)
				{
					BumpBuoy(buoy);
					m_px = buoy.X + (buoy.PushRight ? TS : (0f - TS));
					m_py = buoy.Y;
					m_playerReady = false;
					m_facingLeft = buoy.PushRight;
					m_direction = buoy.PushRight ? mg_pres_Direction.LEFT : mg_pres_Direction.RIGHT;
					m_playerRiding = false;
					StartBuoyFall(buoy.PushRight);
				}
			}
		}

		private void BumpBuoy(Buoy _buoy)
		{
			_buoy.Anim.Play("Bump", 0, 0f);
			m_minigame.PlaySFX(mg_pres_Constants.SFX_BUOY_BUMP);
		}

		private void UpdateSharks()
		{
			float num = m_platformSpeed[m_levelN];
			foreach (Shark shark in m_sharks)
			{
				if (shark.Swim)
				{
					UpdateSharkDirection(shark);
					int col;
					int row;
					switch (shark.Dir)
					{
					case mg_pres_Direction.UP:
						shark.Y -= num;
						col = Mathf.FloorToInt((shark.X + 25f) / TS);
						row = Mathf.FloorToInt(shark.Y / TS);
						break;
					case mg_pres_Direction.DOWN:
						shark.Y += num;
						col = Mathf.FloorToInt((shark.X + 25f) / TS);
						row = Mathf.FloorToInt((shark.Y + TS) / TS);
						break;
					case mg_pres_Direction.LEFT:
						shark.X -= num;
						col = Mathf.FloorToInt(shark.X / TS);
						row = Mathf.FloorToInt((shark.Y + 25f) / TS);
						break;
					default:
						shark.X += num;
						col = Mathf.FloorToInt((shark.X + TS) / TS);
						row = Mathf.FloorToInt((shark.Y + 25f) / TS);
						break;
					}
					Tile tile = GetTile(col, row);
					if (tile != null && tile.Ground && tile.Sharkbait)
					{
						shark.Target = tile;
						shark.Swim = false;
						shark.EatTick = 0;
						shark.EatenN++;
						shark.Anim.Play("Eat" + DirName(shark.Dir), 0, 0f);
						m_minigame.PlaySFX(mg_pres_Constants.SFX_SHARK_EAT);
					}
				}
				else
				{
					shark.EatTick++;
					if (shark.EatTick == 1 && shark.Target != null)
					{
						SetTileFrame(shark.Target, 14);
						shark.Target.Shark = shark;
						shark.Target.CountN = shark.EatenN;
					}
					int num2 = (shark.Dir == mg_pres_Direction.UP) ? 25 : ((shark.Dir == mg_pres_Direction.DOWN) ? 22 : 29);
					if (shark.EatTick >= num2)
					{
						shark.Swim = true;
						shark.Anim.Play("Swim" + DirName(shark.Dir), 0, 0f);
					}
				}
			}
		}

		private void UpdateSharkDirection(Shark _shark)
		{
			int num = Mathf.FloorToInt((_shark.X + 25f) / TS);
			int num2 = Mathf.FloorToInt((_shark.Y + 25f) / TS);
			mg_pres_Direction value;
			if (m_markers.TryGetValue(num + num2 * 1000, out value) && value != _shark.Dir)
			{
				_shark.X = num * TS;
				_shark.Y = num2 * TS;
				_shark.Dir = value;
				_shark.Anim.Play("Swim" + DirName(value), 0, 0f);
			}
		}

		private void UpdatePuffles()
		{
			for (int num = m_puffles.Count - 1; num >= 0; num--)
			{
				Puffle puffle = m_puffles[num];
				if (m_px == puffle.X && m_py == puffle.Y && !IsSnow)
				{
					if (!HomeAllowed())
					{
						continue;
					}
					m_checkPointX = Mathf.FloorToInt(puffle.X / TS);
					m_checkPointY = Mathf.FloorToInt(puffle.Y / TS);
					CollectPuffle();
					Object.Destroy(puffle.Root);
					m_puffles.RemoveAt(num);
				}
				else if (m_px == puffle.X && m_py == puffle.Y)
				{
					m_checkPointX = Mathf.FloorToInt(puffle.X / TS);
					m_checkPointY = Mathf.FloorToInt(puffle.Y / TS);
					m_carryN++;
					m_scoreN += (10 + m_pufflePoints) * 3;
					ShowPoints((10 + m_pufflePoints) * 3);
					m_pufflesSaved++;
					m_pufflePoints++;
					Object.Destroy(puffle.Root);
					m_puffles.RemoveAt(num);
					m_minigame.PlaySFX(mg_pres_Constants.SFX_PUFFLE_PICKUP);
					UpdateHud();
					UpdateCoins();
				}
			}
		}

		private Vector2 CamTarget()
		{
			return new Vector2(m_px / TS + 0.5f - VIEW_W / 2f, m_py / TS + 0.5f - (HUD_H + (VIEW_H - HUD_H) / 2f));
		}

		private void UpdateCam()
		{
			Vector2 vector = CamTarget();
			float num = vector.x - m_camLeft;
			float num2 = vector.y - m_camTop;
			if (num * num + num2 * num2 > 0.04f)
			{
				m_camVX += num / 40f;
				m_camVY += num2 / 40f;
			}
			m_camVX *= 0.7f;
			m_camVY *= 0.7f;
			m_camLeft += m_camVX;
			m_camTop += m_camVY;
			ClampCam();
		}

		private void ClampCam()
		{
			if (IsSea)
			{
				return;
			}
			float num = m_cols - VIEW_W;
			m_camLeft = ((num < 0f) ? (num / 2f) : Mathf.Clamp(m_camLeft, 0f, num));
			float num2 = m_rows - VIEW_H;
			m_camTop = ((num2 < 0f - HUD_H) ? (num2 / 2f) : Mathf.Clamp(m_camTop, 0f - HUD_H, num2));
		}

		private void UpdateScoreDisplay()
		{
			if (m_scoreD < m_scoreN)
			{
				int num = m_scoreN - m_scoreD;
				m_scoreD += ((num > 200) ? 50 : ((num > 100) ? 10 : ((num > 50) ? 6 : ((num > 40) ? 5 : ((num > 30) ? 4 : ((num > 20) ? 3 : ((num <= 10) ? 1 : 2)))))));
				m_screen.SetScore(m_scoreD);
			}
		}

		private void UpdateHud()
		{
			m_screen.SetLives(m_lives);
			m_screen.SetPuffles(m_pufflesSaved, m_puffleGoal);
			m_screen.SetScore(m_scoreD);
			m_screen.SetLevel(m_stageN);
		}

		private void StorePrev()
		{
			foreach (Floe floe in m_floes)
			{
				floe.Prev = ToWorld(floe.X, floe.Y);
			}
			foreach (Shark shark in m_sharks)
			{
				shark.Prev = ToWorld(shark.X, shark.Y);
			}
			m_playerPrev = ToWorld(m_px, m_py);
			m_camPrev = new Vector2(m_camLeft, m_camTop);
			if (!IsSnow)
			{
				StorePrevClimate();
			}
		}

		private void Render(float _alpha)
		{
			foreach (Floe floe in m_floes)
			{
				floe.Root.localPosition = Interpolate(floe.Prev, ToWorld(floe.X, floe.Y), _alpha);
			}
			foreach (Shark shark in m_sharks)
			{
				shark.Root.localPosition = Interpolate(shark.Prev, ToWorld(shark.X, shark.Y), _alpha);
			}
			m_player.localPosition = Interpolate(m_playerPrev, ToWorld(m_px, m_py), _alpha);
			m_playerBody.localScale = new Vector3(m_facingLeft ? (-1f) : 1f, 1f, 1f);
			Camera mainCamera = m_minigame.MainCamera;
			if (mainCamera != null)
			{
				Vector2 vector = Vector2.Lerp(m_camPrev, new Vector2(m_camLeft, m_camTop), _alpha);
				Vector3 position = mainCamera.transform.position;
				mainCamera.transform.position = new Vector3(vector.x + VIEW_W / 2f, 0f - (vector.y + VIEW_H / 2f), position.z);
			}
			if (!IsSnow)
			{
				RenderClimate(_alpha);
			}
		}

		private static Vector3 Interpolate(Vector3 _from, Vector3 _to, float _alpha)
		{
			if ((_to - _from).sqrMagnitude > 2.25f)
			{
				return _to;
			}
			return Vector3.Lerp(_from, _to, _alpha);
		}

		private static Vector3 ToWorld(float _x, float _y)
		{
			return new Vector3(_x / TS + 0.5f, 0f - (_y / TS + 0.5f), 0f);
		}

		private GameObject Spawn(mg_pres_EResourceList _resource, float _x, float _y, float _lifetime = 0f)
		{
			GameObject instancedResource = m_minigame.Resources.GetInstancedResource(_resource);
			instancedResource.transform.SetParent(m_world.transform, false);
			instancedResource.transform.localPosition = ToWorld(_x, _y);
			if (_lifetime > 0f)
			{
				Object.Destroy(instancedResource, _lifetime);
			}
			return instancedResource;
		}

		private void SpawnGlow(float _x, float _y)
		{
			Spawn(mg_pres_EResourceList.GAME_ASSET_GLOW, _x, _y, 2f).GetComponentInChildren<Animator>().Play("Play", 0, 0f);
		}

		private static bool IsShelf(int _frame)
		{
			switch (_frame)
			{
			case 1:
			case 2:
			case 3:
			case 13:
			case 15:
			case 16:
			case 21:
				return true;
			default:
				return false;
			}
		}

		private void SpawnEndCap(int _frame, int _col, int _row, bool _left)
		{
			if (_frame == 4)
			{
				SpawnEdge(_left ? 20 : 17, _col, _row);
			}
			else if (_frame == 6)
			{
				SpawnEdge(_left ? 19 : 18, _col, _row);
			}
			else if (IsShelf(_frame))
			{
				SpawnEdge(_left ? 8 : 7, _col, _row);
			}
		}

		private void SpawnEdge(int _frame, int _col, int _row)
		{
			string value;
			if (EDGE_ART.TryGetValue(_frame, out value))
			{
				GameObject gameObject = Spawn(mg_pres_EResourceList.GAME_ASSET_EDGE, _col * TS, _row * TS);
				gameObject.GetComponentInChildren<Animator>().Play(value, 0, 0f);
			}
		}

		private void SetTileFrame(Tile _tile, int _frame)
		{
			_tile.Frame = _frame;
			switch (_frame)
			{
			case 1:
			case 21:
				_tile.Ground = true;
				_tile.Unstable = false;
				break;
			case 3:
			case 16:
				_tile.Ground = true;
				_tile.Unstable = false;
				_tile.Checkpoint = true;
				break;
			case 13:
				_tile.Ground = true;
				_tile.Sharkbait = true;
				_tile.Unstable = false;
				break;
			case 15:
				_tile.Ground = true;
				_tile.Unstable = true;
				break;
			default:
				_tile.Ground = false;
				break;
			}
			string text = "Water";
			switch (_frame)
			{
			case 2:
				text = "Hole";
				break;
			case 1:
			case 13:
			case 21:
				text = "Ground";
				break;
			case 3:
				text = "Home";
				break;
			case 16:
				text = "Checkpoint";
				break;
			case 15:
				text = "Thin";
				break;
			}
			PlayTile(_tile, text);
		}

		private void PlayTile(Tile _tile, string _state)
		{
			if (_tile.AnimState == _state)
			{
				return;
			}
			if (_tile.Anim == null)
			{
				if (_state == "Water")
				{
					return;
				}
				_tile.Anim = Spawn(mg_pres_EResourceList.GAME_ASSET_TILE, _tile.Col * TS, _tile.Row * TS).GetComponentInChildren<Animator>();
			}
			_tile.AnimState = _state;
			_tile.Anim.Play(_state, 0, 0f);
		}

		private Tile GetInfo(int _offsetX, int _offsetY)
		{
			return GetTile(Mathf.FloorToInt((m_px + TS / 2f) / TS + _offsetX), Mathf.FloorToInt((m_py + TS / 2f) / TS + _offsetY));
		}

		private Tile GetTile(int _col, int _row)
		{
			if (m_tiles == null || _col < 0 || _row < 0 || _col >= m_cols || _row >= m_rows)
			{
				return null;
			}
			return m_tiles[_col, _row];
		}

		private int PartsMap2(int _col, int _row)
		{
			if (_col < 0 || _row < 0 || _col >= m_cols || _row >= m_rows)
			{
				return 0;
			}
			return m_partsMap2[_row, _col];
		}

		private static float Distance(float _x1, float _y1, float _x2, float _y2)
		{
			float num = _x2 - _x1;
			float num2 = _y2 - _y1;
			return Mathf.Sqrt(num * num + num2 * num2);
		}

		private static string DirName(mg_pres_Direction _dir)
		{
			switch (_dir)
			{
			case mg_pres_Direction.UP:
				return "Up";
			case mg_pres_Direction.DOWN:
				return "Down";
			case mg_pres_Direction.LEFT:
				return "Left";
			default:
				return "Right";
			}
		}

		private void AddCaveBags(int[,] _partsMap, int _goal)
		{
			int[] array = (_goal > 2) ? new int[6] { 12, 25, 12, 9, 2, 21 } : ((_goal > 1) ? new int[4] { 3, 25, 3, 9 } : new int[2] { 3, 9 });
			for (int i = 0; i < array.Length; i += 2)
			{
				if (array[i] < _partsMap.GetLength(0) && array[i + 1] < _partsMap.GetLength(1))
				{
					_partsMap[array[i], array[i + 1]] = 27;
				}
			}
		}

		private int[,] ParseMap(string _data)
		{
			string[] array = _data.Substring(_data.IndexOf(':') + 1).Split(';');
			int[,] array2 = new int[m_rows, m_cols];
			for (int i = 0; i < m_rows && i < array.Length; i++)
			{
				string[] array3 = array[i].Split(',');
				for (int j = 0; j < m_cols && j < array3.Length; j++)
				{
					array2[i, j] = int.Parse(array3[j]);
				}
			}
			return array2;
		}
	}
}
