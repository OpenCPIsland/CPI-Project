using UnityEngine;

namespace PuffleLaunch
{
	public class mg_pl_Hud : MonoBehaviour, mg_pl_IClipOwner
	{
		public mg_pl_Clip Panel;

		public mg_pl_Clip Slow;

		public mg_pl_Button ExitButton;

		private mg_pl_World m_world;

		public void Init(mg_pl_World _world)
		{
			m_world = _world;
			Panel.Setup(this);
			Slow.Setup(this);
			ExitButton.gameObject.SetActive(false);
		}

		public void Begin(int _sky)
		{
			Panel.SetPresent(true);
			Panel.Find("puffleOprogress").GotoAndStop(1);
			Panel.Find("xbutton").GotoAndStop(_sky);
			ExitButton.gameObject.SetActive(true);
		}

		public void End()
		{
			Panel.SetPresent(false);
			Slow.SetPresent(false);
			ExitButton.gameObject.SetActive(false);
		}

		public void SetProgress(float _progress)
		{
			int num = Mathf.FloorToInt(_progress * 100f + 0.0001f);
			if (num > 0)
			{
				Panel.Find("puffleOprogress").GotoAndStop(num);
			}
		}

		public void ShowSlow()
		{
			Slow.SetPresent(false);
			Slow.SetPresent(true);
		}

		public void WeakenSlow()
		{
			mg_pl_Clip mg_pl_Clip = Slow.Child("weakening");
			if (mg_pl_Clip != null)
			{
				mg_pl_Clip.GotoAndStop("effect");
			}
		}

		public void HideSlow()
		{
			if (!Slow.Removed)
			{
				Slow.GotoAndStop("fade");
			}
		}

		public void Tick()
		{
			Panel.Tick();
			Slow.Tick();
		}

		public void Draw()
		{
			Panel.Paint(Color.white);
			Slow.Paint(Color.white);
		}

		public void OnClipSound(mg_pl_ESound _sound, float _volume)
		{
			m_world.Audio.Play(_sound, _volume);
		}

		public void OnClipEvent(mg_pl_Clip _clip, string _event)
		{
			if (_event == "remove")
			{
				Slow.SetPresent(false);
			}
		}

		public string GetClipText(mg_pl_Clip _clip)
		{
			return m_world.GetClipText(_clip);
		}
	}
}
