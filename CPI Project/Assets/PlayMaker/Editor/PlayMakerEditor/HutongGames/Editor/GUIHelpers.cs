using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace HutongGames.Editor
{
	[Localizable(false)]
	public static class GUIHelpers
	{
		private static readonly Dictionary<UnityEngine.Object, SerializedObject> serializedObjectCache = new Dictionary<UnityEngine.Object, SerializedObject>();

		private static readonly Stack<Color> guiColors = new Stack<Color>();

		private static readonly Color faded = new Color(1f, 1f, 1f, 0.5f);

		private static readonly Stack<Color> guiBackgroundColors = new Stack<Color>();

		private static readonly Stack<Color> guiContentColors = new Stack<Color>();

		public static bool IsHidpi => EditorGUIUtility.pixelsPerPoint > 1f;

		public static void DebugLastRect()
		{
			if (Event.current.type == EventType.Repaint)
			{
				GUILayoutUtility.GetLastRect().DrawFrame(Color.red);
			}
		}

		public static SerializedObject GetSerializedObject(UnityEngine.Object targetObject)
		{
			if (targetObject == null)
			{
				return null;
			}
			return new SerializedObject(targetObject);
		}

		public static SerializedObject GetSharedSerializedObject(UnityEngine.Object targetObject)
		{
			if (targetObject == null)
			{
				return null;
			}
			if (!serializedObjectCache.TryGetValue(targetObject, out var value))
			{
				value = new SerializedObject(targetObject);
				serializedObjectCache.Add(targetObject, value);
			}
			return value;
		}

		private static string GetDebugId(EditorWindow window)
		{
			return window.GetEntityId().ToString();
		}

		public static string GetWindowControlId(EditorWindow window, string controlName)
		{
			return ((window != null) ? (GetDebugId(window) + ".") : "") + controlName;
		}

		public static void SafeExitGUI()
		{
			if (Event.current != null)
			{
				GUIUtility.ExitGUI();
			}
		}

		public static void SafeRepaint()
		{
			if (Event.current != null)
			{
				HandleUtility.Repaint();
			}
		}

		public static void DrawTexture(Rect position, Texture texture, Color tint, ScaleMode scaleMode = ScaleMode.StretchToFill)
		{
			Color color = GUI.color;
			GUI.color = tint;
			GUI.DrawTexture(position, texture, scaleMode);
			GUI.color = color;
		}

		public static void ArrayGUI(SerializedProperty property)
		{
			SerializedProperty serializedProperty = property.FindPropertyRelative("Array.size");
			EditorGUILayout.PropertyField(serializedProperty);
			EditorGUI.indentLevel++;
			for (int i = 0; i < serializedProperty.intValue; i++)
			{
				EditorGUILayout.PropertyField(property.GetArrayElementAtIndex(i));
			}
			EditorGUI.indentLevel--;
		}

		public static void ObjectPropertyField(SerializedProperty prop, GUIContent label, UnityEngine.Object value, Type type, bool allowSceneObjects)
		{
			if (prop == null)
			{
				GUILayout.Label("SerializedProperty is null!");
				return;
			}
			if (type == null)
			{
				GUILayout.Label("Error null type: " + prop.propertyPath);
				return;
			}
			Rect rect = GUILayoutUtility.GetRect(0f, EditorGUIUtility.singleLineHeight, EditorStyles.textField);
			EditorGUI.BeginProperty(rect, label, prop);
			EditorGUI.BeginChangeCheck();
			value = EditorGUI.ObjectField(rect, label, value, type, allowSceneObjects);
			if (EditorGUI.EndChangeCheck())
			{
				prop.objectReferenceValue = value;
			}
			EditorGUI.EndProperty();
		}

		public static void EnumFromIntPropertyField(SerializedProperty prop, GUIContent label, Type type)
		{
			if (type == null)
			{
				GUILayout.Label("Error null type: " + prop.propertyPath);
				return;
			}
			if (!type.IsEnum)
			{
				GUILayout.Label("Error !type.IsEnum: " + type);
				return;
			}
			if (prop == null)
			{
				GUILayout.Label("SerializedProperty is null!");
				return;
			}
			Enum selected = (Enum)Enum.Parse(type, prop.intValue.ToString());
			Rect rect = GUILayoutUtility.GetRect(0f, EditorGUIUtility.singleLineHeight, EditorStyles.textField);
			EditorGUI.BeginProperty(rect, label, prop);
			EditorGUI.BeginChangeCheck();
			selected = EditorGUI.EnumPopup(rect, label, selected);
			if (EditorGUI.EndChangeCheck())
			{
				prop.intValue = Convert.ToInt32(selected);
			}
			EditorGUI.EndProperty();
		}

		public static void QuaternionEulerAnglesPropertyField(SerializedProperty prop, GUIContent label)
		{
			if (prop == null)
			{
				GUILayout.Label("SerializedProperty is null!");
				return;
			}
			Vector3 eulerAngles = prop.quaternionValue.eulerAngles;
			Rect vectorRect = GetVectorRect();
			EditorGUI.BeginProperty(vectorRect, label, prop);
			EditorGUI.BeginChangeCheck();
			eulerAngles = EditorGUI.Vector3Field(vectorRect, label, eulerAngles);
			if (EditorGUI.EndChangeCheck())
			{
				prop.quaternionValue = Quaternion.Euler(eulerAngles);
			}
			EditorGUI.EndProperty();
		}

		public static Rect GetVectorRect()
		{
			return GUILayoutUtility.GetRect(0f, EditorGUIUtility.singleLineHeight * (EditorGUIUtility.wideMode ? 1f : 2f), EditorStyles.textField);
		}

		public static Rect GetVector4Rect()
		{
			return GUILayoutUtility.GetRect(0f, EditorGUIUtility.singleLineHeight * (EditorGUIUtility.wideMode ? 2f : 3f), EditorStyles.textField);
		}

		public static Rect GetSingleLineRect()
		{
			return GUILayoutUtility.GetRect(0f, EditorGUIUtility.singleLineHeight, EditorStyles.textField);
		}

		public static bool ClickableEmptySpace()
		{
			GUILayout.BeginVertical();
			if (GUILayout.Button("", GUIStyle.none) || GUILayout.Button("", GUIStyle.none, GUILayout.ExpandHeight(expand: true)))
			{
				GUILayout.EndVertical();
				return true;
			}
			GUILayout.EndVertical();
			return false;
		}

		public static Texture2D FlipTexture(Texture2D original, bool upSideDown = true)
		{
			original = DuplicateTexture(original);
			Texture2D texture2D = new Texture2D(original.width, original.height);
			int width = original.width;
			int height = original.height;
			for (int i = 0; i < width; i++)
			{
				for (int j = 0; j < height; j++)
				{
					if (upSideDown)
					{
						texture2D.SetPixel(j, width - i - 1, original.GetPixel(j, i));
					}
					else
					{
						texture2D.SetPixel(width - i - 1, j, original.GetPixel(i, j));
					}
				}
			}
			texture2D.Apply();
			return texture2D;
		}

		public static Texture2D DuplicateTexture(Texture2D source)
		{
			RenderTexture temporary = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.Default, RenderTextureReadWrite.Linear);
			Graphics.Blit(source, temporary);
			RenderTexture active = RenderTexture.active;
			RenderTexture.active = temporary;
			Texture2D texture2D = new Texture2D(source.width, source.height);
			texture2D.ReadPixels(new Rect(0f, 0f, temporary.width, temporary.height), 0, 0);
			texture2D.Apply();
			RenderTexture.active = active;
			RenderTexture.ReleaseTemporary(temporary);
			return texture2D;
		}

		public static void DrawRect(Rect rect, Color color)
		{
			Vector3[] points = new Vector3[5]
			{
				new Vector3(rect.x, rect.y),
				new Vector3(rect.xMax, rect.y),
				new Vector3(rect.xMax, rect.yMax),
				new Vector3(rect.x, rect.yMax),
				new Vector3(rect.x, rect.y)
			};
			Color color2 = Handles.color;
			Handles.color = color;
			Handles.DrawPolyLine(points);
			Handles.color = color2;
		}

		public static Texture2D NewTexture(Color color)
		{
			Texture2D texture2D = new Texture2D(1, 1);
			texture2D.SetPixel(1, 1, color);
			texture2D.Apply(updateMipmaps: false);
			return texture2D;
		}

		public static Texture GetBuiltinIcon(string name)
		{
			return EditorGUIUtility.IconContent(name).image;
		}

		public static void DrawPolyline(Color color, Texture2D lineTexture, float width, params Vector3[] points)
		{
			Color color2 = Handles.color;
			Handles.color = color;
			Handles.DrawAAPolyLine(lineTexture, width, points);
			Handles.color = color2;
		}

		public static void DrawPolyline(Color color, Texture2D lineTexture, float width, Vector2 offset, params Vector3[] points)
		{
			Vector3[] array = new Vector3[points.Length];
			for (int i = 0; i < points.Length; i++)
			{
				array[i] = new Vector3(points[i].x + offset.x, points[i].y + offset.y, 0f);
			}
			Color color2 = Handles.color;
			Handles.color = color;
			Handles.DrawAAPolyLine(lineTexture, width, array);
			Handles.color = color2;
		}

		public static void BeginGuiColor(Color color)
		{
			guiColors.Push(GUI.color);
			GUI.color = color;
		}

		public static void BeginGuiColorFaded()
		{
			guiColors.Push(GUI.color);
			GUI.color = faded;
		}

		public static void BeginGuiColor(Color color, float alpha)
		{
			guiColors.Push(GUI.color);
			GUI.color = new Color(color.r, color.g, color.b, alpha);
		}

		public static void BeginGuiColorFaded(float alpha)
		{
			BeginGuiColor(new Color(GUI.color.r, GUI.color.g, GUI.color.b, GUI.color.a * alpha));
		}

		public static void BeginGuiColorKeepAlpha(Color color)
		{
			BeginGuiColor(new Color(color.r, color.g, color.b, GUI.color.a));
		}

		public static void BeginGuiColor()
		{
			guiColors.Push(GUI.color);
		}

		public static void EndGuiColor()
		{
			GUI.color = guiColors.Pop();
		}

		public static void BeginGuiBackgroundColor(Color color)
		{
			guiBackgroundColors.Push(GUI.backgroundColor);
			GUI.backgroundColor = color;
		}

		public static void EndGuiBackgroundColor()
		{
			GUI.backgroundColor = guiBackgroundColors.Pop();
		}

		public static void BeginGuiContentColor(Color color)
		{
			guiContentColors.Push(GUI.contentColor);
			GUI.contentColor = color;
		}

		public static void EndGuiContentColor()
		{
			GUI.contentColor = guiContentColors.Pop();
		}

		public static bool TryParseHtmlString(string htmlColor, out Color color)
		{
			if (ColorUtility.TryParseHtmlString("#" + htmlColor, out color))
			{
				return true;
			}
			color = Color.white;
			return false;
		}

		public static bool TryLoadHtmlColor(string htmlColor, out Color color)
		{
			if (ColorUtility.TryParseHtmlString("#" + htmlColor, out color))
			{
				return true;
			}
			color = Color.white;
			return false;
		}

		public static string GetHtmlColor(Color color, bool useColor)
		{
			if (!useColor)
			{
				return "";
			}
			return ColorUtility.ToHtmlStringRGBA(color);
		}

		public static Color GetAutoTextColor(Color bgColor)
		{
			Debug.Log("bgColor: " + bgColor);
			if (!(bgColor.r * 0.299f + bgColor.g * 0.587f + bgColor.b * 0.114f > 186f / 255f))
			{
				return Color.white;
			}
			return Color.black;
		}

		public static void UseEvent(string use)
		{
			if (Event.current.type != EventType.Used)
			{
				Event.current.Use();
			}
		}

		public static void AddMenuItem(GenericMenu menu, string action, bool selected, bool enabled, GenericMenu.MenuFunction func)
		{
			if (enabled)
			{
				menu.AddItem(new GUIContent(action), selected, func);
			}
			else
			{
				menu.AddDisabledItem(new GUIContent(action));
			}
		}

		public static int LayerMaskField(GUIContent label, int layermask)
		{
			return FieldToLayerMask(EditorGUILayout.MaskField(label, LayerMaskToField(layermask), InternalEditorUtility.layers));
		}

		public static int LayerMaskField(Rect position, GUIContent label, int layermask)
		{
			return FieldToLayerMask(EditorGUI.MaskField(position, label, LayerMaskToField(layermask), InternalEditorUtility.layers));
		}

		public static LayerMask FieldToLayerMask(int field)
		{
			LayerMask layerMask = 0;
			string[] layers = InternalEditorUtility.layers;
			for (int i = 0; i < layers.Length; i++)
			{
				if ((field & (1 << i)) != 0)
				{
					layerMask = (int)layerMask | (1 << LayerMask.NameToLayer(layers[i]));
				}
			}
			return layerMask;
		}

		public static int LayerMaskToField(LayerMask mask)
		{
			int num = 0;
			string[] layers = InternalEditorUtility.layers;
			for (int i = 0; i < layers.Length; i++)
			{
				if (((int)mask & (1 << LayerMask.NameToLayer(layers[i]))) != 0)
				{
					num |= 1 << i;
				}
			}
			return num;
		}
	}
}
