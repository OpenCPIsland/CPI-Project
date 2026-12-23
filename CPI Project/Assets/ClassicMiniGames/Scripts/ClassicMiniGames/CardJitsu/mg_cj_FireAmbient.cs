using System;
using UnityEngine;

namespace CardJitsu
{
	public class mg_cj_FireAmbient : MonoBehaviour
	{
		[Serializable]
		public class Group
		{
			public mg_cj_Clip[] Clips;

			public int MaxTime;

			public int MaxStep;

			internal int Time;
		}

		private const int FIRST_FRAME = 2;

		public mg_cj_Clip[] AlwaysPlaying;

		public Group[] Groups;

		public void Init(mg_cj_Audio _audio)
		{
			foreach (mg_cj_Clip clip in AlwaysPlaying)
			{
				clip.Init(_audio);
				clip.Begin();
			}
			foreach (Group group in Groups)
			{
				foreach (mg_cj_Clip clip2 in group.Clips)
				{
					clip2.Init(_audio);
					clip2.Begin();
				}
			}
		}

		public void Tick()
		{
			foreach (mg_cj_Clip clip in AlwaysPlaying)
			{
				clip.Tick();
			}
			foreach (Group group in Groups)
			{
				foreach (mg_cj_Clip clip2 in group.Clips)
				{
					clip2.Tick();
				}
				if (group.Time > group.MaxTime)
				{
					group.Time = 0;
					group.Clips[UnityEngine.Random.Range(0, group.Clips.Length)].Play(FIRST_FRAME);
				}
				else
				{
					group.Time += UnityEngine.Random.Range(1, group.MaxStep + 1);
				}
			}
		}
	}
}
