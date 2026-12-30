using System.Collections.Generic;
using UnityEngine;

namespace ClubPenguin.Puffles
{
	[RequireComponent(typeof(Collider))]
	public class PuffleSafeZone : MonoBehaviour
	{
		private static readonly List<PuffleSafeZone> zones = new List<PuffleSafeZone>();

		private static readonly Vector3 parityDirection = new Vector3(0.1237f, 1f, 0.0713f).normalized;

		[SerializeField]
		[HideInInspector]
		private Vector3[] meshVertices;

		[SerializeField]
		[HideInInspector]
		private int[] meshTriangles;

		[SerializeField]
		[HideInInspector]
		private Bounds meshBounds;

		private Collider zoneCollider;

		private MeshCollider meshCollider;

		public static bool Contains(Vector3 point)
		{
			for (int i = 0; i < zones.Count; i++)
			{
				if (zones[i].contains(point))
				{
					return true;
				}
			}
			return false;
		}

		private void Reset()
		{
			Collider target = GetComponent<Collider>();
			MeshCollider mesh = target as MeshCollider;
			if (mesh != null && !mesh.convex)
			{
				mesh.enabled = false;
			}
			else
			{
				target.isTrigger = true;
			}
			cacheMesh();
		}

		private void OnValidate()
		{
			cacheMesh();
		}

		private void Awake()
		{
			zoneCollider = GetComponent<Collider>();
			meshCollider = zoneCollider as MeshCollider;
			cacheMesh();
		}

		private void OnEnable()
		{
			if (!zones.Contains(this))
			{
				zones.Add(this);
			}
		}

		private void OnDisable()
		{
			zones.Remove(this);
		}

		private void cacheMesh()
		{
			MeshCollider mesh = GetComponent<MeshCollider>();
			if (mesh == null || mesh.sharedMesh == null)
			{
				meshVertices = null;
				meshTriangles = null;
				return;
			}
			if (!mesh.sharedMesh.isReadable)
			{
				return;
			}
			meshVertices = mesh.sharedMesh.vertices;
			meshTriangles = mesh.sharedMesh.triangles;
			meshBounds = mesh.sharedMesh.bounds;
		}

		private bool contains(Vector3 point)
		{
			if (zoneCollider == null)
			{
				return false;
			}
			if (meshCollider != null)
			{
				return containsMesh(point);
			}
			if (!zoneCollider.enabled || !zoneCollider.bounds.Contains(point))
			{
				return false;
			}
			return (zoneCollider.ClosestPoint(point) - point).sqrMagnitude < 0.0001f;
		}

		private bool containsMesh(Vector3 point)
		{
			if (meshVertices == null || meshTriangles == null || meshTriangles.Length < 3)
			{
				return false;
			}
			Vector3 local = transform.InverseTransformPoint(point);
			if (!meshBounds.Contains(local))
			{
				return false;
			}
			int crossings = 0;
			for (int i = 0; i + 2 < meshTriangles.Length; i += 3)
			{
				if (rayHitsTriangle(local, meshVertices[meshTriangles[i]], meshVertices[meshTriangles[i + 1]], meshVertices[meshTriangles[i + 2]]))
				{
					crossings++;
				}
			}
			return (crossings & 1) == 1;
		}

		private static bool rayHitsTriangle(Vector3 origin, Vector3 a, Vector3 b, Vector3 c)
		{
			Vector3 edge1 = b - a;
			Vector3 edge2 = c - a;
			Vector3 p = Vector3.Cross(parityDirection, edge2);
			float determinant = Vector3.Dot(edge1, p);
			if (Mathf.Abs(determinant) < 1E-08f)
			{
				return false;
			}
			float inverse = 1f / determinant;
			Vector3 s = origin - a;
			float u = Vector3.Dot(s, p) * inverse;
			if (u < 0f || u > 1f)
			{
				return false;
			}
			Vector3 q = Vector3.Cross(s, edge1);
			float v = Vector3.Dot(parityDirection, q) * inverse;
			if (v < 0f || u + v > 1f)
			{
				return false;
			}
			return Vector3.Dot(edge2, q) * inverse > 0f;
		}

		private void OnDrawGizmos()
		{
			Collider target = GetComponent<Collider>();
			if (target == null)
			{
				return;
			}
			Gizmos.color = new Color(0.2f, 1f, 0.6f, 0.8f);
			BoxCollider box = target as BoxCollider;
			SphereCollider sphere = target as SphereCollider;
			MeshCollider mesh = target as MeshCollider;
			if (box != null)
			{
				Gizmos.matrix = transform.localToWorldMatrix;
				Gizmos.DrawWireCube(box.center, box.size);
				Gizmos.matrix = Matrix4x4.identity;
			}
			else if (sphere != null)
			{
				Vector3 scale = transform.lossyScale;
				float radius = sphere.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z));
				Gizmos.DrawWireSphere(transform.TransformPoint(sphere.center), radius);
			}
			else if (mesh != null && mesh.sharedMesh != null)
			{
				Gizmos.matrix = transform.localToWorldMatrix;
				Gizmos.DrawWireMesh(mesh.sharedMesh);
				Gizmos.matrix = Matrix4x4.identity;
			}
			else
			{
				Gizmos.DrawWireCube(target.bounds.center, target.bounds.size);
			}
		}
	}
}
