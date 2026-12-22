using System;
using MinigameFramework;
using UnityEngine;

namespace PuffleScape
{
	public class mg_ps_Audio : MonoBehaviour
	{
		[Serializable]
		public class Entry
		{
			public mg_ps_ESound Sound;

			public AudioSource Source;

			internal float Volume;
		}

		public Entry[] Sounds;

		public AudioSource Snoring;

		public AudioSource MusicIntro;

		public AudioSource MusicLoop;

		public AudioSource MusicExtreme;

		private AudioSource m_music;

		private float m_musicLevel = 1f;

		private float m_snoringVolume;

		private float m_musicSetting = -1f;

		private float m_soundSetting = -1f;

		private bool m_paused;

		private void Awake()
		{
			foreach (Entry entry in Sounds)
			{
				entry.Volume = entry.Source.volume;
			}
			m_snoringVolume = Snoring.volume;
			ApplySettings();
		}

		public void Play(mg_ps_ESound _sound)
		{
			foreach (Entry entry in Sounds)
			{
				if (entry.Sound == _sound && entry.Source != null && entry.Source.clip != null)
				{
					entry.Source.PlayOneShot(entry.Source.clip);
					return;
				}
			}
		}

		public void SetSnoring(bool _snoring)
		{
			if (_snoring && !Snoring.isPlaying)
			{
				Snoring.Play();
			}
			else if (!_snoring)
			{
				Snoring.Stop();
			}
		}

		public void PlayNormalMusic()
		{
			if (m_music != MusicIntro && m_music != MusicLoop)
			{
				PlayMusic(MusicIntro);
			}
		}

		public void PlayExtremeMusic()
		{
			PlayMusic(MusicExtreme);
		}

		public void SetMusicVolume(float _volume)
		{
			m_musicLevel = _volume;
			ApplyMusicVolume();
		}

		public void SetPaused(bool _paused)
		{
			if (m_paused == _paused)
			{
				return;
			}
			m_paused = _paused;
			if (m_music == null)
			{
				return;
			}
			if (_paused)
			{
				m_music.Pause();
			}
			else
			{
				m_music.UnPause();
			}
		}

		public void StopAll()
		{
			SetSnoring(false);
			if (m_music != null)
			{
				m_music.Stop();
				m_music = null;
			}
		}

		private void PlayMusic(AudioSource _music)
		{
			if (m_music != null)
			{
				m_music.Stop();
			}
			m_music = _music;
			m_music.Play();
			if (m_paused)
			{
				m_music.Pause();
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
				ApplyMusicVolume();
			}
			if (active.SFxVolume != m_soundSetting)
			{
				m_soundSetting = active.SFxVolume;
				foreach (Entry entry in Sounds)
				{
					MinigameAudioGain.Apply(entry.Source, entry.Volume * m_soundSetting);
				}
				MinigameAudioGain.Apply(Snoring, m_snoringVolume * m_soundSetting);
			}
		}

		private void ApplyMusicVolume()
		{
			float volume = m_musicLevel * Mathf.Max(0f, m_musicSetting);
			MinigameAudioGain.Apply(MusicIntro, volume);
			MinigameAudioGain.Apply(MusicLoop, volume);
			MinigameAudioGain.Apply(MusicExtreme, volume);
		}

		private void Update()
		{
			ApplySettings();
			if (m_music == MusicIntro && m_music != null && !m_paused && Application.isFocused && !m_music.isPlaying)
			{
				PlayMusic(MusicLoop);
			}
		}
	}
}
