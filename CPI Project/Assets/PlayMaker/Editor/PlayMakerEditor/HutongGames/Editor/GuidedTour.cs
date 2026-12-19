using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace HutongGames.Editor
{
	[Localizable(false)]
	public class GuidedTour
	{
		public delegate bool Validate();

		public class Topic
		{
			public Topic Parent;

			public Type Window;

			public bool IsOpen;

			public int Indent;

			public GUIContent Label;

			public HtmlText HelpText;

			public string HighlightID;

			public string HelpUrl;

			public Action OnClick;

			public Validate Validate;

			public int version;

			public bool IsNew(int newVersion)
			{
				return version >= newVersion;
			}
		}

		private readonly List<Type> windows = new List<Type>();

		private readonly Dictionary<Type, List<Topic>> windowTopics = new Dictionary<Type, List<Topic>>();

		public Action OnSelectionChanged;

		private Type highlightedWindow;

		private string highlightedId;

		public Topic SelectedTopic { get; private set; }

		public void Reset()
		{
			windows.Clear();
			windowTopics.Clear();
			ClearHighlight();
		}

		public List<Type> GetWindows()
		{
			return windows;
		}

		public List<Topic> GetTopics(Type window)
		{
			if (!windowTopics.TryGetValue(window, out var value))
			{
				return null;
			}
			return value;
		}

		public Topic AddWindow(Type window, string label, string tooltip = "", string helpText = "", string highlightID = "", string helpUrl = "")
		{
			if (windows.Contains(window))
			{
				Debug.LogError("Guided Tour already contains window: " + window.Name);
				return null;
			}
			windows.Add(window);
			Topic topic = new Topic
			{
				Window = window,
				Label = new GUIContent(label, tooltip),
				HelpText = HtmlText.ParseHtml(helpText),
				HighlightID = highlightID,
				HelpUrl = helpUrl,
				Indent = 0
			};
			return AddTopic(window, topic);
		}

		public Topic AddTopic(Topic parent, string label, string tooltip = "", string helpText = "", string highlightID = "", string helpUrl = "")
		{
			return AddTopic(parent.Window, new Topic
			{
				Parent = parent,
				Window = parent.Window,
				Indent = parent.Indent + 1,
				Label = new GUIContent(label, tooltip),
				HelpText = HtmlText.ParseHtml(helpText),
				HighlightID = highlightID,
				HelpUrl = helpUrl
			});
		}

		private Topic AddTopic(Type window, Topic topic)
		{
			if (string.IsNullOrEmpty(topic.HighlightID))
			{
				topic.HighlightID = topic.Label.text;
			}
			List<Topic> topics = GetTopics(window);
			if (topics == null)
			{
				windowTopics.Add(window, new List<Topic> { topic });
			}
			else
			{
				topics.Add(topic);
			}
			return topic;
		}

		public bool IsSelected(Type window)
		{
			return highlightedWindow == window;
		}

		public bool IsHighlighted(Topic topic)
		{
			if (highlightedId == topic.HighlightID)
			{
				return highlightedWindow == topic.Window;
			}
			return false;
		}

		public void UpdateTopicTree()
		{
			foreach (Topic item in windowTopics.SelectMany((KeyValuePair<Type, List<Topic>> x) => x.Value))
			{
				item.IsOpen = false;
			}
			for (Topic topic = SelectedTopic; topic != null; topic = topic.Parent)
			{
				if (topic.Validate != null)
				{
					topic.IsOpen = topic.Validate();
					if (!topic.IsOpen)
					{
						ClearHighlight();
						SelectedTopic = topic.Parent;
						if (OnSelectionChanged != null)
						{
							OnSelectionChanged();
						}
					}
				}
				else
				{
					topic.IsOpen = true;
				}
			}
		}

		public bool IsVisible(Topic topic)
		{
			if (topic.Indent == 0)
			{
				return true;
			}
			if (!HighlighterHelper.IsDefined(topic.Window, topic.HighlightID) && topic.OnClick == null)
			{
				return false;
			}
			return topic.Parent.IsOpen;
		}

		public bool IsDescendant(Topic parent, Topic topic)
		{
			while (topic.Parent != null)
			{
				if (topic.Parent == parent)
				{
					return true;
				}
				topic = topic.Parent;
			}
			return false;
		}

		public void HighlightTopic(Topic topic)
		{
			EditorWindow window = EditorWindow.GetWindow(topic.Window);
			if (topic.OnClick != null)
			{
				topic.OnClick();
			}
			HighlighterHelper.SetActiveHighlight(window.GetType(), topic.HighlightID);
			highlightedWindow = topic.Window;
			highlightedId = topic.HighlightID;
			SelectedTopic = topic;
			window.Repaint();
		}

		public void ValidateHighlight()
		{
			if (SelectedTopic != null && SelectedTopic.Validate != null && !SelectedTopic.Validate())
			{
				ClearHighlight();
			}
			HighlighterHelper.ValidateActiveHighlight();
			if (HighlighterHelper.ActiveHighlight == null)
			{
				ClearHighlight();
			}
		}

		public void ClearHighlight()
		{
			HighlighterHelper.ClearActiveHighlight();
			highlightedWindow = null;
			highlightedId = string.Empty;
			SelectedTopic = null;
		}
	}
}
