using UnityEngine;
using UnityEngine.UI;

namespace CardJitsu
{
	public class mg_cj_Flipbook : MonoBehaviour
	{
		public Image Image;

		public Sprite[] Frames;

		public int FramesPerSprite = 1;

		private int m_frame;

		public void Show(Sprite[] _frames, int _framesPerSprite)
		{
			if (_frames == Frames)
			{
				return;
			}
			Frames = _frames;
			FramesPerSprite = _framesPerSprite;
			m_frame = 0;
			Refresh();
		}

		public void Tick()
		{
			if (Frames.Length > 1)
			{
				m_frame = (m_frame + 1) % (Frames.Length * FramesPerSprite);
				Refresh();
			}
		}

		private void Refresh()
		{
			Image.sprite = Frames[m_frame / FramesPerSprite];
		}
	}
}
