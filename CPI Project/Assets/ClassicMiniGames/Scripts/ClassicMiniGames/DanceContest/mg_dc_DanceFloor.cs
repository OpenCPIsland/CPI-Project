using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DanceContest
{
	public class mg_dc_DanceFloor : MonoBehaviour
	{
		[Serializable]
		public class Tile
		{
			public Image Image;

			public Sprite[] Colors;
		}

		private const int MENU_COLORS = 6;

		public Tile[] Tiles;

		private readonly List<int> m_colors = new List<int>();

		private float m_time;

		private int m_step = -1;

		public void Tick(float _deltaTime, int _multiplier, bool _dancing, bool _effects)
		{
			m_time += _deltaTime;
			int num = Mathf.RoundToInt(m_time / (_effects ? 0.5f : 2f)) % 3;
			if (num == m_step)
			{
				return;
			}
			m_step = num;
			m_colors.Clear();
			if (_dancing && _multiplier < MENU_COLORS)
			{
				for (int i = 0; i < 3; i++)
				{
					m_colors.Add(_multiplier - 1 + i);
				}
			}
			else
			{
				for (int j = 0; j < MENU_COLORS; j++)
				{
					m_colors.Add(UnityEngine.Random.Range(1, MENU_COLORS + 1));
				}
			}
			foreach (Tile tile in Tiles)
			{
				num = Next(num);
				if (UnityEngine.Random.Range(0, 10) % 4 == 0)
				{
					num = Next(num);
				}
				if (num < m_colors.Count)
				{
					tile.Image.sprite = tile.Colors[m_colors[num]];
				}
			}
		}

		private int Next(int _index)
		{
			return (_index <= m_colors.Count) ? (_index + 1) : 0;
		}
	}
}
