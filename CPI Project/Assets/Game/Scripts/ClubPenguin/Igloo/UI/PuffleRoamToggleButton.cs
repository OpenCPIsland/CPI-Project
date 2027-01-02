using ClubPenguin.Net;
using DevonLocalization.Core;
using Disney.Kelowna.Common;
using Disney.LaunchPadFramework;
using Disney.MobileNetwork;
using UnityEngine;
using UnityEngine.UI;

namespace ClubPenguin.Igloo.UI
{
	public class PuffleRoamToggleButton : MonoBehaviour
	{
		private const string ON_TOKEN = "Igloos.EditMode.PuffleRoamOn";

		private const string OFF_TOKEN = "Igloos.EditMode.PuffleRoamOff";

		[SerializeField]
		private Text label;

		[SerializeField]
		private Image icon;

		[SerializeField]
		private Sprite offSprite;

		[SerializeField]
		private Sprite onSprite;

		private EventChannel eventChannel;

		private bool isOn;

		private bool received;

		public void Click()
		{
			if (received)
			{
				received = false;
				Service.Get<INetworkServicesManager>().PlayerStateService.SetPuffleRoaming(!isOn);
			}
		}

		private void OnEnable()
		{
			eventChannel = new EventChannel(Service.Get<EventDispatcher>());
			eventChannel.AddListener<PlayerStateServiceEvents.PuffleRoamingReceived>(onRoamingReceived);
			show();
			Service.Get<INetworkServicesManager>().PlayerStateService.GetPuffleRoaming();
		}

		private void OnDisable()
		{
			if (eventChannel != null)
			{
				eventChannel.RemoveAllListeners();
			}
		}

		private bool onRoamingReceived(PlayerStateServiceEvents.PuffleRoamingReceived evt)
		{
			if (evt.OwnerName == null)
			{
				received = true;
				isOn = evt.Roaming.enabled;
				show();
			}
			return false;
		}

		private void show()
		{
			label.text = Service.Get<Localizer>().GetTokenTranslation(isOn ? ON_TOKEN : OFF_TOKEN);
			icon.sprite = isOn ? onSprite : offSprite;
		}
	}
}
