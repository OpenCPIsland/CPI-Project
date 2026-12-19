using System.Collections;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace Disney.Kelowna.Common
{
	[AutoStaticsCleanup]
	public partial class ScriptableActionPause : ScriptableAction
	{
		private static ScriptableAction instance;

		public static ScriptableAction Instance
		{
			get
			{
				if (instance == null)
				{
					instance = ScriptableObject.CreateInstance<ScriptableActionPause>();
				}
				return instance;
			}
		}

		[RuntimeInitializeOnLoadMethod]
		private static void initialize()
		{
			Instance.name = "Pause";
		}

		public override IEnumerator Execute(ScriptableActionPlayer player)
		{
			while (!player.ActionIsFinished)
			{
				yield return null;
			}
		}
	}
}
