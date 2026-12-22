namespace AquaGrabber
{
	internal sealed class mg_ag_Part
	{
		public int PartN;

		public int Kind;

		public string DisplayTxt = string.Empty;

		public int Appraise;

		public double Gravity;

		public bool Pickup;

		public bool Collected;

		public bool PauseMode;

		public bool Popped;

		public bool Hidden;

		public bool LockedCam;

		public bool InSafe;

		public bool Collision;

		public double MotionX;

		public double MotionY;

		public double OffsetX;

		public double OffsetY;

		public bool HasCurrentMX;

		public double CurrentMX;

		public bool HasLastMX;

		public double LastMX;

		public string Definition = string.Empty;

		public bool Activated;

		public bool TrapSet;

		public bool Removed;
	}

	internal sealed class mg_ag_Emitter
	{
		public bool BubbleEffect;

		public int BubblesRemain;
	}

	internal sealed class mg_ag_TileRef
	{
		public int Link = 1;

		public bool IsActive;

		public mg_ag_Clip Tile;

		public mg_ag_Clip Mc
		{
			get
			{
				return (Tile != null && !Tile.Removed) ? Tile : null;
			}
		}
	}

	internal sealed class mg_ag_Bubble
	{
		public double SpeedX;

		public double SpeedY;

		public double Friction = 1.0;

		public bool HitAble = true;

		public bool Timing;

		public int CurrentTime;

		public int Timeout1 = -1;

		public int Timeout2 = -1;

		public int PopTime = -1;

		public double Direction1;

		public double Direction2;

		public int Thread;

		public double Air;

		public int Hp = 2;

		public bool FromPuffle;

		public bool Tiny;
	}
}
