using System;
using System.Collections.Generic;
using UnityEngine;

namespace PuffleLaunch
{
	public class mg_pl_World : MonoBehaviour
	{
		private const double SLOW_SPEED = 0.2;

		private const int SLOW_FRAMES = 60;

		private const double CEILING_MARGIN = 500.0;

		public RectTransform ZoomRoot;

		public RectTransform CameraRoot;

		public RectTransform SceneryLayer;

		public RectTransform BossLayer;

		public RectTransform PuffleOLayer;

		public RectTransform CannonLayer;

		public RectTransform ObstacleLayer;

		public RectTransform FinishLayer;

		public mg_pl_Player Player;

		public mg_pl_FallZone FallZone;

		public mg_pl_FallZone CeilingZone;

		public GameObject[] Skies;

		public mg_pl_Effects Effects;

		public mg_pl_Hud Hud;

		private readonly List<mg_pl_Item> m_items = new List<mg_pl_Item>();

		private readonly List<mg_pl_Cannon> m_cannons = new List<mg_pl_Cannon>();

		private readonly List<GameObject> m_loaded = new List<GameObject>();

		private mg_pl_GameScreen m_screen;

		private bool m_slow;

		private int m_slowFrames;

		private double m_speed = 1.0;

		public mg_pl_Config Config
		{
			get;
			private set;
		}

		public mg_pl_Audio Audio
		{
			get;
			private set;
		}

		public mg_pl_Input Input
		{
			get;
			private set;
		}

		public mg_pl_Level Level
		{
			get;
			private set;
		}

		public mg_pl_Camera View
		{
			get;
			private set;
		}

		public List<mg_pl_Plant> Plants
		{
			get;
			private set;
		}

		public List<mg_pl_SodaBalloon> Balloons
		{
			get;
			private set;
		}

		public List<mg_pl_ShatterBox> ShatterBoxes
		{
			get;
			private set;
		}

		public mg_pl_BossMagnet Magnet
		{
			get;
			set;
		}

		public int Portals
		{
			get;
			set;
		}

		public mg_pl_FireBox NewestFireBox
		{
			get;
			set;
		}

		public mg_pl_Portal OpenPortal
		{
			get;
			set;
		}

		public int Sky
		{
			get;
			private set;
		}

		public double Ground
		{
			get;
			private set;
		}

		public double Ceiling
		{
			get;
			private set;
		}

		public bool GravityInverted
		{
			get;
			set;
		}

		public bool InCutscene
		{
			get;
			set;
		}

		public bool ForceSlow
		{
			get;
			set;
		}

		public bool IsFinished
		{
			get;
			private set;
		}

		public int PuffleOs
		{
			get;
			private set;
		}

		public int TotalPuffleOs
		{
			get;
			private set;
		}

		public int Frames
		{
			get;
			private set;
		}

		public double CameraX
		{
			get
			{
				return View.X;
			}
		}

		public mg_pl_Finish Finish
		{
			get
			{
				return Level.Finish;
			}
		}

		public string PuffleLabel
		{
			get
			{
				return m_screen.Puffle.ToString().ToLowerInvariant();
			}
		}

		public void Init(mg_pl_GameScreen _screen, mg_pl_Config _config, mg_pl_Audio _audio, mg_pl_Input _input)
		{
			m_screen = _screen;
			Config = _config;
			Audio = _audio;
			Input = _input;
			Plants = new List<mg_pl_Plant>();
			Balloons = new List<mg_pl_SodaBalloon>();
			ShatterBoxes = new List<mg_pl_ShatterBox>();
			Player.Setup(this);
			FallZone.Setup(this);
			CeilingZone.Setup(this);
			Hud.Init(this);
			base.gameObject.SetActive(false);
		}

		public void Load(mg_pl_Level _prefab)
		{
			Unload();
			base.gameObject.SetActive(true);
			Level = Instantiate(_prefab, FinishLayer, false);
			m_loaded.Add(Level.gameObject);
			Sky = Level.Sky;
			Ground = Level.Ground;
			for (int i = 0; i < Skies.Length; i++)
			{
				Skies[i].SetActive(i == Sky - 1);
			}
			View = new mg_pl_Camera(Player);
			GravityInverted = false;
			InCutscene = false;
			ForceSlow = false;
			IsFinished = false;
			m_slow = false;
			m_speed = 1.0;
			Frames = 0;
			PuffleOs = 0;
			Portals = 0;
			OpenPortal = null;
			NewestFireBox = null;
			Effects.Setup(this);
			double y = 0f - Level.Start.anchoredPosition.y;
			Ceiling = y;
			Add(Level.Scenery, SceneryLayer);
			Add(Level.Cannons, CannonLayer);
			Add(Level.Obstacles, ObstacleLayer);
			Add(Level.Bosses, BossLayer);
			TotalPuffleOs = Add(Level.PuffleOs, PuffleOLayer);
			Ceiling -= CEILING_MARGIN;
			Finish.Setup(this);
			FallZone.Show(Sky, Ground, false);
			if (Sky == mg_pl_Constants.SPACE)
			{
				CeilingZone.Show(Sky, Ceiling, true);
			}
			Player.Begin(Level.Start.anchoredPosition.x, y);
			Hud.Begin(Sky);
			Advance(1.0, false);
			Frames = 0;
			Draw();
		}

		private int Add(RectTransform _group, RectTransform _layer)
		{
			_group.SetParent(_layer, false);
			m_loaded.Add(_group.gameObject);
			mg_pl_Item[] componentsInChildren = _group.GetComponentsInChildren<mg_pl_Item>(false);
			foreach (mg_pl_Item mg_pl_Item in componentsInChildren)
			{
				Add(mg_pl_Item);
				Ceiling = Math.Min(Ceiling, mg_pl_Item.Y);
			}
			return componentsInChildren.Length;
		}

		private void Add(mg_pl_Item _item)
		{
			_item.Setup(this);
			m_items.Add(_item);
			if (_item is mg_pl_Cannon)
			{
				m_cannons.Add((mg_pl_Cannon)_item);
			}
			else if (_item is mg_pl_Plant)
			{
				Plants.Add((mg_pl_Plant)_item);
			}
			else if (_item is mg_pl_SodaBalloon)
			{
				Balloons.Add((mg_pl_SodaBalloon)_item);
			}
			else if (_item is mg_pl_ShatterBox)
			{
				ShatterBoxes.Add((mg_pl_ShatterBox)_item);
			}
		}

		public T Spawn<T>(T _prefab, double _x, double _y) where T : mg_pl_Item
		{
			T val = Instantiate(_prefab, ObstacleLayer, false);
			((RectTransform)val.transform).anchoredPosition = new Vector2((float)_x, (float)(0.0 - _y));
			m_loaded.Add(val.gameObject);
			Add(val);
			return val;
		}

		public void Unload()
		{
			foreach (GameObject item in m_loaded)
			{
				Destroy(item);
			}
			m_loaded.Clear();
			m_items.Clear();
			m_cannons.Clear();
			Plants.Clear();
			Balloons.Clear();
			ShatterBoxes.Clear();
			Magnet = null;
			Level = null;
			Effects.Clear();
			Hud.End();
			FallZone.Hide();
			CeilingZone.Hide();
			base.gameObject.SetActive(false);
		}

		public void RemoveCannons()
		{
			foreach (mg_pl_Cannon cannon in m_cannons)
			{
				if (!cannon.HasPuffle)
				{
					cannon.Remove();
				}
			}
		}

		public bool IsOnScreen(double _x, double _y, double _width, double _height)
		{
			double num = 100.0 / View.Zoom;
			return _x + _width > 0.0 - View.X - mg_pl_Constants.WORLD_X * num && _x - _width < 0.0 - View.X + ((double)mg_pl_Constants.STAGE_W - mg_pl_Constants.WORLD_X) * num && _y + _height > 0.0 - View.Y - mg_pl_Constants.WORLD_Y * num && _y - _height < 0.0 - View.Y + ((double)mg_pl_Constants.STAGE_H - mg_pl_Constants.WORLD_Y) * num;
		}

		public void Tick()
		{
			TickArt();
			if (Level == null)
			{
				return;
			}
			if (!IsFinished)
			{
				bool flag = Input.SlowHeld && m_screen.Progress.HasSlowMotion;
				if ((flag && !InCutscene) || ForceSlow)
				{
					TickSlow(flag || InCutscene);
				}
				else
				{
					Advance(1.0, false);
					if (m_screen.Progress.TurboMode && !IsFinished && Level != null)
					{
						Advance(1.0, true);
					}
					if (!InCutscene && m_slow)
					{
						ExitSlow();
					}
				}
				View.TickZoom();
			}
			Input.ClearPresses();
			Draw();
		}

		private void TickSlow(bool _keep)
		{
			if (!m_slow)
			{
				m_slow = true;
				m_speed = SLOW_SPEED;
				m_slowFrames = SLOW_FRAMES;
				Hud.ShowSlow();
			}
			if (!_keep)
			{
				if (m_slowFrames > 0)
				{
					m_slowFrames--;
					if (m_slowFrames == 0)
					{
						Hud.WeakenSlow();
					}
				}
				else if (m_speed < 1.0)
				{
					m_speed = Math.Min(1.0, m_speed + 0.015);
				}
				else
				{
					ForceSlow = false;
				}
			}
			Advance(m_speed, false);
			Player.BlurCharged = true;
		}

		private void ExitSlow()
		{
			m_slow = false;
			Hud.HideSlow();
		}

		private void TickArt()
		{
			Hud.Tick();
			if (Level == null)
			{
				return;
			}
			Player.TickArt();
			Finish.TickArt();
			for (int i = 0; i < m_items.Count; i++)
			{
				m_items[i].TickArt();
			}
			Effects.TickArt();
		}

		private void Advance(double _speed, bool _skipTime)
		{
			if (!_skipTime)
			{
				Frames++;
			}
			Player.Tick(_speed);
			View.Tick();
			Effects.TickTrail(Player);
			Finish.Tick(_speed);
			FallZone.Tick(_speed);
			CeilingZone.Tick(_speed);
			for (int i = 0; i < m_items.Count; i++)
			{
				if (!m_items[i].IsGone)
				{
					m_items[i].Tick(_speed);
				}
			}
			Effects.TickDebris();
		}

		private void Draw()
		{
			float num = (float)(View.Zoom * 0.01);
			ZoomRoot.localScale = new Vector3(num, num, 1f);
			CameraRoot.anchoredPosition = new Vector2((float)View.X, (float)(0.0 - View.Y));
			Player.Draw();
			Finish.Draw();
			FallZone.Draw();
			CeilingZone.Draw();
			for (int i = 0; i < m_items.Count; i++)
			{
				m_items[i].Draw();
			}
			Effects.Draw();
			Hud.Draw();
		}

		public void RestartPlayer()
		{
			if (!IsFinished)
			{
				Player.Restart();
				View.Restart();
			}
		}

		public void CollectPuffleO()
		{
			PuffleOs++;
			Hud.SetProgress((float)PuffleOs / (float)TotalPuffleOs);
		}

		public void ReachFinish()
		{
			ForceSlow = false;
			if (m_slow)
			{
				ExitSlow();
			}
			IsFinished = true;
			Player.IsVisible = false;
		}

		public void CompleteLevel()
		{
			m_screen.CompleteLevel();
		}

		public string GetClipText(mg_pl_Clip _clip)
		{
			return mg_pl_Text.Get(_clip, Input.Device);
		}

		public void RefreshTexts()
		{
			foreach (mg_pl_Item item in m_items)
			{
				if (item.IsShown)
				{
					item.Art.RefreshText();
				}
			}
		}
	}
}
