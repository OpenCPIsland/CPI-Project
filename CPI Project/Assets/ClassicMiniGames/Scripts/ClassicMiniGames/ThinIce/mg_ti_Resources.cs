using MinigameFramework;
using UnityEngine;

namespace ThinIce
{
	public class mg_ti_Resources : MinigameResources<mg_ti_EResourceList>
	{
		private GameObject m_sounds;

		public override void LoadResources()
		{
			LoadResource("ThinIce/mg_ti_pf_GameSounds", mg_ti_EResourceList.GAME_ASSET_SOUNDS);
		}

		public GameObject LoadSounds(Transform _parent)
		{
			m_sounds = GetInstancedResource(mg_ti_EResourceList.GAME_ASSET_SOUNDS);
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
