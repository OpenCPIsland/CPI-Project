using System;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace PuffleScape
{
	public class mg_ps_GameLogic : MonoBehaviour
	{
		private const string BUNDLE = "classicminigames/mg-pufflescape.sa.unity3d.txt";

		private static T LoadFromBundle<T>(string _path) where T : UnityEngine.Object
		{
			AsyncOperationHandle<IList<IResourceLocation>> locations = Addressables.LoadResourceLocationsAsync(new List<object> { _path, BUNDLE }, Addressables.MergeMode.Intersection, typeof(T));
			IList<IResourceLocation> found = locations.WaitForCompletion();
			T asset = (found != null && found.Count > 0) ? Addressables.LoadAssetAsync<T>(found[0]).WaitForCompletion() : null;
			Addressables.Release(locations);
			return asset;
		}

		private const float RELOAD_DELAY = 1f;

		private const float GATE_BLING_DELAY = 0.11f;

		private const float GRAB_TOLERANCE = 0.5f;

		public mg_ps_Config Config;

		public mg_ps_Puffle Puffle;

		public mg_ps_ForceArrow PuffleArrow;

		public mg_ps_ForceArrow HeldArrow;

		public Transform LevelRoot;

		public Transform EffectRoot;

		public GameObject BlingEffect;

		public GameObject PoofEffect;

		public Material HintMaterial;

		private readonly mg_ps_Dragger m_dragger = new mg_ps_Dragger();

		private Camera m_camera;

		private mg_ps_Audio m_audio;

		private mg_ps_Body m_hovered;

		private Vector2 m_dragPosition;

		private SimulationMode2D m_oldMode;

		private Vector2 m_oldGravity;

		private int m_oldVelocityIterations;

		private int m_oldPositionIterations;

		private float m_oldBounceThreshold;

		private float m_accumulator;

		private float m_gateBling;

		private float m_reload;

		private int m_part;

		private int m_carriedPuffleOs;

		private bool m_frozen = true;

		private bool m_finished;

		public mg_ps_Progress Progress
		{
			get;
			private set;
		}

		public mg_ps_Level Level
		{
			get;
			private set;
		}

		public int LevelIndex
		{
			get;
			private set;
		}

		public bool IsExtreme
		{
			get;
			private set;
		}

		public int PuffleOs
		{
			get;
			private set;
		}

		public bool HasBunch
		{
			get;
			private set;
		}

		public bool HasGateKey
		{
			get;
			private set;
		}

		public float ElapsedTime
		{
			get;
			private set;
		}

		public bool HintsUnlocked
		{
			get;
			private set;
		}

		public int Direction
		{
			get;
			set;
		}

		public bool IsFinalLevel
		{
			get
			{
				return Config.Levels[LevelIndex].Parts.Length > 1;
			}
		}

		public bool IsDragging
		{
			get
			{
				return m_dragger.Body != null;
			}
		}

		public bool IsFalling
		{
			get
			{
				return m_reload > 0f;
			}
		}

		public bool IsFrozen
		{
			get
			{
				return m_frozen;
			}
		}

		public event Action LevelStarted;

		public event Action LevelCompleted;

		public event Action KeyExpired;

		public event Action HintsWereUnlocked;

		public void Init(Camera _camera, mg_ps_Audio _audio)
		{
			m_camera = _camera;
			m_audio = _audio;
			Progress = new mg_ps_Progress(Config);
			m_oldMode = Physics2D.simulationMode;
			m_oldGravity = Physics2D.gravity;
			m_oldVelocityIterations = Physics2D.velocityIterations;
			m_oldPositionIterations = Physics2D.positionIterations;
			m_oldBounceThreshold = Physics2D.bounceThreshold;
			Physics2D.simulationMode = SimulationMode2D.Script;
			Physics2D.gravity = new Vector2(0f, 0f - mg_ps_Constants.GRAVITY);
			Physics2D.velocityIterations = mg_ps_Constants.SOLVER_ITERATIONS;
			Physics2D.positionIterations = mg_ps_Constants.SOLVER_ITERATIONS;
			Physics2D.bounceThreshold = mg_ps_Constants.BOUNCE_THRESHOLD;
			Puffle.gameObject.SetActive(false);
			HideArrows();
			FitCamera();
		}

		private void OnDestroy()
		{
			if (Progress != null)
			{
				Physics2D.simulationMode = m_oldMode;
				Physics2D.gravity = m_oldGravity;
				Physics2D.velocityIterations = m_oldVelocityIterations;
				Physics2D.positionIterations = m_oldPositionIterations;
				Physics2D.bounceThreshold = m_oldBounceThreshold;
			}
		}

		public void SetPuffleColor(string _name)
		{
			Puffle.SetColor(LoadFromBundle<GameObject>(mg_ps_Constants.PUFFLE_ROOT + "mg_ps_pf_Puffle_" + _name));
		}

		public void StartLevel(int _level, bool _extreme)
		{
			LevelIndex = _level;
			IsExtreme = _extreme;
			m_part = 0;
			m_carriedPuffleOs = 0;
			LoadLevel();
		}

		public void Restart()
		{
			if (m_finished)
			{
				m_part = 0;
				m_carriedPuffleOs = 0;
			}
			LoadLevel();
		}

		public void UnloadLevel()
		{
			SetHintsVisible(false);
			m_dragger.Release();
			m_dragger.SetLevel(null, null);
			m_hovered = null;
			for (int i = EffectRoot.childCount - 1; i >= 0; i--)
			{
				Destroy(EffectRoot.GetChild(i).gameObject);
			}
			if (Level != null)
			{
				Level.gameObject.SetActive(false);
				Destroy(Level.gameObject);
				Level = null;
			}
			Puffle.gameObject.SetActive(false);
			HideArrows();
			m_frozen = true;
		}

		private void LoadLevel()
		{
			UnloadLevel();
			mg_ps_Config.Level level = Config.Levels[LevelIndex];
			GameObject original = LoadFromBundle<GameObject>(mg_ps_Constants.LEVEL_ROOT + (IsExtreme ? level.Extreme : level.Parts[m_part]));
			Level = Instantiate(original, LevelRoot, false).GetComponent<mg_ps_Level>();
			Level.Init(HintMaterial);
			foreach (mg_ps_Pickup pickup in Level.Pickups)
			{
				pickup.Collected += OnPickupCollected;
				pickup.TimedOut += OnPickupTimedOut;
			}
			Puffle.Place(Level);
			m_dragger.SetLevel(Level, Puffle);
			PuffleOs = 0;
			HasBunch = false;
			HasGateKey = false;
			HintsUnlocked = Level.HintsAvailable && Progress.GetScore(LevelIndex, IsExtreme).PuffleOs > 0;
			ElapsedTime = 0f;
			Direction = 0;
			m_accumulator = 0f;
			m_gateBling = 0f;
			m_reload = 0f;
			m_finished = false;
			m_frozen = IsExtreme;
			if (LevelStarted != null)
			{
				LevelStarted();
			}
		}

		public void SetFrozen(bool _frozen)
		{
			m_frozen = _frozen;
			if (_frozen)
			{
				m_dragger.Release();
				SetHovered(null);
			}
			if (Level != null)
			{
				Puffle.SetPaused(_frozen);
				Level.SetPaused(_frozen);
			}
		}

		public void SetHintsVisible(bool _visible)
		{
			if (Level != null && Level.HintsVisible != _visible)
			{
				Level.SetHintsVisible(_visible);
				if (_visible)
				{
					m_audio.Play(mg_ps_ESound.ShowHint);
				}
			}
		}

		public Vector2 ScreenToWorld(Vector2 _screen)
		{
			return m_camera.ScreenToWorldPoint(new Vector3(_screen.x, _screen.y, 0f - m_camera.transform.position.z));
		}

		public void Hover(Vector2 _position)
		{
			SetHovered((m_frozen || IsDragging) ? null : FindBody(_position, 0f));
		}

		public void ClearHover()
		{
			SetHovered(null);
		}

		public bool Grab(Vector2 _position, bool _tolerant)
		{
			if (m_frozen || Level == null)
			{
				return false;
			}
			mg_ps_Body mg_ps_Body = FindBody(_position, 0f);
			if (mg_ps_Body == null && _tolerant)
			{
				mg_ps_Body = FindBody(_position, GRAB_TOLERANCE);
				if (mg_ps_Body != null)
				{
					_position = mg_ps_Body.Collider.ClosestPoint(_position);
				}
			}
			m_dragPosition = _position;
			SetHovered(null);
			return m_dragger.Grab(mg_ps_Body, _position);
		}

		public void Drag(Vector2 _position)
		{
			m_dragPosition = _position;
		}

		public void Release()
		{
			m_dragger.Release();
		}

		public void CreateBling(Vector2 _position)
		{
			Instantiate(BlingEffect, _position, Quaternion.identity, EffectRoot);
		}

		public void CreatePoof(Vector2 _position)
		{
			Instantiate(PoofEffect, _position, Quaternion.identity, EffectRoot);
		}

		public void OnPuffleFell()
		{
			if (m_reload <= 0f && !m_finished)
			{
				m_reload = RELOAD_DELAY;
				m_audio.Play(mg_ps_ESound.Fall);
			}
		}

		public void OnGoalReached(mg_ps_EGoal _kind)
		{
			if (m_finished || m_reload > 0f || (Level.HasKey && !HasGateKey))
			{
				return;
			}
			m_finished = true;
			m_carriedPuffleOs += PuffleOs;
			if (_kind != mg_ps_EGoal.NextPart)
			{
				PuffleOs = m_carriedPuffleOs;
				Progress.Complete(LevelIndex, IsExtreme, PuffleOs, HasBunch);
			}
		}

		private void Update()
		{
			FitCamera();
			if (m_frozen || Level == null)
			{
				return;
			}
			m_accumulator = Mathf.Min(m_accumulator + Time.deltaTime, mg_ps_Constants.STEP * mg_ps_Constants.MAX_STEPS);
			while (m_accumulator >= mg_ps_Constants.STEP && !m_frozen && !m_finished)
			{
				m_accumulator -= mg_ps_Constants.STEP;
				Step();
			}
			if (m_finished)
			{
				Finish();
				return;
			}
			if (m_reload > 0f)
			{
				m_reload -= Time.deltaTime;
				if (m_reload <= 0f)
				{
					LoadLevel();
					return;
				}
			}
			if (m_gateBling > 0f)
			{
				m_gateBling -= Time.deltaTime;
				if (m_gateBling <= 0f && Level.Gate != null)
				{
					CreateBling(Level.Gate.transform.position);
				}
			}
			Level.Animate(Time.deltaTime);
		}

		private void LateUpdate()
		{
			if (Level == null)
			{
				return;
			}
			float alpha = m_accumulator / mg_ps_Constants.STEP;
			Puffle.Interpolate(alpha);
			foreach (mg_ps_Body body in Level.Bodies)
			{
				body.Interpolate(alpha);
			}
			PuffleArrow.Refresh(Level.HintsVisible, Puffle.Art.position);
			bool flag = Level.HintsVisible && m_dragger.HoldsBreakable;
			HeldArrow.Refresh(flag, flag ? m_dragger.Body.Art.position : Vector3.zero);
		}

		private void Step()
		{
			if (IsDragging)
			{
				m_dragger.MoveTo(m_dragPosition);
				BreakJoints();
			}
			Physics2D.Simulate(mg_ps_Constants.STEP);
			Level.HoldPivots();
			if (m_frozen)
			{
				return;
			}
			ElapsedTime += mg_ps_Constants.STEP;
			Puffle.Step(IsFalling ? 0 : Direction, mg_ps_Constants.STEP);
			foreach (mg_ps_Body body in Level.Bodies)
			{
				body.AfterStep(mg_ps_Constants.STEP);
				if (body.Landed)
				{
					body.Landed = false;
					m_audio.Play(mg_ps_ESound.BlockLand);
				}
			}
			PuffleArrow.SetTarget(Puffle.Rigidbody);
			PuffleArrow.Step();
			HeldArrow.SetTarget(IsDragging ? m_dragger.Body.Rigidbody : null);
			HeldArrow.Step();
			m_dragger.Step(mg_ps_Constants.STEP, Level.HintsVisible);
			foreach (mg_ps_Pickup pickup in Level.Pickups)
			{
				pickup.Step(mg_ps_Constants.STEP);
				if (m_frozen)
				{
					return;
				}
			}
			foreach (mg_ps_Zone zone in Level.Zones)
			{
				zone.Step(this);
			}
		}

		private void BreakJoints()
		{
			Rigidbody2D rigidbody = m_dragger.Body.Rigidbody;
			foreach (mg_ps_BreakableJoint breakable in Level.Breakables)
			{
				if (breakable.IsAttachedTo(rigidbody) && breakable.ShouldBreak())
				{
					CreatePoof(breakable.Break());
					m_dragger.Body.Detach();
					m_audio.Play(mg_ps_ESound.BlockBreak);
				}
			}
		}

		private void Finish()
		{
			if (m_part + 1 < Config.Levels[LevelIndex].Parts.Length && !IsExtreme)
			{
				m_part++;
				LoadLevel();
				return;
			}
			SetFrozen(true);
			SetHintsVisible(false);
			if (LevelCompleted != null)
			{
				LevelCompleted();
			}
		}

		private void OnPickupCollected(mg_ps_Pickup _pickup)
		{
			CreateBling(_pickup.transform.position);
			Puffle.Eat();
			switch (_pickup.Type)
			{
			case mg_ps_EPickup.PuffleO:
				PuffleOs++;
				m_audio.Play(mg_ps_ESound.PuffleO);
				if (Level.HintsAvailable && !HintsUnlocked)
				{
					HintsUnlocked = true;
					if (HintsWereUnlocked != null)
					{
						HintsWereUnlocked();
					}
				}
				break;
			case mg_ps_EPickup.Bunch:
				HasBunch = true;
				m_audio.Play(mg_ps_ESound.Bunch);
				break;
			case mg_ps_EPickup.Key:
				HasGateKey = true;
				Level.OpenGate();
				m_gateBling = GATE_BLING_DELAY;
				m_audio.Play(mg_ps_ESound.DoorUnlock);
				m_audio.Play(mg_ps_ESound.DoorOpen);
				break;
			}
		}

		private void OnPickupTimedOut(mg_ps_Pickup _pickup)
		{
			if (_pickup.Type == mg_ps_EPickup.Key && !m_finished && m_reload <= 0f)
			{
				SetFrozen(true);
				if (KeyExpired != null)
				{
					KeyExpired();
				}
			}
		}

		private mg_ps_Body FindBody(Vector2 _position, float _radius)
		{
			if (Level == null)
			{
				return null;
			}
			mg_ps_Body result = null;
			float num = _radius;
			foreach (mg_ps_Body body in Level.Bodies)
			{
				if (!body.Grabbable || !body.IsDynamic)
				{
					continue;
				}
				if (body.Collider.OverlapPoint(_position))
				{
					return body;
				}
				float num2 = Vector2.Distance(_position, body.Collider.ClosestPoint(_position));
				if (num2 < num)
				{
					num = num2;
					result = body;
				}
			}
			return result;
		}

		private void SetHovered(mg_ps_Body _body)
		{
			if (m_hovered == _body)
			{
				return;
			}
			if (m_hovered != null)
			{
				m_hovered.Hovered = false;
			}
			m_hovered = _body;
			if (m_hovered != null)
			{
				m_hovered.Hovered = true;
				m_hovered.Touched = true;
			}
		}

		private void HideArrows()
		{
			PuffleArrow.SetTarget(null);
			PuffleArrow.Refresh(false, Vector3.zero);
			HeldArrow.SetTarget(null);
			HeldArrow.Refresh(false, Vector3.zero);
		}

		private void FitCamera()
		{
			if (m_camera != null)
			{
				m_camera.orthographicSize = mg_ps_Constants.WORLD_H * 0.5f * Mathf.Max(1f, mg_ps_Constants.WORLD_W / mg_ps_Constants.WORLD_H / m_camera.aspect);
			}
		}
	}
}
