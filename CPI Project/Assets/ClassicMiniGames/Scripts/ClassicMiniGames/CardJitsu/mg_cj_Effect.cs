namespace CardJitsu
{
	public class mg_cj_Effect
	{
		public readonly mg_cj_EPower Power;

		public readonly int Owner;

		public readonly int Receiver;

		public mg_cj_HandCard Discarded;

		public mg_cj_Effect(mg_cj_EPower _power, int _owner, int _receiver)
		{
			Power = _power;
			Owner = _owner;
			Receiver = _receiver;
		}
	}
}
