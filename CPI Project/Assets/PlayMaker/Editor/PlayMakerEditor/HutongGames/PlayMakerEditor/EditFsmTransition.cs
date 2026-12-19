using HutongGames.PlayMaker;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public static class EditFsmTransition
	{
		public static void SetEvent(this FsmTransition transition, FsmEvent fsmEvent)
		{
			if (transition != null)
			{
				transition.FsmEvent = new FsmEvent(fsmEvent);
			}
		}

		public static void SetColorIndex(this FsmTransition transition, int colorIndex)
		{
			if (transition != null)
			{
				colorIndex = Mathf.Clamp(colorIndex, 0, PlayMakerPrefs.Colors.Length - 1);
				transition.ColorIndex = colorIndex;
			}
		}
	}
}
