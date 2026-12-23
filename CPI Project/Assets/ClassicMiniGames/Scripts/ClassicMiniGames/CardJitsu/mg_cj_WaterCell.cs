using System;
using UnityEngine;

namespace CardJitsu
{
	public class mg_cj_WaterCell : MonoBehaviour
	{
		[Serializable]
		public class Stage
		{
			public Sprite[] Frames;

			public int FramesPerSprite = 1;
		}

		[Serializable]
		public class ElementArt
		{
			public Stage[] Stages;

			public Vector4[] Sizes;

			public GameObject Base;
		}

		public RectTransform Boat;

		public mg_cj_WaterStone Stone;

		public mg_cj_Flipbook Element;

		public ElementArt[] Elements;

		public int[] StageAmounts;

		public RectTransform Slot;

		public mg_cj_Clip Drop;

		public float Scale = 0.9f;

		public float HoverScale = 1.1f;

		private Vector2 m_elementPosition;

		private bool m_hasElementPosition;

		public mg_cj_WaterStack Data
		{
			get;
			private set;
		}

		public bool IsDropping
		{
			get;
			private set;
		}

		public void Show(mg_cj_WaterStack _data)
		{
			Data = _data;
			Stone.SetShape(UnityEngine.Random.Range(0, Stone.DarkShapes.Length));
			SetLit(false);
			SetHovered(false);
			Refresh();
		}

		public void Refresh()
		{
			Element.gameObject.SetActive(!Data.IsEmpty);
			for (int i = 0; i < Elements.Length; i++)
			{
				if (Elements[i].Base != null)
				{
					Elements[i].Base.SetActive(!Data.IsEmpty && i == (int)Data.Element);
				}
			}
			if (!Data.IsEmpty)
			{
				int stage = 0;
				while (stage + 1 < StageAmounts.Length && Data.Amount >= StageAmounts[stage + 1])
				{
					stage++;
				}
				ElementArt elementArt = Elements[(int)Data.Element];
				Stage art = elementArt.Stages[stage];
				Element.Show(art.Frames, art.FramesPerSprite);
				RectTransform rectTransform = (RectTransform)Element.transform;
				if (!m_hasElementPosition)
				{
					m_elementPosition = rectTransform.anchoredPosition;
					m_hasElementPosition = true;
				}
				if (elementArt.Sizes != null && elementArt.Sizes.Length > 0)
				{
					Vector4 size = elementArt.Sizes[Mathf.Clamp(Data.Amount, 1, elementArt.Sizes.Length) - 1];
					rectTransform.localScale = new Vector3(size.x, size.y, 1f);
					rectTransform.anchoredPosition = m_elementPosition + new Vector2(size.z, size.w);
				}
			}
		}

		public void SetLit(bool _lit)
		{
			Stone.SetLit(_lit);
		}

		public void SetHovered(bool _hovered)
		{
			float num = _hovered ? HoverScale : Scale;
			Boat.localScale = new Vector3(num, num, 1f);
		}

		public void StartDrop()
		{
			SetLit(false);
			SetHovered(false);
			IsDropping = true;
			Drop.Play(1);
		}

		public void EndDrop()
		{
			IsDropping = false;
			Drop.Stop(1);
		}

		public void Tick()
		{
			Stone.Tick();
			if (Element.gameObject.activeSelf)
			{
				Element.Tick();
			}
			if (IsDropping)
			{
				Drop.Tick();
				IsDropping = !Drop.IsDone;
			}
		}
	}
}
