using DevonLocalization.Core;
using Disney.MobileNetwork;
using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using UnityEngine;

namespace SmoothieSmashClassic
{
	public class mg_SmoothieSmashClassic : Minigame
	{
		private mg_sc_Resources m_resources = new mg_sc_Resources();

		internal mg_sc_Resources Resources
		{
			get
			{
				return m_resources;
			}
		}

		internal mg_sc_Audio Audio
		{
			get;
			private set;
		}

		private void Start()
		{
			m_resources.LoadResources();
			SetMainCamera("mg_sc_MainCamera");
			GameObject gameObject = m_resources.LoadSounds(base.transform);
			Audio = (gameObject != null) ? gameObject.GetComponent<mg_sc_Audio>() : null;
			UIManager.Instance.OpenScreen("mg_sc_GameScreen", false, null, null);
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
				return Service.Get<Localizer>().GetTokenTranslation("Activity.MiniGames.SmoothieSmashClassic");
			}
			return "Smoothie Smash Classic";
		}
	}
}
