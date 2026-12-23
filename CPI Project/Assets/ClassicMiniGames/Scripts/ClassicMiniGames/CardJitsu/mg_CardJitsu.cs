using DevonLocalization.Core;
using Disney.MobileNetwork;
using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using UnityEngine;

namespace CardJitsu
{
	public class mg_CardJitsu : Minigame
	{
		private mg_cj_GameScreen m_screen;

		private mg_cj_Resources m_resources = new mg_cj_Resources();

		internal mg_cj_Resources Resources
		{
			get
			{
				return m_resources;
			}
		}

		internal mg_cj_Audio Audio
		{
			get;
			private set;
		}

		private void Start()
		{
			m_resources.LoadResources();
			SetMainCamera("mg_cj_MainCamera");
			GameObject gameObject = m_resources.LoadSounds(base.transform);
			Audio = (gameObject != null) ? gameObject.GetComponent<mg_cj_Audio>() : null;
			m_screen = UIManager.Instance.OpenScreen("mg_cj_GameScreen", false, null, null) as mg_cj_GameScreen;
		}

		private void OnDestroy()
		{
			m_resources.UnloadSounds();
			m_resources.UnloadAllResources();
		}

		public override void OnQuit()
		{
			if (m_screen != null)
			{
				m_screen.LeaveMatch();
			}
			base.OnQuit();
		}

		public override void MinigameUpdate(float _deltaTime)
		{
		}

		public override string GetMinigameName()
		{
			if (Service.IsSet<Localizer>())
			{
				return Service.Get<Localizer>().GetTokenTranslation("Activity.MiniGames.CardJitsu");
			}
			return "Card-Jitsu";
		}
	}
}
