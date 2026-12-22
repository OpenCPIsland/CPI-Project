using System.Collections.Generic;

namespace ThinIce
{
	internal static class mg_ti_TextTable
	{
		public const char UPPER = '^';

		public const char JOIN = '+';

		public static readonly Dictionary<int, string> TOKENS = new Dictionary<int, string>
		{
			{ 134, "^menu_start" },
			{ 139, "^menu_play" },
			{ 141, "^menu_next" },
			{ 152, "^menu_back" },
			{ 176, "^menu_reset" },
			{ 205, "^menu_continue" },
			{ 287, "^menu_getcoins" },
			{ 171, "^ingame_level" },
			{ 178, "^ingame_solved" },
			{ 179, "^ingame_points" },
			{ 144, "help_meltice+help_melted+help_solve" },
			{ 154, "help_gotoexit" },
			{ 155, "help_arrowkeys" },
			{ 158, "help_bonuspoints" },
			{ 162, "help_firsttry+help_coinbags" },
			{ 184, "endscreen_solved" },
			{ 185, "endscreen_firsttry" },
			{ 186, "endscreen_collected" },
			{ 187, "endscreen_totalpoints" },
			{ 188, "endscreen_coinsearned" },
			{ 189, "endscreen_quickbonus" },
			{ 190, "endscreen_melted" },
			{ 191, "endscreen_tiles" },
			{ 192, "ingame_points" }
		};
	}
}
