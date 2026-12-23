using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CardJitsu
{
	public class mg_cj_CardView : MonoBehaviour
	{
		public const float WIDTH = 234.6f;

		private const float THUMBNAIL_EXPLOSION = 0.5f;

		public GameObject Front;

		public GameObject Back;

		public GameObject Thumbnail;

		public GameObject Over;

		public GameObject Locked;

		public GameObject PowerInfo;

		public GameObject[] PowerIcons;

		public TextMeshProUGUI PowerText;

		public Image Art;

		public Image Frame;

		public Image ThumbnailFrame;

		public GameObject[] Elements;

		public GameObject[] ThumbnailElements;

		public TextMeshProUGUI Value;

		public mg_cj_Anim Glow;

		public Image[] GlowImages;

		public mg_cj_Anim Explosion;

		public GameObject Body;

		public mg_cj_Button Button;

		public Color[] Colors;

		public Color[] GlowColors;

		private RectTransform m_transform;

		private Vector2 m_from;

		private Vector2 m_to;

		private float m_moveTime;

		private float m_moveLength;

		private float m_flipTime;

		private float m_flipLength;

		private float m_scale = 1f;

		private bool m_exploding;

		public mg_cj_HandCard Card
		{
			get;
			private set;
		}

		public int Slot
		{
			get;
			set;
		}

		public bool IsBusy
		{
			get
			{
				return m_moveLength > 0f || m_flipLength > 0f;
			}
		}

		public bool IsGone
		{
			get
			{
				return m_exploding && Explosion.IsDone;
			}
		}

		private RectTransform Rect
		{
			get
			{
				if (m_transform == null)
				{
					m_transform = (RectTransform)base.transform;
				}
				return m_transform;
			}
		}

		public void Init(mg_cj_HandCard _card, Vector2 _position, float _scale)
		{
			Card = _card;
			SetPosition(_position);
			SetScale(_scale);
			Art.sprite = mg_cj_CardList.LoadArt(_card.Card);
			Value.text = _card.Card.Value.ToString();
			Color color = Colors[(int)_card.Card.Color];
			Frame.color = color;
			ThumbnailFrame.color = color;
			for (int i = 0; i < Elements.Length; i++)
			{
				Elements[i].SetActive(i == (int)_card.Card.Element);
				ThumbnailElements[i].SetActive(i == (int)_card.Card.Element);
			}
			Glow.gameObject.SetActive(_card.Card.IsPower);
			foreach (Image image in GlowImages)
			{
				image.color = GlowColors[(int)_card.Card.Color];
			}
			if (_card.Card.IsPower)
			{
				PowerText.text = mg_cj_Text.Get("pow_" + (int)_card.Card.Power);
			}
			for (int j = 0; j < PowerIcons.Length; j++)
			{
				PowerIcons[j].SetActive(j + 1 == (int)_card.Card.Power);
			}
			Over.SetActive(false);
			PowerInfo.SetActive(false);
			Locked.SetActive(false);
			ShowBack();
		}

		public void ShowFront()
		{
			Show(Front);
		}

		public void ShowBack()
		{
			Show(Back);
		}

		public void ShowThumbnail()
		{
			Show(Thumbnail);
		}

		public void SetScale(float _scale)
		{
			m_scale = _scale;
			Rect.localScale = new Vector3(_scale, _scale, 1f);
		}

		public void SetOver(bool _over)
		{
			Over.SetActive(_over && !Card.Card.IsPower);
			PowerInfo.SetActive(_over && Card.Card.IsPower);
			if (_over)
			{
				base.transform.SetAsLastSibling();
			}
		}

		public void SetLocked(bool _locked)
		{
			Locked.SetActive(_locked);
		}

		public void MoveTo(Vector2 _position, float _time)
		{
			m_from = Rect.anchoredPosition;
			m_to = new Vector2(_position.x, 0f - _position.y);
			m_moveTime = 0f;
			m_moveLength = _time;
		}

		public void Flip(float _halfTime)
		{
			m_flipTime = 0f;
			m_flipLength = _halfTime * 2f;
		}

		public void Explode()
		{
			m_exploding = true;
			if (Thumbnail.activeSelf)
			{
				Explosion.transform.localScale = new Vector3(THUMBNAIL_EXPLOSION, THUMBNAIL_EXPLOSION, 1f);
			}
			Body.SetActive(false);
			Explosion.gameObject.SetActive(true);
			Explosion.Restart();
		}

		public void Tick(float _deltaTime)
		{
			if (m_moveLength > 0f)
			{
				m_moveTime = Mathf.Min(m_moveLength, m_moveTime + _deltaTime);
				float num = 1f - m_moveTime / m_moveLength;
				Rect.anchoredPosition = Vector2.LerpUnclamped(m_from, m_to, 1f - num * num);
				if (m_moveTime >= m_moveLength)
				{
					m_moveLength = 0f;
				}
			}
			if (m_flipLength > 0f)
			{
				TickFlip(_deltaTime);
			}
			if (Glow.gameObject.activeInHierarchy)
			{
				Glow.Tick(_deltaTime);
			}
			if (m_exploding)
			{
				Explosion.Tick(_deltaTime);
			}
		}

		private void TickFlip(float _deltaTime)
		{
			float num = m_flipLength * 0.5f;
			bool flag = m_flipTime < num;
			m_flipTime = Mathf.Min(m_flipLength, m_flipTime + _deltaTime);
			if (flag && m_flipTime >= num)
			{
				ShowFront();
			}
			float num2 = Mathf.Abs(m_flipTime - num) / num;
			Body.transform.localScale = new Vector3(num2, 1f, 1f);
			((RectTransform)Body.transform).anchoredPosition = new Vector2(WIDTH * 0.5f * (1f - num2), 0f);
			if (m_flipTime >= m_flipLength)
			{
				m_flipLength = 0f;
			}
		}

		private void SetPosition(Vector2 _position)
		{
			Rect.anchoredPosition = new Vector2(_position.x, 0f - _position.y);
			m_moveLength = 0f;
		}

		private void Show(GameObject _side)
		{
			Front.SetActive(_side == Front);
			Back.SetActive(_side == Back);
			Thumbnail.SetActive(_side == Thumbnail);
			if (_side == Front && Glow.gameObject.activeSelf)
			{
				Glow.Restart();
			}
		}
	}
}
