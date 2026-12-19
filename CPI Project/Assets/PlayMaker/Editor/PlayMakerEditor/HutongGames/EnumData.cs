using System;

namespace HutongGames
{
	internal struct EnumData
	{
		public Enum[] values;

		public int[] flagValues;

		public string[] displayNames;

		public string[] tooltip;

		public bool flags;

		public Type underlyingType;

		public bool unsigned;

		public bool serializable;
	}
}
