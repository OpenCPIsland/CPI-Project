using System.Collections.Generic;
using UnityEngine;

namespace PuffleLaunch
{
	public class mg_pl_Effects : MonoBehaviour
	{
		private const int TRAIL = 12;

		private const double TRAIL_WIDTH = 6.0;

		public RectTransform TrailLayer;

		public RectTransform ParticleLayer;

		public mg_pl_Effect TrailPrefab;

		public mg_pl_Effect SplashPrefab;

		public mg_pl_Effect HitPrefab;

		public mg_pl_Debris DebrisPrefab;

		private readonly List<mg_pl_Item> m_items = new List<mg_pl_Item>();

		private readonly List<mg_pl_Debris> m_debris = new List<mg_pl_Debris>();

		private readonly mg_pl_Effect[] m_trail = new mg_pl_Effect[TRAIL];

		private mg_pl_World m_world;

		private mg_pl_Effect m_splash;

		private mg_pl_Effect m_hit;

		private int m_index;

		private bool m_hasLast;

		private double m_lastX;

		private double m_lastY;

		public void Setup(mg_pl_World _world)
		{
			m_world = _world;
			for (int i = 0; i < TRAIL; i++)
			{
				m_trail[i] = Create(TrailPrefab, TrailLayer);
			}
			m_splash = Create(SplashPrefab, ParticleLayer);
			m_hit = Create(HitPrefab, ParticleLayer);
		}

		public void Clear()
		{
			foreach (mg_pl_Item item in m_items)
			{
				Destroy(item.gameObject);
			}
			m_items.Clear();
			m_debris.Clear();
			m_hasLast = false;
			m_index = 0;
		}

		private T Create<T>(T _prefab, RectTransform _layer) where T : mg_pl_Item
		{
			T val = Instantiate(_prefab, _layer, false);
			val.Setup(m_world);
			m_items.Add(val);
			return val;
		}

		public void TickArt()
		{
			for (int i = 0; i < m_items.Count; i++)
			{
				m_items[i].TickArt();
			}
		}

		public void Draw()
		{
			for (int i = 0; i < m_items.Count; i++)
			{
				m_items[i].Draw();
			}
		}

		public void TickDebris()
		{
			foreach (mg_pl_Debris item in m_debris)
			{
				item.Tick(1.0);
			}
		}

		public void TickTrail(mg_pl_Player _player)
		{
			if (!_player.BlurCharged || _player.InCannon)
			{
				m_hasLast = false;
				return;
			}
			if (_player.SkipNextBlur)
			{
				_player.SkipNextBlur = false;
			}
			else if (m_hasLast)
			{
				mg_pl_Effect mg_pl_Effect = m_trail[m_index];
				m_index = (m_index + 1) % TRAIL;
				mg_pl_Effect.Play(_player.X, _player.Y);
				mg_pl_Effect.Rotation = mg_pl_Math.Angle(_player.X, _player.Y, m_lastX, m_lastY);
				mg_pl_Effect.SetScale(mg_pl_Math.Distance(_player.X, _player.Y, m_lastX, m_lastY) / TRAIL_WIDTH, 1.0);
				mg_pl_Clip mg_pl_Clip = mg_pl_Effect.Art.Child("art");
				if (mg_pl_Clip != null)
				{
					mg_pl_Clip.GotoAndStop(m_world.PuffleLabel);
				}
			}
			m_hasLast = true;
			m_lastX = _player.X;
			m_lastY = _player.Y;
		}

		public void Splash(double _x, double _y, bool _up)
		{
			m_splash.Play(_x, _y);
			m_splash.SetScale(1.0, _up ? (-1.0) : 1.0);
			m_splash.Art.GotoAndStop(m_world.Sky);
		}

		public void Hit(double _x, double _y)
		{
			m_hit.Play(_x, _y);
		}

		public mg_pl_Effect Spawn(mg_pl_Effect _prefab, double _x, double _y)
		{
			mg_pl_Effect mg_pl_Effect = Create(_prefab, ParticleLayer);
			mg_pl_Effect.Play(_x, _y);
			return mg_pl_Effect;
		}

		public void DropDebris(double _x, double _y, double _motionX, double _motionY)
		{
			for (int i = 0; i < 5; i++)
			{
				mg_pl_Debris mg_pl_Debris = m_debris.Find((mg_pl_Debris _item) => !_item.IsShown);
				if (mg_pl_Debris == null)
				{
					mg_pl_Debris = Create(DebrisPrefab, ParticleLayer);
					m_debris.Add(mg_pl_Debris);
				}
				mg_pl_Debris.Drop(Random.Range(1, 6), _x, _y, _motionX + (double)Random.Range(-20, 21), _motionY - 40.0);
			}
		}
	}
}
