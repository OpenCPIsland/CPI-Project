using DevonLocalization.Core;
using Disney.MobileNetwork;
using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using UnityEngine;

namespace CatchinWaves
{
	public class mg_CatchinWaves : Minigame
	{
		private mg_cw_Resources m_resources = new mg_cw_Resources();

		internal mg_cw_Resources Resources
		{
			get
			{
				return m_resources;
			}
		}

		internal mg_cw_SoundBank SoundBank
		{
			get;
			private set;
		}

		private void Start()
		{
			m_resources.LoadResources();
			SetMainCamera("mg_cw_MainCamera");
			GameObject gameObject = m_resources.LoadSounds(base.transform);
			SoundBank = (gameObject != null) ? gameObject.GetComponent<mg_cw_SoundBank>() : null;
			UIManager.Instance.OpenScreen("mg_cw_GameScreen", false, null, null);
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
				return Service.Get<Localizer>().GetTokenTranslation("Activity.MiniGames.CatchinWaves");
			}
			return "Catchin' Waves";
		}
	}
}
