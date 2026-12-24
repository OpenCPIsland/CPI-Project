using MinigameFramework;
using System.Collections.Generic;
using UnityEngine;

namespace PuffleRescue
{
	public class mg_pres_Resources : MinigameResources<mg_pres_EResourceList>
	{
		protected override string Bundle
		{
			get
			{
				return "classicminigames/mg-pufflerescue.sa.unity3d.txt";
			}
		}

		private List<GameObject> m_loadedSounds = new List<GameObject>();

		public override void LoadResources()
		{
			LoadResource("PuffleRescue/mg_pres_pf_GameSounds", mg_pres_EResourceList.GAME_ASSET_SOUNDS);
			LoadResource("PuffleRescue/mg_pres_pf_Tile", mg_pres_EResourceList.GAME_ASSET_TILE);
			LoadResource("PuffleRescue/mg_pres_pf_Edge", mg_pres_EResourceList.GAME_ASSET_EDGE);
			LoadResource("PuffleRescue/mg_pres_pf_Floe", mg_pres_EResourceList.GAME_ASSET_FLOE);
			LoadResource("PuffleRescue/mg_pres_pf_Buoy", mg_pres_EResourceList.GAME_ASSET_BUOY);
			LoadResource("PuffleRescue/mg_pres_pf_Shark", mg_pres_EResourceList.GAME_ASSET_SHARK);
			LoadResource("PuffleRescue/mg_pres_pf_Puffle", mg_pres_EResourceList.GAME_ASSET_PUFFLE);
			LoadResource("PuffleRescue/mg_pres_pf_Penguin", mg_pres_EResourceList.GAME_ASSET_PENGUIN);
			LoadResource("PuffleRescue/mg_pres_pf_Splash", mg_pres_EResourceList.GAME_ASSET_SPLASH);
			LoadResource("PuffleRescue/mg_pres_pf_Glow", mg_pres_EResourceList.GAME_ASSET_GLOW);
		}

		public void LoadSounds(Transform _parent)
		{
			for (int i = 0; i < 2; i++)
			{
				GameObject instancedResource = GetInstancedResource(mg_pres_EResourceList.GAME_ASSET_SOUNDS);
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
