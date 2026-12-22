using System;
using MinigameFramework;
using UnityEngine;

namespace ThinIce
{
	public class mg_ti_AnimationEvents : MonoBehaviour
	{
		public event Action Finished;

		public void PlaySound(string _sound)
		{
			mg_ThinIce active = MinigameManager.GetActive<mg_ThinIce>();
			if (active != null && active.Audio != null)
			{
				active.Audio.Play((mg_ti_ESound)Enum.Parse(typeof(mg_ti_ESound), _sound));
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
