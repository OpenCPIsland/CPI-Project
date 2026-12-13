using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text.RegularExpressions;
using HutongGames.PlayMaker;
using HutongGames.PlayMakerEditor;
using HutongGames.PlayMakerEditorData;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace HutongGames.Editor
{
	[Localizable(false)]
	public class HtmlText
	{
		private class Link
		{
			public string Url { get; set; }

			public string Label { get; set; }

			public int StartIndex { get; set; }

			public int EndIndex { get; set; }

			public override string ToString()
			{
				return Url + ": " + Label + " [" + StartIndex + "," + EndIndex + "]";
			}
		}

		private class Line
		{
			private readonly List<Word> words = new List<Word>();

			public void AddWord(Word word)
			{
				words.Add(word);
			}

			public void DoGUILayout()
			{
				GUILayout.BeginHorizontal();
				foreach (Word word in words)
				{
					word.DoGUILayout();
				}
				GUILayout.FlexibleSpace();
				GUILayout.EndHorizontal();
			}
		}

		private class Word
		{
			public bool IsUrl;

			public bool IsBold;

			public bool IsItalic;

			private readonly GUIContent content = new GUIContent();

			private string text = "";

			private string Tooltip = "";

			private string url = "";

			private bool urlHasError;

			private GUIStyle style;

			private Vector2 size;

			private Rect drawRect;

			private Texture icon;

			public string Text
			{
				get
				{
					return text;
				}
				set
				{
					text = value;
					content.text = text;
				}
			}

			public string Url
			{
				get
				{
					return url;
				}
				set
				{
					url = value;
					UpdateTooltip();
				}
			}

			public float Width => size.x;

			internal bool CanCombine(Word otherWord)
			{
				if (IsBold == otherWord.IsBold && IsItalic == otherWord.IsItalic)
				{
					return Url == otherWord.Url;
				}
				return false;
			}

			internal void Append(Word otherWord)
			{
				Text += otherWord.Text;
				size = new Vector2(size.x + otherWord.size.x, Mathf.Max(size.y, otherWord.size.y));
			}

			internal void TrimEnd(char trimChar)
			{
				Text = Text.TrimEnd(trimChar);
			}

			internal bool EndsWith(string value)
			{
				return Text.EndsWith(value);
			}

			internal bool ParseTag(string tag)
			{
				if (!Text.Contains(tag))
				{
					return false;
				}
				Text = Text.Replace(tag, "");
				return true;
			}

			public void SetStyle(GUIStyle _style)
			{
				style = _style;
				size = style.CalcSize(new GUIContent(Text));
			}

			public void DoGUILayout()
			{
				EventType type = Event.current.type;
				if (!IsUrl)
				{
					GUILayout.Label(Text, style);
				}
				else
				{
					Color color = GUI.color;
					GUI.color = (urlHasError ? Color.red : linkColor);
					GUILayout.Label(content, style);
					GUI.color = color;
					if (type == EventType.Repaint)
					{
						drawRect = GUILayoutUtility.GetLastRect();
						EditorGUIUtility.AddCursorRect(drawRect, MouseCursor.Link);
					}
				}
				if (IsUrl && type == EventType.MouseUp && drawRect.Contains(Event.current.mousePosition))
				{
					HandleClick();
				}
			}

			private void UpdateTooltip()
			{
				icon = null;
				Tooltip = "";
				urlHasError = false;
				if (url.StartsWith("http"))
				{
					Tooltip = url;
				}
				else if (url.StartsWith("W"))
				{
					if (int.TryParse(url.Substring(2), out var result))
					{
						WikiPages wikiPages = (WikiPages)result;
						Tooltip = "Go to Online Wiki Page: " + wikiPages;
					}
					else
					{
						Tooltip = "Go to Online Wiki Page (" + Url + ")";
					}
				}
				else if (url.StartsWith("Scene:"))
				{
					Tooltip = "Scene:\n" + url.Substring(6);
				}
				else if (url.StartsWith("Action:"))
				{
					string text = url.Substring(7);
					Type type = Actions.FindByName(text);
					if (type == null)
					{
						Tooltip = "Couldn't find action: " + text;
					}
					else
					{
						Tooltip = CustomAttributeHelpers.GetTooltip(type);
					}
				}
				else if (url.StartsWith("Assets/"))
				{
					Tooltip = "Asset: " + url;
					if (AssetDatabase.LoadAssetAtPath(Url, typeof(UnityEngine.Object)) == null)
					{
						urlHasError = true;
						Tooltip += " (Missing)";
					}
				}
				else if (url.StartsWith("State:"))
				{
					string text2 = url.Substring(6);
					Tooltip = "State: " + text2;
					if (FsmEditor.SelectedFsm != null)
					{
						FsmState state = FsmEditor.SelectedFsm.GetState(text2);
						if (state != null)
						{
							Tooltip = Tooltip + "\n" + state.Description;
						}
						else
						{
							urlHasError = true;
							Tooltip += " (missing)";
						}
					}
				}
				else if (url.StartsWith("Var:"))
				{
					string text3 = url.Substring(4);
					Tooltip = "Variable: " + text3;
					if (FsmEditor.SelectedFsm != null)
					{
						NamedVariable variable = FsmEditor.SelectedFsm.Variables.GetVariable(text3);
						if (variable != null)
						{
							Tooltip = Tooltip + "\nType: " + variable.VariableType;
							Tooltip = Tooltip + "\n" + variable.Tooltip;
						}
						else
						{
							urlHasError = true;
							Tooltip += " (missing)";
						}
					}
				}
				else if (url.StartsWith("Event:"))
				{
					string text4 = Url.Substring(6);
					Tooltip = "Event: " + text4;
					FsmEvent fsmEvent = FsmEvent.FindEvent(text4);
					if (fsmEvent != null)
					{
						string eventTooltip = EventEditorData.GetEventTooltip(fsmEvent);
						if (!string.IsNullOrEmpty(eventTooltip))
						{
							Tooltip = Tooltip + "\n" + eventTooltip;
						}
					}
					else
					{
						urlHasError = true;
						Tooltip += " (missing)";
					}
				}
				content.image = icon;
				content.text = Text;
				content.tooltip = Tooltip;
			}

			private void HandleClick()
			{
				if (Url.StartsWith("http"))
				{
					Application.OpenURL(Url);
				}
				else if (Url.StartsWith("W"))
				{
					Application.OpenURL("https://hutonggames.fogbugz.com/default.asp?" + Url);
				}
				else if (Url.StartsWith("Assets/"))
				{
					UnityEngine.Object obj = AssetDatabase.LoadAssetAtPath(Url, typeof(UnityEngine.Object));
					if (obj != null)
					{
						EditorGUIUtility.PingObject(obj);
					}
				}
				else if (url.StartsWith("Scene:"))
				{
					EditorApplication.delayCall = (EditorApplication.CallbackFunction)Delegate.Combine(EditorApplication.delayCall, (EditorApplication.CallbackFunction)(() =>
					{
						EditorSceneManager.OpenScene(url.Substring(6));
					}));
				}
				else if (url.StartsWith("Action:"))
				{
					Type type = Actions.FindByName(url.Substring(7));
					if (type != null)
					{
						ActionSelector.FindAction(type);
					}
				}
				else if (Url.StartsWith("State:"))
				{
					FsmEditor.SelectStateByName(Url.Substring(6));
					GUIUtility.ExitGUI();
				}
				else if (Url.StartsWith("Var:"))
				{
					string text = Url.Substring(4);
					NamedVariable variable = FsmEditor.SelectedFsm.Variables.GetVariable(text);
					if (variable != null)
					{
						FsmEditor.Inspector.SetMode(HutongGames.PlayMakerEditor.InspectorMode.VariableManager);
						FsmEditor.VariablesManager.SelectVariable(variable);
					}
					else
					{
						HRefNotFoundError("Could not find variable: " + text);
					}
				}
				else
				{
					if (!Url.StartsWith("Event:"))
					{
						return;
					}
					string text2 = Url.Substring(6);
					FsmEvent fsmEvent = FsmEvent.FindEvent(text2);
					if (fsmEvent != null)
					{
						if (FsmEditor.SelectedFsm.HasEvent(text2))
						{
							FsmEditor.Inspector.SetMode(HutongGames.PlayMakerEditor.InspectorMode.EventManager);
							EditorApplication.delayCall = (EditorApplication.CallbackFunction)Delegate.Combine(EditorApplication.delayCall, (EditorApplication.CallbackFunction)(() =>
							{
								FsmEditor.EventsManager.SelectEvent(fsmEvent);
							}));
						}
						else
						{
							FsmEditor.OpenGlobalEventsWindow();
							EditorApplication.delayCall = (EditorApplication.CallbackFunction)Delegate.Combine(EditorApplication.delayCall, (EditorApplication.CallbackFunction)(() =>
							{
								GlobalEventsWindow.SyncSelection(fsmEvent);
							}));
						}
					}
					else
					{
						HRefNotFoundError("Could not find event: " + text2);
					}
				}
			}
		}

		public static Color linkColor;

		private static GUIStyle wordStyle;

		private static GUIStyle wordStyleBold;

		private static GUIStyle wordStyleItalic;

		private static GUIStyle wordStyleBoldItalic;

		private static GUIStyle urlStyleBold;

		private static GUIStyle urlStyleItalic;

		private static GUIStyle urlStyleBoldItalic;

		private readonly List<Word> words = new List<Word>();

		private readonly List<Line> lines = new List<Line>();

		private readonly List<Link> links = new List<Link>();

		private string text;

		private float lineWidth;

		private float lastLineWidth;

		private readonly char[] wordBreakChars = new char[5] { ' ', '\n', '\r', ':', '-' };

		public string rawText { get; private set; }

		public string parseError { get; private set; }

		public int parseErrorAtIndex { get; private set; }

		public static GUIStyle urlStyle { get; private set; }

		private static void HRefNotFoundError(object message)
		{
			UnityEngine.Debug.LogError("Link Error: " + message);
		}

		public static string StripTags(string textWithTags)
		{
			return Regex.Replace(textWithTags, "<.*?>", string.Empty);
		}

		public static HtmlText ParseHtml(string _rawText)
		{
			HtmlText htmlText = new HtmlText
			{
				rawText = _rawText
			};
			string text = "";
			int num = -1;
			int num2 = 0;
			int num3 = _rawText.IndexOf("<a href=\"", StringComparison.Ordinal);
			while (num3 != -1 && num2 < 1000)
			{
				int num4 = _rawText.IndexOf("</a>", num3, StringComparison.Ordinal);
				int num5 = _rawText.IndexOf(">", num3, StringComparison.Ordinal) + 1;
				if (num5 == -1 || (num4 != -1 && num5 > num4))
				{
					text = "Could not parse <a href=\"";
					num = num3;
					break;
				}
				if (num4 == -1)
				{
					text = "Could not find </a>";
					num = num5;
					break;
				}
				string url = _rawText.Substring(num3 + "<a href=\"".Length, num5 - (num3 + "<a href=\"".Length) - 2);
				string text2 = _rawText.Substring(num5, num4 - num5);
				Link item = new Link
				{
					Url = url,
					Label = text2,
					StartIndex = num3,
					EndIndex = num3 + text2.Length
				};
				htmlText.links.Add(item);
				_rawText = _rawText.Substring(0, num3) + text2 + _rawText.Substring(num4 + "</a>".Length);
				num3 = _rawText.IndexOf("<a href=\"", StringComparison.Ordinal);
				num2++;
			}
			htmlText.parseError = text;
			htmlText.parseErrorAtIndex = num;
			htmlText.text = _rawText;
			return htmlText;
		}

		public void DoGUILayout()
		{
			float width = GUILayoutUtility.GetRect(GUIContent.none, EditorStyles.label, GUILayout.Height(0f)).width;
			if (width > 1f)
			{
				lineWidth = width;
			}
			DoGUILayout(lineWidth);
		}

		public void DoGUILayout(float width)
		{
			if (width <= 1f)
			{
				return;
			}
			try
			{
				InitGUI(width);
				foreach (Line line in lines)
				{
					line.DoGUILayout();
				}
			}
			catch (Exception ex)
			{
				EditorGUILayout.HelpBox(ex.Message, MessageType.Error);
			}
			if (parseErrorAtIndex != -1)
			{
				string text = this.text.Substring(parseErrorAtIndex).Split('\n')[0];
				EditorGUILayout.HelpBox(parseError + " near:\n" + text, MessageType.Error);
			}
		}

		private void InitGUI(float width)
		{
			InitStyles();
			if (Math.Abs(lastLineWidth - width) > 1f && Event.current.type == EventType.Layout)
			{
				lastLineWidth = width;
				BuildWords();
				BuildLines(width);
			}
		}

		private static void InitStyles()
		{
			if (wordStyle == null)
			{
				wordStyle = new GUIStyle(EditorStyles.label)
				{
					padding = new RectOffset(),
					margin = new RectOffset()
				};
				wordStyleBold = new GUIStyle(wordStyle)
				{
					fontStyle = FontStyle.Bold
				};
				wordStyleItalic = new GUIStyle(wordStyle)
				{
					fontStyle = FontStyle.Italic
				};
				wordStyleBoldItalic = new GUIStyle(wordStyle)
				{
					fontStyle = FontStyle.BoldAndItalic
				};
				urlStyle = new GUIStyle(wordStyle)
				{
					normal = 
					{
						textColor = Color.white
					}
				};
				urlStyleBold = new GUIStyle(urlStyle)
				{
					fontStyle = FontStyle.Bold
				};
				urlStyleItalic = new GUIStyle(urlStyle)
				{
					fontStyle = FontStyle.Italic
				};
				urlStyleBoldItalic = new GUIStyle(urlStyle)
				{
					fontStyle = FontStyle.BoldAndItalic
				};
			}
			linkColor = new Color(0.7f, 0.7f, 1f);
			if (!EditorGUIUtility.isProSkin)
			{
				linkColor = new Color(0.1f, 0.1f, 1f);
			}
		}

		private Link GetLink(int charIndex)
		{
			foreach (Link link in links)
			{
				if (charIndex >= link.StartIndex && charIndex <= link.EndIndex)
				{
					return link;
				}
			}
			return null;
		}

		private void BuildLines(float width)
		{
			lines.Clear();
			if (words.Count == 0)
			{
				return;
			}
			Line line = new Line();
			Word word = words[0];
			float num = word.Width;
			for (int i = 1; i < words.Count; i++)
			{
				Word word2 = words[i];
				if (word.EndsWith("\n"))
				{
					word.TrimEnd('\n');
					line.AddWord(word);
					lines.Add(line);
					line = new Line();
					word = word2;
					num = word.Width;
				}
				else if (num + word2.Width > width)
				{
					line.AddWord(word);
					lines.Add(line);
					line = new Line();
					word = word2;
					num = word2.Width;
				}
				else
				{
					if (word2.CanCombine(word))
					{
						word.Append(word2);
					}
					else
					{
						line.AddWord(word);
						word = word2;
					}
					num += word2.Width;
				}
			}
			line.AddWord(word);
			lines.Add(line);
		}

		private void BuildWords()
		{
			words.Clear();
			int num = 0;
			int num2 = 0;
			Word word = GetWord(text, num2);
			while (word != null && num++ < 1000)
			{
				words.Add(word);
				num2 += word.Text.Length;
				word = GetWord(text, num2);
			}
			ParseWordsForStyleTags();
		}

		private void ParseWordsForStyleTags()
		{
			bool flag = false;
			bool flag2 = false;
			foreach (Word word in words)
			{
				bool flag3 = (word.IsUrl = !string.IsNullOrEmpty(word.Url));
				if (word.ParseTag("<b>"))
				{
					flag = true;
				}
				if (word.ParseTag("<i>"))
				{
					flag2 = true;
				}
				word.IsBold = flag;
				word.IsItalic = flag2;
				if (flag3)
				{
					if (flag)
					{
						word.SetStyle(flag2 ? urlStyleBoldItalic : urlStyleBold);
					}
					else if (flag2)
					{
						word.SetStyle(urlStyleItalic);
					}
					else
					{
						word.SetStyle(urlStyle);
					}
				}
				else if (flag)
				{
					word.SetStyle(flag2 ? wordStyleBoldItalic : wordStyleBold);
				}
				else if (flag2)
				{
					word.SetStyle(wordStyleItalic);
				}
				else
				{
					word.SetStyle(wordStyle);
				}
				if (word.ParseTag("</b>"))
				{
					flag = false;
				}
				if (word.ParseTag("</i>"))
				{
					flag2 = false;
				}
			}
		}

		private Word GetWord(string sourceText, int startIndex = 0)
		{
			if (string.IsNullOrEmpty(sourceText) || startIndex >= sourceText.Length - 1)
			{
				return null;
			}
			int num = sourceText.IndexOfAny(wordBreakChars, startIndex);
			num = ((num != -1) ? (num + 1) : sourceText.Length);
			string text = sourceText.Substring(startIndex, num - startIndex);
			Link link = GetLink(startIndex);
			string url = ((link != null) ? link.Url : string.Empty);
			return new Word
			{
				Text = text.Replace(' ', '\u00a0'),
				Url = url
			};
		}
	}
}
