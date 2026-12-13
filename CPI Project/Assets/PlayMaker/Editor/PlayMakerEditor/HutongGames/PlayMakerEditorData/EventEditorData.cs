using System.Collections.Generic;
using HutongGames.PlayMaker;
using HutongGames.PlayMakerEditor;

namespace HutongGames.PlayMakerEditorData
{
	public class EventEditorData
	{
		private static bool systemEventPropertiesInitialized;

		private static readonly Dictionary<string, string> systemEventTooltips = new Dictionary<string, string>();

		public static string GetEventTooltip(FsmEvent fsmEvent)
		{
			if (fsmEvent == null)
			{
				return null;
			}
			InitSystemEventProperties();
			systemEventTooltips.TryGetValue(fsmEvent.Name, out var value);
			return value;
		}

		private static void InitSystemEventProperties()
		{
			if (!systemEventPropertiesInitialized && FsmEvent.CollisionEnter != null)
			{
				systemEventPropertiesInitialized = true;
				systemEventTooltips.Clear();
				AddLookup(FsmEvent.Disable, "Sent when the PlayMakerFSM component is disabled. Also sent when the GameObject is destroyed.");
				AddLookup(FsmEvent.BecameVisible, "Sent when the renderer became visible by any camera. NOTE: This includes the Scene View camera!");
				AddLookup(FsmEvent.BecameInvisible, "Sent when the renderer is no longer visible by any camera. NOTE: This includes the Scene View camera!");
				AddLookup(FsmEvent.CollisionEnter, Strings.Tooltip_Collision_Enter);
				AddLookup(FsmEvent.CollisionExit, Strings.Tooltip_Collision_Exit);
				AddLookup(FsmEvent.CollisionStay, Strings.Tooltip_Collision_Stay);
				AddLookup(FsmEvent.TriggerEnter, Strings.Tooltip_Trigger_Enter);
				AddLookup(FsmEvent.TriggerExit, Strings.Tooltip_Trigger_Exit);
				AddLookup(FsmEvent.TriggerStay, Strings.Tooltip_Trigger_Stay);
				AddLookup(FsmEvent.ControllerColliderHit, Strings.Tooltip_Controller_Collider_Hit);
				AddLookup(FsmEvent.CollisionEnter2D, Strings.Tooltip_Collision_Enter_2D);
				AddLookup(FsmEvent.CollisionExit2D, Strings.Tooltip_Collision_Exit_2D);
				AddLookup(FsmEvent.CollisionStay2D, Strings.Tooltip_Collision_Stay_2D);
				AddLookup(FsmEvent.TriggerEnter2D, Strings.Tooltip_Trigger_Enter_2D);
				AddLookup(FsmEvent.TriggerExit2D, Strings.Tooltip_Trigger_Exit_2D);
				AddLookup(FsmEvent.TriggerStay2D, Strings.Tooltip_Trigger_Stay_2D);
				AddLookup(FsmEvent.ParticleCollision, Strings.Tooltip_Particle_Collision);
				AddLookup(FsmEvent.JointBreak, Strings.Tooltip_Joint_Break);
				AddLookup(FsmEvent.JointBreak2D, Strings.Tooltip_Joint_Break_2D);
				AddLookup(FsmEvent.MouseDown, Strings.Tooltip_Mouse_Down);
				AddLookup(FsmEvent.MouseDrag, Strings.Tooltip_Mouse_Drag);
				AddLookup(FsmEvent.MouseEnter, Strings.Tooltip_Mouse_Enter);
				AddLookup(FsmEvent.MouseExit, Strings.Tooltip_Mouse_Exit);
				AddLookup(FsmEvent.MouseOver, Strings.Tooltip_Mouse_Over);
				AddLookup(FsmEvent.MouseUp, Strings.Tooltip_Mouse_Up);
				AddLookup(FsmEvent.MouseUpAsButton, Strings.Tooltip_Mouse_Up_As_Button);
				AddLookup(FsmEvent.ApplicationFocus, Strings.Tooltip_Application_Focus);
				AddLookup(FsmEvent.ApplicationPause, Strings.Tooltip_Application_Pause);
				AddLookup(FsmEvent.ApplicationQuit, Strings.Tooltip_Application_Quit);
				AddLookup(FsmEvent.UiClick, Strings.Tooltip_UI_Click);
				AddLookup(FsmEvent.UiBeginDrag, Strings.Tooltip_UI_Begin_Drag);
				AddLookup(FsmEvent.UiDrag, Strings.Tooltip_UI_Drag);
				AddLookup(FsmEvent.UiEndDrag, Strings.Tooltip_UI_End_Drag);
				AddLookup(FsmEvent.UiDrop, Strings.Tooltip_UI_Drop);
				AddLookup(FsmEvent.UiPointerUp, Strings.Tooltip_UI_Pointer_Up);
				AddLookup(FsmEvent.UiPointerClick, Strings.Tooltip_UI_Pointer_Click);
				AddLookup(FsmEvent.UiPointerDown, Strings.Tooltip_UI_Pointer_Down);
				AddLookup(FsmEvent.UiPointerEnter, Strings.Tooltip_UI_Pointer_Enter);
				AddLookup(FsmEvent.UiPointerExit, Strings.Tooltip_UI_Pointer_Exit);
				AddLookup(FsmEvent.UiBoolValueChanged, Strings.Tooltip_UI_Bool_Value_Changed);
				AddLookup(FsmEvent.UiFloatValueChanged, Strings.Tooltip_UI_Float_Value_Changed);
				AddLookup(FsmEvent.UiIntValueChanged, Strings.Tooltip_UI_Int_Value_Changed);
				AddLookup(FsmEvent.UiVector2ValueChanged, Strings.Tooltip_UI_Vector2_Value_Changed);
				AddLookup(FsmEvent.UiEndEdit, Strings.Tooltip_UI_End_Edit);
			}
		}

		private static void AddLookup(FsmEvent fsmEvent, string tooltip)
		{
			if (fsmEvent != null)
			{
				systemEventTooltips.Add(fsmEvent.Name, tooltip);
			}
		}
	}
}
