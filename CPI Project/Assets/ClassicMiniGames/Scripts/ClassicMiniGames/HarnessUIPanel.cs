#if UNITY_WEBGL
using ClubPenguin.Classic;
using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using UnityEngine;

public class HarnessUIPanel : MonoBehaviour
{
	public AudioSource CloseButtonAudioSource;
	public mg_PlatformPopup PlatformPopup;

	public void Awake()
	{
		ClassicMiniGames.PushBackButtonHandler(OnExitPressed);
		AudioSource[] componentsInChildren = GetComponentsInChildren<AudioSource>();
		foreach (AudioSource audioSource in componentsInChildren)
		{
			audioSource.volume = ClassicMiniGames.MainGameSFXVolume;
		}
		CloseButtonAudioSource.volume = ClassicMiniGames.MainGameSFXVolume;
	}

	private void OnDestroy()
	{
		ClassicMiniGames.RemoveBackButtonHandler(OnExitPressed);
	}

	private void ShowMinigame(EMinigameTypes _minigame)
	{
		if (PlatformPopup.Blocks(_minigame))
		{
			PlatformPopup.Show(transform.parent, CloseButtonAudioSource);
			return;
		}
		MinigameManager.Instance.ShowMinigame(_minigame);
	}

	public void OnBeanCounterPressed()
	{
		Debug.Log("Bean Counter!");
		ShowMinigame(EMinigameTypes.BEAN_COUNTER);
	}

	public void OnIceFishingPressed()
	{
		Debug.Log("Ice Fishing!");
		ShowMinigame(EMinigameTypes.ICE_FISHING);
	}

	public void OnPuffleRoundupPressed()
	{
		Debug.Log("Puffle Roundup!");
		ShowMinigame(EMinigameTypes.PUFFLE_ROUNDUP);
	}

	public void OnPizzatronPressed()
	{
		Debug.Log("Pizzatron!");
		ShowMinigame(EMinigameTypes.PIZZATRON);
	}

	public void OnSmoothieSmashPressed()
	{
		Debug.Log("Smoothie Smash!");
		ShowMinigame(EMinigameTypes.SMOOTHIE_SMASH);
	}

	public void OnJetpackRebootPressed()
	{
		Debug.Log("Jetpack Boost!");
		ShowMinigame(EMinigameTypes.JETPACK_REBOOT);
	}

	public void OnSushiDropPressed()
	{
		ShowMinigame(EMinigameTypes.SUSHI_DROP);
	}

	public void OnPuffleRescuePressed()
	{
		ShowMinigame(EMinigameTypes.PUFFLE_RESCUE);
	}

	public void OnHydroHopperPressed()
	{
		ShowMinigame(EMinigameTypes.HYDRO_HOPPER);
	}

	public void OnSystemDefenderPressed()
	{
		ShowMinigame(EMinigameTypes.SYSTEM_DEFENDER);
	}

	public void OnAquaGrabberPressed()
	{
		ShowMinigame(EMinigameTypes.AQUA_GRABBER);
	}

	public void OnCatchinWavesPressed()
	{
		ShowMinigame(EMinigameTypes.CATCHIN_WAVES);
	}

	public void OnThinIcePressed()
	{
		ShowMinigame(EMinigameTypes.THIN_ICE);
	}

	public void OnPuffleScapePressed()
	{
		ShowMinigame(EMinigameTypes.PUFFLE_SCAPE);
	}

	public void OnCardJitsuPressed()
	{
		ShowMinigame(EMinigameTypes.CARD_JITSU);
	}

	public void OnDanceContestPressed()
	{
		ShowMinigame(EMinigameTypes.DANCE_CONTEST);
	}

	public void OnCartSurferPressed()
	{
		ShowMinigame(EMinigameTypes.CART_SURFER);
	}

	public void OnPuffleLaunchPressed()
	{
		ShowMinigame(EMinigameTypes.PUFFLE_LAUNCH);
	}

	public void OnSmoothieSmashClassicPressed()
	{
		ShowMinigame(EMinigameTypes.SMOOTHIE_SMASH_CLASSIC);
	}

	public void OnIceFishingClassicPressed()
	{
		ShowMinigame(EMinigameTypes.ICE_FISHING_CLASSIC);
	}

	public void OnExitPressed()
	{
		Debug.Log("Mini Games - OnExitPressed");
			Debug.Log("Mini Games - Finsihed waiting for screen rotation... exiting mini games now");
        ClassicMiniGames.ReturnToWorld();
        MinigameManager.Instance.Shutdown();
			InputManager.Instance.Shutdown();
			RealTime.Shutdown();
	}
}
#else
using ClubPenguin.Classic;
using DisneyMobile.CoreUnitySystems;
using MinigameFramework;
using UnityEngine;

public class HarnessUIPanel : MonoBehaviour
{
	public AudioSource CloseButtonAudioSource;
	public mg_PlatformPopup PlatformPopup;

	public void Awake()
	{
		ClassicMiniGames.PushBackButtonHandler(OnExitPressed);
		AudioSource[] componentsInChildren = GetComponentsInChildren<AudioSource>();
		foreach (AudioSource audioSource in componentsInChildren)
		{
			audioSource.volume = ClassicMiniGames.MainGameSFXVolume;
		}
		CloseButtonAudioSource.volume = ClassicMiniGames.MainGameSFXVolume;
	}

	private void OnDestroy()
	{
		ClassicMiniGames.RemoveBackButtonHandler(OnExitPressed);
	}

	private void ShowMinigame(EMinigameTypes _minigame)
	{
		if (PlatformPopup.Blocks(_minigame))
		{
			PlatformPopup.Show(transform.parent, CloseButtonAudioSource);
			return;
		}
		MinigameManager.Instance.ShowMinigame(_minigame);
	}

	public void OnBeanCounterPressed()
	{
		Debug.Log("Bean Counter!");
		ShowMinigame(EMinigameTypes.BEAN_COUNTER);
	}

	public void OnIceFishingPressed()
	{
		Debug.Log("Ice Fishing!");
		ShowMinigame(EMinigameTypes.ICE_FISHING);
	}

	public void OnPuffleRoundupPressed()
	{
		Debug.Log("Puffle Roundup!");
		ShowMinigame(EMinigameTypes.PUFFLE_ROUNDUP);
	}

	public void OnPizzatronPressed()
	{
		Debug.Log("Pizzatron!");
		ShowMinigame(EMinigameTypes.PIZZATRON);
	}

	public void OnSmoothieSmashPressed()
	{
		Debug.Log("Smoothie Smash!");
		ShowMinigame(EMinigameTypes.SMOOTHIE_SMASH);
	}

	public void OnJetpackRebootPressed()
	{
		Debug.Log("Jetpack Boost!");
		ShowMinigame(EMinigameTypes.JETPACK_REBOOT);
	}

	public void OnSushiDropPressed()
	{
		ShowMinigame(EMinigameTypes.SUSHI_DROP);
	}

	public void OnPuffleRescuePressed()
	{
		ShowMinigame(EMinigameTypes.PUFFLE_RESCUE);
	}

	public void OnHydroHopperPressed()
	{
		ShowMinigame(EMinigameTypes.HYDRO_HOPPER);
	}

	public void OnSystemDefenderPressed()
	{
		ShowMinigame(EMinigameTypes.SYSTEM_DEFENDER);
	}

	public void OnAquaGrabberPressed()
	{
		ShowMinigame(EMinigameTypes.AQUA_GRABBER);
	}

	public void OnCatchinWavesPressed()
	{
		ShowMinigame(EMinigameTypes.CATCHIN_WAVES);
	}

	public void OnThinIcePressed()
	{
		ShowMinigame(EMinigameTypes.THIN_ICE);
	}

	public void OnPuffleScapePressed()
	{
		ShowMinigame(EMinigameTypes.PUFFLE_SCAPE);
	}

	public void OnCardJitsuPressed()
	{
		ShowMinigame(EMinigameTypes.CARD_JITSU);
	}

	public void OnDanceContestPressed()
	{
		ShowMinigame(EMinigameTypes.DANCE_CONTEST);
	}

	public void OnCartSurferPressed()
	{
		ShowMinigame(EMinigameTypes.CART_SURFER);
	}

	public void OnPuffleLaunchPressed()
	{
		ShowMinigame(EMinigameTypes.PUFFLE_LAUNCH);
	}

	public void OnSmoothieSmashClassicPressed()
	{
		ShowMinigame(EMinigameTypes.SMOOTHIE_SMASH_CLASSIC);
	}

	public void OnIceFishingClassicPressed()
	{
		ShowMinigame(EMinigameTypes.ICE_FISHING_CLASSIC);
	}

	public void OnExitPressed()
	{
		Debug.Log("Mini Games - OnExitPressed");
		ClassicMiniGames.RotateToPortrait(delegate
		{
			Debug.Log("Mini Games - Finsihed waiting for screen rotation... exiting mini games now");
			MinigameManager.Instance.Shutdown();
			InputManager.Instance.Shutdown();
			RealTime.Shutdown();
			ClassicMiniGames.ReturnToWorld();
		});
	}
}
#endif
