namespace PuffleLaunch
{
	public class mg_pl_Cutscene : mg_pl_Page
	{
		private string PuffleLabel
		{
			get
			{
				return base.Screen.Puffle.ToString().ToLowerInvariant();
			}
		}

		public override void Open()
		{
			base.Open();
			Art.Find("cannon.puffle").GotoAndStop(PuffleLabel);
			Art.Find("cannon.cannon").GotoAndStop(base.Progress.HasEpicCannon ? "super" : "normal");
		}

		public override void OnClipEvent(mg_pl_Clip _clip, string _event)
		{
			if (_event == "blur")
			{
				_clip.Child("blur").GotoAndStop(PuffleLabel);
			}
			else if (_event == "cutsceneEnd")
			{
				base.Screen.OpenLevelSelect(0, null);
			}
		}
	}
}
