using DevonLocalization.Core;
using Disney.MobileNetwork;
using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using UnityEngine;

namespace DanceContest
{
	public class mg_DanceContest : Minigame
	{
		private mg_dc_Resources m_resources = new mg_dc_Resources();

		internal mg_dc_Resources Resources
		{
			get
			{
				return m_resources;
			}
		}

		internal mg_dc_Audio Audio
		{
			get;
			private set;
		}

		private void Start()
		{
			m_resources.LoadResources();
			SetMainCamera("mg_dc_MainCamera");
			GameObject gameObject = m_resources.LoadSounds(base.transform);
			Audio = (gameObject != null) ? gameObject.GetComponent<mg_dc_Audio>() : null;
			UIManager.Instance.OpenScreen("mg_dc_GameScreen", false, null, null);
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
				return Service.Get<Localizer>().GetTokenTranslation("Activity.MiniGames.DanceContest");
			}
			return "Dance Contest";
		}
	}
}
