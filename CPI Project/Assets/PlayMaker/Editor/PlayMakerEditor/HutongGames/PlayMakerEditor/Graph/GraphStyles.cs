using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor.Graph
{
	public class GraphStyles
	{
		public const float DefaultStateRowHeight = 16f;

		public const float StateMinWidth = 100f;

		public const float StateMaxWidth = 400f;

		public const float StateWidthPadding = 20f;

		public const float DescriptionHeight = 44f;

		public const float MaxFsmDescriptionWidth = 200f;

		public static Color DefaultStateColor = new Color(0.15f, 0.15f, 0.15f);

		public static Color LightTextColor = new Color(1f, 1f, 1f, 0.8f);

		public static Color DarkTextColor = new Color(0f, 0f, 0f, 0.8f);

		public static bool IsInitialized { get; private set; }

		public static Color TitleTextColor { get; private set; }

		public static Color WatermarkTint { get; private set; }

		public static GUIStyle StateTransitionNode { get; private set; }

		public static GUIStyle StateTransitionNodeLast { get; private set; }

		public static GUIStyle TitleNode { get; private set; }

		public static RoundedBoxNode RoundedBox4px { get; private set; }

		public static RoundedBoxNode RoundedBox16px { get; private set; }

		public static RoundedBoxNode PanelNode { get; private set; }

		public static RoundedBoxNode StateNode { get; private set; }

		public static RoundedBoxNode StateNodeClosed { get; private set; }

		public static GUIStyle StateNodeBreakpoint { get; private set; }

		public static GUIStyle StateNodeClosedBreakpoint { get; private set; }

		public static GUIStyle Box { get; private set; }

		public static GUIStyle BoxBottomRadius4px { get; private set; }

		public static GUIStyle BreakpointOn { get; private set; }

		public static GUIStyle BreakpointOff { get; private set; }

		public static void ReInitialize()
		{
			IsInitialized = false;
			Initialize();
		}

		public static bool Initialize()
		{
			if (IsInitialized)
			{
				return false;
			}
			IsInitialized = true;
			TitleTextColor = new Color(1f, 1f, 1f, 0.7f);
			WatermarkTint = new Color(0f, 0f, 0f, 0.075f);
			Box = NewStyle("Graph/Box");
			Box.border = new RectOffset(2, 2, 2, 2);
			RoundedBox4px = new RoundedBoxNode(4);
			RoundedBox16px = new RoundedBoxNode(16);
			BoxBottomRadius4px = NewStyle("Graph/BoxBottomRadius4px");
			BoxBottomRadius4px.border = new RectOffset(6, 6, 2, 6);
			StateTransitionNode = new GUIStyle
			{
				normal = 
				{
					background = Texture2D.whiteTexture,
					textColor = Color.white
				},
				overflow = new RectOffset(1, 1, 1, 0),
				alignment = TextAnchor.MiddleCenter,
				fontSize = 11,
				contentOffset = new Vector2(0f, -2f),
				fixedHeight = 16f
			};
			StateTransitionNodeLast = new GUIStyle(BoxBottomRadius4px)
			{
				overflow = new RectOffset(1, 1, 1, 0),
				alignment = TextAnchor.MiddleCenter,
				fontSize = 11,
				contentOffset = new Vector2(0f, -1f),
				fixedHeight = 16f,
				normal = 
				{
					textColor = Color.white
				}
			};
			StateNode = new RoundedBoxNode(4);
			StateNode.SetOverflow(new RectOffset(1, 1, 4, 0));
			StateNode.box.alignment = TextAnchor.UpperCenter;
			StateNode.box.fontStyle = FontStyle.Bold;
			StateNode.box.fontSize = 12;
			StateNode.box.contentOffset = new Vector2(0f, -2f);
			StateNode.box.padding = new RectOffset(5, 5, 0, 0);
			StateNodeClosed = new RoundedBoxNode(4);
			StateNodeClosed.SetOverflow(new RectOffset(1, 1, 4, 4));
			StateNodeClosed.box.alignment = TextAnchor.UpperCenter;
			StateNodeClosed.box.fontStyle = FontStyle.Bold;
			StateNodeClosed.box.fontSize = 12;
			StateNodeClosed.box.padding = new RectOffset(5, 5, 0, 0);
			PanelNode = new RoundedBoxNode(16);
			PanelNode.box.normal.textColor = TitleTextColor;
			PanelNode.box.fontSize = 20;
			PanelNode.box.fontStyle = FontStyle.Bold;
			PanelNode.box.alignment = TextAnchor.UpperLeft;
			PanelNode.box.padding = new RectOffset(10, 10, 5, 5);
			StateNodeBreakpoint = NewStyle("Graph/StateNodeBreakpoint");
			StateNodeBreakpoint.overflow = new RectOffset(0, 0, 3, 0);
			StateNodeBreakpoint.border = new RectOffset(5, 2, 5, 2);
			StateNodeBreakpoint.fixedWidth = 6f;
			StateNodeBreakpoint.fixedHeight = 16f;
			StateNodeClosedBreakpoint = NewStyle("Graph/StateNodeClosedBreakpoint");
			StateNodeClosedBreakpoint.overflow = new RectOffset(0, 0, 3, 3);
			StateNodeClosedBreakpoint.border = new RectOffset(5, 2, 5, 5);
			StateNodeClosedBreakpoint.fixedWidth = 6f;
			StateNodeClosedBreakpoint.fixedHeight = 16f;
			TitleNode = new GUIStyle(EditorStyles.label)
			{
				fontSize = 20,
				fontStyle = FontStyle.Bold
			};
			BreakpointOn = NewStyle("Graph/Breakpoint");
			BreakpointOff = NewStyle("Graph/BreakpointOff");
			return true;
		}

		public static void Draw(GUIStyle style, Rect pos, GUIContent content = null)
		{
			style.Draw(pos, content, isHover: false, isActive: false, on: false, hasKeyboardFocus: false);
		}

		public static GUIStyle NewStyle(string bgTexture)
		{
			return NewStyle(null, bgTexture);
		}

		public static GUIStyle NewStyle(GUIStyle baseStyle, string bgTexture)
		{
			GUIStyle gUIStyle = ((baseStyle != null) ? new GUIStyle(baseStyle) : new GUIStyle());
			LoadBackground(gUIStyle, bgTexture);
			return gUIStyle;
		}

		private static void LoadBackground(GUIStyle style, string fileName)
		{
			style.normal.background = Resources.Load<Texture2D>(fileName);
			Texture2D texture2D = Resources.Load<Texture2D>(fileName + "@2x");
			if (texture2D != null)
			{
				style.normal.scaledBackgrounds = new Texture2D[1] { texture2D };
			}
		}
	}
}
