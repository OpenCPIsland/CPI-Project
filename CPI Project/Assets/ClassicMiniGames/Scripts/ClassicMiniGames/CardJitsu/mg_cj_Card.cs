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

		public int Power;

		public string ArtSheet;

		public bool IsPower
		{
			get
			{
				return Power > 0;
			}
		}
	}
}
