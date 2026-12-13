#define ENABLE_PROFILER
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using UnityEngine.Profiling;

namespace HutongGames.Editor
{
	[Localizable(false)]
	public class BlockTimer
	{
		private static readonly Stack<BlockTimer> stack = new Stack<BlockTimer>();

		private readonly string name;

		private readonly Stopwatch stopwatch;

		private readonly float warningThreshold;

		private readonly float errorThreshold;

		public static void Start(string name, float warning = 10f, float error = 20f)
		{
			stack.Push(new BlockTimer(name, warning, error));
			Profiler.BeginSample(name);
		}

		public static string End()
		{
			BlockTimer blockTimer = stack.Pop();
			if (blockTimer != null)
			{
				Profiler.EndSample();
				return blockTimer.GetReport();
			}
			UnityEngine.Debug.LogError("BlockTimer: Bad stack!");
			return "<color=red><b>BlockTimer: Bad stack!</b></color>";
		}

		private BlockTimer(string name, float warning, float error)
		{
			this.name = name;
			warningThreshold = warning;
			errorThreshold = error;
			stopwatch = Stopwatch.StartNew();
		}

		private string GetReport()
		{
			long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
			string color = GetColor(elapsedMilliseconds);
			return $"<color={color}>{name}: {elapsedMilliseconds}ms</color>";
		}

		private string GetColor(float time)
		{
			if (time > errorThreshold)
			{
				return "red";
			}
			if (time > warningThreshold)
			{
				return "yellow";
			}
			return "green";
		}
	}
}
