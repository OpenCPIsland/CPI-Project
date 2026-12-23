namespace PuffleLaunch
{
	public class mg_pl_LevelRecord
	{
		public int Total;

		public int PuffleOs;

		public int Seconds = mg_pl_Constants.NO_TIME;

		public bool IsCompleted;

		public bool IsTurboDone;

		public bool IsMastered
		{
			get
			{
				return PuffleOs >= Total;
			}
		}

		public mg_pl_ERanking Ranking
		{
			get
			{
				if (IsTurboDone)
				{
					return mg_pl_ERanking.TURBO;
				}
				if (PuffleOs == 0)
				{
					return mg_pl_ERanking.EMPTY;
				}
				if (IsMastered)
				{
					return mg_pl_ERanking.GOLD;
				}
				return (PuffleOs * 2 >= Total) ? mg_pl_ERanking.SILVER : mg_pl_ERanking.NORMAL;
			}
		}
	}
}
