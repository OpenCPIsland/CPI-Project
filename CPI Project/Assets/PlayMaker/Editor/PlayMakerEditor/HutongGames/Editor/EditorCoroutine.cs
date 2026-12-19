using System;
using System.Collections;
using UnityEditor;

namespace HutongGames.Editor
{
	public class EditorCoroutine
	{
		private readonly IEnumerator routine;

		public static EditorCoroutine Start(IEnumerator routine)
		{
			EditorCoroutine editorCoroutine = new EditorCoroutine(routine);
			editorCoroutine.Start();
			return editorCoroutine;
		}

		private EditorCoroutine(IEnumerator routine)
		{
			this.routine = routine;
		}

		private void Start()
		{
			EditorApplication.update = (EditorApplication.CallbackFunction)Delegate.Combine(EditorApplication.update, new EditorApplication.CallbackFunction(Update));
		}

		public void Stop()
		{
			EditorApplication.update = (EditorApplication.CallbackFunction)Delegate.Remove(EditorApplication.update, new EditorApplication.CallbackFunction(Update));
		}

		private void Update()
		{
			if (!routine.MoveNext())
			{
				Stop();
			}
		}
	}
}
