using System;
using System.ComponentModel;
using HutongGames.Editor;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	[Localizable(false)]
	public static class FsmEditorStyles
	{
		public enum ColorScheme
		{
			Default,
			DarkBackground,
			LightBackground
		}

		private static bool usingProSkin;

		public const float dragAndDropInsertLineSpacer = 2f;

		public const string toolbarSearchTextFieldStyle = "ToolbarSeachTextField";

		public const string toolbarSearchCancelButtonStyle = "ToolbarSeachCancelButton";

		public const string buttonStyle = "Button";

		public const string labelStyle = "Label";

		public const string toggleStyle = "Toggle";

		public const string boxStyle = "Box";

		public const string newline = "\n";

		public const string tab = "\t";

		public const string tab2 = "\t\t";

		public const float linkAlpha = 0.9f;

		public static float linkAlphaFaded;

		public const float globalLinkAlpha = 0.9f;

		public const float globalLinkAlphaFaded = 0.3f;

		public const float DefaultStateRowHeight = 16f;

		public const float StateWidthPadding = 20f;

		public const float DescriptionHeight = 44f;

		public const float MaxFsmDescriptionWidth = 200f;

		public static Vector2 IconSize;

		public static float StateRowHeight;

		public static readonly Color ErrorTextColor;

		public static readonly Color ErrorTextColorIndie;

		public static readonly Color DimmedStateColor;

		public static readonly Color[] LinkColors;

		public static Color[] FadedColors;

		public static Color FadedLinkColor;

		public static Color[] HighlightColors;

		public static readonly Color[] ActionColors;

		public static readonly float[] LinkWidths;

		private static Color graphTextColor;

		private static float initScale;

		private static bool scaleInitialized;

		private static bool initialized;

		private static Texture2D[] gameStateIcons;

		private static GUIStyle[] logTypeStyles;

		public static Color DefaultBackgroundColor;

		public static float Scale { get; private set; }

		public static bool UsingFlatStyle { get; private set; }

		public static int ScrollBarWidth { get; set; }

		public static Texture2D SplitLine { get; set; }

		public static GUIStyle OutputEventIndicator { get; set; }

		public static GUIStyle ReadonlyObjectField { get; set; }

		public static GUIStyle ReadonlyObjectFieldNone { get; set; }

		public static GUIStyle ErrorTitle { get; set; }

		public static GUIStyle ErrorTitleSelected { get; set; }

		public static GUIStyle ErrorLine { get; set; }

		public static GUIStyle ErrorLineSelected { get; set; }

		public static GUIStyle ResizeHandle { get; set; }

		public static GUIStyle InfoButton { get; set; }

		public static GUIStyle InfoButtonDisabled { get; set; }

		public static GUIStyle Toolbar { get; set; }

		public static GUIStyle ToolbarBottom { get; set; }

		public static GUIStyle ToolbarCheckbox { get; set; }

		public static GUIStyle ToolbarImageButton { get; set; }

		public static GUIStyle InspectorHeader { get; set; }

		public static GUIStyle LogLineFoldout { get; set; }

		public static GUIStyle LogLineFoldoutBackground { get; set; }

		public static GUIStyle SectionTitle { get; set; }

		public static GUIStyle SectionHeader { get; set; }

		public static GUIStyle HintText { get; set; }

		public static GUIStyle StandardMargins { get; set; }

		public static GUIStyle LeftArrowHead { get; set; }

		public static GUIStyle RightArrowHead { get; set; }

		public static GUIStyle GlobalTransitionArrow { get; set; }

		public static Texture2D LogIcon { get; set; }

		public static GUIStyle EventButton { get; set; }

		public static GUIStyle EventGlobalButton { get; set; }

		public static GUIStyle ButtonLeftText { get; set; }

		public static Texture2D InfoIcon { get; set; }

		public static Texture2D WarningIcon { get; set; }

		public static Texture2D ErrorIcon { get; set; }

		public static Texture2D HelpIcon { get; set; }

		public static GUIStyle HelpBoxSolid { get; set; }

		public static Color DefaultSetPropertyColor { get; set; }

		public static GUIStyle StandardPadding { get; private set; }

		public static GUIStyle IconButton { get; private set; }

		public static GUIStyle ToolbarIconButton { get; private set; }

		public static Color GraphBackgroundColor { get; private set; }

		public static Color BackgroundColor { get; private set; }

		public static Color LabelTextColor { get; private set; }

		public static Texture2D SelectedBG { get; private set; }

		public static GUIStyle PropertyListRow { get; private set; }

		public static GUIStyle DragHandle { get; private set; }

		public static GUIStyle LockButton { get; private set; }

		public static GUIStyle NewTag { get; private set; }

		public static GUIStyle TopBarBG { get; private set; }

		public static GUIStyle BottomBarBG { get; private set; }

		public static GUIStyle FlatButton { get; private set; }

		public static GUIStyle TimelineLabelLeft { get; private set; }

		public static GUIStyle TimelineLabelRight { get; private set; }

		public static GUIStyle TimelineBarText { get; private set; }

		public static GUIStyle TimelineDebugLine { get; private set; }

		public static GUIStyle TimelineBar { get; private set; }

		public static GUIStyle DarkPreviewBg { get; private set; }

		public static GUIStyle RightAlignedLabel { get; private set; }

		public static GUIStyle ColorSwatch { get; private set; }

		public static GUIStyle CenteredLabel { get; private set; }

		public static GUIStyle LabelWithWordWrap { get; private set; }

		public static GUIStyle BoldLabelWithWordWrap { get; private set; }

		public static GUIStyle ActionPreviewTitle { get; private set; }

		public static GUIStyle ToolbarTab { get; private set; }

		public static GUIStyle TextAreaWithWordWrap { get; private set; }

		public static GUIStyle TextFieldWithWordWrap { get; private set; }

		public static GUIStyle RichTextLabelWithWordWrap { get; private set; }

		public static GUIStyle Background { get; private set; }

		public static GUIStyle InnerShadow { get; private set; }

		public static GUIStyle InnerGlowBox { get; private set; }

		public static GUIStyle SelectionBox { get; private set; }

		public static GUIStyle DropShadowBox { get; private set; }

		public static GUIStyle SinglePixelFrame { get; private set; }

		public static GUIStyle DoublePixelFrame { get; private set; }

		public static GUIStyle SelectionFrame { get; private set; }

		public static GUIStyle SelectionRect { get; private set; }

		public static GUIStyle CommentNode { get; private set; }

		public static GUIStyle GroupBox { get; private set; }

		public static GUIStyle StateBox { get; private set; }

		public static GUIStyle StateTitleBox { get; private set; }

		public static GUIStyle StateTitleLongBox { get; private set; }

		public static GUIStyle TransitionBox { get; private set; }

		public static GUIStyle TransitionBoxSelected { get; private set; }

		public static GUIStyle GlobalTransitionBox { get; private set; }

		public static GUIStyle StartTransitionBox { get; private set; }

		public static GUIStyle BreakpointOff { get; private set; }

		public static GUIStyle BreakpointOn { get; private set; }

		public static GUIStyle FoldoutClosed { get; private set; }

		public static GUIStyle FoldoutOpen { get; private set; }

		public static GUIStyle FoldoutUp { get; private set; }

		public static GUIStyle FoldoutDown { get; private set; }

		public static Texture2D LineTexture { get; private set; }

		public static Texture2D TitleIcon { get; private set; }

		public static Texture2D LeftArrow { get; private set; }

		public static Texture2D RightArrow { get; private set; }

		public static Texture2D StartArrow { get; private set; }

		public static Texture2D GlobalArrow { get; private set; }

		public static Texture2D StateErrorIcon { get; private set; }

		public static Texture2D BroadcastIcon { get; private set; }

		public static Texture2D SendEventIcon { get; private set; }

		public static Texture2D SendsEventsIcon { get; private set; }

		public static Texture2D ColorIcon { get; private set; }

		public static Texture2D ColorWheelIcon { get; private set; }

		public static Texture2D WanMediumIcon { get; private set; }

		public static Texture2D WanTabIcon { get; private set; }

		public static Texture2D AnimateVariableIcon { get; private set; }

		public static Texture2D AnimationIcon { get; private set; }

		public static Texture2D AnimatorIcon { get; private set; }

		public static Texture2D ApplicationIcon { get; private set; }

		public static Texture2D ArrayIcon { get; private set; }

		public static Texture2D AudioIcon { get; private set; }

		public static Texture2D CameraIcon { get; private set; }

		public static Texture2D CanvasIcon { get; private set; }

		public static Texture2D ConvertIcon { get; private set; }

		public static Texture2D ControllerIcon { get; private set; }

		public static Texture2D DeviceIcon { get; private set; }

		public static Texture2D EffectsIcon { get; private set; }

		public static Texture2D EnumIcon { get; private set; }

		public static Texture2D FavoritesIcon { get; private set; }

		public static Texture2D GameObjectIcon { get; private set; }

		public static Texture2D GuiIcon { get; private set; }

		public static Texture2D GuiElementIcon { get; private set; }

		public static Texture2D GuiLayoutIcon { get; private set; }

		public static Texture2D InputIcon { get; private set; }

		public static Texture2D LightIcon { get; private set; }

		public static Texture2D LogicIcon { get; private set; }

		public static Texture2D MathIcon { get; private set; }

		public static Texture2D MaterialIcon { get; private set; }

		public static Texture2D MeshIcon { get; private set; }

		public static Texture2D MovieCamIcon { get; private set; }

		public static Texture2D SphereColliderIcon { get; private set; }

		public static Texture2D CircleColliderIcon { get; private set; }

		public static Texture2D QuaternionIcon { get; private set; }

		public static Texture2D RectIcon { get; private set; }

		public static Texture2D RectTransformIcon { get; private set; }

		public static Texture2D RecentIcon { get; private set; }

		public static Texture2D RenderIcon { get; private set; }

		public static Texture2D SceneIcon { get; private set; }

		public static Texture2D SpriteIcon { get; private set; }

		public static Texture2D StringIcon { get; private set; }

		public static Texture2D StateMachineIcon { get; private set; }

		public static Texture2D SubstanceIcon { get; private set; }

		public static Texture2D TestsIcon { get; private set; }

		public static Texture2D TransformIcon { get; private set; }

		public static Texture2D Vector2Icon { get; private set; }

		public static Texture2D Vector3Icon { get; private set; }

		public static Texture2D TweenIcon { get; private set; }

		public static Texture2D TrigIcon { get; private set; }

		public static Texture2D TimeIcon { get; private set; }

		public static Texture2D UnityObjectIcon { get; private set; }

		public static Texture2D WwwIcon { get; private set; }

		public static Texture2D DebugIcon { get; private set; }

		public static Texture2D SaveIcon { get; private set; }

		public static Texture2D StopwatchIcon { get; private set; }

		public static Texture2D PoolIcon { get; private set; }

		public static Texture2D GamepadIcon { get; private set; }

		public static GUIStyle Divider { get; private set; }

		public static GUIStyle DividerSequence { get; private set; }

		public static GUIStyle ActionFoldout { get; private set; }

		public static GUIStyle ActionToggle { get; private set; }

		public static GUIStyle ActionTitlebar { get; private set; }

		public static GUIStyle HeaderTitlebar { get; private set; }

		public static GUIStyle ActionTitle { get; private set; }

		public static GUIStyle ActionTitleError { get; private set; }

		public static GUIStyle ActionTitleSelected { get; private set; }

		public static GUIStyle ActionHeader { get; private set; }

		public static GUIStyle ActionHeaderSelected { get; private set; }

		public static GUIStyle CategoryHeader { get; private set; }

		public static GUIStyle CategoryHeaderEditing { get; private set; }

		public static GUIStyle CategoryFoldout { get; private set; }

		public static GUIStyle VersionInfo { get; private set; }

		public static GUIStyle ActionErrorBox { get; private set; }

		public static GUIStyle EventBox { get; private set; }

		public static GUIStyle SelectedEventBox { get; private set; }

		public static GUIStyle TableSectionHeader { get; private set; }

		public static GUIStyle TableRowHeader { get; private set; }

		public static GUIStyle TableRowBox { get; private set; }

		public static GUIStyle TableRowBoxNoDivider { get; private set; }

		public static GUIStyle ErrorBox { get; private set; }

		public static GUIStyle InfoBox { get; private set; }

		public static GUIStyle HintBox { get; private set; }

		public static GUIStyle InlineButton { get; private set; }

		public static GUIStyle MiniButton { get; private set; }

		public static GUIStyle MiniButtonPadded { get; private set; }

		public static GUIStyle MiniToggle { get; private set; }

		public static GUIStyle ActionCategory { get; private set; }

		public static GUIStyle ActionCategoryIcon { get; private set; }

		public static GUIStyle ActionCategoryCount { get; private set; }

		public static GUIStyle ActionItem { get; private set; }

		public static GUIStyle ActionItemSelected { get; private set; }

		public static GUIStyle ActionLabel { get; private set; }

		public static GUIStyle ActionLabelSelected { get; private set; }

		public static GUIStyle BoldLabel { get; private set; }

		public static GUIStyle BoldLabelSelected { get; private set; }

		public static GUIStyle LargeLabel { get; private set; }

		public static GUIStyle LargeLabelSelected { get; private set; }

		public static GUIStyle ErrorCount { get; private set; }

		public static Texture2D NoErrors { get; private set; }

		public static Texture2D Errors { get; private set; }

		public static GUIStyle RightAlignedToolbarDropdown { get; private set; }

		public static GUIStyle ToolbarHeading { get; private set; }

		public static GUIStyle TableRow { get; private set; }

		public static GUIStyle TableRowSelected { get; private set; }

		public static GUIStyle TableRowCheckBox { get; private set; }

		public static GUIStyle LogoLarge { get; private set; }

		public static GUIStyle CommentBox { get; private set; }

		public static GUIStyle CommentBoxEditor { get; private set; }

		public static GUIStyle HintBoxTextOnly { get; private set; }

		public static GUIStyle TextArea { get; private set; }

		public static GUIStyle RichTextHelpBox { get; private set; }

		public static GUIStyle RichTextHelpBoxSolid { get; private set; }

		public static GUIStyle BoldFoldout { get; private set; }

		public static GUIStyle TableRowText { get; private set; }

		public static GUIStyle TableRowTextSelected { get; private set; }

		public static GUIStyle TableRowTextAlignRight { get; private set; }

		public static GUIStyle TableRowTextSelectedAlignRight { get; private set; }

		public static GUIStyle SelectedRow { get; private set; }

		public static GUIStyle InsertLine { get; private set; }

		public static GUIStyle LogBackground { get; private set; }

		public static GUIStyle LogLine { get; private set; }

		public static GUIStyle LogLine2 { get; private set; }

		public static GUIStyle LogLineSelected { get; private set; }

		public static GUIStyle LogLineTimeline { get; private set; }

		public static GUIStyle InlineErrorIcon { get; set; }

		public static Color GuiContentErrorColor { get; private set; }

		public static Color GuiBackgroundErrorColor { get; private set; }

		public static Color MinimapFrameColor { get; private set; }

		public static Color MinimapViewRectColor { get; private set; }

		public static Color WatermarkTint { get; private set; }

		public static Color WatermarkTintSolid { get; private set; }

		public static Texture DefaultWatermark { get; private set; }

		public static GUIStyle Watermark { get; set; }

		public static GUIStyle LargeWatermarkText { get; private set; }

		public static GUIStyle LargeText { get; private set; }

		public static GUIStyle SmallWatermarkText { get; private set; }

		public static GUIStyle LargeTitleText { get; private set; }

		public static GUIStyle LargeTitleWithLogo { get; private set; }

		public static GUIStyle PlaymakerHeader { get; private set; }

		public static GUIStyle MediumTitleText { get; private set; }

		public static GUIStyle WelcomeLink { get; private set; }

		public static Texture BasicsIcon { get; private set; }

		public static Texture DocsIcon { get; private set; }

		public static Texture VideoIcon { get; private set; }

		public static Texture ForumIcon { get; private set; }

		public static Texture SamplesIcon { get; private set; }

		public static Texture PhotonIcon { get; private set; }

		public static Texture AddonsIcon { get; private set; }

		public static Texture BlackBerryAddonIcon { get; set; }

		public static Texture WP8AddonIcon { get; set; }

		public static Texture MetroAddonIcon { get; set; }

		public static Texture BackButton { get; private set; }

		public static GUIStyle DefaultStateBoxStyle { get; private set; }

		public static Color ActiveHighlightColor => HighlightColors[2];

		public static Color PausedHighlightColor => HighlightColors[5];

		public static Color BreakpointHighlightColor => HighlightColors[4];

		public static GUIStyle LogInfo { get; private set; }

		static FsmEditorStyles()
		{
			linkAlphaFaded = 0.3f;
			IconSize = new Vector2(16f, 16f);
			StateRowHeight = 16f;
			ErrorTextColor = new Color(1f, 0f, 0f);
			ErrorTextColorIndie = new Color(0.8f, 0f, 0f);
			DimmedStateColor = new Color(1f, 1f, 1f, 0.5f);
			LinkColors = new Color[6]
			{
				new Color(0.1f, 0.1f, 0.1f),
				new Color(0.24f, 0.38f, 0.57f),
				new Color(0.06f, 0.44f, 0.06f),
				new Color(1f, 0f, 0f),
				new Color(1f, 0f, 0f),
				new Color(0.8f, 0.8f, 0f)
			};
			HighlightColors = new Color[6];
			ActionColors = new Color[6]
			{
				new Color(1f, 1f, 1f),
				new Color(1f, 1f, 1f),
				new Color(0.06f, 1f, 0.06f),
				new Color(1f, 0f, 0f),
				new Color(1f, 1f, 1f),
				new Color(0.8f, 0.8f, 0f)
			};
			LinkWidths = new float[6] { 1.75f, 3f, 2f, 3f, 3f, 1.75f };
			DefaultBackgroundColor = new Color(0.3f, 0.3f, 0.3f);
			EditorApplication.playModeStateChanged += (PlayModeStateChange change) =>
			{
				Reinitialize();
			};
		}

		[Localizable(false)]
		public static bool UsingProSkin()
		{
			return EditorGUIUtility.isProSkin;
		}

		public static bool IsInitialized()
		{
			if (!initialized || !scaleInitialized || usingProSkin != UsingProSkin())
			{
				return false;
			}
			if (SectionHeader.normal.background == null)
			{
				return false;
			}
			return LeftArrow != null;
		}

		public static void Reinitialize()
		{
			initialized = false;
		}

		public static void Init()
		{
			if (!IsInitialized() && Event.current != null)
			{
				InitCommon();
				usingProSkin = UsingProSkin();
				if (usingProSkin)
				{
					InitProSkin();
				}
				else
				{
					InitIndieSkin();
				}
				InspectorHeader = new GUIStyle(ActionCategory)
				{
					padding = new RectOffset(5, 0, 0, 0)
				};
				FsmEditorContent.Init(usingProSkin);
				InitColorScheme(FsmEditorSettings.ColorScheme);
				InitFadedColors();
				SetScale(initScale);
				initialized = true;
			}
		}

		public static Texture2D GetMessageIcon(MessageIcons icon)
		{
			switch (icon)
			{
			case MessageIcons.None:
			case MessageIcons.Custom:
				return null;
			case MessageIcons.Info:
				return InfoIcon;
			case MessageIcons.Warning:
				return WarningIcon;
			case MessageIcons.Error:
				return ErrorIcon;
			case MessageIcons.Help:
				return HelpIcon;
			case MessageIcons.PlayMaker:
				return WanMediumIcon;
			default:
				UnityEngine.Debug.LogError("Missing Message Icon: " + icon);
				return null;
			}
		}

		public static Texture2D TextureFromColor(float grey, float alpha = 0f)
		{
			return TextureFromColor(new Color(grey, grey, grey), alpha);
		}

		public static Texture2D TextureFromColor(Color color, float alpha = 0f)
		{
			Texture2D texture2D = new Texture2D(2, 2, TextureFormat.ARGB32, mipChain: false);
			if (alpha > 0f)
			{
				color.a = alpha;
			}
			texture2D.SetPixel(0, 0, color);
			texture2D.SetPixel(1, 0, color);
			texture2D.SetPixel(0, 1, color);
			texture2D.SetPixel(1, 1, color);
			texture2D.Apply();
			return texture2D;
		}

		private static void LoadStyleBackground(GUIStyle style, string resourceName, int width, int height, FilterMode filterMode = FilterMode.Bilinear)
		{
			style.normal.background = Files.LoadEmbeddedTexture(resourceName, width, height, filterMode);
			Texture2D texture2D = Files.LoadEmbeddedTexture(resourceName + "@2x", width * 2, height * 2, filterMode);
			if (texture2D != null)
			{
				style.normal.scaledBackgrounds = new Texture2D[1] { texture2D };
			}
		}

		private static void InitCommon()
		{
			UsingFlatStyle = EditorGUIUtility.singleLineHeight > 16f;
			ScrollBarWidth = (int)GUI.skin.verticalScrollbar.fixedWidth;
			linkAlphaFaded = 0.3f;
			if (FsmEditorSettings.ColorScheme == ColorScheme.LightBackground || !usingProSkin)
			{
				linkAlphaFaded = 0.5f;
			}
			ResizeHandle = new GUIStyle();
			LoadStyleBackground(ResizeHandle, "resizeHandle", 16, 16);
			InfoButton = new GUIStyle(EditorStyles.label);
			InfoButtonDisabled = new GUIStyle(InfoButton);
			Toolbar = new GUIStyle(EditorStyles.toolbar);
			ToolbarBottom = (UsingFlatStyle ? new GUIStyle("ToolbarBottom") : EditorStyles.toolbar);
			ToolbarCheckbox = new GUIStyle(EditorStyles.toggle);
			if (UsingFlatStyle)
			{
				ToolbarCheckbox.margin.top++;
				ToolbarCheckbox.padding.bottom += 2;
			}
			else
			{
				ToolbarCheckbox.margin = new RectOffset();
				ToolbarCheckbox.padding = new RectOffset(15, 3, 2, 2);
			}
			ToolbarImageButton = new GUIStyle(EditorStyles.toolbarButton)
			{
				padding = new RectOffset(6, 6, 0, 0)
			};
			ReadonlyObjectField = new GUIStyle("TextField")
			{
				fixedHeight = EditorGUIUtility.singleLineHeight,
				imagePosition = ImagePosition.ImageLeft
			};
			ReadonlyObjectFieldNone = new GUIStyle("TextField")
			{
				fixedHeight = EditorGUIUtility.singleLineHeight,
				imagePosition = ImagePosition.TextOnly
			};
			SectionTitle = new GUIStyle(EditorStyles.largeLabel)
			{
				fontSize = 14,
				margin = 
				{
					top = 10
				},
				normal = 
				{
					textColor = (EditorGUIUtility.isProSkin ? new Color(0.7f, 0.7f, 0.7f, 1f) : new Color(0.2f, 0.2f, 0.2f, 1f))
				}
			};
			SectionHeader = new GUIStyle(EditorStyles.label)
			{
				alignment = TextAnchor.MiddleLeft,
				normal = 
				{
					background = TextureFromColor(182f / 255f)
				},
				margin = new RectOffset(0, 0, 5, 0),
				padding = new RectOffset(5, 0, 0, 0),
				fixedHeight = 21f
			};
			LogLineFoldout = new GUIStyle(EditorStyles.foldout)
			{
				fontStyle = FontStyle.Bold,
				normal = 
				{
					textColor = Color.white
				},
				active = 
				{
					textColor = Color.white
				},
				onActive = 
				{
					textColor = Color.white
				},
				onNormal = 
				{
					textColor = Color.white
				},
				onFocused = 
				{
					textColor = Color.white
				}
			};
			LogLineFoldoutBackground = new GUIStyle(SectionHeader)
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("logEntryBox", 16, 16),
					textColor = Color.white
				}
			};
			HintText = new GUIStyle(EditorStyles.label)
			{
				alignment = TextAnchor.UpperLeft,
				padding = EditorStyles.textField.padding
			};
			StandardMargins = new GUIStyle
			{
				padding = new RectOffset(5, 4, 0, 0)
			};
			LeftArrowHead = new GUIStyle();
			LoadStyleBackground(LeftArrowHead, "leftArrow", 17, 11);
			RightArrowHead = new GUIStyle();
			LoadStyleBackground(RightArrowHead, "rightArrow", 17, 11);
			GlobalTransitionArrow = new GUIStyle();
			LoadStyleBackground(GlobalTransitionArrow, "globalArrow", 16, 32);
			DefaultSetPropertyColor = new Color(64f / 255f, 132f / 255f, 142f / 255f);
			graphTextColor = new Color(1f, 1f, 1f, 0.7f);
			LabelTextColor = EditorStyles.label.normal.textColor;
			BackgroundColor = (EditorGUIUtility.isProSkin ? new Color32(63, 63, 63, byte.MaxValue) : new Color32(151, 151, 151, byte.MaxValue));
			GraphBackgroundColor = BackgroundColor;
			if (FsmEditorSettings.ColorScheme == ColorScheme.LightBackground)
			{
				GraphBackgroundColor = new Color32(151, 151, 151, byte.MaxValue);
			}
			else if (FsmEditorSettings.ColorScheme == ColorScheme.DarkBackground)
			{
				GraphBackgroundColor = new Color32(63, 63, 63, byte.MaxValue);
			}
			InfoIcon = (Texture2D)GUIHelpers.GetBuiltinIcon("console.infoicon");
			WarningIcon = (Texture2D)GUIHelpers.GetBuiltinIcon("console.warnicon");
			ErrorIcon = (Texture2D)GUIHelpers.GetBuiltinIcon("console.erroricon");
			HelpIcon = (Texture2D)GUIHelpers.GetBuiltinIcon("_Help");
			LogIcon = (Texture2D)GUIHelpers.GetBuiltinIcon("d_UnityEditor.ConsoleWindow");
			ButtonLeftText = new GUIStyle("Button")
			{
				alignment = TextAnchor.MiddleLeft
			};
			EventButton = ButtonLeftText;
			EventButton.padding.left = 20;
			EventGlobalButton = new GUIStyle(EventButton);
			EventGlobalButton.padding.left = 26;
			HelpBoxSolid = new GUIStyle(EditorStyles.helpBox)
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("noteBackground", 11, 8)
				}
			};
			RichTextHelpBox = new GUIStyle(EditorStyles.helpBox)
			{
				richText = true
			};
			RichTextHelpBoxSolid = new GUIStyle(HelpBoxSolid)
			{
				richText = true
			};
			IconButton = new GUIStyle();
			ToolbarIconButton = new GUIStyle(IconButton)
			{
				padding = new RectOffset(4, 4, 2, 2)
			};
			BottomBarBG = new GUIStyle("ProjectBrowserBottomBarBg");
			BottomBarBG.stretchHeight = false;
			BottomBarBG.padding.top += 4;
			BottomBarBG.padding.bottom += 6;
			TopBarBG = new GUIStyle("ProjectBrowserTopBarBg");
			TopBarBG.fixedHeight = 0f;
			TopBarBG.border = new RectOffset(0, 0, 0, 1);
			TopBarBG.padding = new RectOffset(2, 0, 0, 0);
			FoldoutClosed = new GUIStyle("IN foldout");
			FoldoutClosed.padding = new RectOffset(16, 0, 0, 0);
			FoldoutClosed.margin = new RectOffset(0, 0, 1, 0);
			FoldoutOpen = new GUIStyle(FoldoutClosed);
			FoldoutOpen.normal.background = FoldoutOpen.onNormal.background;
			FoldoutDown = new GUIStyle
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("GroupFoldoutDown", 27, 16)
				}
			};
			FoldoutUp = new GUIStyle(FoldoutDown)
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("GroupFoldoutUp", 27, 16)
				}
			};
			LockButton = new GUIStyle("IN LockButton");
			DragHandle = new GUIStyle("RL DragHandle");
			DragHandle.alignment = TextAnchor.MiddleCenter;
			DragHandle.margin = new RectOffset(5, 5, 5, 5);
			DragHandle.padding = new RectOffset(5, 5, 5, 5);
			PropertyListRow = new GUIStyle
			{
				padding = new RectOffset(5, 5, 0, 0)
			};
			FlatButton = new GUIStyle
			{
				normal = 
				{
					textColor = BackgroundColor,
					background = TextureFromColor(LabelTextColor, 0.5f)
				},
				fontSize = 12,
				border = new RectOffset(5, 0, 2, 2),
				padding = new RectOffset(3, 3, 3, 3),
				margin = new RectOffset(3, 3, 1, 1),
				alignment = TextAnchor.MiddleLeft,
				fixedHeight = 22f
			};
			TimelineBarText = new GUIStyle
			{
				normal = 
				{
					textColor = Color.white
				},
				alignment = TextAnchor.MiddleLeft,
				padding = new RectOffset(2, 0, 0, 1)
			};
			TimelineLabelLeft = new GUIStyle(TimelineBarText)
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("smallLeftArrow", 6, 20, FilterMode.Point)
				},
				border = new RectOffset(5, 0, 0, 0),
				padding = new RectOffset(6, 0, 0, 1)
			};
			TimelineLabelRight = new GUIStyle(TimelineBarText)
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("smallRightArrow", 6, 20, FilterMode.Point)
				},
				border = new RectOffset(0, 5, 0, 0),
				padding = new RectOffset(0, 6, 0, 1)
			};
			TimelineDebugLine = new GUIStyle
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("whiteVertical", 5, 2),
					textColor = Color.white
				},
				fixedWidth = 5f
			};
			TimelineBar = new GUIStyle
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("timelineBar", 4, 16, FilterMode.Point)
				},
				border = new RectOffset(1, 1, 1, 1)
			};
			DarkPreviewBg = new GUIStyle
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("darkPreviewBg", 32, 32)
				},
				border = new RectOffset(13, 13, 13, 13)
			};
			ColorSwatch = new GUIStyle("Box")
			{
				border = new RectOffset(2, 2, 2, 2),
				margin = (UsingFlatStyle ? new RectOffset(0, 4, 4, 1) : new RectOffset(0, 4, 2, 2))
			};
			LoadStyleBackground(ColorSwatch, "swatchBox", 16, 16);
			RightAlignedLabel = new GUIStyle(EditorStyles.label)
			{
				alignment = TextAnchor.MiddleRight
			};
			CenteredLabel = new GUIStyle(EditorStyles.label)
			{
				alignment = TextAnchor.MiddleCenter
			};
			TextAreaWithWordWrap = new GUIStyle(EditorStyles.textField)
			{
				wordWrap = true
			};
			TextFieldWithWordWrap = new GUIStyle(EditorStyles.textField)
			{
				wordWrap = true
			};
			LabelWithWordWrap = new GUIStyle(EditorStyles.label)
			{
				wordWrap = true
			};
			RichTextLabelWithWordWrap = new GUIStyle(LabelWithWordWrap)
			{
				richText = true
			};
			BoldLabelWithWordWrap = new GUIStyle(EditorStyles.boldLabel)
			{
				wordWrap = true
			};
			TextArea = new GUIStyle(EditorStyles.textField)
			{
				wordWrap = true
			};
			ToolbarTab = new GUIStyle(EditorStyles.toolbarButton);
			ActionPreviewTitle = new GUIStyle(BoldLabelWithWordWrap)
			{
				padding = new RectOffset(2, 2, -3, 5)
			};
			LogoLarge = new GUIStyle
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("playMakerLogo", 256, 67)
				},
				margin = new RectOffset(4, 4, 4, 8),
				fixedWidth = 256f,
				fixedHeight = 67f
			};
			RightAlignedToolbarDropdown = new GUIStyle(EditorStyles.toolbarDropDown)
			{
				alignment = TextAnchor.MiddleRight
			};
			ToolbarHeading = new GUIStyle(EditorStyles.toolbarButton)
			{
				alignment = TextAnchor.MiddleLeft
			};
			ErrorCount = new GUIStyle(EditorStyles.toolbarButton)
			{
				padding = new RectOffset(21, 5, 2, 2),
				alignment = TextAnchor.MiddleLeft
			};
			Errors = Files.LoadTexture("errorCount", 14, 14);
			NoErrors = Files.LoadTexture("noErrors", 14, 14);
			Background = new GUIStyle
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("graphBackground", 32, 32)
				},
				border = new RectOffset(16, 16, 20, 10)
			};
			InnerShadow = new GUIStyle
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("innerGlowBox", 32, 32)
				},
				border = new RectOffset(14, 14, 14, 14)
			};
			InnerGlowBox = new GUIStyle
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture(UsingFlatStyle ? "innerGlowBox_flat" : "innerGlowBox", 32, 32)
				},
				border = new RectOffset(14, 14, 14, 14)
			};
			SelectionBox = new GUIStyle
			{
				border = new RectOffset(11, 11, 11, 11),
				margin = new RectOffset(3, 3, 3, 3),
				overflow = new RectOffset(10, 10, 10, 10)
			};
			LoadStyleBackground(SelectionBox, "outerGlow", 32, 32);
			SelectionRect = new GUIStyle
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("selectionRect", 8, 8)
				},
				border = new RectOffset(3, 3, 3, 3)
			};
			DropShadowBox = new GUIStyle
			{
				border = new RectOffset(31, 31, 16, 16),
				margin = new RectOffset(3, 3, 3, 3),
				overflow = new RectOffset(15, 15, 15, 15)
			};
			LoadStyleBackground(DropShadowBox, "dropShadowBox", 64, 64);
			StateBox = new GUIStyle
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("stateBox", 16, 16)
				},
				border = new RectOffset(2, 2, 2, 2),
				overflow = new RectOffset(1, 1, 2, 1)
			};
			StateTitleBox = new GUIStyle
			{
				normal = 
				{
					textColor = graphTextColor
				},
				border = new RectOffset(1, 1, 1, 1),
				alignment = TextAnchor.MiddleCenter,
				fontStyle = FontStyle.Bold,
				fontSize = 12,
				contentOffset = new Vector2(0f, -1f),
				fixedHeight = StateRowHeight,
				padding = new RectOffset(5, 5, 0, 0),
				overflow = new RectOffset(0, 0, 1, 0)
			};
			LoadStyleBackground(StateTitleBox, "stateTitleBox", 16, 16);
			DefaultStateBoxStyle = new GUIStyle(StateTitleBox);
			StateTitleLongBox = new GUIStyle(StateTitleBox)
			{
				alignment = TextAnchor.MiddleLeft
			};
			CommentNode = new GUIStyle
			{
				normal = 
				{
					background = Texture2D.whiteTexture
				},
				padding = new RectOffset(5, 5, 5, 5)
			};
			GroupBox = new GUIStyle(StateTitleBox)
			{
				border = new RectOffset(2, 2, 17, 2),
				fixedHeight = 0f,
				alignment = TextAnchor.UpperLeft,
				overflow = new RectOffset(0, 0, 16, 0),
				padding = 
				{
					top = -15
				}
			};
			LoadStyleBackground(GroupBox, "groupBox", 16, 20);
			TransitionBox = new GUIStyle
			{
				normal = 
				{
					textColor = Color.white
				},
				border = new RectOffset(4, 4, 2, 2),
				fixedHeight = StateRowHeight,
				alignment = TextAnchor.MiddleCenter
			};
			LoadStyleBackground(TransitionBox, "transitionBox", 16, 16);
			TransitionBoxSelected = new GUIStyle(TransitionBox)
			{
				normal = 
				{
					textColor = graphTextColor
				}
			};
			LoadStyleBackground(TransitionBoxSelected, "transitionBoxSelected", 16, 16);
			OutputEventIndicator = new GUIStyle
			{
				border = new RectOffset(8, 8, 0, 0),
				fixedHeight = StateRowHeight,
				overflow = new RectOffset(12, 12, 0, 0)
			};
			LoadStyleBackground(OutputEventIndicator, "outputEvent", 20, 16);
			GlobalTransitionBox = new GUIStyle(TransitionBox)
			{
				normal = 
				{
					textColor = new Color(0.8f, 0.8f, 0.8f)
				},
				fontStyle = FontStyle.Bold,
				contentOffset = new Vector2(0f, -1f)
			};
			LoadStyleBackground(GlobalTransitionBox, "globalTransitionBox", 16, 16);
			StartTransitionBox = new GUIStyle(GlobalTransitionBox)
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("startTransitionBox", 16, 16)
				},
				fontStyle = FontStyle.Bold
			};
			LoadStyleBackground(StartTransitionBox, "startTransitionBox", 16, 16);
			SinglePixelFrame = new GUIStyle
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("singlePixelFrame", 16, 16)
				},
				border = new RectOffset(8, 8, 8, 8),
				padding = new RectOffset(0, 0, -10, 0)
			};
			DoublePixelFrame = new GUIStyle
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("doublePixelFrame", 16, 16)
				},
				border = new RectOffset(8, 8, 8, 8),
				padding = new RectOffset(0, 0, -10, 0)
			};
			SelectionFrame = new GUIStyle(DoublePixelFrame)
			{
				overflow = new RectOffset(0, 0, 2, 0)
			};
			BreakpointOff = new GUIStyle
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("breakpointOff", 5, 16)
				},
				overflow = new RectOffset(0, 0, 1, 0)
			};
			BreakpointOn = new GUIStyle
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("breakpointOn", 5, 16)
				},
				overflow = new RectOffset(0, 0, 1, 0)
			};
			TitleIcon = Files.LoadEmbeddedTexture("wanIcon", 20, 20);
			LineTexture = Files.LoadEmbeddedTexture("line", 2, 4);
			LeftArrow = Files.LoadTexture("leftArrow", 17, 12);
			RightArrow = Files.LoadEmbeddedTexture("rightArrow", 17, 12);
			StartArrow = Files.LoadEmbeddedTexture("startArrow", 28, 64);
			GlobalArrow = Files.LoadEmbeddedTexture("globalArrow", 16, 32);
			StateErrorIcon = Files.LoadTexture("errorCount", 14, 14);
			BroadcastIcon = Files.LoadTexture("broadcastIcon", 16, 16);
			SendEventIcon = Files.LoadTexture("sendEventIcon", 16, 16);
			SendsEventsIcon = Files.LoadTexture("SendsEventsIcon", 10, 16);
			ColorIcon = Files.LoadEmbeddedTexture("colorIcon", 64, 64);
			ColorWheelIcon = Files.LoadEmbeddedTexture("colorWheelIcon", 32, 32);
			WanMediumIcon = Files.LoadEmbeddedTexture("wanMedium", 32, 32);
			WanTabIcon = Files.LoadEmbeddedTexture("wanTabIcon", 64, 64);
			AnimateVariableIcon = Files.LoadEmbeddedTexture("animateVariableIcon", 64, 64);
			AnimationIcon = Files.LoadEmbeddedTexture("animationIcon", 64, 64);
			AnimatorIcon = Files.LoadEmbeddedTexture("animatorIcon", 64, 64);
			ApplicationIcon = Files.LoadEmbeddedTexture("applicationIcon", 64, 64);
			ArrayIcon = Files.LoadEmbeddedTexture("arrayIcon", 64, 64);
			AudioIcon = Files.LoadEmbeddedTexture("audioIcon", 64, 64);
			CameraIcon = Files.LoadEmbeddedTexture("cameraIcon", 64, 64);
			CanvasIcon = Files.LoadEmbeddedTexture("canvasIcon", 64, 64);
			ConvertIcon = Files.LoadEmbeddedTexture("convertIcon", 64, 64);
			TestsIcon = Files.LoadEmbeddedTexture("testsIcon", 64, 64);
			ControllerIcon = Files.LoadEmbeddedTexture("controllerIcon", 64, 64);
			DeviceIcon = Files.LoadEmbeddedTexture("deviceIcon", 64, 64);
			EffectsIcon = Files.LoadEmbeddedTexture("effectsIcon", 64, 64);
			EnumIcon = Files.LoadEmbeddedTexture("enumIcon", 64, 64);
			FavoritesIcon = Files.LoadEmbeddedTexture("favoritesIcon", 64, 64);
			GameObjectIcon = Files.LoadEmbeddedTexture("gameobjectIcon", 64, 64);
			GuiIcon = Files.LoadEmbeddedTexture("guiIcon", 64, 64);
			GuiElementIcon = Files.LoadEmbeddedTexture("guiElementIcon", 64, 64);
			GuiLayoutIcon = Files.LoadEmbeddedTexture("guiLayoutIcon", 64, 64);
			InputIcon = Files.LoadEmbeddedTexture("inputIcon", 64, 64);
			LightIcon = Files.LoadEmbeddedTexture("lightIcon", 64, 64);
			LogicIcon = Files.LoadEmbeddedTexture("logicIcon", 64, 64);
			MathIcon = Files.LoadEmbeddedTexture("mathIcon", 64, 64);
			MaterialIcon = Files.LoadEmbeddedTexture("materialIcon", 64, 64);
			MeshIcon = Files.LoadEmbeddedTexture("meshIcon", 64, 64);
			RectIcon = Files.LoadEmbeddedTexture("rectIcon", 64, 64);
			RectTransformIcon = Files.LoadEmbeddedTexture("rectTransformIcon", 64, 64);
			RenderIcon = Files.LoadEmbeddedTexture("renderIcon", 64, 64);
			RecentIcon = Files.LoadEmbeddedTexture("recentIcon", 64, 64);
			SceneIcon = Files.LoadEmbeddedTexture("sceneIcon", 64, 64);
			SaveIcon = Files.LoadEmbeddedTexture("saveIcon", 64, 64);
			SphereColliderIcon = Files.LoadEmbeddedTexture("sphereColliderIcon", 64, 64);
			CircleColliderIcon = Files.LoadEmbeddedTexture("circleColliderIcon", 64, 64);
			StopwatchIcon = Files.LoadEmbeddedTexture("stopwatchIcon", 64, 64);
			StateMachineIcon = Files.LoadEmbeddedTexture("playmakerIcon", 64, 64);
			StringIcon = Files.LoadEmbeddedTexture("stringIcon", 64, 64);
			SpriteIcon = Files.LoadEmbeddedTexture("spriteIcon", 64, 64);
			SubstanceIcon = Files.LoadEmbeddedTexture("substanceIcon", 64, 64);
			TimeIcon = Files.LoadEmbeddedTexture("timeIcon", 64, 64);
			TransformIcon = Files.LoadEmbeddedTexture("transformIcon", 64, 64);
			QuaternionIcon = Files.LoadEmbeddedTexture("quaternionIcon", 64, 64);
			Vector2Icon = Files.LoadEmbeddedTexture("vector2Icon", 64, 64);
			Vector3Icon = Files.LoadEmbeddedTexture("vector3Icon", 64, 64);
			MovieCamIcon = Files.LoadEmbeddedTexture("videoIcon", 64, 64);
			UnityObjectIcon = Files.LoadEmbeddedTexture("unityObjectIcon", 64, 64);
			DebugIcon = Files.LoadEmbeddedTexture("debugIcon", 64, 64);
			WwwIcon = Files.LoadEmbeddedTexture("wwwIcon", 64, 64);
			TweenIcon = Files.LoadEmbeddedTexture("tweenIcon", 64, 64);
			TrigIcon = Files.LoadEmbeddedTexture("trigIcon", 64, 64);
			PoolIcon = Files.LoadEmbeddedTexture("poolIcon", 64, 64);
			GamepadIcon = Files.LoadEmbeddedTexture("gamepadIcon", 64, 64);
			gameStateIcons = new Texture2D[5]
			{
				null,
				Files.LoadTexture("playIcon", 64, 64),
				Files.LoadTexture("breakIcon", 64, 64),
				Files.LoadTexture("pauseIcon", 64, 64),
				Files.LoadTexture("errorIcon", 64, 64)
			};
			NewTag = new GUIStyle("Label")
			{
				alignment = TextAnchor.MiddleRight,
				padding = new RectOffset(0, 4, 0, 0),
				richText = true
			};
			CommentBox = new GUIStyle
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("infoBox", 16, 16),
					textColor = graphTextColor
				},
				border = new RectOffset(2, 2, 2, 2),
				padding = new RectOffset(5, 5, 3, 3),
				margin = new RectOffset(3, 3, 3, 3),
				alignment = TextAnchor.UpperLeft,
				wordWrap = true,
				font = EditorStyles.standardFont,
				clipping = TextClipping.Clip
			};
			Divider = new GUIStyle
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("divider_flat", 32, 2, FilterMode.Point)
				},
				border = new RectOffset(1, 1, 2, 0),
				fixedHeight = 2f
			};
			DividerSequence = new GUIStyle
			{
				border = new RectOffset(37, 0, 0, 0),
				fixedHeight = 12f
			};
			LoadStyleBackground(DividerSequence, "dividerSequence", 42, 12);
			InlineButton = new GUIStyle("Button")
			{
				margin = new RectOffset(0, 4, 2, 0),
				fixedHeight = EditorGUIUtility.singleLineHeight
			};
			MiniToggle = new GUIStyle(InlineButton)
			{
				padding = new RectOffset(0, 0, 0, 0),
				margin = new RectOffset(0, 3, 2, 0),
				fixedWidth = 18f,
				stretchWidth = false
			};
			MiniButton = new GUIStyle(EditorStyles.miniButton)
			{
				overflow = new RectOffset(0, 0, 0, 2),
				padding = new RectOffset(0, 0, 0, 0),
				margin = new RectOffset(0, 0, 3, 2),
				stretchWidth = false,
				stretchHeight = false
			};
			MiniButtonPadded = new GUIStyle(EditorStyles.miniButton)
			{
				overflow = new RectOffset(0, 0, 0, 2),
				padding = new RectOffset(0, 0, 0, 0),
				stretchWidth = false,
				stretchHeight = false
			};
			if (UsingFlatStyle)
			{
				MiniButtonPadded.margin.right++;
				MiniButtonPadded.margin.left = 0;
				MiniButtonPadded.overflow = new RectOffset();
			}
			ActionFoldout = new GUIStyle(EditorStyles.foldout)
			{
				fixedWidth = 15f,
				margin = new RectOffset(2, 0, 0, 0)
			};
			ActionToggle = new GUIStyle(EditorStyles.toggle)
			{
				fixedWidth = 17f,
				margin = new RectOffset(0, 0, 0, 0)
			};
			if (!UsingFlatStyle)
			{
				ActionToggle.overflow = new RectOffset(0, 0, -1, 0);
			}
			ActionTitlebar = new GUIStyle("IN Title")
			{
				padding = new RectOffset(2, 0, 4, 0),
				margin = new RectOffset(0, 0, 0, 0),
				fixedHeight = 22f
			};
			HeaderTitlebar = new GUIStyle(ActionTitlebar)
			{
				normal = 
				{
					background = null
				},
				onNormal = 
				{
					background = null
				},
				active = 
				{
					background = null
				},
				onActive = 
				{
					background = null
				}
			};
			ActionTitle = new GUIStyle(EditorStyles.boldLabel)
			{
				alignment = TextAnchor.UpperLeft,
				padding = new RectOffset(2, 0, 0, 0),
				margin = new RectOffset(0, 0, 0, 0),
				fixedHeight = 20f
			};
			ActionTitleError = new GUIStyle(ActionTitle)
			{
				normal = 
				{
					textColor = new Color(0.7f, 0.7f, 0.7f)
				}
			};
			ActionTitleSelected = new GUIStyle(ActionTitle)
			{
				normal = 
				{
					textColor = Color.white
				},
				onHover = 
				{
					textColor = Color.white
				},
				hover = 
				{
					textColor = Color.white
				},
				onActive = 
				{
					textColor = Color.white
				},
				active = 
				{
					textColor = Color.white
				},
				onFocused = 
				{
					textColor = Color.white
				},
				focused = 
				{
					textColor = Color.white
				}
			};
			ActionHeader = new GUIStyle(EditorStyles.largeLabel)
			{
				padding = new RectOffset(0, 0, 0, 0),
				fontSize = 16,
				alignment = TextAnchor.UpperLeft,
				contentOffset = new Vector2(-1f, -3f)
			};
			ActionHeaderSelected = new GUIStyle(ActionHeader)
			{
				normal = 
				{
					textColor = Color.white
				}
			};
			CategoryHeader = new GUIStyle(ActionHeader)
			{
				padding = new RectOffset(4, 0, 8, 0)
			};
			CategoryHeaderEditing = new GUIStyle(EditorStyles.textField)
			{
				alignment = TextAnchor.MiddleLeft,
				padding = new RectOffset(3, 0, 0, 0),
				margin = new RectOffset(4, 4, 8, 8),
				fontSize = CategoryHeader.fontSize,
				fixedHeight = CategoryHeader.fontSize + 8
			};
			StandardPadding = new GUIStyle
			{
				padding = new RectOffset(2, 0, 3, 0)
			};
			SelectedBG = Files.LoadEmbeddedTexture("selectedColor", 2, 2);
			SelectedRow = new GUIStyle
			{
				normal = 
				{
					background = SelectedBG,
					textColor = Color.white
				},
				padding = new RectOffset(2, 0, 4, 0),
				margin = new RectOffset(0, 0, 0, 0),
				fixedHeight = ActionTitlebar.fixedHeight
			};
			CategoryFoldout = new GUIStyle(EditorStyles.foldout);
			InfoBox = new GUIStyle
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("infoBox", 16, 16),
					textColor = LabelTextColor
				},
				border = new RectOffset(2, 2, 2, 2),
				padding = new RectOffset(5, 5, 3, 3),
				margin = new RectOffset(5, 5, 3, 3),
				alignment = TextAnchor.LowerLeft,
				wordWrap = true
			};
			HintBox = new GUIStyle(InfoBox)
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("hintBox", 16, 16),
					textColor = Color.white
				}
			};
			ErrorBox = new GUIStyle(InfoBox)
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("errorBox", 16, 16),
					textColor = ErrorTextColor
				}
			};
			ActionErrorBox = new GUIStyle(ErrorBox);
			EventBox = new GUIStyle
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("transitionBox", 16, 16)
				},
				border = new RectOffset(5, 5, 5, 5),
				padding = new RectOffset(5, 0, 3, 0),
				alignment = TextAnchor.MiddleLeft,
				fixedHeight = 20f
			};
			SelectedEventBox = new GUIStyle(EventBox)
			{
				normal = 
				{
					background = SelectedBG,
					textColor = Color.white
				},
				fixedHeight = 22f
			};
			TableRowBox = new GUIStyle
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("tableRowBox", 16, 16)
				},
				border = new RectOffset(5, 5, 5, 5),
				padding = new RectOffset(5, 0, 3, 0),
				alignment = TextAnchor.MiddleLeft,
				fixedHeight = 22f
			};
			TableRowBoxNoDivider = new GUIStyle
			{
				border = new RectOffset(5, 5, 5, 5),
				padding = new RectOffset(5, 0, 3, 0),
				alignment = TextAnchor.MiddleLeft,
				fixedHeight = 22f
			};
			TableRowHeader = new GUIStyle("Label")
			{
				alignment = TextAnchor.MiddleLeft,
				margin = new RectOffset(0, 0, 1, 0),
				padding = new RectOffset()
			};
			TableSectionHeader = new GUIStyle(TableRowHeader)
			{
				margin = new RectOffset(2, 0, 0, 0),
				padding = new RectOffset(0, 0, 0, 1)
			};
			VersionInfo = new GUIStyle
			{
				padding = new RectOffset(5, 5, 0, 0),
				alignment = TextAnchor.LowerRight
			};
			LogInfo = new GUIStyle
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("logInfoIcon", 20, 20),
					textColor = EditorStyles.label.normal.textColor
				},
				border = new RectOffset(20, 0, 0, 0),
				padding = new RectOffset(24, 0, 0, 0),
				margin = new RectOffset(3, 3, 0, 0),
				alignment = TextAnchor.MiddleLeft,
				fixedHeight = 20f
			};
			GUIStyle gUIStyle = new GUIStyle(LogInfo);
			GUIStyle gUIStyle2 = new GUIStyle(LogInfo)
			{
				normal = 
				{
					background = null
				},
				fontStyle = FontStyle.Bold
			};
			GUIStyle gUIStyle3 = new GUIStyle(gUIStyle2);
			GUIStyle gUIStyle4 = new GUIStyle(LogInfo)
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("logWarningIcon", 20, 20)
				}
			};
			GUIStyle gUIStyle5 = new GUIStyle(LogInfo)
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("logErrorIcon", 20, 20)
				}
			};
			GUIStyle gUIStyle6 = new GUIStyle(LogInfo)
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("logTransitionIcon", 20, 20)
				}
			};
			logTypeStyles = new GUIStyle[11]
			{
				LogInfo, gUIStyle4, gUIStyle5, LogInfo, gUIStyle6, LogInfo, gUIStyle6, LogInfo, gUIStyle, gUIStyle2,
				gUIStyle3
			};
			ActionCategory = new GUIStyle(EditorStyles.label)
			{
				alignment = TextAnchor.MiddleLeft,
				normal = 
				{
					background = TextureFromColor(182f / 255f),
					textColor = new Color(0.3f, 0.3f, 0.3f)
				},
				active = 
				{
					background = TextureFromColor(2f / 3f)
				},
				margin = new RectOffset(4, 4, 6, 6),
				padding = new RectOffset(28, 0, 0, 0),
				fontStyle = FontStyle.Bold,
				fixedHeight = 22f
			};
			ActionCategory.active.textColor = Color.black;
			ActionCategory.onNormal = ActionCategory.active;
			ActionCategory.onActive = ActionCategory.active;
			ActionCategoryIcon = new GUIStyle
			{
				alignment = TextAnchor.MiddleLeft,
				padding = new RectOffset(7, 1, 2, 2)
			};
			ActionCategoryCount = new GUIStyle("Label")
			{
				alignment = TextAnchor.MiddleRight,
				padding = new RectOffset(0, 4, 0, 0)
			};
			ActionItem = new GUIStyle
			{
				normal = 
				{
					textColor = EditorStyles.label.normal.textColor
				},
				padding = new RectOffset(25, 0, 0, 0),
				margin = new RectOffset(3, 3, 0, 0),
				alignment = TextAnchor.UpperLeft,
				fixedHeight = 16f
			};
			ActionItemSelected = new GUIStyle(ActionItem)
			{
				normal = 
				{
					background = SelectedBG,
					textColor = Color.white
				}
			};
			ErrorLine = new GUIStyle
			{
				normal = 
				{
					textColor = EditorStyles.label.normal.textColor
				},
				padding = new RectOffset(5, 0, 0, 10),
				margin = new RectOffset(3, 3, 0, 0)
			};
			ErrorLineSelected = new GUIStyle(ErrorLine)
			{
				normal = 
				{
					background = SelectedBG,
					textColor = Color.white
				}
			};
			ErrorTitle = new GUIStyle(ErrorLine)
			{
				fontStyle = FontStyle.Bold,
				fixedHeight = 20f
			};
			ErrorTitleSelected = new GUIStyle(ErrorLineSelected)
			{
				fontStyle = FontStyle.Bold,
				fixedHeight = 20f
			};
			ActionLabel = new GUIStyle(EditorStyles.label)
			{
				margin = new RectOffset(3, 4, 0, 0),
				alignment = TextAnchor.UpperLeft,
				fixedHeight = 16f
			};
			ActionLabelSelected = new GUIStyle(ActionLabel)
			{
				normal = 
				{
					textColor = Color.white
				}
			};
			BoldLabel = new GUIStyle(EditorStyles.label)
			{
				fontStyle = FontStyle.Bold
			};
			BoldLabelSelected = new GUIStyle(BoldLabel)
			{
				normal = 
				{
					textColor = Color.white
				}
			};
			LargeLabel = new GUIStyle(EditorStyles.largeLabel)
			{
				alignment = TextAnchor.UpperLeft,
				fontSize = 14,
				fontStyle = FontStyle.Normal
			};
			LargeLabelSelected = new GUIStyle(LargeLabel)
			{
				normal = 
				{
					textColor = Color.white
				}
			};
			TableRow = new GUIStyle
			{
				normal = 
				{
					textColor = EditorStyles.label.normal.textColor
				},
				padding = new RectOffset(1, 0, 3, 2),
				fixedHeight = 18f
			};
			TableRowSelected = new GUIStyle(TableRow)
			{
				normal = 
				{
					background = SelectedBG,
					textColor = Color.white
				}
			};
			TableRowText = new GUIStyle("Label")
			{
				alignment = TextAnchor.MiddleLeft
			};
			TableRowTextSelected = new GUIStyle(TableRowText)
			{
				normal = 
				{
					textColor = Color.white
				}
			};
			TableRowTextAlignRight = new GUIStyle(TableRowText)
			{
				alignment = TextAnchor.MiddleRight
			};
			TableRowTextSelectedAlignRight = new GUIStyle(TableRowTextSelected)
			{
				alignment = TextAnchor.MiddleRight
			};
			TableRowCheckBox = new GUIStyle("Toggle")
			{
				padding = new RectOffset(0, 0, 0, 0),
				margin = new RectOffset(4, 0, 1, 0)
			};
			BoldFoldout = new GUIStyle(EditorStyles.foldout)
			{
				fontStyle = FontStyle.Bold
			};
			LogBackground = new GUIStyle
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("logEntryBox", 16, 16),
					textColor = Color.white
				}
			};
			LogLine = new GUIStyle
			{
				normal = 
				{
					textColor = Color.white
				},
				padding = new RectOffset(1, 0, 3, 2),
				fixedHeight = 18f
			};
			LogLine2 = new GUIStyle(LogLine)
			{
				padding = new RectOffset(27, 0, 3, 2)
			};
			LogLineSelected = new GUIStyle(LogLine)
			{
				normal = 
				{
					background = SelectedBG,
					textColor = Color.white
				}
			};
			LogLineTimeline = new GUIStyle
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("yellow", 2, 6),
					textColor = Color.white
				},
				fixedHeight = 6f
			};
			InsertLine = new GUIStyle
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("pasteDivider", 2, 2),
					textColor = Color.white
				},
				fixedHeight = 2f
			};
			DefaultWatermark = Files.LoadEmbeddedTexture("playMakerWatermark", 256, 256);
			Watermark = new GUIStyle
			{
				alignment = TextAnchor.LowerRight
			};
			LargeWatermarkText = new GUIStyle(EditorStyles.label)
			{
				alignment = TextAnchor.UpperLeft,
				normal = 
				{
					textColor = new Color(1f, 1f, 1f, 0.1f)
				},
				fontSize = 32,
				fontStyle = FontStyle.Bold
			};
			SmallWatermarkText = new GUIStyle
			{
				normal = 
				{
					textColor = new Color(1f, 1f, 1f, 0.15f)
				},
				padding = new RectOffset(5, 0, 0, 0),
				font = EditorStyles.standardFont,
				fontSize = 14,
				fontStyle = FontStyle.Normal,
				wordWrap = true
			};
			LargeTitleText = new GUIStyle(EditorStyles.label)
			{
				fontSize = 32,
				fontStyle = FontStyle.Bold
			};
			MediumTitleText = new GUIStyle(EditorStyles.label)
			{
				fontSize = 18,
				fontStyle = FontStyle.Bold,
				alignment = TextAnchor.UpperLeft
			};
			LargeText = new GUIStyle
			{
				normal = 
				{
					textColor = Color.white
				},
				fontSize = 32,
				fontStyle = FontStyle.Bold
			};
			LargeTitleWithLogo = new GUIStyle
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("wanLarge", 42, 42),
					textColor = Color.white
				},
				border = new RectOffset(42, 0, 0, 0),
				padding = new RectOffset(42, 0, 0, 0),
				margin = new RectOffset(0, 0, 0, 0),
				contentOffset = new Vector2(0f, 0f),
				alignment = TextAnchor.MiddleLeft,
				fixedHeight = 42f,
				fontSize = 32,
				fontStyle = FontStyle.Bold
			};
			LoadStyleBackground(LargeTitleWithLogo, "wanLarge", 42, 42);
			PlaymakerHeader = new GUIStyle
			{
				normal = 
				{
					textColor = Color.white
				},
				border = new RectOffset(253, 0, 0, 0)
			};
			LoadStyleBackground(PlaymakerHeader, "playMakerHeader", 253, 60);
			WelcomeLink = new GUIStyle
			{
				normal = 
				{
					textColor = EditorStyles.label.normal.textColor
				},
				border = new RectOffset(64, 0, 0, 0),
				padding = new RectOffset(66, 0, 0, 0),
				margin = new RectOffset(20, 20, 20, 0),
				alignment = TextAnchor.UpperLeft,
				fixedHeight = 64f
			};
			DocsIcon = Files.LoadEmbeddedTexture("linkDocs", 48, 48);
			BasicsIcon = Files.LoadEmbeddedTexture("linkBasics", 64, 64);
			VideoIcon = Files.LoadEmbeddedTexture("linkVideos", 48, 48);
			ForumIcon = Files.LoadEmbeddedTexture("linkForums", 48, 48);
			SamplesIcon = Files.LoadEmbeddedTexture("linkSamples", 48, 48);
			PhotonIcon = Files.LoadEmbeddedTexture("photonIcon", 48, 48);
			AddonsIcon = Files.LoadEmbeddedTexture("linkAddons", 48, 48);
			BackButton = Files.LoadEmbeddedTexture("backButton", 123, 24);
			InlineErrorIcon = new GUIStyle
			{
				fixedWidth = 16f,
				fixedHeight = 16f,
				padding = new RectOffset(2, 1, 1, 0)
			};
		}

		private static void InitProSkin()
		{
			SplitLine = TextureFromColor(26f / 255f);
			GuiContentErrorColor = new Color(1f, 0.1f, 0.1f);
			GuiBackgroundErrorColor = new Color(1f, 0.4f, 0.4f);
			SectionHeader.normal.background = TextureFromColor(67f / 255f);
			ActionCategory.normal = SectionHeader.normal;
			ActionCategory.active.background = TextureFromColor(90f / 255f);
			ActionCategory.active.textColor = Color.white;
			ActionCategory.onNormal = ActionCategory.active;
			ActionCategory.onActive = ActionCategory.active;
			HintBox = new GUIStyle(InfoBox)
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("hintBox", 16, 16),
					textColor = new Color(0.6f, 0.7f, 0.8f)
				}
			};
			HintBoxTextOnly = new GUIStyle(HintBox)
			{
				normal = 
				{
					background = null
				}
			};
		}

		private static void InitIndieSkin()
		{
			SplitLine = TextureFromColor(0.5f);
			ErrorBox.normal.background = InfoBox.normal.background;
			ErrorBox.normal.textColor = ErrorTextColorIndie;
			ActionErrorBox.normal.textColor = ErrorTextColorIndie;
			LoadStyleBackground(ColorSwatch, "swatchBox_indie", 16, 16);
			WanTabIcon = Files.LoadEmbeddedTexture("wanTabIcon_indie", 64, 64);
			SelectedBG = Files.LoadEmbeddedTexture("selectedColor_indie", 2, 2);
			SelectedRow.normal.background = SelectedBG;
			ActionItemSelected.normal.background = SelectedBG;
			SelectedEventBox.normal.background = SelectedBG;
			TableRowSelected.normal.background = SelectedBG;
			GuiContentErrorColor = new Color(1f, 0f, 0f);
			GuiBackgroundErrorColor = new Color(1f, 0.3f, 0.3f);
			HintBox = new GUIStyle(InfoBox)
			{
				normal = 
				{
					background = Files.LoadEmbeddedTexture("hintBox", 16, 16),
					textColor = new Color(0.9f, 0.95f, 1f)
				}
			};
			HintBoxTextOnly = new GUIStyle(HintBox)
			{
				normal = 
				{
					background = null
				}
			};
		}

		private static void InitColorScheme(ColorScheme colorScheme)
		{
			if (colorScheme == ColorScheme.Default)
			{
				colorScheme = (usingProSkin ? ColorScheme.DarkBackground : ColorScheme.LightBackground);
			}
			switch (colorScheme)
			{
			case ColorScheme.DarkBackground:
				LinkColors[0] = new Color(0.1f, 0.1f, 0.1f);
				LargeWatermarkText.normal.textColor = new Color(1f, 1f, 1f, 0.15f);
				SmallWatermarkText.normal.textColor = new Color(1f, 1f, 1f, 0.2f);
				MinimapViewRectColor = new Color(1f, 1f, 1f, 0.3f);
				MinimapFrameColor = new Color(1f, 1f, 1f, 0.05f);
				WatermarkTint = new Color(1f, 1f, 1f, 0.05f);
				WatermarkTintSolid = new Color(0.8f, 0.8f, 0.8f);
				HighlightColors = new Color[6]
				{
					new Color(0f, 0f, 0f),
					new Color(0.24f, 0.38f, 0.57f),
					new Color(0.06f, 0.8f, 0.06f),
					new Color(1f, 0f, 0f),
					new Color(1f, 0f, 0f),
					new Color(0.8f, 0.8f, 0f)
				};
				break;
			case ColorScheme.LightBackground:
				LinkColors[0] = new Color(0.25f, 0.25f, 0.25f);
				Background.normal.background = Files.LoadEmbeddedTexture("graphBackground_indie", 32, 32);
				CommentBox.normal.background = Files.LoadEmbeddedTexture("infoBox_indie", 16, 16);
				LargeWatermarkText.normal.textColor = new Color(0f, 0f, 0f, 0.2f);
				SmallWatermarkText.normal.textColor = new Color(0f, 0f, 0f, 0.3f);
				MinimapViewRectColor = new Color(1f, 1f, 1f, 0.5f);
				MinimapFrameColor = new Color(0f, 0f, 0f, 0.1f);
				WatermarkTint = new Color(0f, 0f, 0f, 0.075f);
				WatermarkTintSolid = new Color(0.2f, 0.2f, 0.2f);
				HighlightColors = new Color[6]
				{
					new Color(0f, 0f, 0f),
					new Color(0.24f, 0.5f, 0.875f),
					new Color(0.06f, 0.8f, 0.06f),
					new Color(1f, 0f, 0f),
					new Color(1f, 0f, 0f),
					new Color(0.8f, 0.8f, 0f)
				};
				break;
			default:
				throw new ArgumentOutOfRangeException("colorScheme");
			}
		}

		private static void InitFadedColors()
		{
			FadedColors = new Color[PlayMakerPrefs.Colors.Length];
			for (int i = 0; i < PlayMakerPrefs.Colors.Length; i++)
			{
				FadedColors[i] = BlendColor(PlayMakerPrefs.Colors[i], GraphBackgroundColor, linkAlphaFaded);
			}
			FadedLinkColor = BlendColor(LinkColors[0], GraphBackgroundColor, linkAlphaFaded);
		}

		private static Color BlendColor(Color color, Color bgColor, float alpha)
		{
			color.r = color.r * alpha + bgColor.r * (1f - alpha);
			color.g = color.g * alpha + bgColor.g * (1f - alpha);
			color.b = color.b * alpha + bgColor.b * (1f - alpha);
			return color;
		}

		public static Texture2D[] GetGameStateIcons()
		{
			return gameStateIcons;
		}

		public static GUIStyle[] GetLogTypeStyles()
		{
			return logTypeStyles;
		}

		public static void OnDestroy()
		{
		}

		public static void InitScale(float scale)
		{
			scaleInitialized = false;
			initScale = scale;
		}

		public static void SetScale(float scale)
		{
			int num = Mathf.CeilToInt(Mathf.Clamp(scale * 12f, 4f, 12f));
			int fontSize = num;
			StateRowHeight = 16f * scale;
			StateTitleBox.fontSize = num;
			StateTitleBox.fixedHeight = StateRowHeight;
			TransitionBox.fontSize = fontSize;
			TransitionBox.fixedHeight = StateRowHeight;
			TransitionBoxSelected.fontSize = fontSize;
			TransitionBoxSelected.fixedHeight = StateRowHeight;
			GlobalTransitionBox.fontSize = fontSize;
			GlobalTransitionBox.fixedHeight = StateRowHeight;
			StartTransitionBox.fontSize = fontSize;
			StartTransitionBox.fixedHeight = StateRowHeight;
			CommentBox.fontSize = fontSize;
			CommentBox.padding = new RectOffset((int)(5f * scale), (int)(5f * scale), (int)(3f * scale), (int)(3f * scale));
			CommentNode.fontSize = fontSize;
			CommentNode.padding = new RectOffset((int)(5f * scale), (int)(5f * scale), (int)(5f * scale), (int)(5f * scale));
			Scale = scale;
			scaleInitialized = true;
		}
	}
}
