using System;
using MinigameFramework;
using UnityEngine;

namespace PuffleLaunch
{
	public class mg_pl_Audio : MonoBehaviour
	{
		[Serializable]
		public class Entry
		{
			public mg_pl_ESound Sound;

			public AudioSource Source;

			public float[] DistanceVolumes = new float[0];

			internal float Volume;
		}

		[Serializable]
		public class Track
		{
			public mg_pl_EMusic Music;

			public AudioSource Source;

			internal float Volume;
		}

		public Entry[] Sounds;

		public Track[] Tracks;

		private mg_pl_EMusic m_music;

		private float m_musicSetting = -1f;

		private float m_soundSetting = -1f;

		private bool m_paused;

		private void Awake()
		{
			foreach (Entry entry in Sounds)
			{
				entry.Volume = entry.Source.volume;
			}
			foreach (Track track in Tracks)
			{
				track.Volume = track.Source.volume;
			}
			ApplySettings();
		}

		private Entry Find(mg_pl_ESound _sound)
		{
			foreach (Entry entry in Sounds)
			{
				if (entry.Sound == _sound)
				{
					return entry;
				}
			}
			return null;
		}

		public void Play(mg_pl_ESound _sound, float _volume)
		{
			Entry entry = Find(_sound);
			if (entry != null)
			{
				entry.Source.PlayOneShot(entry.Source.clip, _volume);
			}
		}

		public void PlayFrom(mg_pl_ESound _sound, int _distance)
		{
			Entry entry = Find(_sound);
			if (entry != null && _distance < entry.DistanceVolumes.Length)
			{
				entry.Source.PlayOneShot(entry.Source.clip, entry.DistanceVolumes[_distance]);
			}
		}

		public void SetMusic(mg_pl_EMusic _music)
		{
			if (m_music == _music)
			{
				return;
			}
			m_music = _music;
			StopSounds();
			foreach (Track track in Tracks)
			{
				if (track.Music == _music)
				{
					track.Source.Play();
				}
				else
				{
					track.Source.Stop();
				}
			}
		}

		private void StopSounds()
		{
			foreach (Entry entry in Sounds)
			{
				entry.Source.Stop();
			}
		}

		public void StopAll()
		{
			SetMusic(mg_pl_EMusic.NONE);
			StopSounds();
		}

		public void SetPaused(bool _paused)
		{
			if (m_paused == _paused)
			{
				return;
			}
			m_paused = _paused;
			foreach (Track track in Tracks)
			{
				SetPaused(track.Source, _paused);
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
				foreach (Track track in Tracks)
				{
					MinigameAudioGain.Apply(track.Source, track.Volume * m_musicSetting);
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
