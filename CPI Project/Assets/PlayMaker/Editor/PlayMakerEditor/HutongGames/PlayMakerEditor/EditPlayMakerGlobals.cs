using HutongGames.PlayMaker;

namespace HutongGames.PlayMakerEditor
{
	public static class EditPlayMakerGlobals
	{
		public static void SetEventIsGlobal(FsmEvent fsmEvent, bool isGlobal)
		{
			if (fsmEvent == null)
			{
				return;
			}
			FsmEditor.RecordGlobalsUndo(Strings.Command_Edit_Event_Global_Setting);
			fsmEvent.IsGlobal = isGlobal;
			fsmEvent = FsmEvent.GetFsmEvent(fsmEvent.Name);
			fsmEvent.IsGlobal = isGlobal;
			FsmEditor.SaveGlobals();
			foreach (Fsm fsm in FsmEditor.FsmList)
			{
				FsmEvent[] events = fsm.Events;
				foreach (FsmEvent fsmEvent2 in events)
				{
					if (fsmEvent2.Name == fsmEvent.Name)
					{
						fsmEvent2.IsGlobal = isGlobal;
						FsmEditor.SetFsmDirty(fsm, errorCheck: true);
					}
				}
			}
			FsmEditor.RepaintAll();
		}
	}
}
