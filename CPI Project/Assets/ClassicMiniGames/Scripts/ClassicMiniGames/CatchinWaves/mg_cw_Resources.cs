using MinigameFramework;
using UnityEngine;

namespace CatchinWaves
{
	public class mg_cw_Resources : MinigameResources<mg_cw_EResourceList>
	{
		protected override string Bundle
		{
			get
			{
				return "classicminigames/mg-catchinwaves.sa.unity3d.txt";
			}
		}

		private GameObject m_sounds;

		public override void LoadResources()
		{
			LoadResource("CatchinWaves/mg_cw_pf_GameSounds", mg_cw_EResourceList.GAME_ASSET_SOUNDS);
		}

		public GameObject LoadSounds(Transform _parent)
		{
			m_sounds = GetInstancedResource(mg_cw_EResourceList.GAME_ASSET_SOUNDS);
			if (m_sounds != null)
			{
				m_sounds.transform.SetParent(_parent, false);
			}
			return m_sounds;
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
