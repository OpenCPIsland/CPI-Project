using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DanceContest
{
	public class mg_dc_SongChooser : MonoBehaviour
	{
		[Serializable]
		public class View
		{
			public mg_dc_Anim Anim;

			public Image[] Labels;

			public int[] Offsets;
		}

		private const int IDLE = 0;

		private const int PREVIOUS = 1;

		private const int NEXT = 2;

		public View[] Views;

		public TextMeshProUGUI Title;

		public mg_dc_Button Play;

		public mg_dc_Button LeftButton;

		public mg_dc_Button RightButton;

		private mg_dc_Song[] m_songs;

		private int m_view;

		public event Action Chosen;

		public event Action Changed;

		public int Song
		{
			get;
			private set;
		}

		public void Init(mg_dc_Config _config)
		{
			m_songs = _config.Songs;
			Song = _config.FirstSong;
			Play.Clicked += OnPlayClicked;
			LeftButton.Clicked += OnLeftClicked;
			RightButton.Clicked += OnRightClicked;
		}

		public void Open()
		{
			base.gameObject.SetActive(true);
			Show(IDLE);
		}

		public void Close()
		{
			base.gameObject.SetActive(false);
		}

		public void Move(int _direction)
		{
			Song = (Song + _direction + m_songs.Length) % m_songs.Length;
			Show((_direction > 0) ? NEXT : PREVIOUS);
			if (Changed != null)
			{
				Changed();
			}
		}

		public void Tick(float _deltaTime)
		{
			Views[m_view].Anim.Tick(_deltaTime);
		}

		private void Show(int _view)
		{
			m_view = _view;
			for (int i = 0; i < Views.Length; i++)
			{
				Views[i].Anim.gameObject.SetActive(i == _view);
			}
			View view = Views[_view];
			for (int j = 0; j < view.Labels.Length; j++)
			{
				int num = (Song + view.Offsets[j] + m_songs.Length) % m_songs.Length;
				Color discColor = m_songs[num].DiscColor;
				discColor.a = view.Labels[j].color.a;
				view.Labels[j].color = discColor;
			}
			view.Anim.Restart();
			Title.text = mg_dc_Text.Get(m_songs[Song].Token);
		}

		private void OnPlayClicked(mg_dc_Button _button)
		{
			if (Chosen != null)
			{
				Chosen();
			}
		}

		private void OnLeftClicked(mg_dc_Button _button)
		{
			Move(1);
		}

		private void OnRightClicked(mg_dc_Button _button)
		{
			Move(-1);
		}
	}
}
