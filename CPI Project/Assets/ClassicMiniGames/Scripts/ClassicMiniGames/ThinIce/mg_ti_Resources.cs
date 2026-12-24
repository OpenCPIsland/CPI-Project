using MinigameFramework;
using UnityEngine;

namespace ThinIce
{
	public class mg_ti_Resources : MinigameResources<mg_ti_EResourceList>
	{
		protected override string Bundle
		{
			get
			{
				return "classicminigames/mg-thinice.sa.unity3d.txt";
			}
		}

		public override void LoadResources()
		{
			LoadResource(mg_ti_Constants.RESOURCE_ROOT + "mg_ti_pf_GameLogic", mg_ti_EResourceList.GAME_LOGIC);
			LoadResource(mg_ti_Constants.RESOURCE_ROOT + "mg_ti_pf_GameSounds", mg_ti_EResourceList.GAME_SOUNDS);
		}

		public mg_ti_GameLogic CreateGame(Transform _parent)
		{
			return Create<mg_ti_GameLogic>(mg_ti_EResourceList.GAME_LOGIC, _parent);
		}

		public mg_ti_Audio CreateSounds(Transform _parent)
		{
			return Create<mg_ti_Audio>(mg_ti_EResourceList.GAME_SOUNDS, _parent);
		}

		private T Create<T>(mg_ti_EResourceList _resource, Transform _parent) where T : Component
		{
			GameObject instancedResource = GetInstancedResource(_resource);
			instancedResource.transform.SetParent(_parent, false);
			return instancedResource.GetComponent<T>();
		}
	}
}
