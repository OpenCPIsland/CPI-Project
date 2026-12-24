using MinigameFramework;
using UnityEngine;

namespace CardJitsu
{
	public class mg_cj_Resources : MinigameResources<mg_cj_EResourceList>
	{
		protected override string Bundle
		{
			get
			{
				return "classicminigames/mg-cardjitsu.sa.unity3d.txt";
			}
		}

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
			return Object.Instantiate(LoadFromBundle<GameObject>(FIRE).GetComponent<mg_cj_FireTable>(), _parent, false);
		}

		public mg_cj_WaterTable LoadWater(Transform _parent)
		{
			return Object.Instantiate(LoadFromBundle<GameObject>(WATER).GetComponent<mg_cj_WaterTable>(), _parent, false);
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
