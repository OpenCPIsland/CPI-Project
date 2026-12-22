using DevonLocalization.Core;
using Disney.MobileNetwork;
using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using UnityEngine;

namespace ThinIce
{
	public class mg_ThinIce : Minigame
	{
		private mg_ti_Resources m_resources = new mg_ti_Resources();

		internal mg_ti_Resources Resources
		{
			get
			{
				return m_resources;
			}
		}

		internal mg_ti_SoundBank SoundBank
		{
			get;
			private set;
		}

		private void Start()
		{
			m_resources.LoadResources();
			SetMainCamera("mg_ti_MainCamera");
			GameObject gameObject = m_resources.LoadSounds(base.transform);
			SoundBank = (gameObject != null) ? gameObject.GetComponent<mg_ti_SoundBank>() : null;
			UIManager.Instance.OpenScreen("mg_ti_GameScreen", false, null, null);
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
				return Service.Get<Localizer>().GetTokenTranslation("Activity.MiniGames.ThinIce");
			}
			return "Thin Ice";
		}
	}
}
