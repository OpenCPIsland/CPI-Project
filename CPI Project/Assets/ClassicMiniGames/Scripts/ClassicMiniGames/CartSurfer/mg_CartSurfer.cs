using DevonLocalization.Core;
using Disney.MobileNetwork;
using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using UnityEngine;

namespace CartSurfer
{
	public class mg_CartSurfer : Minigame
	{
		private mg_cs_Resources m_resources = new mg_cs_Resources();

		internal mg_cs_Resources Resources
		{
			get
			{
				return m_resources;
			}
		}

		internal mg_cs_Audio Audio
		{
			get;
			private set;
		}

		private void Start()
		{
			m_resources.LoadResources();
			SetMainCamera("mg_cs_MainCamera");
			GameObject gameObject = m_resources.LoadSounds(base.transform);
			Audio = (gameObject != null) ? gameObject.GetComponent<mg_cs_Audio>() : null;
			UIManager.Instance.OpenScreen("mg_cs_GameScreen", false, null, null);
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
				return Service.Get<Localizer>().GetTokenTranslation("Activity.MiniGames.CartSurfer");
			}
			return "Cart Surfer";
		}
	}
}
