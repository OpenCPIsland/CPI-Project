using System;
using System.Collections.Generic;
using System.IO;
using HutongGames.Extensions;
using UnityEditor;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	public class CanvasView
	{
		public class Marker
		{
			public Vector2 pos;

			public Color color;
		}

		private static float verticalScrollbarWidth;

		private static float horizontalScrollbarHeight;

		private EditorWindow parentWindow;

		private Rect parentWindowPosition;

		private float scale = 1f;

		private float minScale = 0.25f;

		private float maxScale = 1f;

		private float zoomSpeed = 0.01f;

		private float contentMargin = 0.5f;

		private Rect viewRect;

		private Vector2 scrollPosition;

		private Vector2 mousePosition;

		private bool mouseOverView;

		private Vector2 oldScrollPosition = Vector2.zero;

		private Rect activeView;

		private bool viewRectInitialized;

		private Vector2 setScrollPosition;

		private bool startPanToPosition;

		private bool isPanningToPosition;

		private Vector2 panToPositionEnd;

		private Vector2 panToPositionStart;

		private float panToPositionLerp;

		private string screenshotFilename;

		private Texture2D screenshotTexture;

		private Rect screenshotCaptureRect;

		private Vector2 screenshotTargetPosition;

		private Vector2 screenshotStartScrollPosition;

		private float screenshotInitialMargin;

		private bool showSavedScreenshotDialog;

		private string savedScreenshot;

		private bool graphRepainted;

		private bool isDocked;

		private bool stylesInitialized;

		private GUIStyle hiddenHorizontalScrollbar;

		private GUIStyle hiddenVerticalScrollbar;

		private float edgeScrollRampUp;

		private readonly List<Marker> markers = new List<Marker>();

		private Vector2 tabOffset;

		private Matrix4x4 savedGuiMatrix;

		public Vector2 ContentSize { get; set; }

		public Rect ContentArea => new Rect((int)(viewRect.width - margin * 0.5f), (int)(viewRect.height - margin * 0.5f), (int)(ContentSize.x * scale), (int)(ContentSize.y * scale));

		public Rect Canvas => new Rect(0f, 0f, CanvasSize.x, CanvasSize.y);

		public Rect ViewRectInCanvas => new Rect(scrollPosition.x - ContentOrigin.x, scrollPosition.y - ContentOrigin.y, View.width, View.height);

		public Vector2 ScrollPosition => scrollPosition;

		public bool ViewChanged { get; set; }

		public Vector2 MousePosition => mousePosition;

		public float ContentMargin
		{
			get
			{
				return contentMargin;
			}
			set
			{
				contentMargin = value;
			}
		}

		public bool MouseWheelZoomsView { get; set; }

		public float Scale => scale;

		public float MinScale
		{
			get
			{
				return minScale;
			}
			set
			{
				minScale = Mathf.Max(0.01f, value);
			}
		}

		public float MaxScale
		{
			get
			{
				return maxScale;
			}
			set
			{
				maxScale = value;
			}
		}

		public float ZoomSpeed
		{
			get
			{
				return zoomSpeed;
			}
			set
			{
				zoomSpeed = value;
			}
		}

		public Vector2 CanvasSize => new Vector2(ContentSize.x * scale + viewRect.width * 2f - margin, ContentSize.y * scale + viewRect.height * 2f - margin);

		public Vector2 CanvasCenter => CanvasSize * 0.5f;

		public Vector2 ContentOrigin => new Vector2(ContentArea.x, ContentArea.y);

		public Rect View => viewRect;

		public Rect ActiveView => activeView;

		public Vector2 ViewOrigin => new Vector2(viewRect.x, viewRect.y);

		public Vector2 ViewSize => new Vector2(viewRect.width, viewRect.height);

		public Vector2 ViewCenter => new Vector2(viewRect.width * 0.5f, viewRect.height * 0.5f);

		public bool DraggingCanvas { get; private set; }

		public bool TakingScreenshot { get; private set; }

		public bool ScreenshotFirstTile { get; private set; }

		public bool IsEdgeScrolling { get; private set; }

		public float EdgeScrollZone { get; set; }

		public float EdgeScrollSpeed { get; set; }

		public bool MouseDown { get; private set; }

		private Vector2 screenshotSourcePosition => new Vector2(scrollPosition.x - ContentArea.x, scrollPosition.y - ContentArea.y);

		private Vector2 viewCenter => new Vector2(viewRect.width * 0.5f, viewRect.height * 0.5f);

		private float margin => contentMargin * scale;

		public void Init(EditorWindow window)
		{
			parentWindow = window;
			viewRectInitialized = false;
		}

		public Vector2 BeginGUILayout(Rect view, bool showScrollBars)
		{
			GUIUtility.GetControlID(FocusType.Passive, view);
			oldScrollPosition.Set(scrollPosition.x - CanvasCenter.x, scrollPosition.y - CanvasCenter.y);
			HandleWindowResize();
			viewRect = view;
			activeView = view;
			if (showScrollBars)
			{
				activeView.width -= verticalScrollbarWidth;
				activeView.height -= horizontalScrollbarHeight;
			}
			if (!viewRectInitialized)
			{
				viewRectInitialized = true;
				SetContentScrollPosition(setScrollPosition);
				isPanningToPosition = false;
			}
			GUILayout.BeginArea(viewRect);
			InitStyles();
			HandleInputEvents();
			if (TakingScreenshot)
			{
				showScrollBars = false;
			}
			if (DraggingCanvas)
			{
				showScrollBars = true;
				EditorGUIUtility.AddCursorRect(Canvas, MouseCursor.Pan);
			}
			scrollPosition = (showScrollBars ? GUILayout.BeginScrollView(scrollPosition) : GUILayout.BeginScrollView(scrollPosition, hiddenHorizontalScrollbar, hiddenVerticalScrollbar));
			GUILayout.Box(GUIContent.none, GUIStyle.none, GUILayout.Width(CanvasSize.x), GUILayout.Height(CanvasSize.y));
			if (Event.current.type == EventType.Repaint)
			{
				graphRepainted = true;
			}
			return scrollPosition - ContentOrigin;
		}

		public Rect BeginZoomArea(Rect zoomArea, float zoom)
		{
			Vector2 vector = GUIUtility.GUIToScreenPoint(Vector2.zero);
			GUI.EndClip();
			Vector2 vector2 = GUIUtility.GUIToScreenPoint(Vector2.zero);
			tabOffset = vector - vector2;
			Rect result = zoomArea;
			result.size /= zoom;
			result.position /= zoom;
			result.position += tabOffset / zoom;
			savedGuiMatrix = GUI.matrix;
			GUI.matrix = Matrix4x4.Scale(zoom * Vector3.one);
			GUI.BeginClip(new Rect(0f, 0f, CanvasSize.x, CanvasSize.y), -scrollPosition, Vector2.zero, resetOffset: false);
			return result;
		}

		public void EndZoomArea()
		{
			GUI.EndClip();
			GUI.matrix = savedGuiMatrix;
			GUI.BeginClip(new Rect(tabOffset, new Vector2(Screen.width, Screen.height)));
		}

		public void MarkWorldPosition(Vector2 pos, Color color)
		{
			markers.Add(new Marker
			{
				pos = pos,
				color = color
			});
		}

		public void ClearMarkers()
		{
			markers.Clear();
		}

		public void DrawMarker(Vector2 pos, Color color)
		{
			Color color2 = GUI.color;
			GUI.color = color;
			GUI.Box(new Rect(pos.x - 5f, pos.y - 5f, 10f, 10f), GUIContent.none);
			GUI.color = color2;
		}

		public void EndGUILayout()
		{
			GUILayout.EndScrollView();
			GUILayout.EndArea();
			if (DragAndDropManager.IsDraggingObject)
			{
				scrollPosition = oldScrollPosition + CanvasCenter;
			}
			if (Event.current.type == EventType.Repaint && TakingScreenshot)
			{
				CaptureScreenshotTile();
			}
			if (Math.Abs(scrollPosition.x - CanvasCenter.x - oldScrollPosition.x) > 1f || Math.Abs(scrollPosition.y - CanvasCenter.y - oldScrollPosition.y) > 1f)
			{
				ViewChanged = true;
			}
		}

		private void HandleWindowResize()
		{
			if (parentWindow == null)
			{
				return;
			}
			if (parentWindowPosition.width == 0f)
			{
				parentWindowPosition = parentWindow.position;
				return;
			}
			float num = parentWindow.position.width - parentWindowPosition.width;
			float num2 = parentWindow.position.height - parentWindowPosition.height;
			scrollPosition.Set(scrollPosition.x + num, scrollPosition.y + num2);
			parentWindowPosition = parentWindow.position;
			if (num != 0f || num2 != 0f)
			{
				ViewChanged = true;
			}
		}

		public void Update()
		{
			if (startPanToPosition)
			{
				PanToPosition(panToPositionEnd);
				startPanToPosition = false;
			}
			if (TakingScreenshot)
			{
				Repaint();
				ViewChanged = true;
			}
			if (isPanningToPosition)
			{
				DoPanToPosition();
				Repaint();
				ViewChanged = true;
			}
			if (IsEdgeScrolling)
			{
				edgeScrollRampUp += 0.05f;
				if (edgeScrollRampUp > 1f)
				{
					edgeScrollRampUp = 1f;
				}
				Repaint();
				ViewChanged = true;
			}
			if (!showSavedScreenshotDialog || !graphRepainted)
			{
				return;
			}
			showSavedScreenshotDialog = false;
			switch (EditorUtility.DisplayDialogComplex(Strings.Dialog_Saved_Screenshot, savedScreenshot, Strings.OK, Strings.Command_Open, Strings.Command_Browse_Screenshots))
			{
			case 1:
				EditorUtility.OpenWithDefaultApp(savedScreenshot);
				break;
			case 2:
			{
				string text = EditorUtility.OpenFilePanel(Strings.Title_Screenshots, Path.GetDirectoryName(savedScreenshot), "png");
				if (!string.IsNullOrEmpty(text))
				{
					EditorUtility.OpenWithDefaultApp(text);
				}
				break;
			}
			case 0:
				break;
			}
		}

		private void Repaint()
		{
			if (parentWindow != null)
			{
				parentWindow.Repaint();
			}
		}

		public void SetScrollPosition(Vector2 pos)
		{
			scrollPosition = pos;
		}

		public void Pan(Vector2 offset)
		{
			scrollPosition += offset * scale;
		}

		public void CancelAutoPan()
		{
			startPanToPosition = false;
			isPanningToPosition = false;
		}

		public void SetContentScrollPosition(Vector2 pos)
		{
			if (!viewRectInitialized)
			{
				setScrollPosition = pos;
			}
			else
			{
				SetScrollPosition(pos + ContentOrigin);
			}
		}

		public float ZoomView(Vector2 center, float delta)
		{
			CancelAutoPan();
			Vector2 vector = ViewToWorldCoordinates(center);
			float b = Mathf.Clamp(scale + delta, MinScale, MaxScale);
			if (Mathf.Approximately(scale, b))
			{
				return scale;
			}
			scale = b;
			SetScrollPosition(WorldToLocalCoordinates(vector - center / scale));
			Repaint();
			return scale;
		}

		public float SetZoom(float zoom)
		{
			scale = Mathf.Clamp(zoom, MinScale, MaxScale);
			return scale;
		}

		public bool IsVisible(Rect rect)
		{
			if (!viewRectInitialized)
			{
				return true;
			}
			if (scale < 1f)
			{
				return true;
			}
			if (scrollPosition.x < 0f)
			{
				return true;
			}
			float num = scrollPosition.x - ContentOrigin.x;
			float num2 = num + View.width / scale;
			float num3 = scrollPosition.y - ContentOrigin.y;
			float num4 = num3 + View.height / scale;
			if (rect.x > num2)
			{
				return false;
			}
			if (rect.x + rect.width < num)
			{
				return false;
			}
			if (rect.y > num4)
			{
				return false;
			}
			if (rect.y + rect.height < num3)
			{
				return false;
			}
			return true;
		}

		public void StartPanToPosition(Vector2 pos)
		{
			if (!DraggingCanvas)
			{
				startPanToPosition = true;
				panToPositionEnd = pos;
			}
		}

		private void PanToPosition(Vector2 pos)
		{
			panToPositionStart = scrollPosition;
			panToPositionEnd = ContentOrigin + pos * scale - viewCenter;
			if ((panToPositionEnd - scrollPosition).magnitude > 50f)
			{
				isPanningToPosition = true;
			}
		}

		private void DoPanToPosition()
		{
			panToPositionLerp = Mathf.Min(panToPositionLerp + 0.06f, 1f);
			float t = Mathf.SmoothStep(0f, 1f, panToPositionLerp);
			scrollPosition = Vector2.Lerp(panToPositionStart, panToPositionEnd, t);
			if (panToPositionLerp.Equals(1f))
			{
				panToPositionLerp = 0f;
				isPanningToPosition = false;
			}
		}

		public Vector2 DoEdgeScroll()
		{
			Vector2 vector = default;
			if (mousePosition.x < EdgeScrollZone && mousePosition.x > 0f)
			{
				float f = (0f - (EdgeScrollZone - mousePosition.x)) / EdgeScrollZone;
				vector.x = EdgeScrollSpeed * Mathf.Pow(f, 3f);
			}
			else if (mousePosition.x > viewRect.width - EdgeScrollZone && mousePosition.x < viewRect.width)
			{
				float f2 = (mousePosition.x - (viewRect.width - EdgeScrollZone)) / EdgeScrollZone;
				vector.x = EdgeScrollSpeed * Mathf.Pow(f2, 3f);
			}
			if (mousePosition.y < EdgeScrollZone && mousePosition.y > 0f)
			{
				float f3 = (0f - (EdgeScrollZone - mousePosition.y)) / EdgeScrollZone;
				vector.y = EdgeScrollSpeed * Mathf.Pow(f3, 3f);
			}
			else if (mousePosition.y > viewRect.height - EdgeScrollZone && mousePosition.y < viewRect.height)
			{
				float f4 = (mousePosition.y - (viewRect.height - EdgeScrollZone)) / EdgeScrollZone;
				vector.y = EdgeScrollSpeed * Mathf.Pow(f4, 3f);
			}
			if (vector.sqrMagnitude > 0f)
			{
				IsEdgeScrolling = true;
			}
			vector *= edgeScrollRampUp;
			if (vector.sqrMagnitude > 0f)
			{
				scrollPosition += vector;
				if (!(vector.x > 0f))
				{
					_ = vector.y;
				}
			}
			return vector;
		}

		public void TakeScreenshot(string filename)
		{
			if (!(parentWindow == null))
			{
				isDocked = parentWindow.docked;
				CancelAutoPan();
				screenshotFilename = filename;
				TakingScreenshot = true;
				ScreenshotFirstTile = true;
				SetZoom(1f);
				screenshotCaptureRect = new Rect(viewRect)
				{
					x = 0f
				};
				screenshotCaptureRect.width--;
				screenshotCaptureRect.y = parentWindow.position.height - screenshotCaptureRect.height - screenshotCaptureRect.y + 1f;
				screenshotCaptureRect.height--;
				if (isDocked)
				{
					screenshotCaptureRect.width--;
					screenshotCaptureRect.height--;
				}
				float pixelsPerPoint = EditorGUIUtility.pixelsPerPoint;
				screenshotTexture = new Texture2D((int)(ContentSize.x * pixelsPerPoint), (int)(ContentSize.y * pixelsPerPoint), TextureFormat.RGB24, mipChain: false);
				screenshotStartScrollPosition = scrollPosition;
				screenshotInitialMargin = contentMargin;
				contentMargin = 0f;
				SetContentScrollPosition(Vector2.zero);
				screenshotTargetPosition = new Vector2(0f, Mathf.Max(ContentSize.y - screenshotCaptureRect.height, 0f));
				Repaint();
				ViewChanged = true;
			}
		}

		private void CaptureScreenshotTile()
		{
			Rect rect = new Rect(screenshotCaptureRect);
			bool flag = false;
			bool flag2 = false;
			if (screenshotSourcePosition.x + screenshotCaptureRect.width >= ContentArea.width)
			{
				rect.width = ContentArea.width - screenshotSourcePosition.x;
				flag = true;
			}
			if (screenshotSourcePosition.y + screenshotCaptureRect.height >= ContentArea.height)
			{
				rect.height = ContentArea.height - screenshotSourcePosition.y;
				rect.y = screenshotCaptureRect.y + screenshotCaptureRect.height - rect.height;
				if (flag)
				{
					flag2 = true;
				}
			}
			if (isDocked)
			{
				rect.x += 2f;
				rect.y += 2f;
			}
			float pixelsPerPoint = EditorGUIUtility.pixelsPerPoint;
			screenshotTexture.ReadPixels(rect.Scale(pixelsPerPoint), (int)(screenshotTargetPosition.x * pixelsPerPoint), (int)(screenshotTargetPosition.y * pixelsPerPoint));
			screenshotTexture.Apply(updateMipmaps: false);
			ScreenshotFirstTile = false;
			if (flag2)
			{
				SaveScreenShot();
			}
			else if (flag)
			{
				scrollPosition.x = ContentArea.x;
				scrollPosition.y += screenshotCaptureRect.height;
				screenshotTargetPosition.x = 0f;
				screenshotTargetPosition.y -= screenshotCaptureRect.height;
				if (screenshotTargetPosition.y < 0f)
				{
					screenshotTargetPosition.y = 0f;
				}
			}
			else
			{
				scrollPosition.x += screenshotCaptureRect.width;
				screenshotTargetPosition.x += screenshotCaptureRect.width;
			}
			Repaint();
			graphRepainted = false;
		}

		private void SaveScreenShot(bool showConfirmDialog = true)
		{
			if (screenshotTexture == null)
			{
				Debug.LogError(Strings.Error_Bad_screenshot_texture);
				return;
			}
			string fullPath = Path.GetFullPath(Application.dataPath + "/" + screenshotFilename + ".png");
			Debug.Log(Strings.Log_Saving_FSM_Screenshot__ + fullPath);
			if (CreateFilePath(fullPath))
			{
				byte[] bytes = screenshotTexture.EncodeToPNG();
				UnityEngine.Object.DestroyImmediate(screenshotTexture, allowDestroyingAssets: true);
				File.WriteAllBytes(fullPath, bytes);
				TakingScreenshot = false;
				SetScrollPosition(screenshotStartScrollPosition);
				contentMargin = screenshotInitialMargin;
				Repaint();
				ViewChanged = true;
				graphRepainted = false;
				showSavedScreenshotDialog = showConfirmDialog;
				savedScreenshot = fullPath;
			}
		}

		public Vector2 EventToViewCoordinates(Vector2 eventPos)
		{
			return new Vector2(eventPos.x - viewRect.x, eventPos.y - viewRect.y);
		}

		public Vector2 ContentToViewCoordinates(Vector2 contentPos)
		{
			return contentPos + ContentOrigin - ScrollPosition;
		}

		public Vector2 ViewToWorldCoordinates(Vector2 viewPos)
		{
			return LocalToWorldCoordinates(scrollPosition + viewPos);
		}

		public Vector2 LocalToWorldCoordinates(Vector2 localPos)
		{
			return (localPos - CanvasCenter) / scale;
		}

		public Vector2 WorldToLocalCoordinates(Vector2 worldPos)
		{
			return worldPos * scale + CanvasCenter;
		}

		public Vector2 WorldToViewCoordinates(Vector2 worldPos)
		{
			return WorldToLocalCoordinates(worldPos) - scrollPosition;
		}

		private static bool CreateFilePath(string fullFileName)
		{
			string directoryName = Path.GetDirectoryName(fullFileName);
			if (string.IsNullOrEmpty(directoryName))
			{
				Debug.LogError(string.Format(Strings.File_Invalid_Path, fullFileName));
				return false;
			}
			try
			{
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
			}
			catch (Exception)
			{
				Debug.LogError(string.Format(Strings.File_Failed_To_Create_Directory, directoryName));
				return false;
			}
			return true;
		}

		private void InitStyles()
		{
			if (!stylesInitialized)
			{
				horizontalScrollbarHeight = GUI.skin.horizontalScrollbar.fixedHeight;
				verticalScrollbarWidth = GUI.skin.verticalScrollbar.fixedWidth;
				hiddenHorizontalScrollbar = new GUIStyle(GUI.skin.horizontalScrollbar)
				{
					normal = 
					{
						background = null
					},
					fixedHeight = 0f
				};
				hiddenVerticalScrollbar = new GUIStyle(GUI.skin.verticalScrollbar)
				{
					normal = 
					{
						background = null
					},
					fixedWidth = 0f
				};
				stylesInitialized = true;
			}
		}

		private void HandleInputEvents()
		{
			Event current = Event.current;
			EventType type = current.type;
			mousePosition = current.mousePosition;
			mouseOverView = mousePosition.x < viewRect.width && mousePosition.y < viewRect.height;
			if (mouseOverView && type == EventType.MouseDown)
			{
				MouseDown = true;
			}
			if (type == EventType.MouseMove)
			{
				MouseDown = false;
			}
			if (mouseOverView && type == EventType.ScrollWheel)
			{
				if (MouseWheelZoomsView)
				{
					if (!EditorGUI.actionKey)
					{
						ZoomView(mousePosition, (0f - current.delta.y) * zoomSpeed);
						current.delta = new Vector2(0f, 0f);
					}
				}
				else if (EditorGUI.actionKey)
				{
					ZoomView(mousePosition, (0f - current.delta.y) * zoomSpeed);
					current.delta = new Vector2(0f, 0f);
				}
				else if (current.shift)
				{
					scrollPosition += new Vector2(current.delta.y * 10f, 0f);
					current.delta = Vector2.zero;
					Repaint();
					ViewChanged = true;
				}
			}
			if (mouseOverView && type == EventType.MouseDrag && (current.button == 2 || Keyboard.Alt()))
			{
				CancelAutoPan();
				DraggingCanvas = true;
				scrollPosition -= current.delta;
				Repaint();
				ViewChanged = true;
			}
			if (type == EventType.MouseUp)
			{
				DraggingCanvas = false;
				IsEdgeScrolling = false;
				edgeScrollRampUp = 0f;
				MouseDown = false;
			}
			if (GUIUtility.keyboardControl == 0 && type == EventType.KeyDown)
			{
				switch (Event.current.keyCode)
				{
				case KeyCode.Minus:
				case KeyCode.KeypadMinus:
					ZoomView(mousePosition, -0.1f);
					break;
				case KeyCode.Plus:
				case KeyCode.Equals:
				case KeyCode.KeypadPlus:
					ZoomView(mousePosition, 0.1f);
					break;
				}
			}
		}
	}
}
