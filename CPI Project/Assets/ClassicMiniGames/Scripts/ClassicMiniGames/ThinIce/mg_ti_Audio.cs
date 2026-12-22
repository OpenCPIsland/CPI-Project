using System;
using MinigameFramework;
using UnityEngine;

namespace ThinIce
{
	public class mg_ti_Audio : MonoBehaviour
	{
		[Serializable]
		public class Entry
		{
			public mg_ti_ESound Sound;

			public AudioSource Source;

			internal float Volume;
		}

		public Entry[] Sounds;

		public AudioSource Music;

		public float MusicLoopStart;

		public float MusicLoopEnd;

		private float m_musicVolume;

		private float m_musicSetting = -1f;

		private float m_soundSetting = -1f;

		private bool m_playing;

		private bool m_paused;

		private void Awake()
		{
			foreach (Entry entry in Sounds)
			{
				entry.Volume = entry.Source.volume;
			}
			m_musicVolume = Music.volume;
			ApplySettings();
		}

		public void Play(mg_ti_ESound _sound)
		{
			foreach (Entry entry in Sounds)
			{
				if (entry.Sound == _sound && entry.Source.clip != null)
				{
					entry.Source.PlayOneShot(entry.Source.clip);
					return;
				}
			}
		}

		public void PlayMusic()
		{
			m_playing = true;
			Music.time = 0f;
			Music.Play();
		}

		public void StopAll()
		{
			m_playing = false;
			Music.Stop();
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
			SetPaused(Music, _paused);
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
			if (!m_playing || m_paused || !Application.isFocused)
			{
				return;
			}
			if (!Music.isPlaying)
			{
				Music.Play();
				Music.time = MusicLoopStart;
			}
			else if (Music.time >= MusicLoopEnd)
			{
				Music.time -= MusicLoopEnd - MusicLoopStart;
			}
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
				MinigameAudioGain.Apply(Music, m_musicVolume * m_musicSetting);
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
