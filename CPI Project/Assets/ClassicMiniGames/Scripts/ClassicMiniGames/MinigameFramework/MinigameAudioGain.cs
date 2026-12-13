using UnityEngine;

namespace MinigameFramework
{
	public class MinigameAudioGain : MonoBehaviour
	{
		private volatile float gain = 1f;

		public static void Apply(AudioSource source, float volume)
		{
			if (source == null)
			{
				return;
			}
			volume = Mathf.Max(0f, volume);
			source.volume = Mathf.Min(volume, 1f);
			MinigameAudioGain component = source.GetComponent<MinigameAudioGain>();
			if (component == null)
			{
				component = source.gameObject.AddComponent<MinigameAudioGain>();
			}
			component.gain = Mathf.Max(volume, 1f);
		}

		private void OnAudioFilterRead(float[] data, int channels)
		{
			float g = gain;
			if (g <= 1f)
			{
				return;
			}
			for (int i = 0; i < data.Length; i++)
			{
				float sample = data[i] * g;
				data[i] = (sample > 1f) ? 1f : ((sample < -1f) ? -1f : sample);
			}
		}
	}
}
