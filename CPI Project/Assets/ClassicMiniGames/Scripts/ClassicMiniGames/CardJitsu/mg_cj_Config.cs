using System;
using UnityEngine;

namespace CardJitsu
{
	public class mg_cj_Config : ScriptableObject
	{
		[Serializable]
		public class Belt
		{
			public string Token;

			public int Level;

			public bool AllCards;

			public Color Color;
		}

		[Serializable]
		public class Skill
		{
			[Range(0f, 1f)]
			public float ThinkChance;

			[Range(0f, 1f)]
			public float ReadChance;

			[Range(0f, 1f)]
			public float MistakeChance;

			public int MaxCardValue;

			[Range(0f, 1f)]
			public float PowerCardChance;
		}

		[Header("Match")]
		public int HandSize = 5;

		public int TurnSeconds = 20;

		[Header("Coins")]
		public int CoinsWin = 15;

		public int CoinsLoss = 5;

		[Header("XP and levels")]
		public int XpWin = 15;

		public int XpLoss = 3;

		public int XpDaily = 5;

		public int FirstLevelXp = 50;

		public int XpAddedPerLevel = 10;

		public int DoubleDayMultiplier = 2;

		[Header("Card-Jitsu Fire")]
		public int FireEnergy = 6;

		public int FireBoardSeconds = 20;

		public int FireBattleSeconds = 20;

		public int FireWinXpMultiplier = 2;

		public int FireLossXpMultiplier = 2;

		[Range(0f, 1f)]
		public float FireSenseiMistakes = 0.2f;

		public int FireSenseiExtraValue = 2;

		[Header("Card-Jitsu Water")]
		public int WaterStartSeconds = 5;

		public float WaterRowSeconds = 7f;

		public float WaterCardSeconds = 2f;

		public int WaterPowerValue = 9;

		public int WaterPowerAmount = 4;

		public int WaterWinXpMultiplier = 2;

		public int WaterLossXpMultiplier = 2;

		public float WaterSenseiFirstSeconds = 2.6f;

		public float WaterSenseiLastSeconds = 2.7f;

		[Range(0f, 1f)]
		public float WaterSenseiMistakes = 0.2f;

		[Header("Cards for each level")]
		public int CardsPerLevel = 3;

		public int MaxPowerCardsPerLevel = 1;

		[Header("Belts")]
		public Belt[] Belts;

		[Header("Sensei")]
		public int SenseiMaxLevel = 42;

		public Skill SenseiEasiest;

		public Skill SenseiHardest;

		public Color SenseiColor;

		public int GetLevel(int _xp)
		{
			int num = 1;
			int num2 = Mathf.Max(1, FirstLevelXp);
			while (_xp >= num2)
			{
				_xp -= num2;
				num2 += Mathf.Max(0, XpAddedPerLevel);
				num++;
			}
			return num;
		}

		public int GetXpForLevel(int _level)
		{
			int num = Mathf.Max(0, _level - 1);
			return num * Mathf.Max(1, FirstLevelXp) + num * (num - 1) / 2 * Mathf.Max(0, XpAddedPerLevel);
		}

		public Skill GetFireSenseiSkill(int _level)
		{
			Skill skill = GetSenseiSkill(_level);
			skill.MistakeChance *= FireSenseiMistakes;
			skill.MaxCardValue += FireSenseiExtraValue;
			return skill;
		}

		public Skill GetWaterSenseiSkill(int _level)
		{
			Skill skill = GetSenseiSkill(_level);
			skill.MistakeChance *= WaterSenseiMistakes;
			return skill;
		}

		public float GetWaterSenseiSeconds(int _level)
		{
			return Mathf.Lerp(WaterSenseiFirstSeconds, WaterSenseiLastSeconds, GetSenseiProgress(_level));
		}

		public int GetWinMultiplier(mg_cj_EMode _mode)
		{
			switch (_mode)
			{
			case mg_cj_EMode.FIRE:
				return FireWinXpMultiplier;
			case mg_cj_EMode.WATER:
				return WaterWinXpMultiplier;
			default:
				return 1;
			}
		}

		public int GetLossMultiplier(mg_cj_EMode _mode)
		{
			switch (_mode)
			{
			case mg_cj_EMode.FIRE:
				return FireLossXpMultiplier;
			case mg_cj_EMode.WATER:
				return WaterLossXpMultiplier;
			default:
				return 1;
			}
		}

		public int GetMatchXp(bool _won, bool _doubleXp, mg_cj_EMode _mode)
		{
			return (_won ? (XpWin * GetWinMultiplier(_mode)) : (XpLoss * GetLossMultiplier(_mode))) * (_doubleXp ? DoubleDayMultiplier : 1);
		}

		public int GetBelt(int _level, bool _hasAllCards)
		{
			int result = 0;
			for (int i = 0; i < Belts.Length; i++)
			{
				if (Belts[i].AllCards ? _hasAllCards : (_level >= Belts[i].Level))
				{
					result = i + 1;
				}
			}
			return result;
		}

		private float GetSenseiProgress(int _level)
		{
			return Mathf.Clamp01((_level - 1f) / Mathf.Max(1, SenseiMaxLevel - 1));
		}

		public Skill GetSenseiSkill(int _level)
		{
			float t = GetSenseiProgress(_level);
			Skill skill = new Skill();
			skill.ThinkChance = Mathf.Lerp(SenseiEasiest.ThinkChance, SenseiHardest.ThinkChance, t);
			skill.ReadChance = Mathf.Lerp(SenseiEasiest.ReadChance, SenseiHardest.ReadChance, t);
			skill.MistakeChance = Mathf.Lerp(SenseiEasiest.MistakeChance, SenseiHardest.MistakeChance, t);
			skill.MaxCardValue = Mathf.RoundToInt(Mathf.Lerp(SenseiEasiest.MaxCardValue, SenseiHardest.MaxCardValue, t));
			skill.PowerCardChance = Mathf.Lerp(SenseiEasiest.PowerCardChance, SenseiHardest.PowerCardChance, t);
			return skill;
		}
	}
}
