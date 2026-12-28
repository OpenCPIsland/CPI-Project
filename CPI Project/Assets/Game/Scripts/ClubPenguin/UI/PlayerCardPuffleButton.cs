using ClubPenguin.Core;
using Disney.Kelowna.Common.DataModel;
using Disney.LaunchPadFramework;
using Disney.MobileNetwork;
using UnityEngine;

namespace ClubPenguin.UI
{
	public class PlayerCardPuffleButton : MonoBehaviour
	{
		[SerializeField]
		private PlayerCardController playerCardController;

		[SerializeField]
		private GameObject button;

		[SerializeField]
		private GameObject pufflesScreenPrefab;

		public void OnButtonClicked()
		{
			EventDispatcher dispatcher = Service.Get<EventDispatcher>();
			GameObject pufflesScreen = Instantiate(pufflesScreenPrefab);
			dispatcher.DispatchEvent(default(PlayerCardEvents.DismissPlayerCard));
			dispatcher.DispatchEvent(new PopupEvents.ShowTopPopup(pufflesScreen, false, true, "Accessibility.Popup.Title.Puffles"));
		}

		private void Start()
		{
			if (!playerCardController.Handle.IsNull)
			{
				setup(playerCardController.Handle);
			}
			else
			{
				playerCardController.OnHandleSet += onHandleSet;
			}
		}

		private void OnDestroy()
		{
			playerCardController.OnHandleSet -= onHandleSet;
		}

		private void onHandleSet(DataEntityHandle handle)
		{
			playerCardController.OnHandleSet -= onHandleSet;
			setup(handle);
		}

		private void setup(DataEntityHandle handle)
		{
			button.SetActive(handle == Service.Get<CPDataEntityCollection>().LocalPlayerHandle);
		}
	}
}
