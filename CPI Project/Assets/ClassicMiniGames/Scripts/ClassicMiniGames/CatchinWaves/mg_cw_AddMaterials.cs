using System.Collections.Generic;
using UnityEngine;

namespace CatchinWaves
{
	public class mg_cw_AddMaterials
	{
		private readonly Dictionary<int, Material> m_materials = new Dictionary<int, Material>();

		private readonly Material m_base;

		public mg_cw_AddMaterials(Material _base)
		{
			m_base = _base;
		}

		public Material Get(Color32 _add)
		{
			int num = (_add.r << 24) | (_add.g << 16) | (_add.b << 8) | _add.a;
			if (num == 0)
			{
				return null;
			}
			Material value;
			if (!m_materials.TryGetValue(num, out value))
			{
				value = new Material(m_base);
				value.SetColor("_AddColor", _add);
				m_materials[num] = value;
			}
			return value;
		}

		public void Clear()
		{
			foreach (Material value in m_materials.Values)
			{
				Object.Destroy(value);
			}
			m_materials.Clear();
		}
	}
}
