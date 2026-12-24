using MinigameFramework;
using UnityEngine;

namespace PuffleLaunch
{
	public class mg_pl_Resources : MinigameResources<mg_pl_EResourceList>
	{
		protected override string Bundle
		{
			get
			{
				return "classicminigames/mg-pufflelaunch.sa.unity3d.txt";
			}
		}

		private GameObject m_sounds;

		public override void LoadResources()
		{
			LoadResource("PuffleLaunch/mg_pl_pf_GameSounds", mg_pl_EResourceList.GAME_ASSET_SOUNDS);
		}

		public GameObject LoadSounds(Transform _parent)
		{
			m_sounds = GetInstancedResource(mg_pl_EResourceList.GAME_ASSET_SOUNDS);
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
