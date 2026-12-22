using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UI;

namespace CatchinWaves
{
	public partial class mg_cw_Pic : MonoBehaviour
	{
		[AutoStaticsCleanup]
		private static readonly List<Vector2> s_points = new List<Vector2>();

		[AutoStaticsCleanup]
		public static mg_cw_AddMaterials AddMaterials;

		public Image Image;

		public Image Tint;

		public mg_cw_Tone Tone;

		public bool HitShape;

		public Vector2[] Shape;

		private Color32 m_add;

		private Material m_material;

		private mg_cw_M Matrix
		{
			get
			{
				Transform transform = Image.transform;
				Vector2 anchoredPosition = Image.rectTransform.anchoredPosition;
				Vector3 localScale = transform.localScale;
				return mg_cw_M.FromProps(anchoredPosition.x, 0f - anchoredPosition.y, 0f - transform.localEulerAngles.z, localScale.x * 100f, localScale.y * 100f);
			}
		}

		public void Paint(Color _multiply, Color _add, Color _tint)
		{
			if (!base.gameObject.activeSelf)
			{
				return;
			}
			if (Tone != null)
			{
				mg_cw_Clip.Blend(Tone, ref _multiply, ref _add);
			}
			if (Image.color != _multiply)
			{
				Image.color = _multiply;
			}
			Color32 color = new Color(Mathf.Clamp01(_add.r), Mathf.Clamp01(_add.g), Mathf.Clamp01(_add.b), Mathf.Clamp01(_add.a));
			if (color.r != m_add.r || color.g != m_add.g || color.b != m_add.b || color.a != m_add.a)
			{
				m_add = color;
				if (m_material == null)
				{
					m_material = Image.material;
				}
				Material material = AddMaterials.Get(color);
				Image.material = (material != null) ? material : m_material;
			}
			if (Tint != null)
			{
				Color color2 = new Color(_tint.r * _multiply.r, _tint.g * _multiply.g, _tint.b * _multiply.b, _multiply.a);
				if (Tint.color != color2)
				{
					Tint.color = color2;
				}
			}
		}

		internal bool Bounds(mg_cw_M _toSpace, ref double _x0, ref double _y0, ref double _x1, ref double _y1)
		{
			if (!base.gameObject.activeSelf)
			{
				return false;
			}
			mg_cw_M mg_cw_M = mg_cw_M.Concat(Matrix, _toSpace);
			Rect rect = Image.rectTransform.rect;
			for (int i = 0; i < 4; i++)
			{
				double ox;
				double oy;
				mg_cw_M.Apply(((i & 1) == 0) ? rect.xMin : rect.xMax, 0f - (((i & 2) == 0) ? rect.yMin : rect.yMax), out ox, out oy);
				_x0 = System.Math.Min(_x0, ox);
				_y0 = System.Math.Min(_y0, oy);
				_x1 = System.Math.Max(_x1, ox);
				_y1 = System.Math.Max(_y1, oy);
			}
			return true;
		}

		public bool ShapeHit(float _x, float _y)
		{
			Sprite sprite = Image.sprite;
			if (!HitShape || !base.gameObject.activeSelf)
			{
				return false;
			}
			double ox;
			double oy;
			Matrix.Inverse().Apply(_x, _y, out ox, out oy);
			Rect rect = Image.rectTransform.rect;
			Vector2 point = new Vector2((float)ox, 0f - (float)oy);
			if (!rect.Contains(point))
			{
				return false;
			}
			if (sprite != null)
			{
				point *= sprite.rect.width / sprite.pixelsPerUnit / rect.width;
			}
			if (sprite == null)
			{
				return Inside(Shape, point);
			}
			bool flag = false;
			for (int i = 0; i < sprite.GetPhysicsOutlineCount(); i++)
			{
				sprite.GetPhysicsOutline(i, s_points);
				flag ^= Inside(s_points, point);
			}
			return flag;
		}

		private static bool Inside(IList<Vector2> _points, Vector2 _point)
		{
			bool flag = false;
			int index = _points.Count - 1;
			for (int i = 0; i < _points.Count; i++)
			{
				Vector2 vector = _points[i];
				Vector2 vector2 = _points[index];
				if (vector.y > _point.y != vector2.y > _point.y && _point.x < (vector2.x - vector.x) * (_point.y - vector.y) / (vector2.y - vector.y) + vector.x)
				{
					flag = !flag;
				}
				index = i;
			}
			return flag;
		}
	}
}
