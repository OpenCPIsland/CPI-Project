using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PuffleScape
{
	public class mg_ps_PuffleButton : MonoBehaviour, IPointerEnterHandler
	{
		private const string EXCITED = "Excited";

		private const string PRESSED = "Pressed";

		public string PuffleName;

		public Button Button;

		public Animator Animator;

		public void OnPointerEnter(PointerEventData _eventData)
		{
			if (Button.interactable)
			{
				Animator.Play(EXCITED, 0, 0f);
			}
		}

		public void Press()
		{
			Animator.Play(PRESSED, 0, 0f);
		}
	}
}
