using MinigameFramework;
using UnityEngine;

namespace CardJitsu
{
	public class mg_cj_Resources : MinigameResources<mg_cj_EResourceList>
	{
		private GameObject m_sounds;

		private const string FIRE = "CardJitsu/Fire/mg_cj_pf_Fire";

		private const string WATER = "CardJitsu/Water/mg_cj_pf_Water";

		public override void LoadResources()
		{
			LoadResource("CardJitsu/mg_cj_pf_GameSounds", mg_cj_EResourceList.GAME_ASSET_SOUNDS);
		}

		public GameObject LoadSounds(Transform _parent)
		{
			m_sounds = GetInstancedResource(mg_cj_EResourceList.GAME_ASSET_SOUNDS);
			if (m_sounds != null)
			{
				m_sounds.transform.SetParent(_parent, false);
			}
			return m_sounds;
		}

		public mg_cj_FireTable LoadFire(Transform _parent)
		{
			return Object.Instantiate(ClassicMinigameAssets.Load<mg_cj_FireTable>(FIRE), _parent, false);
		}

		public mg_cj_WaterTable LoadWater(Transform _parent)
		{
			return Object.Instantiate(ClassicMinigameAssets.Load<mg_cj_WaterTable>(WATER), _parent, false);
		}

		public void UnloadSounds()
		{
			if (m_sounds != null)
			{
				Object.Destroy(m_sounds);
				m_sounds = null;
			}
		}
	}
}
