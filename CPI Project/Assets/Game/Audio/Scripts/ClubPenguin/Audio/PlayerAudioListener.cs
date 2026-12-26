using UnityEngine;

namespace ClubPenguin.Audio
{
	public class PlayerAudioListener : MonoBehaviour
	{
		private AudioListener audioListener;

		private void Start()
		{
			audioListener = base.gameObject.AddComponent<AudioListener>();
			if (EventManager.Instance != null)
			{
				EventManager.Instance.SetAudioListener(audioListener);
			}
		}

		private void OnDestroy()
		{
			if (audioListener != null)
			{
				Destroy(audioListener);
			}
		}
	}
}
