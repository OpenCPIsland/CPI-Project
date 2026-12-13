using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using UnityEditor;
using UnityEditor.AnimatedValues;
using UnityEngine;

namespace HutongGames.Editor
{
	[Localizable(false)]
	public class HighlighterHelper
	{
		public class Highlight
		{
			public EditorWindow inWindow;

			public Type window;

			public string id;

			public Rect rect;

			private static Rect left;

			private static Rect right;

			private static Rect top;

			private static Rect bottom;

			public Highlight(EditorWindow inWindow, string id, Rect rect)
			{
				this.inWindow = inWindow;
				window = inWindow.GetType();
				this.rect = default;
				this.rect.Set(Mathf.Max(rect.x, 0f), Mathf.Max(rect.y, 0f), rect.width, rect.height);
				this.id = id;
			}

			public void DrawInnerRect(Color color, float width)
			{
				left.Set(rect.x, rect.y, width, rect.height);
				right.Set(rect.xMax - width, rect.y, width, rect.height);
				top.Set(rect.x, rect.y, rect.width, width);
				bottom.Set(rect.x, rect.yMax - width, rect.width, width);
				DrawRect(color, width);
			}

			public void DrawOuterRect(Color color, float width)
			{
				left.Set(rect.x - width, rect.y - width, width, rect.height + width);
				right.Set(rect.xMax, rect.y - width, width, rect.height + width);
				top.Set(rect.x, rect.y - width, rect.width + width, width);
				bottom.Set(rect.x, rect.yMax, rect.width, width);
				DrawRect(color, width);
			}

			public void DrawRect(Color color, float width)
			{
				left.Set(rect.x, rect.y, width, rect.height);
				right.Set(rect.xMax, rect.y, width, rect.height);
				top.Set(rect.x, rect.y, rect.width, width);
				bottom.Set(rect.x, rect.yMax, rect.width + width, width);
				EditorGUI.DrawRect(left, color);
				EditorGUI.DrawRect(top, color);
				EditorGUI.DrawRect(bottom, color);
				EditorGUI.DrawRect(right, color);
			}
		}

		public static Color HighlightColor = new Color(253f / 255f, 150f / 255f, 4f / 255f);

		public static float HighlightWidth = 3f;

		private static readonly Dictionary<Type, List<Highlight>> highlightLookup = new Dictionary<Type, List<Highlight>>();

		public static bool Enabled;

		public static Action<EditorWindow, string> MouseOver;

		public static Action<EditorWindow, string> MouseEnter;

		private static EditorWindow lastOverWindow;

		private static string lastOverId;

		private static EditorWindow currentWindow;

		private static Type currentWindowType;

		private static AnimFloat pingAnim;

		public static Highlight ActiveHighlight;

		private static Type activateWindow;

		private static string activateId;

		private static bool inArea;

		private static Vector2 scrollPosition;

		private static Rect tempRect = default;

		public static bool Disabled
		{
			get
			{
				return !Enabled;
			}
			set
			{
				Enabled = !value;
			}
		}

		public static bool MouseEvents { get; set; }

		public static Rect areaRect { get; private set; }

		public static void Init(EditorWindow editorWindow)
		{
			if (editorWindow == null)
			{
				UnityEngine.Debug.LogWarning("HighligherHelper: Null window!");
			}
			currentWindow = editorWindow;
			currentWindowType = ((currentWindow != null) ? currentWindow.GetType() : null);
		}

		public static void SetActiveHighlight(Type window, string id)
		{
			ClearActiveHighlight();
			Highlight highlight = GetHighlight(window, id);
			if (highlight != null)
			{
				ActiveHighlight = highlight;
				EditorApplication.update = (EditorApplication.CallbackFunction)Delegate.Combine(EditorApplication.update, new EditorApplication.CallbackFunction(UpdateActiveHighlight));
			}
			else
			{
				EditorApplication.update = (EditorApplication.CallbackFunction)Delegate.Combine(EditorApplication.update, new EditorApplication.CallbackFunction(SetActiveHighlightDelayed));
				activateWindow = window;
				activateId = id;
			}
		}

		public static void PingHighlight(Type window, string id)
		{
			SetActiveHighlight(window, id);
			pingAnim = new AnimFloat(1f)
			{
				target = 0f,
				speed = 0.2f
			};
		}

		public static void PingInspectorComponent(string id)
		{
			PingHighlight(EditorHacks.InspectorWindowType, id);
		}

		private static void SetActiveHighlightDelayed()
		{
			Highlight highlight = GetHighlight(activateWindow, activateId);
			if (highlight != null)
			{
				ActiveHighlight = highlight;
				EditorApplication.update = (EditorApplication.CallbackFunction)Delegate.Combine(EditorApplication.update, new EditorApplication.CallbackFunction(UpdateActiveHighlight));
			}
			EditorApplication.update = (EditorApplication.CallbackFunction)Delegate.Remove(EditorApplication.update, new EditorApplication.CallbackFunction(SetActiveHighlightDelayed));
		}

		public static void ClearActiveHighlight()
		{
			if (ActiveHighlight != null && ActiveHighlight.inWindow != null)
			{
				ActiveHighlight.inWindow.Repaint();
			}
			pingAnim = null;
			ActiveHighlight = null;
			EditorApplication.update = (EditorApplication.CallbackFunction)Delegate.Remove(EditorApplication.update, new EditorApplication.CallbackFunction(UpdateActiveHighlight));
		}

		public static void ValidateActiveHighlight()
		{
			if (ActiveHighlight != null && GetHighlight(ActiveHighlight.window, ActiveHighlight.id) != ActiveHighlight)
			{
				ClearActiveHighlight();
			}
		}

		public static void UpdateActiveHighlight()
		{
			if (ActiveHighlight != null && ActiveHighlight.inWindow != null)
			{
				ActiveHighlight.inWindow.Repaint();
				if (pingAnim != null)
				{
					if ((double)pingAnim.value < 0.1)
					{
						ClearActiveHighlight();
					}
				}
				else
				{
					EditorApplication.update = (EditorApplication.CallbackFunction)Delegate.Remove(EditorApplication.update, new EditorApplication.CallbackFunction(UpdateActiveHighlight));
				}
			}
			else
			{
				EditorApplication.update = (EditorApplication.CallbackFunction)Delegate.Remove(EditorApplication.update, new EditorApplication.CallbackFunction(UpdateActiveHighlight));
			}
		}

		public static void OnGUI()
		{
			if (ActiveHighlight != null && ActiveHighlight.window == currentWindowType)
			{
				Color highlightColor = HighlightColor;
				if (pingAnim != null && pingAnim.isAnimating)
				{
					highlightColor.a = Mathf.Clamp01(pingAnim.value * 4f);
				}
				ActiveHighlight.DrawRect(highlightColor, HighlightWidth);
			}
		}

		public static void Reset()
		{
			highlightLookup.Clear();
		}

		public static List<Highlight> GetHighlights(Type window)
		{
			if (highlightLookup.TryGetValue(window, out var value))
			{
				return value;
			}
			return new List<Highlight>();
		}

		public static Highlight GetHighlight(Type window, string id)
		{
			foreach (Highlight highlight in GetHighlights(window))
			{
				if (highlight.id == id)
				{
					return highlight;
				}
			}
			return null;
		}

		public static void Reset(Type window)
		{
			GetHighlights(window).Clear();
		}

		public static bool IsDefined(Type windowType, string id)
		{
			return GetHighlights(windowType).Any((Highlight highlight) => highlight.id == id);
		}

		public static void AddHighlight(Rect rect, string id, int priority = -1)
		{
			if (currentWindow == null || string.IsNullOrEmpty(id))
			{
				return;
			}
			rect = ClampToWindow(rect, HighlightWidth);
			if (highlightLookup.ContainsKey(currentWindowType))
			{
				Highlight highlight = GetHighlight(currentWindowType, id);
				if (highlight == null)
				{
					highlight = new Highlight(currentWindow, id, rect);
					List<Highlight> highlights = GetHighlights(currentWindowType);
					if (priority < 0 || priority > highlights.Count)
					{
						highlights.Add(highlight);
					}
					else
					{
						highlights.Insert(priority, highlight);
					}
				}
				else
				{
					highlight.rect.Set(rect.x, rect.y, rect.width, rect.height);
				}
			}
			else
			{
				Highlight item = new Highlight(currentWindow, id, rect);
				highlightLookup.Add(currentWindowType, new List<Highlight> { item });
			}
		}

		public static void RemoveHighlight(string id)
		{
			if (!(currentWindow == null))
			{
				GetHighlights(currentWindowType).RemoveAll((Highlight h) => h.id == id);
			}
		}

		public static void BeginArea(Rect area)
		{
			GUILayout.BeginArea(area);
			areaRect = (inArea ? new Rect(areaRect.x + area.x, areaRect.y + area.y, area.width, area.height) : area);
			inArea = true;
		}

		public static void StartArea(Rect area)
		{
			areaRect = (inArea ? new Rect(areaRect.x + area.x, areaRect.y + area.y, area.width, area.height) : area);
			inArea = true;
		}

		public static void SetScrollPosition(Vector2 scroll)
		{
			scrollPosition = scroll;
		}

		public static void EndArea()
		{
			GUILayout.EndArea();
			areaRect = default;
			inArea = false;
		}

		public static void FromGUILayout(string id, int priority = -1)
		{
			if (Disabled || string.IsNullOrEmpty(id) || Event.current.type != EventType.Repaint)
			{
				return;
			}
			if (inArea)
			{
				FromGUILayoutInArea(areaRect, id, priority);
				return;
			}
			Rect lastRect = GUILayoutUtility.GetLastRect();
			AddHighlight(lastRect, id, priority);
			if (MouseEvents)
			{
				UpdateMouseEvents(lastRect, id);
			}
		}

		public static void FromGUILayoutInArea(Rect area, string id, int priority = -1)
		{
			if (!Disabled && !string.IsNullOrEmpty(id) && Event.current.type == EventType.Repaint)
			{
				Rect lastRect = GUILayoutUtility.GetLastRect();
				lastRect.x += area.x;
				lastRect.y += area.y - scrollPosition.y;
				if (lastRect.y < area.y)
				{
					lastRect.height = Mathf.Max(0f, lastRect.height - (area.y - lastRect.y));
					lastRect.y = area.y;
				}
				if (lastRect.y > area.yMax)
				{
					lastRect.y = area.yMax;
					lastRect.height = 0f;
				}
				else if (lastRect.yMax > area.yMax)
				{
					lastRect.height = area.yMax - lastRect.y;
				}
				if (lastRect.xMax > area.xMax)
				{
					lastRect.width = Mathf.Max(0f, area.xMax - lastRect.x);
				}
				AddHighlight(lastRect, id, priority);
				if (MouseEvents)
				{
					UpdateMouseEvents(lastRect, id);
				}
			}
		}

		public static void FromRectInArea(Rect area, Rect rect, string id, int priority = -1)
		{
			if (!Disabled && !string.IsNullOrEmpty(id) && Event.current.type == EventType.Repaint)
			{
				rect.Set(Mathf.Min(rect.x + area.x, area.x + area.width), Mathf.Min(rect.y + area.y, area.y + area.height), rect.width, rect.height);
				if (rect.xMax > area.xMax)
				{
					rect.width = Mathf.Max(0f, area.xMax - rect.x);
				}
				AddHighlight(rect, id, priority);
				if (MouseEvents)
				{
					UpdateMouseEvents(rect, id);
				}
			}
		}

		public static void FromWindowArea(string id, int priority = -1)
		{
			if (!Disabled && !string.IsNullOrEmpty(id) && !(currentWindow == null))
			{
				tempRect.Set(0f, -0f, currentWindow.position.width - 0f, currentWindow.position.height + 0f - 0f);
				AddHighlight(tempRect, id);
				if (MouseEvents)
				{
					UpdateMouseEvents(tempRect, id);
				}
			}
		}

		public static void FromPosition(float x, float y, float width, float height, string id, int priority = -1)
		{
			if (!Disabled && !string.IsNullOrEmpty(id))
			{
				tempRect.Set(x, y, width, height);
				AddHighlight(tempRect, id, priority);
				if (MouseEvents)
				{
					UpdateMouseEvents(tempRect, id);
				}
			}
		}

		public static void FromRect(Rect rect, string id, int priority = -1)
		{
			if (!Disabled && !string.IsNullOrEmpty(id))
			{
				AddHighlight(rect, id, priority);
				if (MouseEvents)
				{
					UpdateMouseEvents(tempRect, id);
				}
			}
		}

		private static void UpdateMouseEvents(Rect highlightRect, string highlightId)
		{
			if (highlightRect.Contains(Event.current.mousePosition))
			{
				if (MouseOver != null)
				{
					MouseOver(currentWindow, highlightId);
				}
				if ((lastOverId != highlightId || lastOverWindow != currentWindow) && MouseEnter != null)
				{
					MouseEnter(currentWindow, highlightId);
				}
				lastOverWindow = currentWindow;
				lastOverId = highlightId;
			}
		}

		public static void DebugPrint()
		{
			foreach (KeyValuePair<Type, List<Highlight>> item in highlightLookup)
			{
				string text = item.Key.Name;
				foreach (Highlight item2 in item.Value)
				{
					text = text + " " + item2;
				}
				GUILayout.Label(text);
			}
		}

		public static void EndVertical(string highlightIdentifier, int priority = -1)
		{
			GUILayout.EndVertical();
			FromGUILayout(highlightIdentifier, priority);
		}

		public static void EndHorizontal(string highlightIdentifier, int priority = -1)
		{
			GUILayout.EndHorizontal();
			FromGUILayout(highlightIdentifier, priority);
		}

		public static void EndScrollView(string highlightIdentifier, int priority = -1)
		{
			EditorGUILayout.EndScrollView();
			FromGUILayout(highlightIdentifier, priority);
		}

		public static void EndDisabledGroup(string id, int priority = -1)
		{
			EditorGUI.EndDisabledGroup();
			FromGUILayout(id, priority);
		}

		private static Rect ClampToWindow(Rect rect, float pad)
		{
			if (currentWindow == null)
			{
				return rect;
			}
			float num = Mathf.Max(rect.x - pad, 0f);
			float num2 = Mathf.Max(rect.y - pad, 0f);
			float width = Mathf.Min(rect.xMax - pad, currentWindow.position.width) - num;
			float height = Mathf.Min(rect.yMax - pad, currentWindow.position.height) - num2;
			rect.Set(num, num2, width, height);
			return rect;
		}
	}
}
