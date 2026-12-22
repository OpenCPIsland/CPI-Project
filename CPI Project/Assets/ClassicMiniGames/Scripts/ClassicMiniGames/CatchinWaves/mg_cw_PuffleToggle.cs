namespace CatchinWaves
{
	internal sealed class mg_cw_PuffleToggle
	{
		private const int LABEL_TEXT = 1473;

		private const int PLATE = 1453;

		private const double PLATE_X = -270.0;

		private const double PLATE_Y = 186.1;

		private readonly mg_cw_Clip m_root;

		private readonly mg_cw_Clip m_puffle;

		private readonly mg_cw_Clip m_label;

		public readonly mg_cw_Clip Button;

		public mg_cw_PuffleToggle(mg_cw_Clip _title, mg_cw_Lib _lib)
		{
			m_root = _title.CreateEmpty("puffletoggle", 1);
			m_root.SetPosition(PLATE_X, PLATE_Y);
			Button = m_root.Attach(_lib.Sym(PLATE), "plate", 0);
			Button.Stop();
			m_puffle = m_root.Attach(_lib.Sym("puffle"), "puffle", 1);
			m_puffle.GotoAndStop("normal");
			m_puffle.SetPosition(4.0, 20.0);
			m_puffle.SetScale(80.0);
			m_label = m_root.AddText(_lib, LABEL_TEXT, "label", 2, string.Empty);
			m_label.SetScale(62.0);
			m_label.SetPosition(34.0, 13.5);
		}

		public void Show(bool _on, string _text)
		{
			m_puffle.Alpha = _on ? 100.0 : 35.0;
			m_label.SetText(_text);
		}

		public void Remove()
		{
			m_root.Remove();
		}
	}
}
