using System;
using MinigameFramework;
using UnityEngine;

namespace IceFishingClassic
{
	public class mg_ifc_Audio : MonoBehaviour
	{
		[Serializable]
		public class Entry
		{
			public mg_ifc_ESound Sound;

			public AudioSource Source;

			internal float Volume;
		}

		public Entry[] Sounds;

		public AudioSource Music;

		private float m_musicVolume;

		private float m_musicSetting = -1f;

		private float m_soundSetting = -1f;

		private bool m_paused;

		private void Awake()
		{
			foreach (Entry entry in Sounds)
			{
				entry.Volume = entry.Source.volume;
			}
			if (Music != null)
			{
				m_musicVolume = Music.volume;
			}
			ApplySettings();
		}

		public void Play(mg_ifc_ESound _sound)
		{
			foreach (Entry entry in Sounds)
			{
				if (entry.Sound == _sound)
				{
					entry.Source.Stop();
					entry.Source.Play();
					return;
				}
			}
		}

		public void PlayMusic()
		{
			if (Music != null && !Music.isPlaying)
			{
				Music.Play();
			}
		}

		public void StopAll()
		{
			if (Music != null)
			{
				Music.Stop();
			}
			foreach (Entry entry in Sounds)
			{
				entry.Source.Stop();
			}
		}

		public void SetPaused(bool _paused)
		{
			if (m_paused == _paused)
			{
				return;
			}
			m_paused = _paused;
			if (Music != null)
			{
				SetPaused(Music, _paused);
			}
			foreach (Entry entry in Sounds)
			{
				SetPaused(entry.Source, _paused);
			}
		}

		private static void SetPaused(AudioSource _source, bool _paused)
		{
			if (_paused)
			{
				_source.Pause();
			}
			else
			{
				_source.UnPause();
			}
		}

		private void Update()
		{
			ApplySettings();
		}

		private void ApplySettings()
		{
			Minigame active = MinigameManager.GetActive();
			if (active == null)
			{
				return;
			}
			if (active.MusicVolume != m_musicSetting)
			{
				m_musicSetting = active.MusicVolume;
				if (Music != null)
				{
					MinigameAudioGain.Apply(Music, m_musicVolume * m_musicSetting);
				}
			}
			if (active.SFxVolume != m_soundSetting)
			{
				m_soundSetting = active.SFxVolume;
				foreach (Entry entry in Sounds)
				{
					MinigameAudioGain.Apply(entry.Source, entry.Volume * m_soundSetting);
				}
			}
		}
	}
}
