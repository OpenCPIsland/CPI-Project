using DevonLocalization.Core;
using Disney.MobileNetwork;
using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using UnityEngine;

namespace PuffleLaunch
{
	public class mg_PuffleLaunch : Minigame
	{
		private mg_pl_Resources m_resources = new mg_pl_Resources();

		internal mg_pl_Resources Resources
		{
			get
			{
				return m_resources;
			}
		}

		internal mg_pl_Audio Audio
		{
			get;
			private set;
		}

		private void Start()
		{
			m_resources.LoadResources();
			SetMainCamera("mg_pl_MainCamera");
			GameObject gameObject = m_resources.LoadSounds(base.transform);
			Audio = (gameObject != null) ? gameObject.GetComponent<mg_pl_Audio>() : null;
			UIManager.Instance.OpenScreen("mg_pl_GameScreen", false, null, null);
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
				return Service.Get<Localizer>().GetTokenTranslation("Activity.MiniGames.PuffleLaunch");
			}
			return "Puffle Launch";
		}
	}
}
