namespace CatchinWaves
{
	internal sealed class mg_cw_PuffleToggle
	{
		private readonly mg_cw_Clip m_root;

		private readonly mg_cw_Clip m_puffle;

		private readonly mg_cw_Clip m_label;

		public readonly mg_cw_Clip Button;

		public mg_cw_PuffleToggle(mg_cw_Clip _root)
		{
			m_root = _root;
			Button = m_root.Child("plate");
			m_puffle = m_root.Child("puffle");
			m_puffle.GotoAndStop("normal");
			m_label = m_root.Child("label");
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
