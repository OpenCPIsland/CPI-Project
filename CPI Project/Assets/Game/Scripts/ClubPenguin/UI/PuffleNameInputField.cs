using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ClubPenguin.UI
{
	public class PuffleNameInputField : InputField
	{
		private readonly Event processingEvent = new Event();

		private readonly Queue<char> typedCharacters = new Queue<char>();

		private Keyboard keyboard;

		protected override void OnEnable()
		{
			base.OnEnable();
			listenToKeyboard(Keyboard.current);
		}

		protected override void OnDisable()
		{
			listenToKeyboard(null);
			typedCharacters.Clear();
			base.OnDisable();
		}

		public override void OnUpdateSelected(BaseEventData eventData)
		{
			if (!isFocused)
			{
				return;
			}
			if (keyboard != Keyboard.current)
			{
				listenToKeyboard(Keyboard.current);
			}
			bool changed = false;
			while (Event.PopEvent(processingEvent))
			{
				if (processingEvent.rawType != EventType.KeyDown || isTypedCharacter(processingEvent))
				{
					continue;
				}
				changed = true;
				if (KeyPressed(processingEvent) == EditState.Finish)
				{
					typedCharacters.Clear();
					DeactivateInputField();
					break;
				}
			}
			while (typedCharacters.Count > 0)
			{
				changed = true;
				Append(typedCharacters.Dequeue());
			}
			if (changed)
			{
				UpdateLabel();
			}
			eventData.Use();
		}

		private void listenToKeyboard(Keyboard newKeyboard)
		{
			if (keyboard != null)
			{
				keyboard.onTextInput -= onTextInput;
			}
			keyboard = newKeyboard;
			if (keyboard != null)
			{
				keyboard.onTextInput += onTextInput;
			}
		}

		private void onTextInput(char character)
		{
			if (isFocused && !char.IsControl(character))
			{
				typedCharacters.Enqueue(character);
			}
		}

		private static bool isTypedCharacter(Event keyEvent)
		{
			bool shortcut = (keyEvent.modifiers & (EventModifiers.Control | EventModifiers.Command)) != 0;
			return !shortcut && keyEvent.character != '\0' && !char.IsControl(keyEvent.character);
		}
	}
}
