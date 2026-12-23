using UnityEngine;

namespace CardJitsu
{
	public class mg_cj_WaterGong : MonoBehaviour
	{
		private const string KICKED = "kicked";

		private const string SWING = "tsunamiSwing";

		private const int FIRST_FRAME = 2;

		public mg_cj_Clip Gong;

		public mg_cj_Clip BackWave;

		public mg_cj_Clip FrontWave;

		public RectTransform Slot;

		public Vector2 Position;

		public int SwingFrame = 45;

		public int[] RowFrames;

		public AudioClip GongSound;

		public AudioClip WaveSound;

		private mg_cj_Audio m_audio;

		private bool m_flooding;

		public int FloodedRows
		{
			get;
			private set;
		}

		public bool IsDone
		{
			get;
			private set;
		}

		public void Init(mg_cj_Audio _audio)
		{
			m_audio = _audio;
			foreach (mg_cj_Clip clip in new mg_cj_Clip[3] { Gong, BackWave, FrontWave })
			{
				clip.Init(_audio);
				clip.Begin();
			}
		}

		public void Kick()
		{
			Gong.Play(KICKED);
			m_audio.PlayClip(GongSound, 1f);
		}

		public void StartWave()
		{
			m_flooding = true;
			BackWave.Play(FIRST_FRAME);
			FrontWave.Play(FIRST_FRAME);
			m_audio.PlayClip(WaveSound, 1f);
		}

		public void Tick()
		{
			Gong.Tick();
			BackWave.Tick();
			FrontWave.Tick();
			if (!m_flooding)
			{
				return;
			}
			int frame = BackWave.CurrentFrame;
			if (frame == SwingFrame)
			{
				Gong.Play(SWING);
			}
			while (FloodedRows < RowFrames.Length && frame >= RowFrames[FloodedRows])
			{
				FloodedRows++;
			}
			if (frame == 1)
			{
				m_flooding = false;
				IsDone = true;
			}
		}
	}
}
