using System;
using MinigameFramework;
using UnityEngine;

namespace PuffleScape
{
	public class mg_ps_Intro : MonoBehaviour
	{
		public event Action Finished;

		public void PlaySound(string _sound)
		{
			mg_PuffleScape active = MinigameManager.GetActive<mg_PuffleScape>();
			if (active != null && active.Audio != null)
			{
				active.Audio.Play((mg_ps_ESound)Enum.Parse(typeof(mg_ps_ESound), _sound));
			}
		}

		public void Finish(string _unused)
		{
			if (Finished != null)
			{
				Finished();
			}
		}
	}
}
