namespace CardJitsu
{
	public class mg_cj_HandCard
	{
		public readonly int Uid;

		public readonly mg_cj_Card Card;

		public mg_cj_HandCard(int _uid, mg_cj_Card _card)
		{
			Uid = _uid;
			Card = _card;
		}
	}
}
