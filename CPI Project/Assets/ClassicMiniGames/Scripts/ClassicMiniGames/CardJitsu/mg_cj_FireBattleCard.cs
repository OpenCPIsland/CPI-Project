using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CardJitsu
{
	public class mg_cj_FireBattleCard : MonoBehaviour
	{
		[Serializable]
		public class LossEffect
		{
			public mg_cj_Clip Clip;

			public float X;

			public float FlippedX;

			public Sprite[] Masks;
		}

		private const int ELEMENT_COUNT = 3;

		private const int CARD_JITSU = ELEMENT_COUNT * 2;

		public GameObject Frame;

		public Image Outline;

		public GameObject[] Symbols;

		[Range(0f, 1f)]
		public float TintStrength = 0.65f;

		public mg_cj_CardView CardPrefab;

		public RectTransform CardLayer;

		public float CardScale = 0.4f;

		public Mask Mask;

		public Image MaskImage;

		public LossEffect[] ElementLosses;

		public LossEffect[] DuelLosses;

		public GameObject FlameIcon;

		public mg_cj_Clip Flame;

		public Image RingTint;

		public TextMeshProUGUI Amount;

		public TextMeshProUGUI AmountOutline;

		private mg_cj_CardView m_card;

		private LossEffect m_effect;

		public bool IsDone
		{
			get
			{
				return m_effect == null || m_effect.Clip.IsDone;
			}
		}

		public void Init(mg_cj_Audio _audio, Color _color)
		{
			_color.a = TintStrength;
			Outline.color = _color;
			RingTint.color = _color;
			Flame.Init(_audio);
			foreach (LossEffect effect in ElementLosses)
			{
				effect.Clip.Init(_audio);
			}
			foreach (LossEffect effect2 in DuelLosses)
			{
				effect2.Clip.Init(_audio);
			}
			Hide();
		}

		public void Hide()
		{
			EndEffect();
			RemoveCard();
			Frame.SetActive(false);
			FlameIcon.SetActive(false);
			base.gameObject.SetActive(false);
		}

		public void ShowDuelFrame()
		{
			ShowFrame(CARD_JITSU);
		}

		public void ShowElementFrame(mg_cj_EElement _element, bool _hasElement)
		{
			ShowFrame((int)_element + (_hasElement ? 0 : ELEMENT_COUNT));
		}

		private void ShowFrame(int _symbol)
		{
			base.gameObject.SetActive(true);
			Frame.SetActive(true);
			for (int i = 0; i < Symbols.Length; i++)
			{
				Symbols[i].SetActive(i == _symbol);
			}
		}

		public void ShowCard(mg_cj_HandCard _card, bool _face)
		{
			RemoveCard();
			m_card = UnityEngine.Object.Instantiate(CardPrefab, CardLayer, false);
			m_card.Init(_card, Vector2.zero, CardScale);
			m_card.Button.enabled = false;
			if (_face)
			{
				m_card.ShowFront();
			}
		}

		public void Resolve(mg_cj_EFireResult _result, bool _duel, mg_cj_EElement _element, bool _flipped)
		{
			m_card.ShowFront();
			FlameIcon.SetActive(true);
			Flame.Begin();
			Amount.text = (_result == mg_cj_EFireResult.LOSE) ? "-1" : ((_result == mg_cj_EFireResult.WIN_ENERGY) ? "+1" : "+0");
			AmountOutline.text = Amount.text;
			EndEffect();
			if (_result != mg_cj_EFireResult.LOSE)
			{
				return;
			}
			base.transform.SetAsLastSibling();
			m_effect = (_duel ? DuelLosses : ElementLosses)[(int)_element];
			m_effect.Clip.gameObject.SetActive(true);
			if (_duel)
			{
				RectTransform rectTransform = (RectTransform)m_effect.Clip.transform;
				rectTransform.localScale = new Vector3(_flipped ? (0f - Mathf.Abs(rectTransform.localScale.x)) : Mathf.Abs(rectTransform.localScale.x), rectTransform.localScale.y, 1f);
				rectTransform.anchoredPosition = new Vector2(_flipped ? m_effect.FlippedX : m_effect.X, rectTransform.anchoredPosition.y);
			}
			m_effect.Clip.Begin();
			MaskImage.enabled = true;
			Mask.enabled = true;
			ShowMask();
		}

		public void Tick(float _deltaTime)
		{
			if (m_card != null)
			{
				m_card.Tick(_deltaTime);
			}
		}

		public void TickFrame()
		{
			if (FlameIcon.activeSelf)
			{
				Flame.Tick();
			}
			if (m_effect != null)
			{
				m_effect.Clip.Tick();
				ShowMask();
			}
		}

		private void ShowMask()
		{
			MaskImage.sprite = m_effect.Masks[Mathf.Clamp(m_effect.Clip.CurrentFrame, 1, m_effect.Masks.Length) - 1];
		}

		private void EndEffect()
		{
			if (m_effect != null)
			{
				m_effect.Clip.End();
				m_effect.Clip.gameObject.SetActive(false);
				m_effect = null;
			}
			Mask.enabled = false;
			MaskImage.enabled = false;
		}

		private void RemoveCard()
		{
			if (m_card != null)
			{
				UnityEngine.Object.Destroy(m_card.gameObject);
				m_card = null;
			}
		}
	}
}
