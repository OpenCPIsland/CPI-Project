using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SmoothieSmashClassic
{
	public class mg_sc_Hud : MonoBehaviour
	{
		[Serializable]
		public class Card
		{
			public mg_sc_EItem Fruit;

			public Sprite Empty;

			public Sprite Current;

			public Sprite Full;

			public Sprite Get(mg_sc_ECard _state)
			{
				return (_state == mg_sc_ECard.EMPTY) ? Empty : ((_state == mg_sc_ECard.CURRENT) ? Current : Full);
			}
		}

		private const int HURRY_SECONDS = 10;

		public TMP_Text Time;

		public TMP_Text Score;

		public Color HurryColor;

		public Image Clock;

		public Sprite ClockNormal;

		public Sprite ClockHurry;

		public Image[] Slots;

		public Card[] Cards;

		public Image Combo;

		public Sprite[] ComboSteps;

		public mg_sc_Clip HealthBar;

		public RectTransform CustomerLayer;

		private Color m_timeColor;

		private IList<mg_sc_EItem> m_recipe;

		public void Init()
		{
			m_timeColor = Time.color;
			base.gameObject.SetActive(false);
		}

		public void Open()
		{
			base.gameObject.SetActive(true);
			SetHurry(false);
			if (HealthBar != null)
			{
				HealthBar.Begin();
			}
		}

		public void Close()
		{
			base.gameObject.SetActive(false);
		}

		public void ShowRecipe(IList<mg_sc_EItem> _recipe)
		{
			m_recipe = _recipe;
			for (int i = 0; i < Slots.Length; i++)
			{
				Slots[i].gameObject.SetActive(i < _recipe.Count);
				if (i < _recipe.Count)
				{
					ShowCard(i, mg_sc_ECard.EMPTY);
				}
			}
			SetCurrentCard(0);
		}

		public void ShowCard(int _index, mg_sc_ECard _state)
		{
			foreach (Card card in Cards)
			{
				if (card.Fruit == m_recipe[_index])
				{
					SetSprite(Slots[_index], card.Get(_state));
				}
			}
		}

		public void SetCurrentCard(int _index)
		{
			ShowCard(_index, mg_sc_ECard.CURRENT);
			Slots[_index].transform.SetAsLastSibling();
		}

		private static void SetSprite(Image _image, Sprite _sprite)
		{
			_image.sprite = _sprite;
			RectTransform rectTransform = _image.rectTransform;
			Vector2 size = _sprite.rect.size;
			rectTransform.pivot = new Vector2(_sprite.pivot.x / size.x, _sprite.pivot.y / size.y);
			rectTransform.sizeDelta = size / mg_sc_Constants.ART_SCALE;
		}

		public void ShowCombo(int _combo)
		{
			if (Combo != null)
			{
				SetSprite(Combo, ComboSteps[Mathf.Min(_combo, ComboSteps.Length - 1)]);
			}
		}

		public void ShowHealth(int _health, int _max)
		{
			if (HealthBar != null)
			{
				HealthBar.Goto(_health * HealthBar.Frames / _max);
			}
		}

		public void ShowScore(int _score)
		{
			Score.text = _score.ToString();
		}

		public void ShowTime(int _seconds, bool _countsDown)
		{
			int num = _seconds % 60;
			string text = _seconds / 60 + ((num < 10) ? ":0" : ":") + num;
			if (Time.text != text)
			{
				Time.text = text;
				SetHurry(_countsDown && _seconds < HURRY_SECONDS);
			}
		}

		private void SetHurry(bool _hurry)
		{
			Time.color = _hurry ? HurryColor : m_timeColor;
			Clock.sprite = _hurry ? ClockHurry : ClockNormal;
		}
	}
}
