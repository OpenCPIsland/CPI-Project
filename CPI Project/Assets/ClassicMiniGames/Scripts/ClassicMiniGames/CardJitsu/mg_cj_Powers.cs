namespace CardJitsu
{
	public static class mg_cj_Powers
	{
		public const int BONUS = 2;

		public const int NOTHING = -1;

		public static bool IsChange(mg_cj_EPower _power)
		{
			return _power >= mg_cj_EPower.WATER_TO_FIRE && _power <= mg_cj_EPower.FIRE_TO_SNOW;
		}

		public static bool IsDiscard(mg_cj_EPower _power)
		{
			return _power >= mg_cj_EPower.DISCARD_SNOW && _power <= mg_cj_EPower.DISCARD_PURPLE;
		}

		public static bool IsBlock(mg_cj_EPower _power)
		{
			return _power >= mg_cj_EPower.BLOCK_SNOW && _power <= mg_cj_EPower.BLOCK_WATER;
		}

		public static bool IsBonus(mg_cj_EPower _power)
		{
			return _power == mg_cj_EPower.RAISE_OWN_CARD || _power == mg_cj_EPower.LOWER_FOE_CARD;
		}

		public static bool WorksWhenPlayed(mg_cj_EPower _power)
		{
			return _power == mg_cj_EPower.LOW_WINS_TIES || IsChange(_power);
		}

		public static mg_cj_EElement Change(mg_cj_EPower _power, mg_cj_EElement _element)
		{
			switch (_power)
			{
			case mg_cj_EPower.WATER_TO_FIRE:
				return (_element == mg_cj_EElement.WATER) ? mg_cj_EElement.FIRE : _element;
			case mg_cj_EPower.SNOW_TO_WATER:
				return (_element == mg_cj_EElement.SNOW) ? mg_cj_EElement.WATER : _element;
			case mg_cj_EPower.FIRE_TO_SNOW:
				return (_element == mg_cj_EElement.FIRE) ? mg_cj_EElement.SNOW : _element;
			default:
				return _element;
			}
		}

		public static int GetBlocked(mg_cj_EPower _power)
		{
			switch (_power)
			{
			case mg_cj_EPower.BLOCK_SNOW:
				return (int)mg_cj_EElement.SNOW;
			case mg_cj_EPower.BLOCK_FIRE:
				return (int)mg_cj_EElement.FIRE;
			case mg_cj_EPower.BLOCK_WATER:
				return (int)mg_cj_EElement.WATER;
			default:
				return NOTHING;
			}
		}

		public static mg_cj_HandCard FindDiscard(mg_cj_EPower _power, mg_cj_Fighter _fighter)
		{
			return _fighter.Won.FindLast((mg_cj_HandCard card) => Discards(_power, card.Card));
		}

		private static bool Discards(mg_cj_EPower _power, mg_cj_Card _card)
		{
			switch (_power)
			{
			case mg_cj_EPower.DISCARD_SNOW:
				return _card.Element == mg_cj_EElement.SNOW;
			case mg_cj_EPower.DISCARD_WATER:
				return _card.Element == mg_cj_EElement.WATER;
			case mg_cj_EPower.DISCARD_FIRE:
				return _card.Element == mg_cj_EElement.FIRE;
			case mg_cj_EPower.DISCARD_RED:
				return _card.Color == mg_cj_EColor.RED;
			case mg_cj_EPower.DISCARD_BLUE:
				return _card.Color == mg_cj_EColor.BLUE;
			case mg_cj_EPower.DISCARD_GREEN:
				return _card.Color == mg_cj_EColor.GREEN;
			case mg_cj_EPower.DISCARD_YELLOW:
				return _card.Color == mg_cj_EColor.YELLOW;
			case mg_cj_EPower.DISCARD_ORANGE:
				return _card.Color == mg_cj_EColor.ORANGE;
			case mg_cj_EPower.DISCARD_PURPLE:
				return _card.Color == mg_cj_EColor.PURPLE;
			default:
				return false;
			}
		}
	}
}
