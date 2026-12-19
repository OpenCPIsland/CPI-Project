#if !UNITY_WEBGL
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Unity.Scripting.LifecycleManagement;

namespace ClubPenguin.Net.Lan
{
	[AutoStaticsCleanup]
	public static partial class LanAccess
	{
		private const int MaxFailures = 10;

		private const long BlockMs = 5L * 60L * 1000L;

		private sealed class Failures
		{
			public int Count;

			public long BlockedUntil;
		}

		[NoAutoStaticsCleanup]
		private static readonly object gate = new object();

		private static readonly Dictionary<string, Failures> failures = new Dictionary<string, Failures>();

		private static volatile string password = "";

		public static string Password
		{
			get
			{
				return password;
			}
			set
			{
				password = value ?? "";
			}
		}

		public static bool Allow(string address, string sessionToken, string given)
		{
			string expected = password;
			bool loopback = LanServer.IsLoopback(address);
			string key = address ?? "";
			long now = System.DateTime.UtcNow.Ticks / System.TimeSpan.TicksPerMillisecond;
			lock (gate)
			{
				Failures entry;
				if (!loopback && failures.TryGetValue(key, out entry) && entry.BlockedUntil > now)
				{
					return false;
				}
				if (expected.Length == 0 || Matches(expected, sessionToken, given))
				{
					failures.Remove(key);
					return true;
				}
				if (!loopback)
				{
					if (!failures.TryGetValue(key, out entry))
					{
						entry = new Failures();
						failures[key] = entry;
					}
					entry.Count++;
					if (entry.Count >= MaxFailures)
					{
						entry.Count = 0;
						entry.BlockedUntil = now + BlockMs;
					}
				}
				return false;
			}
		}

		private static bool Matches(string expected, string sessionToken, string given)
		{
			if (string.IsNullOrEmpty(given))
			{
				return false;
			}
			if (FixedEquals(expected, given))
			{
				return true;
			}
			if (string.IsNullOrEmpty(sessionToken))
			{
				return false;
			}
			string upper = given.ToUpperInvariant();
			return FixedEquals(Hash(sessionToken + expected, Encoding.UTF8), upper) || FixedEquals(Hash(sessionToken + expected, Encoding.Default), upper);
		}

		private static string Hash(string text, Encoding encoding)
		{
			using (SHA256 sha = SHA256.Create())
			{
				byte[] digest = sha.ComputeHash(encoding.GetBytes(text));
				StringBuilder builder = new StringBuilder(digest.Length * 2);
				foreach (byte b in digest)
				{
					builder.Append(b.ToString("X2"));
				}
				return builder.ToString();
			}
		}

		private static bool FixedEquals(string a, string b)
		{
			byte[] x = Encoding.UTF8.GetBytes(a ?? "");
			byte[] y = Encoding.UTF8.GetBytes(b ?? "");
			int diff = x.Length ^ y.Length;
			for (int i = 0; i < x.Length && i < y.Length; i++)
			{
				diff |= x[i] ^ y[i];
			}
			return diff == 0;
		}
	}
}
#endif
