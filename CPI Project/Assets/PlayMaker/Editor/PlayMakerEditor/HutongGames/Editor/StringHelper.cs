using System;
using System.ComponentModel;
using System.Globalization;
using System.Text.RegularExpressions;

namespace HutongGames.Editor
{
	[Localizable(false)]
	public static class StringHelper
	{
		public enum NamingConvention
		{
			None,
			CamelCase,
			TitleCase
		}

		public static string EnforceNamingConvention(string s, NamingConvention namingConvention)
		{
			return namingConvention switch
			{
				NamingConvention.None => s, 
				NamingConvention.CamelCase => s.ToCamelCase(), 
				NamingConvention.TitleCase => s.ToTitleCase(), 
				_ => throw new ArgumentOutOfRangeException("namingConvention", namingConvention, null), 
			};
		}

		public static string ToCamelCase(this string s)
		{
			string text = s.ToTitleCase();
			if (text.Length == 0)
			{
				return "";
			}
			return char.ToLower(text[0]) + text.Substring(1);
		}

		public static string ToTitleCase(this string s)
		{
			return new CultureInfo("en-US", useUserOverride: false).TextInfo.ToTitleCase(s.Trim()).Replace(" ", "").Replace("_", "");
		}

		public static string TrimAndLower(this string input)
		{
			return input.Trim().ToLower();
		}

		public static string ToUrl(string str)
		{
			return str.Replace(" ", "-").ToLower();
		}

		public static string ToHyphenCase(string str)
		{
			return Regex.Replace(str, "([a-z])([A-Z])", "$1-$2").ToLower();
		}
	}
}
