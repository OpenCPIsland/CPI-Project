using MinigameFramework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ThinIce
{
	[RequireComponent(typeof(Button))]
	public class mg_ti_Button : MonoBehaviour, IPointerDownHandler
	{
		public mg_ti_ESound Sound;

		public void OnPointerDown(PointerEventData _eventData)
		{
			mg_ThinIce active = MinigameManager.GetActive<mg_ThinIce>();
			if (active != null && active.Audio != null && GetComponent<Button>().interactable)
			{
				active.Audio.Play(Sound);
			}
		}
	}
}
