using DevonLocalization.Core;
using Disney.MobileNetwork;
using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using UnityEngine;

namespace SystemDefender
{
	public class mg_SystemDefender : Minigame
	{
		private mg_sdef_Resources m_resources = new mg_sdef_Resources();

		internal mg_sdef_Resources Resources
		{
			get
			{
				return m_resources;
			}
		}

		private void Start()
		{
			m_resources.LoadResources();
			SetMainCamera("mg_sdef_MainCamera");
			m_resources.LoadSounds(base.transform);
			UIManager.Instance.OpenScreen("mg_sdef_GameScreen", false, null, null);
		}

		internal void StopMusic()
		{
			AudioSource component = GetComponent<AudioSource>();
			if (component != null)
			{
				component.Stop();
			}
		}

		internal void RestartMusic()
		{
			AudioSource component = GetComponent<AudioSource>();
			if (component != null)
			{
				component.Stop();
				component.timeSamples = 0;
				component.Play();
				component.timeSamples = 0;
			}
		}

		internal void PlayMusic(string name)
		{
			AudioSource component = GetComponent<AudioSource>();
			if (component != null && !component.isPlaying)
			{
				component.Play();
			}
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
				return Service.Get<Localizer>().GetTokenTranslation("Activity.MiniGames.SystemDefender");
			}
			return "System Defender";
		}
	}
}
