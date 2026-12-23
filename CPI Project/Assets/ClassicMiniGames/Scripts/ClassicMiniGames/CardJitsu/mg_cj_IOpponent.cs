namespace CardJitsu
{
	public interface mg_cj_IOpponent
	{
		void BeginTurn(mg_cj_Match _match, int _seat);

		void OnFoePicked(mg_cj_HandCard _card);

		bool TryGetPick(out mg_cj_HandCard _pick);
	}
}
