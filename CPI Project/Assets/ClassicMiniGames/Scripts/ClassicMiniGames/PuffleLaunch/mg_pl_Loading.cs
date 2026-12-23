namespace PuffleLaunch
{
	public class mg_pl_Loading : mg_pl_Page
	{
		public void Open(int _sky)
		{
			Open();
			Art.Find("waitscreen").GotoAndStop(_sky);
		}

		public void Fade()
		{
			Art.GotoAndStop("fade");
		}

		public override void OnClipEvent(mg_pl_Clip _clip, string _event)
		{
			if (_event == "remove")
			{
				Close();
			}
		}
	}
}
