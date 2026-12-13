using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using UnityEditor;
using UnityEditor.AnimatedValues;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	[Localizable(false)]
	public class ListSpacers
	{
		private struct Spacer
		{
			internal AnimFloat animFloat;

			internal float height;

			internal bool isInsert;
		}

		private readonly EditorWindow window;

		private readonly Dictionary<int, Spacer> spacers = new Dictionary<int, Spacer>();

		public ListSpacers(EditorWindow _window)
		{
			window = _window;
		}

		public void AddDeleteSpacer(int atIndex, float height)
		{
			if (spacers.TryGetValue(atIndex, out var value))
			{
				value.height += height;
				value.animFloat.value += height;
				value.animFloat.target = 0f;
				return;
			}
			value = default;
			value.height = height;
			value.animFloat = new AnimFloat(height)
			{
				target = 0f,
				speed = 3f
			};
			value.animFloat.valueChanged.AddListener(Update);
			spacers.Add(atIndex, value);
		}

		public void AddInsertSpacer(int atIndex, float height)
		{
			if (spacers.TryGetValue(atIndex, out var value))
			{
				value.height += height;
				value.animFloat.target += height;
				return;
			}
			value = default;
			value.isInsert = true;
			value.height = height;
			value.animFloat = new AnimFloat(0f)
			{
				target = height,
				speed = 3f
			};
			value.animFloat.valueChanged.AddListener(Update);
			spacers.Add(atIndex, value);
		}

		public void BeginSpacer(int atIndex)
		{
			if (spacers.TryGetValue(atIndex, out var value))
			{
				if (!value.isInsert)
				{
					GUILayout.Box(GUIContent.none, GUIStyle.none, GUILayout.Height(value.animFloat.value));
				}
				else
				{
					EditorGUILayout.BeginFadeGroup(value.animFloat.value / value.height);
				}
			}
		}

		public void EndSpacer(int atIndex)
		{
			if (spacers.TryGetValue(atIndex, out var value) && value.isInsert)
			{
				EditorGUILayout.EndFadeGroup();
			}
		}

		public void Update()
		{
			Repaint();
			int count = spacers.Count;
			for (int num = count - 1; num >= 0; num--)
			{
				KeyValuePair<int, Spacer> keyValuePair = spacers.ElementAt(num);
				AnimFloat animFloat = keyValuePair.Value.animFloat;
				if (Mathf.Abs(animFloat.value - animFloat.target) < 3f)
				{
					spacers.Remove(keyValuePair.Key);
				}
			}
		}

		private void Repaint()
		{
			if (window != null)
			{
				window.Repaint();
			}
			else
			{
				FsmEditor.RepaintAll();
			}
		}
	}
}
