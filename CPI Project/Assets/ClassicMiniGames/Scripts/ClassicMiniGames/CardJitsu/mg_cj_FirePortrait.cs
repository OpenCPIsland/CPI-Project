using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CardJitsu
{
	public class mg_cj_FirePortrait : MonoBehaviour
	{
		public const string THINKING = "thinking";

		public const string BATTLING = "battling";

		public const string HAPPY = "happy";

		public const string OUCH = "ouch";

		public const string SAD = "sad";

		private const string EXTINGUISH = "extinguish";

		private const string SMOKE = "smoke";

		private const string FLARE = "flare";

		private const float OUT_COLOR = 0.5f;

		private static readonly string[] WAITING = new string[4] { "blink", "look_left", "look_right", "waiting" };

		public mg_cj_Clip Emotion;

		public Image[] Body;

		public GameObject[] SenseiParts;

		public GameObject[] NinjaParts;

		public GameObject Normal;

		public GameObject Active;

		public Image[] FrameTints;

		public Image Ring;

		public mg_cj_Clip Flame;

		public Vector2 FlameArtSize;

		public Vector2 FlameBase;

		public Vector2 FlamePerEnergy;

		public mg_cj_Clip Smoke;

		public TextMeshProUGUI Nickname;

		public TextMeshProUGUI NicknameOutline;

		public TextMeshProUGUI Energy;

		public TextMeshProUGUI EnergyOutline;

		public TextMeshProUGUI Place;

		public TextMeshProUGUI PlaceSuffix;

		[Range(0f, 1f)]
		public float ActiveTint = 0.7f;

		[Range(0f, 1f)]
		public float NormalTint = 0.55f;

		private int m_energy;

		public void Init(mg_cj_Audio _audio, mg_cj_Look _look, string _name, int _energy)
		{
			foreach (GameObject part in SenseiParts)
			{
				part.SetActive(_look.IsSensei);
			}
			foreach (GameObject part2 in NinjaParts)
			{
				part2.SetActive(!_look.IsSensei);
			}
			foreach (Image image in Body)
			{
				image.color = _look.Color;
			}
			Nickname.text = _name;
			NicknameOutline.text = _name;
			Place.text = string.Empty;
			PlaceSuffix.text = string.Empty;
			Emotion.Init(_audio);
			Flame.Init(_audio);
			Smoke.Init(_audio);
			Emotion.Begin();
			Flame.Begin();
			Smoke.Begin();
			m_energy = _energy;
			ShowEnergy();
			Wait();
		}

		public void Tick()
		{
			Emotion.Tick();
			Flame.Tick();
			Smoke.Tick();
		}

		public void Wait()
		{
			Show(WAITING[Random.Range(0, WAITING.Length)]);
		}

		public void Show(string _emotion)
		{
			foreach (mg_cj_Clip item in Emotion.GetComponentsInChildren<mg_cj_Clip>(true))
			{
				if (item.Labels.Length > 0)
				{
					item.Play(_emotion);
				}
			}
		}

		public void SetTurn(Color _color, bool _active)
		{
			Normal.SetActive(!_active);
			Active.SetActive(_active);
			Ring.color = _color;
			_color.a = _active ? ActiveTint : NormalTint;
			foreach (Image image in FrameTints)
			{
				image.color = _color;
			}
		}

		public void SetEnergy(int _energy)
		{
			if (_energy == m_energy)
			{
				return;
			}
			Smoke.Play((_energy < m_energy) ? SMOKE : FLARE);
			m_energy = _energy;
			ShowEnergy();
			if (_energy <= 0)
			{
				Flame.Play(EXTINGUISH);
			}
		}

		public void SetPlace(string _place, string _suffix, bool _isOut)
		{
			Place.text = _place;
			PlaceSuffix.text = _suffix;
			if (!_isOut)
			{
				return;
			}
			Show(SAD);
			foreach (Image image in GetComponentsInChildren<Image>(true))
			{
				Color color = image.color;
				image.color = new Color(color.r * OUT_COLOR, color.g * OUT_COLOR, color.b * OUT_COLOR, color.a);
			}
		}

		private void ShowEnergy()
		{
			Energy.text = m_energy.ToString();
			EnergyOutline.text = Energy.text;
			Vector2 vector = FlameBase + FlamePerEnergy * m_energy;
			Vector3 localScale = Flame.transform.localScale;
			Flame.transform.localScale = new Vector3(Mathf.Sign(localScale.x) * vector.x / FlameArtSize.x, vector.y / FlameArtSize.y, 1f);
		}
	}
}
