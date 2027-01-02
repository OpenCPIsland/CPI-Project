using ClubPenguin.Audio;
using Disney.MobileNetwork;
using UnityEngine;

namespace ClubPenguin.Puffles
{
	public class PuffleHopAudio : MonoBehaviour
	{
		[SerializeField]
		private AudioSource source;

		[SerializeField]
		private AudioClip[] hopClips = new AudioClip[0];

		[SerializeField]
		private float volume = 0.25f;

		[SerializeField]
		private Vector2 pitchRange = new Vector2(0.95f, 1.08f);

		private PufflePet pet;

		private void Awake()
		{
			pet = GetComponentInParent<PufflePet>();
		}

		public void HopLanded()
		{
			if (hopClips.Length == 0 || !Service.IsSet<AudioController>() || (pet != null && pet.IsRoaming))
			{
				return;
			}
			source.volume = Mathf.Clamp01(volume * Service.Get<AudioController>().SFXVolume);
			source.pitch = Random.Range(pitchRange.x, pitchRange.y);
			source.PlayOneShot(hopClips[Random.Range(0, hopClips.Length)]);
		}
	}
}
