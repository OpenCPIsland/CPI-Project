using UnityEngine;

namespace CardJitsu
{
	public class mg_cj_WaterLauncher : MonoBehaviour
	{
		private const string FIRE = "f";

		private const string WATER = "w";

		private const string SNOW = "s";

		public GameObject Opening;

		public mg_cj_WaterStone Stone;

		public Vector2 From;

		public Vector2 To;

		public mg_cj_Flipbook Drips;

		public mg_cj_Clip Fish;

		[Range(0f, 1f)]
		public float SpitAt = 0.81f;

		private mg_cj_WaterStack m_data;

		private bool m_spat;

		public void Init(mg_cj_Audio _audio)
		{
			Fish.Init(_audio);
			Fish.Begin();
			Opening.SetActive(false);
		}

		public void Launch(mg_cj_WaterCell _cell)
		{
			m_data = _cell.Data;
			m_spat = false;
			Opening.SetActive(true);
			Stone.SetShape(_cell.Stone.Shape);
			Stone.SetLit(false);
			SetProgress(0f);
		}

		public void SetProgress(float _progress)
		{
			Vector2 vector = Vector2.Lerp(From, To, _progress);
			((RectTransform)Stone.transform).anchoredPosition = new Vector2(vector.x, 0f - vector.y);
			if (_progress >= SpitAt && !m_spat && m_data != null)
			{
				m_spat = true;
				if (!m_data.IsEmpty)
				{
					Fish.Play((m_data.Element == mg_cj_EElement.FIRE) ? FIRE : ((m_data.Element == mg_cj_EElement.WATER) ? WATER : SNOW));
				}
			}
		}

		public void Tick()
		{
			Drips.Tick();
			Fish.Tick();
			if (Opening.activeSelf)
			{
				Stone.Tick();
			}
		}
	}
}
