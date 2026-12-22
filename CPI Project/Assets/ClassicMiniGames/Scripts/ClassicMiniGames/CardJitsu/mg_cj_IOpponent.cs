namespace CardJitsu
{
	public interface mg_cj_IOpponent
	{
		void BeginTurn(mg_cj_Fighter _self, mg_cj_Fighter _foe);

		void OnFoePicked(mg_cj_HandCard _card);

		bool TryGetPick(out mg_cj_HandCard _pick);
	}
}
