using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SushiDrop
{
	public class mg_sd_GameLogic : MonoBehaviour
	{
		public enum EBubbleMode
		{
			BUMPER,
			PUSH
		}

		private enum EGameState
		{
			AIMING,
			FALLING,
			FEEDING,
			PRIZE,
			FINISHING,
			GAME_OVER
		}

		public mg_sd_Sushi Sushi;

		public mg_sd_Clam[] Clams;

		public mg_sd_Fluffy[] Fluffies;

		public mg_sd_Swimmer[] Swimmers;

		public SpriteRenderer Tray;

		public Sprite[] TraySprites;

		public Transform Target;

		public GameObject HelpArrow;

		public Transform DynamicContainer;

		public GameObject BubbleBumperPrefab;

		public GameObject CoinBubblePrefab;

		public GameObject SplashPrefab;

		public GameObject CoinSpewPrefab;

		public int SushiPerGame = 5;

		public float BoardWidth = 10.24f;

		public float BoardTop = 16f;

		public float BoardBottom = -16f;

		public float WaterLineY = 12.23f;

		public float BubbleAreaBottomY = -9.5f;

		public float DropMinX = -4.4f;

		public float DropMaxX = 4.4f;

		public float MaxCameraSize = 3.84f;

		public float CameraFollowSpeed = 4f;

		public float KeyboardAimSpeed = 5f;

		public int MaxTapBubbles = 3;

		public EBubbleMode BubbleMode = EBubbleMode.PUSH;

		public float PushRadius = 1.7f;

		public float PushStrength = 5.2f;

		public float PushFalloff = 0.6f;

		public float PushVerticalScale = 0.7f;

		public float BubbleCooldown = 0.35f;

		public float KeyboardBubbleOffset = 0.6f;

		public float InputDelay = 0.25f;

		public float FinishDelay = 0.8f;

		public float AimViewBottomY = 9.3f;

		public float AimBobAmount = 0.04f;

		public float AimBobSpeed = 3.333f;

		public float ArrowNudge = 0.24f;

		public float ArrowNudgeTime = 0.45f;

		public int ClamBubblesSmall = 4;

		public int ClamBubblesLarge = 6;

		public int FluffyBubbles = 2;

		public float CoinBubbleSpread = 0.6f;

		public float CoinBubbleStagger = 0.09f;

		public float CoinSpewOffsetSmall = 0.6f;

		public float CoinSpewOffsetLarge = 1.2f;

		public float FluffyMouthOffset = 0.55f;

		public float FluffySpewScale = 0.7f;

		public float PrizeDelay = 0.5f;

		public float FallHintTime = 2.5f;

		public Sprite PrizeBackground;

		public Sprite PrizeItemBackground;

		public Sprite PrizeCoinBag;

		public Sprite PrizeOkButton;

		public Sprite PrizeOkButtonPressed;

		public TMPro.TMP_FontAsset HudFont;

		public Sprite HudSushiIcon;

		public Sprite HudCoinIcon;

		private mg_SushiDrop m_minigame;

		private Camera m_camera;

		private readonly List<mg_sd_BubbleBumper> m_bumpers = new List<mg_sd_BubbleBumper>();

		private EGameState m_state;

		private float m_heldX;

		private bool m_dragging;

		private bool m_firstDropDone;

		private float m_inputTimer;

		private float m_finishTimer;

		private float m_arrowPhase;

		private float m_aimPhase;

		private float m_fallTime;

		private Vector2 m_lastPointerPosition;

		private int m_dropCoins;

		private float m_lastBubbleTime = -10f;

		private bool m_dropHitFluffy;

		private bool m_dropLarge;

		private float m_focusY;

		private Vector3 m_arrowOffset;

		public int SushiRemaining
		{
			get;
			private set;
		}

		public int SushiFed
		{
			get;
			private set;
		}

		public int RoundCoins
		{
			get;
			private set;
		}

		public int TotalCoins
		{
			get;
			private set;
		}

		public string HintText
		{
			get
			{
				if (m_state == EGameState.AIMING)
				{
					return "Move to aim, click to drop your sushi!";
				}
				if (m_state == EGameState.FALLING && m_fallTime < FallHintTime)
				{
					return "Click to blow bubbles at your sushi!";
				}
				return string.Empty;
			}
		}

		public void Init(mg_SushiDrop _minigame)
		{
			m_minigame = _minigame;
			m_camera = _minigame.MainCamera;
			if (m_camera == null)
			{
				m_camera = Camera.main;
			}
			Sushi.Init(this);
			foreach (mg_sd_Clam clam in Clams)
			{
				clam.Init(this);
			}
			for (int i = 0; i < Fluffies.Length; i++)
			{
				Fluffies[i].Init(this, i);
			}
			foreach (mg_sd_Swimmer swimmer in Swimmers)
			{
				swimmer.Init(this);
			}
			if (HelpArrow != null)
			{
				m_arrowOffset = HelpArrow.transform.position - Sushi.transform.position;
			}
			m_heldX = Sushi.transform.position.x;
			StartGame();
			SnapCamera();
		}

		public void StartGame()
		{
			ClearDynamic();
			foreach (mg_sd_Clam clam in Clams)
			{
				clam.ResetClam();
			}
			foreach (mg_sd_Fluffy fluffy in Fluffies)
			{
				fluffy.ResetFluffy();
			}
			SushiRemaining = SushiPerGame;
			SushiFed = 0;
			RoundCoins = 0;
			m_dragging = false;
			m_finishTimer = 0f;
			m_inputTimer = InputDelay;
			PlaySFX(mg_sd_Constants.SFX_GAME_START);
			PrepareNextSushi();
		}

		public void Restart()
		{
			StartGame();
		}

		private void ClearDynamic()
		{
			StopAllCoroutines();
			m_bumpers.Clear();
			if (DynamicContainer != null)
			{
				for (int num = DynamicContainer.childCount - 1; num >= 0; num--)
				{
					Object.Destroy(DynamicContainer.GetChild(num).gameObject);
				}
			}
		}

		private void PrepareNextSushi()
		{
			m_state = EGameState.AIMING;
			m_dropCoins = 0;
			m_dropHitFluffy = false;
			m_dropLarge = false;
			foreach (mg_sd_Fluffy fluffy in Fluffies)
			{
				fluffy.ClearHit();
			}
			Sushi.ResetToStart();
			m_heldX = Mathf.Clamp(m_heldX, DropMinX, DropMaxX);
			Sushi.SetHeldX(m_heldX);
			UpdateTray();
			PlaySFX(mg_sd_Constants.SFX_TRAY_WHOOSH);
		}

		private void UpdateTray()
		{
			if (Tray != null && TraySprites != null && TraySprites.Length > 0)
			{
				int num = Mathf.Clamp(SushiRemaining - ((m_state == EGameState.AIMING) ? 1 : 0), 0, TraySprites.Length - 1);
				Tray.sprite = TraySprites[num];
			}
		}

		private void Update()
		{
			if (MinigameManager.IsPaused || m_state == EGameState.GAME_OVER)
			{
				return;
			}
			float deltaTime = Time.deltaTime;
			if (m_inputTimer > 0f)
			{
				m_inputTimer -= deltaTime;
				m_dragging = false;
			}
			else
			{
				HandleInput(deltaTime);
			}
			UpdateAimVisuals(deltaTime);
			CheckFinished(deltaTime);
		}

		private void LateUpdate()
		{
			UpdateCamera(Time.deltaTime);
		}

		private float CameraSize()
		{
			float aspect = (m_camera != null) ? m_camera.aspect : (16f / 9f);
			return Mathf.Min(MaxCameraSize, BoardWidth * 0.5f / Mathf.Max(0.01f, aspect));
		}

		private float FocusY(float _size)
		{
			if (m_state == EGameState.FALLING || m_state == EGameState.FEEDING || m_state == EGameState.PRIZE)
			{
				return m_focusY;
			}
			return Mathf.Min(BoardTop - _size, AimViewBottomY + _size);
		}

		private float ClampCameraY(float _y, float _size)
		{
			return Mathf.Clamp(_y, BoardBottom + _size, BoardTop - _size);
		}

		private void SnapCamera()
		{
			if (!(m_camera == null))
			{
				float num = CameraSize();
				m_camera.orthographicSize = num;
				Vector3 position = m_camera.transform.position;
				m_camera.transform.position = new Vector3(base.transform.position.x, ClampCameraY(FocusY(num), num), position.z);
			}
		}

		private void UpdateCamera(float _deltaTime)
		{
			if (m_camera == null)
			{
				return;
			}
			if (m_state == EGameState.FALLING && Sushi.State == mg_sd_Sushi.EState.FALLING)
			{
				m_focusY = Sushi.transform.position.y;
			}
			float num = CameraSize();
			m_camera.orthographicSize = num;
			Vector3 position = m_camera.transform.position;
			float b = ClampCameraY(FocusY(num), num);
			float t = 1f - Mathf.Exp((0f - CameraFollowSpeed) * _deltaTime);
			position.x = base.transform.position.x;
			position.y = Mathf.Lerp(position.y, b, t);
			m_camera.transform.position = position;
		}

		private Vector3 ScreenToWorld(Vector2 _screen)
		{
			Vector3 result = m_camera.ScreenToWorldPoint(new Vector3(_screen.x, _screen.y, Mathf.Abs(m_camera.transform.position.z)));
			result.z = 0f;
			return result;
		}

		private void HandleInput(float _deltaTime)
		{
			mg_sd_Pointer pointer = mg_sd_Input.ReadPointer();
			if (!Application.isFocused)
			{
				m_dragging = false;
			}
			if (m_state == EGameState.AIMING && !m_dragging && pointer.Valid && Application.isFocused && mg_sd_Input.IsInsideWindow(pointer.Position) && (pointer.Position - m_lastPointerPosition).sqrMagnitude > 0.25f)
			{
				m_heldX = Mathf.Clamp(ScreenToWorld(pointer.Position).x, DropMinX, DropMaxX);
			}
			if (pointer.Valid)
			{
				m_lastPointerPosition = pointer.Position;
			}
			if (pointer.Valid && pointer.Down && mg_sd_Input.IsInsideWindow(pointer.Position) && !mg_sd_Input.IsOverButton(pointer.Position))
			{
				Vector3 vector = ScreenToWorld(pointer.Position);
				if (m_state == EGameState.AIMING)
				{
					m_dragging = true;
					m_heldX = Mathf.Clamp(vector.x, DropMinX, DropMaxX);
					PlaySFX(mg_sd_Constants.SFX_SUSHI_SELECT);
				}
				else if (CanMakeBubbles() && vector.y < WaterLineY && vector.y > BubbleAreaBottomY)
				{
					MakeBubble(vector);
				}
			}
			if (m_dragging)
			{
				if (pointer.Valid && pointer.Held && mg_sd_Input.IsInsideWindow(pointer.Position))
				{
					m_heldX = Mathf.Clamp(ScreenToWorld(pointer.Position).x, DropMinX, DropMaxX);
				}
				else
				{
					m_dragging = false;
					if (pointer.Up)
					{
						DropSushi();
					}
				}
			}
			if (m_state == EGameState.AIMING && !m_dragging)
			{
				float num = mg_sd_Input.HorizontalAxis();
				if (num != 0f)
				{
					m_heldX = Mathf.Clamp(m_heldX + num * KeyboardAimSpeed * _deltaTime, DropMinX, DropMaxX);
				}
				if (mg_sd_Input.DropPressed())
				{
					DropSushi();
				}
			}
			if (mg_sd_Input.BubblePressed() && CanMakeBubbles())
			{
				Vector3 vector2 = Sushi.transform.position + new Vector3(0f, (BubbleMode == EBubbleMode.PUSH) ? (0f - KeyboardBubbleOffset) : (-0.9f), 0f);
				if (vector2.y > BubbleAreaBottomY)
				{
					MakeBubble(vector2);
				}
			}
		}

		private bool CanMakeBubbles()
		{
			return m_state == EGameState.FALLING && Sushi.State == mg_sd_Sushi.EState.FALLING && Sushi.InWater && Sushi.transform.position.y > BubbleAreaBottomY;
		}

		private GameObject SpawnPrefab(GameObject _prefab, Vector3 _position)
		{
			if (_prefab == null)
			{
				return null;
			}
			GameObject gameObject = Object.Instantiate(_prefab, DynamicContainer);
			gameObject.transform.position = new Vector3(_position.x, _position.y, 0f);
			return gameObject;
		}

		private void MakeBubble(Vector3 _position)
		{
			if (BubbleMode == EBubbleMode.BUMPER)
			{
				SpawnBumper(_position);
			}
			else
			{
				PushBubble(_position);
			}
		}

		private void PushBubble(Vector3 _position)
		{
			if (Time.time - m_lastBubbleTime < BubbleCooldown)
			{
				return;
			}
			m_lastBubbleTime = Time.time;
			GameObject gameObject = SpawnPrefab(BubbleBumperPrefab, _position);
			if (gameObject != null)
			{
				gameObject.GetComponent<mg_sd_BubbleBumper>().InitEffect();
			}
			Vector2 vector = Sushi.transform.position - _position;
			float magnitude = vector.magnitude;
			if (magnitude < PushRadius)
			{
				float num = PushStrength * (1f - magnitude / PushRadius * PushFalloff);
				Vector2 vector2 = (magnitude > 0.01f) ? (vector / magnitude) : Vector2.up;
				Sushi.Push(new Vector2(vector2.x * num, vector2.y * num * PushVerticalScale));
				PlaySFX(mg_sd_Constants.SFX_SUSHI_IMPACT_BUBBLE);
			}
		}

		private void SpawnBumper(Vector3 _position)
		{
			m_bumpers.RemoveAll((mg_sd_BubbleBumper b) => b == null || b.IsPopping);
			if (m_bumpers.Count >= MaxTapBubbles)
			{
				m_bumpers[0].Pop();
			}
			GameObject gameObject = SpawnPrefab(BubbleBumperPrefab, _position);
			if (gameObject != null)
			{
				mg_sd_BubbleBumper component = gameObject.GetComponent<mg_sd_BubbleBumper>();
				component.Init(this);
				m_bumpers.Add(component);
			}
		}

		public void OnBumperRemoved(mg_sd_BubbleBumper _bumper)
		{
			m_bumpers.Remove(_bumper);
		}

		private void DropSushi()
		{
			if (m_state == EGameState.AIMING)
			{
				Sushi.SetHeldX(m_heldX);
				Sushi.Drop();
				SushiRemaining--;
				m_firstDropDone = true;
				m_state = EGameState.FALLING;
				m_fallTime = 0f;
				m_focusY = Sushi.transform.position.y;
				UpdateTray();
				PlaySFX(mg_sd_Constants.SFX_SUSHI_DROP);
			}
		}

		private void UpdateAimVisuals(float _deltaTime)
		{
			bool flag = m_state == EGameState.AIMING;
			if (m_state == EGameState.FALLING)
			{
				m_fallTime += _deltaTime;
			}
			float num = 0f;
			if (flag)
			{
				m_aimPhase += _deltaTime;
				num = Mathf.Sin(m_aimPhase * AimBobSpeed) * AimBobAmount;
				Sushi.SetHeldX(m_heldX, num);
			}
			if (Target != null)
			{
				Target.gameObject.SetActive(flag);
				if (flag)
				{
					Vector3 position = Target.position;
					position.x = m_heldX;
					Target.position = position;
				}
			}
			if (HelpArrow != null)
			{
				bool flag2 = flag && !m_firstDropDone;
				HelpArrow.SetActive(flag2);
				if (flag2)
				{
					m_arrowPhase += _deltaTime;
					float num2 = (1f - Mathf.Cos(m_arrowPhase * Mathf.PI / Mathf.Max(0.01f, ArrowNudgeTime))) * 0.5f * ArrowNudge;
					HelpArrow.transform.position = Sushi.transform.position + m_arrowOffset + new Vector3(num2, 0f, 0f);
				}
			}
		}

		public void OnSushiEnteredWater(mg_sd_Sushi _sushi)
		{
			Vector3 position = _sushi.transform.position;
			SpawnPrefab(SplashPrefab, new Vector3(position.x, WaterLineY, 0f));
			PlaySFX(mg_sd_Constants.SFX_WATER_SPLASH);
		}

		public void OnSushiReachedClam(mg_sd_Sushi _sushi, mg_sd_Clam _clam)
		{
			SushiFed++;
			m_state = EGameState.FEEDING;
			m_focusY = _clam.transform.position.y;
			foreach (mg_sd_BubbleBumper item in new List<mg_sd_BubbleBumper>(m_bumpers))
			{
				if (item != null)
				{
					item.Pop();
				}
			}
			m_bumpers.Clear();
			_clam.Feed();
		}

		public void OnClamPayout(mg_sd_Clam _clam, Vector3 _position)
		{
			m_dropCoins += _clam.Value;
			m_dropLarge = _clam.IsLarge;
			RoundCoins += m_dropCoins;
			TotalCoins += m_dropCoins;
			m_minigame.CoinsEarned = TotalCoins;
			PlaySFX(mg_sd_Constants.SFX_CLAM_COINS_SELECT);
			SpawnPrefab(CoinSpewPrefab, _position + new Vector3(0f, _clam.IsLarge ? CoinSpewOffsetLarge : CoinSpewOffsetSmall, 0f));
			SpawnCoinBubbles(_position, _clam.IsLarge ? ClamBubblesLarge : ClamBubblesSmall);
		}

		public void OnClamFinished(mg_sd_Clam _clam)
		{
			if (m_state == EGameState.FEEDING)
			{
				m_state = EGameState.PRIZE;
				StartCoroutine(ShowPrizeRoutine());
			}
		}

		private IEnumerator ShowPrizeRoutine()
		{
			yield return new WaitForSeconds(PrizeDelay);
			string title = m_dropLarge ? "Bonus Treasure!" : "Yum!";
			string text = m_dropHitFluffy ? string.Format("Great job! You hit Fluffy too.\nYou earned {0} coins.", m_dropCoins) : string.Format("Great job!\nYou earned {0} coins.", m_dropCoins);
			mg_sd_GameScreen gameScreen = (m_minigame != null) ? m_minigame.GameScreen : null;
			if (gameScreen != null)
			{
				gameScreen.ShowPrize(title, text, OnPrizeClosed);
			}
			else
			{
				OnPrizeClosed();
			}
		}

		private void OnPrizeClosed()
		{
			if (m_state != EGameState.PRIZE)
			{
				return;
			}
			PlaySFX(mg_sd_Constants.SFX_UI_SELECT);
			m_inputTimer = InputDelay;
			if (SushiRemaining > 0)
			{
				PrepareNextSushi();
				return;
			}
			m_state = EGameState.FINISHING;
			m_finishTimer = 0f;
		}

		private void SpawnCoinBubbles(Vector3 _position, int _count)
		{
			if (_count > 0)
			{
				PlaySFX(mg_sd_Constants.SFX_COIN_SELECT);
				StartCoroutine(SpawnCoinBubblesRoutine(_position, _count));
			}
		}

		private IEnumerator SpawnCoinBubblesRoutine(Vector3 _position, int _count)
		{
			for (int i = 0; i < _count; i++)
			{
				if (i > 0 && CoinBubbleStagger > 0f)
				{
					yield return new WaitForSeconds(CoinBubbleStagger);
				}
				GameObject gameObject = SpawnPrefab(CoinBubblePrefab, _position + new Vector3(Random.Range(0f - CoinBubbleSpread, CoinBubbleSpread), 0f, 0f));
				if (gameObject != null)
				{
					gameObject.GetComponent<mg_sd_CoinBubble>().Init();
				}
			}
		}

		public void OnFluffyHit(mg_sd_Fluffy _fluffy)
		{
			m_dropHitFluffy = true;
			m_dropCoins += _fluffy.Value;
			PlaySFX(mg_sd_Constants.SFX_FISH_IMPACT);
			Vector3 position = _fluffy.transform.position + new Vector3(Mathf.Sign(_fluffy.transform.lossyScale.x) * FluffyMouthOffset, 0f, 0f);
			GameObject gameObject = SpawnPrefab(CoinSpewPrefab, position);
			if (gameObject != null)
			{
				gameObject.transform.localScale *= FluffySpewScale;
			}
			SpawnCoinBubbles(position, FluffyBubbles);
		}

		private bool AnyClamBusy()
		{
			foreach (mg_sd_Clam clam in Clams)
			{
				if (clam.IsBusy)
				{
					return true;
				}
			}
			return false;
		}

		private void CheckFinished(float _deltaTime)
		{
			if (m_state != EGameState.FINISHING)
			{
				return;
			}
			if (AnyClamBusy())
			{
				m_finishTimer = 0f;
				return;
			}
			m_finishTimer += _deltaTime;
			if (m_finishTimer >= FinishDelay)
			{
				GameOver();
			}
		}

		private void GameOver()
		{
			m_state = EGameState.GAME_OVER;
			m_dragging = false;
			PlaySFX(mg_sd_Constants.SFX_GAME_OVER);
			m_minigame.CoinsEarned = TotalCoins;
			UIManager.Instance.OpenScreen("mg_sd_ResultScreen", false, null, null);
		}

		public void PlaySFX(string _name)
		{
			Minigame active = MinigameManager.GetActive();
			if (active != null)
			{
				active.PlaySFX(_name);
			}
		}
	}
}
