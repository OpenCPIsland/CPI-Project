using UnityEditor;
using UnityEditor.AnimatedValues;
using UnityEngine;

namespace HutongGames.Editor
{
	public class ScrollView
	{
		public Vector2 ScrollPosition;

		public bool Animate = true;

		private readonly EditorWindow window;

		private Rect autoScrollTarget;

		private bool autoScrolling;

		private bool waitingForAutoScrollTarget;

		private readonly AnimFloat autoScrollAnim;

		public Rect Area { get; private set; }

		public Rect ContentArea { get; private set; }

		public bool VerticalScrollbarVisible { get; private set; }

		public ScrollView(EditorWindow window)
		{
			this.window = window;
			autoScrollAnim = new AnimFloat(0f, UpdateAutoScroll)
			{
				speed = 4f
			};
		}

		public void Begin()
		{
			ScrollPosition = GUILayout.BeginScrollView(ScrollPosition);
			GUILayout.BeginVertical();
		}

		public void Begin(bool enabled)
		{
			bool changed = GUI.changed;
			bool enabled2 = GUI.enabled;
			GUI.enabled = enabled;
			ScrollPosition = GUILayout.BeginScrollView(ScrollPosition);
			GUI.enabled = enabled2;
			GUI.changed = changed;
			GUILayout.BeginVertical();
		}

		public void AutoScroll()
		{
			waitingForAutoScrollTarget = true;
			autoScrolling = true;
		}

		public void SetAutoScrollTarget(Rect target)
		{
			autoScrollTarget = target;
			waitingForAutoScrollTarget = false;
		}

		public void CancelAutoScroll()
		{
			autoScrolling = false;
		}

		public void ScrollToTop()
		{
			ScrollPosition.y = 0f;
		}

		public void ScrollToBottom()
		{
			ScrollPosition.y = float.MaxValue;
		}

		public void End()
		{
			bool flag = Event.current.type == EventType.Repaint;
			GUILayout.EndVertical();
			if (flag)
			{
				ContentArea = GUILayoutUtility.GetLastRect();
			}
			GUILayout.EndScrollView();
			if (flag)
			{
				Area = GUILayoutUtility.GetLastRect();
				VerticalScrollbarVisible = ContentArea.height > Area.height;
				if (autoScrolling && !waitingForAutoScrollTarget)
				{
					DoAutoScroll();
				}
			}
		}

		private void DoAutoScroll()
		{
			autoScrolling = false;
			waitingForAutoScrollTarget = true;
			float num = ScrollPosition.y + Area.height;
			if (autoScrollTarget.y < ScrollPosition.y)
			{
				if (Animate)
				{
					autoScrollAnim.value = ScrollPosition.y;
					autoScrollAnim.target = autoScrollTarget.y;
				}
				else
				{
					ScrollPosition.y = autoScrollTarget.y;
				}
			}
			else if (autoScrollTarget.yMax > num)
			{
				float num2 = ScrollPosition.y + autoScrollTarget.yMax - num;
				if (ScrollPosition.y > autoScrollTarget.y)
				{
					ScrollPosition.y = autoScrollTarget.y;
				}
				if (Animate)
				{
					autoScrollAnim.value = ScrollPosition.y;
					autoScrollAnim.target = num2;
				}
				else
				{
					ScrollPosition.y = num2;
				}
			}
			Repaint();
		}

		private void UpdateAutoScroll()
		{
			ScrollPosition.y = autoScrollAnim.value;
			Repaint();
		}

		private void Repaint()
		{
			if (window != null)
			{
				window.Repaint();
			}
			else if (Event.current != null)
			{
				HandleUtility.Repaint();
			}
		}
	}
}
