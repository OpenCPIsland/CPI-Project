using MinigameFramework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace HydroHopper
{
	internal class mg_hh_GameLogic
	{
		private class LevelData
		{
			public int NumHazards;

			public int TotalHazards;

			public int RandomHazards;

			public bool ExtraLife;

			public LevelData(int _num, int _total, int _random, bool _extra)
			{
				NumHazards = _num;
				TotalHazards = _total;
				RandomHazards = _random;
				ExtraLife = _extra;
			}
		}

		private class Hazard
		{
			public GameObject Root;

			public Animator Animator;

			public SortingGroup Group;

			public Animator Item;

			public Transform Art;

			public readonly List<Transform> Arts = new List<Transform>();

			public int Id;

			public float X;

			public bool IsScored;

			public bool IsExtraLife;

			public bool IsBuoy;

			public bool IsPlay;
		}

		private static readonly LevelData[] LEVELS = new LevelData[17]
		{
			null,
			new LevelData(2, 20, 10, false),
			new LevelData(3, 45, 12, true),
			new LevelData(4, 60, 14, true),
			new LevelData(6, 90, 16, true),
			new LevelData(8, 120, 18, true),
			new LevelData(10, 150, 18, true),
			new LevelData(12, 180, 18, true),
			new LevelData(14, 210, 18, true),
			new LevelData(16, 240, 18, true),
			new LevelData(18, 270, 18, true),
			new LevelData(20, 300, 18, true),
			new LevelData(25, 375, 18, true),
			new LevelData(30, 450, 18, true),
			new LevelData(35, 525, 18, true),
			new LevelData(40, 600, 18, true),
			new LevelData(50, 750, 18, true)
		};

		private const int MAX_LIVES = 4;

		private const int WAKE_COUNT = 30;

		private const float WAKE_HIDDEN_Y = -3.9f;

		private const int PATH_FRAMES = 41;

		private const float ROPE_UNIT = 0.04f;

		private const float ROPE_THICKNESS = 0.5f;

		private readonly mg_HydroHopper m_minigame;

		private readonly mg_hh_Input m_input = new mg_hh_Input();

		private readonly List<Hazard> m_hazards = new List<Hazard>();

		private readonly List<Transform> m_tubes = new List<Transform>();

		private readonly Transform[] m_wake = new Transform[WAKE_COUNT + 1];

		private readonly Vector2[] m_wakePrev = new Vector2[WAKE_COUNT + 1];

		private readonly Vector2[] m_wakeCur = new Vector2[WAKE_COUNT + 1];

		private GameObject m_game;

		private Transform m_gameRoot;

		private Animator m_boat;

		private SortingGroup m_boatGroup;

		private Transform m_player;

		private Animator m_playerAnimator;

		private SortingGroup m_playerGroup;

		private Transform m_art;

		private Animator m_penguin;

		private Transform m_rope;

		private Transform m_crash;

		private Animator m_crashArt;

		private int m_currentLevel = 1;

		private int m_currentScore;

		private int m_currentLives = MAX_LIVES;

		private int m_missPoint = 1;

		private int m_jumpPoint = 10;

		private int m_displayScore;

		private int m_frameCounter;

		private int m_hazardCounter;

		private LevelData m_level;

		private bool m_running;

		private bool m_isJumping;

		private bool m_isCrashed;

		private bool m_isInvincible;

		private int m_invincibleCounter;

		private float m_playerX;

		private float m_playerY;

		private int m_tileX1;

		private int m_tileX2;

		private int m_tileY;

		private float m_clock;

		private bool m_gameOver;

		public mg_hh_GameLogic(mg_HydroHopper _minigame)
		{
			m_minigame = _minigame;
		}

		public void StartLevel()
		{
			ClearGame();
			m_level = LEVELS[Mathf.Min(m_currentLevel, 16)];
			m_isJumping = false;
			m_isCrashed = false;
			m_isInvincible = false;
			m_invincibleCounter = 0;
			m_frameCounter = 0;
			m_hazardCounter = 0;
			m_clock = 0f;
			m_game = m_minigame.Resources.GetInstancedResource(mg_hh_EResourceList.GAME_ASSET_GAME);
			if (m_game == null)
			{
				return;
			}
			m_gameRoot = m_game.transform;
			m_boat = Find(m_gameRoot, "boat").GetComponent<Animator>();
			m_boatGroup = m_boat.GetComponent<SortingGroup>();
			m_player = Find(m_gameRoot, "player");
			m_playerAnimator = m_player.GetComponent<Animator>();
			m_playerGroup = m_player.GetComponent<SortingGroup>();
			m_art = Find(m_player, "art");
			m_penguin = Find(m_art, "penguin").GetComponent<Animator>();
			m_rope = Find(m_player, "rope");
			m_crash = Find(m_gameRoot, "crash_mc");
			m_crashArt = Find(m_crash, "art").GetComponent<Animator>();
			Transform transform = Find(m_gameRoot, "wake");
			for (int i = 1; i <= WAKE_COUNT; i++)
			{
				m_wake[i] = Find(transform, "wake" + i);
				m_wakeCur[i] = new Vector2(m_wake[i].localPosition.x, m_wake[i].localPosition.y);
				m_wakePrev[i] = m_wakeCur[i];
			}
			m_tubes.Clear();
			foreach (Transform item in m_penguin.GetComponentsInChildren<Transform>(true))
			{
				if (item.name.StartsWith("tube"))
				{
					m_tubes.Add(item);
				}
			}
			Color penguinColor = MinigameManager.Instance.GetPenguinColor();
			foreach (SpriteRenderer item2 in m_game.GetComponentsInChildren<SpriteRenderer>(true))
			{
				if (item2.gameObject.name == "body")
				{
					item2.color = new Color(penguinColor.r, penguinColor.g, penguinColor.b, item2.color.a);
				}
			}
			SetSortingOrder(m_boatGroup, 140f, 1999);
			m_input.Update();
			UpdatePlayer();
			UpdateRope();
			UpdateWake();
			System.Array.Copy(m_wakeCur, m_wakePrev, m_wakeCur.Length);
			RenderWake(1f);
			if (m_minigame.GameScreen != null)
			{
				m_minigame.GameScreen.ShowLives(true);
				m_minigame.GameScreen.SetLevel(m_currentLevel);
				m_minigame.GameScreen.SetScore(m_displayScore);
			}
			UpdateLives();
			m_running = true;
		}

		private static Transform Find(Transform _parent, string _name)
		{
			foreach (Transform item in _parent.GetComponentsInChildren<Transform>(true))
			{
				if (item.name == _name)
				{
					return item;
				}
			}
			return null;
		}

		public void MinigameUpdate(float _deltaTime)
		{
			if (!m_running)
			{
				return;
			}
			m_input.Update();
			if (m_input.JumpPressed)
			{
				Jump();
			}
			UpdatePlayer();
			m_clock += _deltaTime;
			int num = 0;
			while (m_clock >= mg_hh_Constants.TICK && m_running && num < 5)
			{
				m_clock -= mg_hh_Constants.TICK;
				num++;
				Tick();
			}
			if (m_clock >= mg_hh_Constants.TICK)
			{
				m_clock = 0f;
			}
			if (m_running)
			{
				UpdateRope();
				RenderWake(m_clock / mg_hh_Constants.TICK);
			}
		}

		private void Tick()
		{
			CheckPenguin();
			if (!m_running)
			{
				return;
			}
			UpdateWake();
			UpdateHazards();
			if (!m_running)
			{
				return;
			}
			UpdateScore();
			if (m_frameCounter > 12)
			{
				if (m_hazardCounter < m_level.NumHazards + 1)
				{
					NewHazard();
				}
				m_frameCounter = 0;
			}
			else
			{
				m_frameCounter++;
			}
			if (m_invincibleCounter > 0)
			{
				m_isInvincible = true;
				m_invincibleCounter--;
			}
			else if (m_isInvincible)
			{
				m_penguin.Play("Idle", 0, 0f);
				m_isInvincible = false;
				m_invincibleCounter = 0;
				m_isCrashed = false;
			}
		}

		private void CheckPenguin()
		{
			AnimatorStateInfo currentAnimatorStateInfo = m_penguin.GetCurrentAnimatorStateInfo(0);
			if (currentAnimatorStateInfo.normalizedTime < 1f)
			{
				return;
			}
			if (m_isJumping && currentAnimatorStateInfo.IsName("Jump"))
			{
				JumpDone();
			}
			else if (m_isCrashed && !m_isInvincible && currentAnimatorStateInfo.IsName("Crash"))
			{
				CrashDone();
			}
		}

		private void UpdatePlayer()
		{
			if (m_input.HasPointer && m_minigame.MainCamera != null)
			{
				Vector3 vector = m_minigame.MainCamera.ScreenToWorldPoint(new Vector3(m_input.Pointer.x, m_input.Pointer.y, 0f));
				float num = vector.x * 100f - mg_hh_Constants.GAME_X;
				int num2 = Mathf.Clamp(Mathf.RoundToInt(num / 10f), 0, 40);
				int num3 = Mathf.Min(num2 + 2, PATH_FRAMES);
				m_playerAnimator.Play("Path", 0, (num3 - 1) / (float)PATH_FRAMES);
				m_playerAnimator.Update(0f);
			}
			Vector2 vector2 = ToGame(m_art.position);
			m_playerX = vector2.x;
			m_playerY = vector2.y;
			m_tileX1 = Mathf.FloorToInt((m_playerX - 20f) / 40f);
			m_tileX2 = Mathf.FloorToInt((m_playerX + 20f) / 40f);
			m_tileY = Mathf.FloorToInt(m_playerY / 40f);
			SetSortingOrder(m_playerGroup, m_playerY, 1999);
		}

		private Vector2 ToGame(Vector3 _world)
		{
			Vector3 vector = m_gameRoot.InverseTransformPoint(_world);
			return new Vector2(vector.x * 100f, (0f - vector.y) * 100f);
		}

		private Vector3 FromGame(float _x, float _y)
		{
			return new Vector3(_x / 100f, (0f - _y) / 100f, 0f);
		}

		private void UpdateRope()
		{
			Transform transform = null;
			foreach (Transform tube in m_tubes)
			{
				if (tube.gameObject.activeInHierarchy)
				{
					transform = tube;
					break;
				}
			}
			if (transform == null || m_rope == null)
			{
				return;
			}
			Vector3 vector = m_player.InverseTransformPoint(transform.position) - m_rope.localPosition;
			vector.z = 0f;
			m_rope.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(vector.y, vector.x) * Mathf.Rad2Deg);
			m_rope.localScale = new Vector3(vector.magnitude / ROPE_UNIT, ROPE_THICKNESS, 1f);
		}

		private void UpdateWake()
		{
			System.Array.Copy(m_wakeCur, m_wakePrev, m_wakeCur.Length);
			Vector3 localPosition = m_art.localPosition;
			m_wakeCur[1] = new Vector2(localPosition.x, m_isJumping ? -4f : localPosition.y);
			for (int num = WAKE_COUNT; num > 1; num--)
			{
				Vector2 vector = (num == 2) ? m_wakeCur[1] : m_wakePrev[num - 1];
				m_wakeCur[num] = new Vector2(vector.x, vector.y - 0.08f);
			}
		}

		private void RenderWake(float _t)
		{
			_t = Mathf.Clamp01(_t);
			for (int i = 1; i <= WAKE_COUNT; i++)
			{
				Vector2 vector = m_wakeCur[i];
				if (i <= 2 && !m_isJumping)
				{
					Vector3 localPosition = m_art.localPosition;
					vector = new Vector2(localPosition.x, localPosition.y - ((i == 2) ? 0.08f : 0f));
				}
				else if ((m_wakeCur[i].y < WAKE_HIDDEN_Y) == (m_wakePrev[i].y < WAKE_HIDDEN_Y))
				{
					vector = Vector2.Lerp(m_wakePrev[i], m_wakeCur[i], _t);
				}
				else if (m_wakeCur[i].y < WAKE_HIDDEN_Y)
				{
					vector = new Vector2(m_wakePrev[i].x, m_wakePrev[i].y - 0.08f * _t);
				}
				else
				{
					vector = new Vector2(m_wakeCur[i].x, m_wakeCur[i].y + 0.08f * (1f - _t));
				}
				m_wake[i].localPosition = new Vector3(vector.x, vector.y, m_wake[i].localPosition.z);
			}
		}

		private void UpdateHazards()
		{
			for (int i = 0; i < m_hazards.Count; i++)
			{
				Hazard hazard = m_hazards[i];
				if (hazard.Item == null)
				{
					BindItem(hazard);
					if (hazard.Item == null)
					{
						continue;
					}
				}
				AnimatorStateInfo currentAnimatorStateInfo = hazard.Item.GetCurrentAnimatorStateInfo(0);
				if (!hazard.IsPlay && currentAnimatorStateInfo.normalizedTime * currentAnimatorStateInfo.length * 24f >= 8.5f)
				{
					hazard.IsPlay = true;
				}
				if (hazard.IsPlay)
				{
					float x = hazard.X;
					float y = ToGame(ActiveArt(hazard).position).y;
					SetSortingOrder(hazard.Group, y, hazard.Id);
					int num = Mathf.FloorToInt(x / 40f);
					int num2 = Mathf.FloorToInt(y / 40f);
					if (num2 == m_tileY && (num == m_tileX1 || num == m_tileX2) && !hazard.IsScored)
					{
						if (hazard.IsExtraLife)
						{
							if (m_currentLives < MAX_LIVES)
							{
								m_minigame.PlaySFX(mg_hh_Constants.SFX_BONUS);
								m_currentLives++;
								UpdateLives();
							}
							hazard.IsScored = true;
							RemoveHazard(hazard);
							if (!m_running)
							{
								return;
							}
							i--;
							continue;
						}
						if (m_isJumping && !hazard.IsBuoy)
						{
							m_minigame.PlaySFX(mg_hh_Constants.SFX_SCORE);
							m_boat.Play("Score", 0, 0f);
							m_currentScore += m_jumpPoint;
							hazard.IsScored = true;
						}
						else if (!m_isInvincible && !m_isCrashed)
						{
							Crash();
						}
					}
					if (num2 > 8 && !hazard.IsScored)
					{
						m_currentScore += m_missPoint;
						hazard.IsScored = true;
					}
				}
				if (currentAnimatorStateInfo.normalizedTime >= 1f && !hazard.Item.IsInTransition(0))
				{
					RemoveHazard(hazard);
					if (!m_running)
					{
						return;
					}
					i--;
				}
			}
			m_minigame.CoinsEarned = m_currentScore / 10;
		}

		private static Transform ActiveArt(Hazard _hazard)
		{
			for (int i = 0; i < _hazard.Arts.Count; i++)
			{
				if (_hazard.Arts[i].gameObject.activeSelf)
				{
					return _hazard.Arts[i];
				}
			}
			return _hazard.Art;
		}

		private void BindItem(Hazard _hazard)
		{
			foreach (Animator item in _hazard.Root.GetComponentsInChildren<Animator>(false))
			{
				if (item != _hazard.Animator)
				{
					_hazard.Item = item;
					_hazard.Art = Find(item.transform, "art");
					_hazard.Arts.Clear();
					foreach (Transform item2 in item.transform)
					{
						if (item2.name == "art" || item2.name.StartsWith("art_"))
						{
							_hazard.Arts.Add(item2);
						}
					}
					break;
				}
			}
			if (_hazard.Art == null)
			{
				_hazard.Item = null;
			}
		}

		private void UpdateScore()
		{
			if (m_displayScore < m_currentScore)
			{
				m_displayScore++;
				if (m_minigame.GameScreen != null)
				{
					m_minigame.GameScreen.SetScore(m_displayScore);
				}
			}
		}

		private void Crash()
		{
			if (!m_isCrashed)
			{
				m_minigame.PlaySFX(mg_hh_Constants.SFX_CRASH);
				m_isCrashed = true;
				m_isJumping = false;
				m_penguin.Play("Crash", 0, 0f);
				m_crash.localPosition = FromGame(m_playerX, m_playerY);
				m_crashArt.Play("Play", 0, 0f);
				m_currentLives--;
				UpdateLives();
			}
		}

		private void CrashDone()
		{
			if (m_currentLives > 0)
			{
				m_penguin.Play("Invincible", 0, 0f);
				m_invincibleCounter = 24;
				m_isCrashed = true;
				m_isJumping = false;
			}
			else
			{
				GameOver();
			}
		}

		private void Jump()
		{
			if (!m_isCrashed && !m_isJumping)
			{
				m_minigame.PlaySFX(mg_hh_Constants.SFX_JUMP);
				m_isJumping = true;
				m_penguin.Play("Jump", 0, 0f);
			}
		}

		private void JumpDone()
		{
			m_minigame.PlaySFX(mg_hh_Constants.SFX_SPLASH);
			m_isJumping = false;
			m_penguin.Play("Idle", 0, 0f);
		}

		private void UpdateLives()
		{
			if (m_minigame.GameScreen != null)
			{
				m_minigame.GameScreen.SetLives(Mathf.Max(0, m_currentLives - 1));
			}
		}

		private void NewHazard()
		{
			if (m_hazardCounter >= m_level.TotalHazards)
			{
				return;
			}
			GameObject instancedResource = m_minigame.Resources.GetInstancedResource(mg_hh_EResourceList.GAME_ASSET_HAZARD);
			if (instancedResource == null)
			{
				return;
			}
			int hazardCounter = m_hazardCounter;
			instancedResource.transform.SetParent(m_gameRoot, false);
			int num = Random.Range(0, 8) + 1;
			Hazard hazard = new Hazard();
			hazard.Root = instancedResource;
			hazard.Animator = instancedResource.GetComponent<Animator>();
			hazard.Group = instancedResource.GetComponent<SortingGroup>();
			hazard.Id = hazardCounter;
			hazard.X = num * 40 + 20;
			instancedResource.transform.localPosition = FromGame(hazard.X, 80f);
			if (hazard.X > 160f && hazard.X < 240f)
			{
				m_boat.Play("Bump", 0, 0f);
			}
			int num2;
			if (hazardCounter == 10 && m_level.ExtraLife && m_currentLives < MAX_LIVES)
			{
				hazard.IsExtraLife = true;
				num2 = 25;
			}
			else
			{
				num2 = Random.Range(0, m_level.RandomHazards);
			}
			if (num2 == 10 || num2 == 11)
			{
				hazard.IsBuoy = true;
			}
			hazard.Animator.Play("T" + Mathf.Min(num2 + 2, 25), 0, 0f);
			if (hazard.Group != null)
			{
				hazard.Group.sortingOrder = -32500 + hazard.Id % 400;
			}
			m_hazards.Add(hazard);
			m_hazardCounter++;
		}

		private void RemoveHazard(Hazard _hazard)
		{
			m_hazards.Remove(_hazard);
			if (_hazard.Root != null)
			{
				Object.Destroy(_hazard.Root);
			}
			if (m_hazardCounter == m_level.TotalHazards)
			{
				if (m_hazards.Count == 0)
				{
					NextLevel();
				}
			}
			else
			{
				NewHazard();
			}
		}

		private void NextLevel()
		{
			m_running = false;
			m_currentLevel++;
			m_isJumping = false;
			m_isCrashed = false;
			m_isInvincible = false;
			m_invincibleCounter = 0;
			ClearGame();
			if (m_minigame.GameScreen != null)
			{
				m_minigame.GameScreen.ShowLives(false);
			}
			if (m_currentLevel < 100)
			{
				DisneyMobile.CoreUnitySystems.UIManager.Instance.OpenScreen("mg_hh_NextLevelScreen", false, null, null);
			}
			else
			{
				GameOver();
			}
		}

		private void GameOver()
		{
			if (m_gameOver)
			{
				return;
			}
			m_gameOver = true;
			m_running = false;
			m_displayScore = m_currentScore;
			if (m_minigame.GameScreen != null)
			{
				m_minigame.GameScreen.SetScore(m_displayScore);
			}
			m_minigame.CoinsEarned = m_currentScore / 10;
			MinigameManager.Instance.OnMinigameEnded();
		}

		internal int CurrentLevel
		{
			get
			{
				return m_currentLevel;
			}
		}

		internal int DisplayScore
		{
			get
			{
				return m_displayScore;
			}
		}

		private static void SetSortingOrder(SortingGroup _group, float _y, int _id)
		{
			if (_group != null)
			{
				_group.sortingOrder = Mathf.Clamp(Mathf.RoundToInt(_y) * 64 + ((_id == 1999) ? 63 : (_id % 63)), -30000, 30000);
			}
		}

		private void ClearGame()
		{
			foreach (Hazard hazard in m_hazards)
			{
				if (hazard.Root != null)
				{
					Object.Destroy(hazard.Root);
				}
			}
			m_hazards.Clear();
			if (m_game != null)
			{
				Object.Destroy(m_game);
				m_game = null;
			}
		}

		public void Destroy()
		{
			m_running = false;
			ClearGame();
		}
	}
}
