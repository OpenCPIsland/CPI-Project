using UnityEngine;

namespace CardJitsu
{
	public class mg_cj_WaterPoof : MonoBehaviour
	{
		private const int FIRST_FRAME = 2;

		public mg_cj_Clip Smaller;

		public mg_cj_Clip Same;

		public mg_cj_Clip Larger;

		public void Init(mg_cj_Audio _audio)
		{
			foreach (mg_cj_Clip clip in new mg_cj_Clip[3] { Smaller, Same, Larger })
			{
				clip.Init(_audio);
				clip.Begin();
			}
		}

		public void Play(Vector2 _position, int _change)
		{
			((RectTransform)base.transform).anchoredPosition = new Vector2(_position.x, 0f - _position.y);
			base.transform.SetAsLastSibling();
			((_change < 0) ? Smaller : ((_change > 0) ? Larger : Same)).Play(FIRST_FRAME);
		}

		public void Tick()
		{
			Smaller.Tick();
			Same.Tick();
			Larger.Tick();
		}
	}
}
