using MinigameFramework;
using System.Collections.Generic;
using UnityEngine;

namespace SystemDefender
{
	public class mg_sdef_Resources : MinigameResources<mg_sdef_EResourceList>
	{
		protected override string Bundle
		{
			get
			{
				return "classicminigames/mg-systemdefender.sa.unity3d.txt";
			}
		}

		private List<GameObject> m_loaded = new List<GameObject>();

		public override void LoadResources()
		{
			LoadResource("SystemDefender/mg_sdef_pf_GameSounds", mg_sdef_EResourceList.GAME_ASSET_SOUNDS);
		}

		public void LoadSounds(Transform _parent)
		{
			for (int i = 0; i < 3; i++)
			{
				Add(GetInstancedResource(mg_sdef_EResourceList.GAME_ASSET_SOUNDS), _parent);
			}
		}

		public void UnloadSounds()
		{
			foreach (GameObject item in m_loaded)
			{
				if (item != null)
				{
					Object.Destroy(item);
				}
			}
			m_loaded.Clear();
		}

		private void Add(GameObject _go, Transform _parent)
		{
			if (_go != null)
			{
				_go.transform.SetParent(_parent, false);
				m_loaded.Add(_go);
			}
		}
	}
}
