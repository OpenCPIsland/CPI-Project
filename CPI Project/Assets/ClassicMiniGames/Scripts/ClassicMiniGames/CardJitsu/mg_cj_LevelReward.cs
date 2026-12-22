using System.Collections.Generic;

namespace CardJitsu
{
	public class mg_cj_LevelReward
	{
		public int Xp;

		public int OldLevel;

		public int NewLevel;

		public int OldBelt;

		public int NewBelt;

		public readonly List<mg_cj_Card> Cards = new List<mg_cj_Card>();
	}
}
