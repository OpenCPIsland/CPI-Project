using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace CardJitsu
{
	public class mg_cj_BattleView : MonoBehaviour
	{
		private const string BUNDLE = "classicminigames/mg-cardjitsu.sa.unity3d.txt";

		private static AsyncOperationHandle<GameObject> LoadAsyncFromBundle(string _path)
		{
			AsyncOperationHandle<IList<IResourceLocation>> locations = Addressables.LoadResourceLocationsAsync(new List<object> { _path, BUNDLE }, Addressables.MergeMode.Intersection, typeof(GameObject));
			IList<IResourceLocation> found = locations.WaitForCompletion();
			AsyncOperationHandle<GameObject> handle = (found != null && found.Count > 0) ? Addressables.LoadAssetAsync<GameObject>(found[0]) : default(AsyncOperationHandle<GameObject>);
			Addressables.Release(locations);
			return handle;
		}

		[Serializable]
		public class Pair
		{
			public mg_cj_BattleActor Attack;

			public mg_cj_BattleActor React;
		}

		public RectTransform[] Seats;

		public mg_cj_BattleActor Walk;

		public mg_cj_BattleActor Ambient;

		public mg_cj_BattleActor Tie;

		public Pair Fire;

		public Pair Water;

		public Pair Snow;

		private const string POWER_PATH = "CardJitsu/Powers/";

		private readonly Dictionary<string, AsyncOperationHandle<GameObject>> m_powers = new Dictionary<string, AsyncOperationHandle<GameObject>>();

		private readonly mg_cj_BattleActor[] m_actors = new mg_cj_BattleActor[2];

		private readonly mg_cj_Look[] m_looks = new mg_cj_Look[2];

		private mg_cj_Audio m_audio;

		public bool IsDone
		{
			get
			{
				return m_actors[0] == null || m_actors[0].Anim.IsDone;
			}
		}

		public void Init(mg_cj_Audio _audio, mg_cj_Look _foe, mg_cj_Look _player)
		{
			m_audio = _audio;
			m_looks[mg_cj_Match.FOE] = _foe;
			m_looks[mg_cj_Match.PLAYER] = _player;
		}

		public void Preload(mg_cj_Card _card)
		{
			if (_card.IsPower && !m_powers.ContainsKey(_card.Battle))
			{
				m_powers[_card.Battle] = LoadAsyncFromBundle(POWER_PATH + _card.Battle);
			}
		}

		public void Unload()
		{
			if (m_powers.Count > 0)
			{
				ReleasePowers();
				Resources.UnloadUnusedAssets();
			}
		}

		private void OnDestroy()
		{
			ReleasePowers();
		}

		private void ReleasePowers()
		{
			foreach (AsyncOperationHandle<GameObject> value in m_powers.Values)
			{
				if (value.IsValid())
				{
					Addressables.Release(value);
				}
			}
			m_powers.Clear();
		}

		public void Clear()
		{
			for (int i = 0; i < m_actors.Length; i++)
			{
				if (m_actors[i] != null)
				{
					m_actors[i].gameObject.SetActive(false);
					UnityEngine.Object.Destroy(m_actors[i].gameObject);
					m_actors[i] = null;
				}
			}
		}

		public void PlayWalk()
		{
			PlayBoth(Walk);
		}

		public void PlayAmbient()
		{
			PlayBoth(Ambient);
		}

		public void PlayTie(bool _withSound)
		{
			PlayBoth(Tie);
			if (_withSound && m_audio != null)
			{
				m_audio.Play(mg_cj_ESound.TIE);
			}
		}

		public void PlayAttack(mg_cj_Card _card, int _winner)
		{
			mg_cj_BattleActor attack;
			mg_cj_BattleActor react;
			bool attackOnTop = true;
			if (_card.IsPower)
			{
				Preload(_card);
				AsyncOperationHandle<GameObject> handle = m_powers[_card.Battle];
				mg_cj_PowerBattle power = handle.IsValid() ? handle.WaitForCompletion().GetComponent<mg_cj_PowerBattle>() : null;
				attack = power.Attack;
				react = power.React;
				attackOnTop = power.AttackOnTop;
			}
			else
			{
				Pair pair = (_card.Element == mg_cj_EElement.FIRE) ? Fire : ((_card.Element == mg_cj_EElement.WATER) ? Water : Snow);
				attack = pair.Attack;
				react = pair.React;
			}
			Clear();
			Spawn(react, 1 - _winner);
			Spawn(attack, _winner);
			Seats[attackOnTop ? _winner : (1 - _winner)].SetAsLastSibling();
		}

		public void Tick(float _deltaTime)
		{
			for (int i = 0; i < m_actors.Length; i++)
			{
				if (m_actors[i] != null)
				{
					m_actors[i].Tick(_deltaTime, m_audio);
				}
			}
		}

		private void PlayBoth(mg_cj_BattleActor _prefab)
		{
			Clear();
			Spawn(_prefab, mg_cj_Match.FOE);
			Spawn(_prefab, mg_cj_Match.PLAYER);
			Seats[mg_cj_Match.PLAYER].SetAsLastSibling();
		}

		private void Spawn(mg_cj_BattleActor _prefab, int _seat)
		{
			m_actors[_seat] = UnityEngine.Object.Instantiate(_prefab, Seats[_seat], false);
			m_actors[_seat].Show(m_looks[_seat]);
		}
	}
}
