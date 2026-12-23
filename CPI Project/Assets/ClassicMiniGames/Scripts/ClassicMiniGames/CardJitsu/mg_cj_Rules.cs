using System.Collections.Generic;

namespace CardJitsu
{
	public static class mg_cj_Rules
	{
		public const int TIE = -1;

		private const int SET_SIZE = 3;

		public static bool Beats(mg_cj_EElement _first, mg_cj_EElement _second)
		{
			switch (_first)
			{
			case mg_cj_EElement.FIRE:
				return _second == mg_cj_EElement.SNOW;
			case mg_cj_EElement.WATER:
				return _second == mg_cj_EElement.FIRE;
			default:
				return _second == mg_cj_EElement.WATER;
			}
		}

		public static int GetWinner(mg_cj_EElement _first, int _firstValue, mg_cj_EElement _second, int _secondValue)
		{
			if (_first != _second)
			{
				return Beats(_first, _second) ? 0 : 1;
			}
			if (_firstValue == _secondValue)
			{
				return TIE;
			}
			return (_firstValue > _secondValue) ? 0 : 1;
		}

		public static List<mg_cj_HandCard> FindWinningSet(List<mg_cj_HandCard> _won)
		{
			for (int i = 0; i < _won.Count; i++)
			{
				for (int j = i + 1; j < _won.Count; j++)
				{
					for (int k = j + 1; k < _won.Count; k++)
					{
						if (IsWinningSet(_won[i].Card, _won[j].Card, _won[k].Card))
						{
							List<mg_cj_HandCard> list = new List<mg_cj_HandCard>(SET_SIZE);
							list.Add(_won[i]);
							list.Add(_won[j]);
							list.Add(_won[k]);
							return list;
						}
					}
				}
			}
			return null;
		}

		public static bool Completes(List<mg_cj_HandCard> _won, mg_cj_EElement _element, mg_cj_EColor _color)
		{
			for (int i = 0; i < _won.Count; i++)
			{
				for (int j = i + 1; j < _won.Count; j++)
				{
					mg_cj_Card card = _won[i].Card;
					mg_cj_Card card2 = _won[j].Card;
					if (IsWinningSet(card.Element, card.Color, card2.Element, card2.Color, _element, _color))
					{
						return true;
					}
				}
			}
			return false;
		}

		private static bool IsWinningSet(mg_cj_Card _a, mg_cj_Card _b, mg_cj_Card _c)
		{
			return IsWinningSet(_a.Element, _a.Color, _b.Element, _b.Color, _c.Element, _c.Color);
		}

		private static bool IsWinningSet(mg_cj_EElement _elementA, mg_cj_EColor _colorA, mg_cj_EElement _elementB, mg_cj_EColor _colorB, mg_cj_EElement _elementC, mg_cj_EColor _colorC)
		{
			if (_colorA == _colorB || _colorA == _colorC || _colorB == _colorC)
			{
				return false;
			}
			bool flag = _elementA == _elementB && _elementB == _elementC;
			bool flag2 = _elementA != _elementB && _elementA != _elementC && _elementB != _elementC;
			return flag || flag2;
		}
	}
}
