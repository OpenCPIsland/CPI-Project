using System;

namespace CardJitsu
{
	[Serializable]
	public class mg_cj_Card
	{
		public int Id;

		public string Name;

		public mg_cj_EElement Element;

		public mg_cj_EColor Color;

		public int Value;

		public mg_cj_EPower Power;

		public string Battle;

		public string ArtSheet;

		public bool IsPower
		{
			get
			{
				return Power != mg_cj_EPower.NONE;
			}
		}
	}
}
