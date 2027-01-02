using DevonLocalization.Core;
using Disney.MobileNetwork;
using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using UnityEngine;

namespace IceFishingClassic
{
	public class mg_IceFishingClassic : Minigame
	{
		private mg_ifc_Resources m_resources = new mg_ifc_Resources();

		internal mg_ifc_Resources Resources
		{
			get
			{
				return m_resources;
			}
		}

		internal mg_ifc_Audio Audio
		{
			get;
			private set;
		}

		private void Start()
		{
			m_resources.LoadResources();
			SetMainCamera("mg_ifc_MainCamera");
			GameObject gameObject = m_resources.LoadSounds(base.transform);
			Audio = (gameObject != null) ? gameObject.GetComponent<mg_ifc_Audio>() : null;
			UIManager.Instance.OpenScreen("mg_ifc_GameScreen", false, null, null);
		}

		private void OnDestroy()
		{
			m_resources.UnloadSounds();
			m_resources.UnloadAllResources();
		}

		public override void MinigameUpdate(float _deltaTime)
		{
		}

		public override string GetMinigameName()
		{
			if (Service.IsSet<Localizer>())
			{
				return Service.Get<Localizer>().GetTokenTranslation("Activity.MiniGames.IceFishingClassic");
			}
			return "Ice Fishing Classic";
		}
	}
}
