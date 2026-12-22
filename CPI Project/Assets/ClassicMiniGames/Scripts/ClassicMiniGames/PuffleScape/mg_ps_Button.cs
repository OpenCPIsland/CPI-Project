using MinigameFramework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PuffleScape
{
	[RequireComponent(typeof(Button))]
	public class mg_ps_Button : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
	{
		public bool HoverSound;

		private Button m_button;

		public Button Button
		{
			get
			{
				if (m_button == null)
				{
					m_button = GetComponent<Button>();
				}
				return m_button;
			}
		}

		public void OnPointerEnter(PointerEventData _eventData)
		{
			if (HoverSound)
			{
				Play(mg_ps_ESound.Hover);
			}
		}

		public void OnPointerClick(PointerEventData _eventData)
		{
			Play(mg_ps_ESound.Click);
		}

		private void Play(mg_ps_ESound _sound)
		{
			mg_PuffleScape active = MinigameManager.GetActive<mg_PuffleScape>();
			if (active != null && active.Audio != null && Button.interactable)
			{
				active.Audio.Play(_sound);
			}
		}
	}
}
