using System.Collections.Generic;
using UnityEngine;

namespace PuffleScape
{
	[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
	public class mg_ps_PickupTimer : MonoBehaviour
	{
		private const int SEGMENTS = 64;

		public float Radius = 1f;

		public Color Color = new Color(1f, 1f, 0f, 0.5f);

		public int SortingOrder = -2;

		private readonly List<Vector3> m_vertices = new List<Vector3>();

		private readonly List<Color> m_colors = new List<Color>();

		private readonly List<int> m_triangles = new List<int>();

		private Mesh m_mesh;

		private float m_remaining = -1f;

		public void SetRemaining(float _remaining)
		{
			_remaining = Mathf.Clamp01(_remaining);
			if (m_mesh == null)
			{
				m_mesh = new Mesh();
				m_mesh.MarkDynamic();
				GetComponent<MeshFilter>().sharedMesh = m_mesh;
				GetComponent<MeshRenderer>().sortingOrder = SortingOrder;
			}
			if (Mathf.Abs(_remaining - m_remaining) < 0.0005f)
			{
				return;
			}
			m_remaining = _remaining;
			m_vertices.Clear();
			m_colors.Clear();
			m_triangles.Clear();
			m_vertices.Add(Vector3.zero);
			m_colors.Add(Color);
			int num = Mathf.Max(1, Mathf.CeilToInt(SEGMENTS * _remaining));
			for (int i = 0; i <= num; i++)
			{
				float num2 = Mathf.PI * 0.5f - Mathf.PI * 2f * _remaining * i / num;
				m_vertices.Add(new Vector3(Mathf.Cos(num2) * Radius, Mathf.Sin(num2) * Radius, 0f));
				m_colors.Add(Color);
				if (i > 0)
				{
					m_triangles.Add(0);
					m_triangles.Add(i);
					m_triangles.Add(i + 1);
				}
			}
			m_mesh.Clear();
			m_mesh.SetVertices(m_vertices);
			m_mesh.SetColors(m_colors);
			m_mesh.SetTriangles(m_triangles, 0);
		}

		private void OnDestroy()
		{
			if (m_mesh != null)
			{
				Destroy(m_mesh);
			}
		}
	}
}
