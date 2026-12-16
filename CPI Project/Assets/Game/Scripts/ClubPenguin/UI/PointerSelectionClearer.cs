using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ClubPenguin.UI
{
	public class PointerSelectionClearer : MonoBehaviour
	{
		private static PointerSelectionClearer instance;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void resetStatics()
		{
			instance = null;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void createInstance()
		{
			if (instance != null)
			{
				return;
			}
			GameObject gameObject = new GameObject("PointerSelectionClearer");
			Object.DontDestroyOnLoad(gameObject);
			instance = gameObject.AddComponent<PointerSelectionClearer>();
		}

		private void OnDestroy()
		{
			if (instance == this)
			{
				instance = null;
			}
		}

		private void LateUpdate()
		{
			if (!wasPointerPressedThisFrame())
			{
				return;
			}
			EventSystem eventSystem = EventSystem.current;
			if (eventSystem == null || eventSystem.alreadySelecting)
			{
				return;
			}
			GameObject selected = eventSystem.currentSelectedGameObject;
			if (selected == null || keepsSelection(selected))
			{
				return;
			}
			eventSystem.SetSelectedGameObject(null);
		}

		private static bool wasPointerPressedThisFrame()
		{
			Mouse mouse = Mouse.current;
			if (mouse != null && (mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame || mouse.middleButton.wasPressedThisFrame))
			{
				return true;
			}
			Touchscreen touchscreen = Touchscreen.current;
			if (touchscreen != null)
			{
				for (int i = 0; i < touchscreen.touches.Count; i++)
				{
					if (touchscreen.touches[i].press.wasPressedThisFrame)
					{
						return true;
					}
				}
			}
			Pen pen = Pen.current;
			return pen != null && pen.tip.wasPressedThisFrame;
		}

		private static bool keepsSelection(GameObject selected)
		{
			return selected.GetComponent<TMP_InputField>() != null || selected.GetComponent<InputField>() != null || selected.GetComponent<TMP_Dropdown>() != null || selected.GetComponent<Dropdown>() != null;
		}
	}
}
