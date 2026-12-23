using System;
using UnityEngine;

namespace PuffleLaunch
{
	public class mg_pl_Level : MonoBehaviour
	{
		[Serializable]
		public class LatePath
		{
			public mg_pl_Item Item;

			public Vector2 Position;
		}

		public int Sky = 1;

		public float Ground;

		public RectTransform Start;

		public mg_pl_Finish Finish;

		public RectTransform Scenery;

		public RectTransform Bosses;

		public RectTransform PuffleOs;

		public RectTransform Cannons;

		public RectTransform Obstacles;

		public LatePath[] AfterBoss;
	}
}
