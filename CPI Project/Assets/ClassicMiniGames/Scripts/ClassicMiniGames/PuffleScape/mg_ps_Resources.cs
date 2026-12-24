using MinigameFramework;
using UnityEngine;

namespace PuffleScape
{
	public class mg_ps_Resources : MinigameResources<mg_ps_EResourceList>
	{
		protected override string Bundle
		{
			get
			{
				return "classicminigames/mg-pufflescape.sa.unity3d.txt";
			}
		}

		public override void LoadResources()
		{
			LoadResource(mg_ps_Constants.RESOURCE_ROOT + "mg_ps_pf_GameLogic", mg_ps_EResourceList.GAME_LOGIC);
			LoadResource(mg_ps_Constants.RESOURCE_ROOT + "mg_ps_pf_GameSounds", mg_ps_EResourceList.GAME_SOUNDS);
		}

		public mg_ps_GameLogic CreateGame(Transform _parent)
		{
			return Create<mg_ps_GameLogic>(mg_ps_EResourceList.GAME_LOGIC, _parent);
		}

		public mg_ps_Audio CreateSounds(Transform _parent)
		{
			return Create<mg_ps_Audio>(mg_ps_EResourceList.GAME_SOUNDS, _parent);
		}

		private T Create<T>(mg_ps_EResourceList _resource, Transform _parent) where T : Component
		{
			GameObject instancedResource = GetInstancedResource(_resource);
			instancedResource.transform.SetParent(_parent, false);
			return instancedResource.GetComponent<T>();
		}
	}
}
