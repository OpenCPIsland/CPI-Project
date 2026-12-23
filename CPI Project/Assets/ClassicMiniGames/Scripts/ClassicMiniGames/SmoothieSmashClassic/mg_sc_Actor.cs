using System;
using UnityEngine;

namespace SmoothieSmashClassic
{
	public abstract class mg_sc_Actor : MonoBehaviour
	{
		protected mg_sc_World World
		{
			get;
			private set;
		}

		public double X
		{
			get;
			protected set;
		}

		public double Y
		{
			get;
			protected set;
		}

		protected double ScaleX
		{
			get;
			set;
		}

		protected double ScaleY
		{
			get;
			set;
		}

		public bool IsGone
		{
			get;
			private set;
		}

		protected void Place(mg_sc_World _world, double _x, double _y)
		{
			World = _world;
			X = _x;
			Y = _y;
			ScaleX = 1.0;
			ScaleY = 1.0;
			Draw();
		}

		public abstract void TickArt();

		public abstract void Tick();

		public void Draw()
		{
			RectTransform rectTransform = (RectTransform)base.transform;
			rectTransform.anchoredPosition = new Vector2((float)X, (float)(0.0 - Y));
			rectTransform.localScale = new Vector3((float)ScaleX, (float)ScaleY, 1f);
		}

		protected double DistanceTo(double _x, double _y)
		{
			double num = Math.Round(_x - X);
			double num2 = Math.Round(_y - Y);
			return Math.Round(Math.Sqrt(num * num + num2 * num2));
		}

		protected void Remove()
		{
			IsGone = true;
		}
	}
}
