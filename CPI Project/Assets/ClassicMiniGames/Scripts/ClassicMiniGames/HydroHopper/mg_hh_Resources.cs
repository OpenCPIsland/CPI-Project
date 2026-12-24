using MinigameFramework;
using System.Collections.Generic;
using UnityEngine;

namespace HydroHopper
{
	public class mg_hh_Resources : MinigameResources<mg_hh_EResourceList>
	{
		protected override string Bundle
		{
			get
			{
				return "classicminigames/mg-hydrohopper.sa.unity3d.txt";
			}
		}

		private List<GameObject> m_loadedSounds = new List<GameObject>();

		public override void LoadResources()
		{
			LoadResource("HydroHopper/mg_hh_pf_GameSounds", mg_hh_EResourceList.GAME_ASSET_SOUNDS);
			LoadResource("HydroHopper/mg_hh_pf_Background", mg_hh_EResourceList.GAME_ASSET_BACKGROUND);
			LoadResource("HydroHopper/mg_hh_pf_Game", mg_hh_EResourceList.GAME_ASSET_GAME);
			LoadResource("HydroHopper/mg_hh_pf_Hazard", mg_hh_EResourceList.GAME_ASSET_HAZARD);
		}

		public void LoadSounds(Transform _parent)
		{
			for (int i = 0; i < 2; i++)
			{
				GameObject instancedResource = GetInstancedResource(mg_hh_EResourceList.GAME_ASSET_SOUNDS);
				if (instancedResource != null)
				{
					instancedResource.transform.SetParent(_parent, false);
					m_loadedSounds.Add(instancedResource);
				}
			}
		}

		public void UnloadSounds()
		{
			foreach (GameObject loadedSound in m_loadedSounds)
			{
				if (loadedSound != null)
				{
					Object.Destroy(loadedSound);
				}
			}
			m_loadedSounds.Clear();
		}
	}
}
