namespace CardJitsu
{
	public class mg_cj_WaterStack
	{
		public const int MAX_AMOUNT = 20;

		public readonly int Row;

		public readonly int Column;

		public mg_cj_EElement Element
		{
			get;
			private set;
		}

		public int Amount
		{
			get;
			private set;
		}

		public bool IsEmpty
		{
			get
			{
				return Amount <= 0;
			}
		}

		public mg_cj_WaterStack(int _row, int _column, mg_cj_EElement _element, int _amount)
		{
			Row = _row;
			Column = _column;
			Element = _element;
			Amount = _amount;
		}

		public void Change(int _amount)
		{
			Amount = System.Math.Max(0, System.Math.Min(MAX_AMOUNT, Amount + _amount));
		}
	}
}
