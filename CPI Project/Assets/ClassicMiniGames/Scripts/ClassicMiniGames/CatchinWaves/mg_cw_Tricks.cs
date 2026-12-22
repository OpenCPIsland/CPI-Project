namespace CatchinWaves
{
	internal sealed partial class mg_cw_Game
	{
		public const int TRICK_WAVE = 0;

		public const int TRICK_HANDSTAND = 1;

		public const int TRICK_SIT = 2;

		public const int TRICK_DANCE = 3;

		private const string TRICK_NONE = "none";

		private static readonly string[] TRICK_NAMES = new string[4] { "wave", "handstand", "sit", "dance" };

		private static readonly string[,] COMBO_NAMES = new string[4, 4]
		{
			{ null, "Wavestand", "Sitwave", "Wavedance" },
			{ "Wavestand", null, "Sitstand", "Handdance" },
			{ "Sitwave", "Sitstand", null, "Breakdance" },
			{ "Wavedance", "Handdance", "Breakdance", null }
		};

		private static readonly int[] TRICK_ORDER = new int[4] { TRICK_WAVE, TRICK_SIT, TRICK_HANDSTAND, TRICK_DANCE };

		private string m_trickType = TRICK_NONE;

		private string m_lastTrick = TRICK_NONE;

		private bool m_doingtrick;

		private bool m_doingAdvancedTrick;

		private bool m_canWeakTrick;

		private double m_basictrickpoints;

		private int m_totalspinjumps;

		private double m_totalwavestand;

		private double m_totalsitstand;

		private double m_totalhanddance;

		private double m_totalwavedance;

		private double m_totalbreakdance;

		private double m_totalsitwave;

		private void UpdateTricks()
		{
			foreach (int item in TRICK_ORDER)
			{
				if (Input.Trick(item) && StartTrick(item))
				{
					return;
				}
			}
			if (m_doingtrick && m_onwater && TrickEndsWhenReleased(m_trickType))
			{
				m_trickType += "end";
			}
		}

		private static bool TrickEndsWhenReleased(string _trick)
		{
			foreach (string text in TRICK_NAMES)
			{
				if (_trick == text || (text == TRICK_NAMES[TRICK_SIT] && _trick == "sitjump"))
				{
					return true;
				}
			}
			return false;
		}

		private bool StartTrick(int _trick)
		{
			string text = TRICK_NAMES[_trick];
			if (m_trickType == TRICK_NONE || m_trickType == text)
			{
				if (!CanStartTrick())
				{
					return true;
				}
				if (m_trickType == TRICK_NONE)
				{
					m_trickType = text + (m_onwater ? "start" : "jump");
				}
				return true;
			}
			for (int i = 0; i < TRICK_NAMES.Length; i++)
			{
				if (i == _trick)
				{
					continue;
				}
				string text2 = TRICK_NAMES[i];
				if (m_trickType == text2 + "end")
				{
					if (CanStartTrick())
					{
						m_doingAdvancedTrick = true;
						m_trickType = m_onwater ? ("start" + text2 + COMBO_NAMES[_trick, i]) : (text + "jump");
					}
					return true;
				}
				if (m_trickType == text2 + "jumpend")
				{
					if (CanStartTrick() && !m_onwater)
					{
						m_trickType = COMBO_NAMES[_trick, i].ToLowerInvariant() + "jump";
						m_lastTrick = text2 + "end";
					}
					return true;
				}
			}
			return false;
		}

		private bool CanStartTrick()
		{
			if (m_balance == 100.0)
			{
				m_doingtrick = true;
				return true;
			}
			m_balance -= 100.0;
			return false;
		}

		private void CountComboTricks()
		{
			switch (m_trickType)
			{
			case "wavestandjump":
			case "handstandWavestand":
			case "waveWavestand":
				m_totalwavestand += 1.0;
				break;
			case "sitstandjump":
			case "handstandSitstand":
			case "sitSitstand":
				m_totalsitstand += 1.0;
				break;
			case "handdancejump":
			case "handstandHanddance":
			case "danceHanddance":
				m_totalhanddance += 1.0;
				break;
			case "wavedancejump":
			case "waveWavedance":
			case "danceWavedance":
				m_totalwavedance += 1.0;
				break;
			case "breakdancejump":
			case "danceBreakdance":
			case "sitBreakdance":
				m_totalbreakdance += 1.0;
				break;
			case "sitwavejump":
			case "waveSitwave":
			case "sitSitwave":
				m_totalsitwave += 1.0;
				break;
			}
		}

		private void CreditCombo(string _trick)
		{
			if (_trick.EndsWith("Wavestand"))
			{
				m_totalwavestand += 5.0;
			}
			else if (_trick.EndsWith("Sitstand"))
			{
				m_totalsitstand += 5.0;
			}
			else if (_trick.EndsWith("Handdance"))
			{
				m_totalhanddance += 5.0;
			}
			else if (_trick.EndsWith("Wavedance"))
			{
				m_totalwavedance += 5.0;
			}
			else if (_trick.EndsWith("Breakdance"))
			{
				m_totalbreakdance += 5.0;
			}
			else if (_trick.EndsWith("Sitwave"))
			{
				m_totalsitwave += 5.0;
			}
		}

		private void TrickLanded(string _trick, bool _combo)
		{
			m_trickType = _trick;
			if (!m_canWeakTrick)
			{
				return;
			}
			int num = _combo ? 20 : 10;
			mg_cw_Clip mg_cw_Clip = MyGame.Attach(Sym("weakpopuppoints"), "popup", DEPTH_POPUP);
			SetPathText(mg_cw_Clip, "pointsContainer_mc.points_tf", num.ToString());
			mg_cw_Clip.SetPosition(m_player.X, m_player.Y - 60.0);
			AddStylePoints(num);
			if (_combo && PlayStyle == STYLE_COMPETITION)
			{
				CreditCombo(_trick);
			}
		}

		private void TrickBack(string _trick)
		{
			m_trickType = _trick;
			m_doingAdvancedTrick = false;
		}

		private void TrickOver()
		{
			m_trickType = TRICK_NONE;
			m_doingtrick = false;
		}

		private void SpinJump(string _trick)
		{
			m_trickType = _trick;
			m_totalspinjumps++;
		}

		private void ComboSpinJump()
		{
			m_doingAdvancedTrick = true;
			m_totalspinjumps++;
		}

		private void TrickOnWater(string _trick)
		{
			if (m_onwater)
			{
				m_trickType = _trick;
			}
		}

		private void TrickNotGrinding(string _trick)
		{
			if (!m_grinding)
			{
				m_trickType = _trick;
			}
		}

		private void RepeatWhileHeld(mg_cw_Clip _clip, int _trick)
		{
			if (Input.Trick(_trick))
			{
				_clip.GotoAndPlay(1);
			}
		}

		private bool TrickFrame(mg_cw_Clip _clip, int _key)
		{
			switch (_key)
			{
			case 521027:
			case 554007:
			case 574005:
				RepeatWhileHeld(_clip, TRICK_HANDSTAND);
				break;
			case 542022:
			case 554016:
			case 584018:
				TrickBack("dance");
				break;
			case 583005:
				TrickLanded("danceBreakdance", true);
				break;
			case 564005:
				TrickLanded("handstandSitstand", true);
				break;
			case 526027:
			case 542018:
			case 594009:
				RepeatWhileHeld(_clip, TRICK_WAVE);
				break;
			case 526031:
			case 550010:
			case 565010:
				TrickBack("handstand");
				break;
			case 574010:
			case 580018:
			case 594012:
				TrickBack("sit");
				break;
			case 538017:
			case 550007:
			case 580013:
				RepeatWhileHeld(_clip, TRICK_DANCE);
				break;
			case 527007:
			case 543007:
			case 555007:
			case 585007:
			case 595007:
				ComboSpinJump();
				break;
			case 543008:
			case 555008:
			case 585008:
			case 595008:
				TrickOnWater(m_lastTrick);
				break;
			case 498009:
				TrickNotGrinding("handstand");
				break;
			case 532007:
				TrickLanded("waveWavedance", true);
				break;
			case 368006:
			case 454007:
			case 493008:
			case 512004:
				TrickOver();
				break;
			case 525004:
				TrickLanded("handstandWavestand", true);
				break;
			case 243001:
			case 367001:
			case 453001:
			case 492001:
			case 511001:
				m_doingAdvancedTrick = false;
				break;
			case 377009:
				TrickNotGrinding("wave");
				break;
			case 521032:
			case 538022:
			case 587019:
				TrickBack("wave");
				break;
			case 565007:
			case 584013:
			case 587009:
				RepeatWhileHeld(_clip, TRICK_SIT);
				break;
			case 477007:
				SpinJump("sitjumpend");
				break;
			case 477008:
				TrickOnWater("sitend");
				break;
			case 593004:
				TrickLanded("sitSitwave", true);
				break;
			case 366006:
				TrickLanded("wave", false);
				break;
			case 586011:
				TrickLanded("waveSitwave", true);
				break;
			case 515007:
				SpinJump("dancejumpend");
				break;
			case 515008:
				TrickOnWater("danceend");
				break;
			case 516008:
				TrickLanded("waveWavestand", true);
				break;
			case 491008:
				TrickLanded("handstand", false);
				break;
			case 509007:
				SpinJump("handstandjumpend");
				break;
			case 509008:
			case 527008:
				TrickOnWater("handstandend");
				break;
			case 510004:
				TrickLanded("dance", false);
				break;
			case 548010:
				TrickLanded("handstandHanddance", true);
				break;
			case 452007:
				TrickLanded("sit", false);
				break;
			case 461009:
				TrickNotGrinding("sit");
				break;
			case 573007:
				TrickLanded("sitSitstand", true);
				break;
			case 575005:
				TrickLanded("sitBreakdance", true);
				break;
			case 513009:
				TrickNotGrinding("dance");
				break;
			case 541007:
				TrickLanded("danceWavedance", true);
				break;
			case 423007:
				SpinJump("wavejumpend");
				break;
			case 423008:
				TrickOnWater("waveend");
				break;
			case 553010:
				TrickLanded("danceHanddance", true);
				break;
			default:
				return false;
			}
			return true;
		}
	}
}
