using UnityEngine;

namespace PuffleLaunch
{
	public abstract class mg_pl_Page : MonoBehaviour, mg_pl_IClipOwner
	{
		public mg_pl_Clip Art;

		public mg_pl_Button ExitButton;

		protected mg_pl_GameScreen Screen
		{
			get;
			private set;
		}

		protected mg_pl_Audio Audio
		{
			get;
			private set;
		}

		protected mg_pl_Input Input
		{
			get;
			private set;
		}

		protected mg_pl_Progress Progress
		{
			get
			{
				return Screen.Progress;
			}
		}

		public bool IsOpen
		{
			get
			{
				return base.gameObject.activeSelf;
			}
		}

		public virtual void Init(mg_pl_GameScreen _screen, mg_pl_Audio _audio, mg_pl_Input _input)
		{
			Screen = _screen;
			Audio = _audio;
			Input = _input;
			Art.Setup(this);
			base.gameObject.SetActive(false);
		}

		public virtual void Open()
		{
			base.gameObject.SetActive(true);
			Art.SetPresent(false);
			Art.SetPresent(true);
		}

		public virtual void Close()
		{
			Art.SetPresent(false);
			base.gameObject.SetActive(false);
		}

		public virtual void ReadInput()
		{
		}

		public virtual void Tick()
		{
			Art.Tick();
		}

		public void Draw()
		{
			if (IsOpen)
			{
				Art.Paint(Color.white);
			}
		}

		public void RefreshTexts()
		{
			if (IsOpen)
			{
				Art.RefreshText();
			}
		}

		public void OnClipSound(mg_pl_ESound _sound, float _volume)
		{
			Audio.Play(_sound, _volume);
		}

		public virtual void OnClipEvent(mg_pl_Clip _clip, string _event)
		{
		}

		public string GetClipText(mg_pl_Clip _clip)
		{
			return mg_pl_Text.Get(_clip, Input.Device);
		}
	}
}
