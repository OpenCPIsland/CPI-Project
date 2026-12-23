using System;

namespace PuffleLaunch
{
	public class mg_pl_PuffleSelect : mg_pl_Page
	{
		public mg_pl_Button[] Puffles;

		public mg_pl_EPuffle[] Colors;

		public int[] Moods;

		private readonly mg_pl_Focus m_focus = new mg_pl_Focus();

		public override void Init(mg_pl_GameScreen _screen, mg_pl_Audio _audio, mg_pl_Input _input)
		{
			base.Init(_screen, _audio, _input);
			foreach (mg_pl_Button puffle in Puffles)
			{
				puffle.Hovered += OnHovered;
				puffle.Pressed += OnPressed;
				puffle.Clicked += OnClicked;
			}
			m_focus.Add(Puffles);
		}

		public override void Open()
		{
			base.Open();
			m_focus.Set(null);
			ShowCannon();
			for (int i = 0; i < Puffles.Length; i++)
			{
				mg_pl_Clip mg_pl_Clip = Art.Child("puffle" + i);
				int num = UnityEngine.Random.Range(0, Moods.Length);
				mg_pl_Clip.Find("art").GotoAndStop(num + 2);
				mg_pl_Clip.Find("art.art").GotoAndStop(UnityEngine.Random.Range(1, Moods[num] + 1));
			}
		}

		public void ShowCannon()
		{
			Art.Find("cannon").GotoAndStop(base.Progress.HasEpicCannon ? "super" : "normal");
		}

		public override void ReadInput()
		{
			if (base.Input.Move != UnityEngine.Vector2.zero)
			{
				m_focus.Move(base.Input.Move, Puffles[0]);
			}
			if (base.Input.Submit)
			{
				if (m_focus.Current != null)
				{
					m_focus.Current.Click();
				}
				else
				{
					m_focus.Set(Puffles[0]);
				}
			}
		}

		private void PlayPuffle(mg_pl_Button _button, string _label)
		{
			mg_pl_Clip mg_pl_Clip = Art.Find("puffle" + Array.IndexOf(Puffles, _button) + ".art.art.art");
			if (mg_pl_Clip != null)
			{
				mg_pl_Clip.GotoAndStop("still");
				mg_pl_Clip.GotoAndStop(_label);
			}
		}

		private void OnHovered(mg_pl_Button _button, bool _hovered)
		{
			if (_hovered && base.IsOpen)
			{
				PlayPuffle(_button, "over");
			}
		}

		private void OnPressed(mg_pl_Button _button)
		{
			PlayPuffle(_button, "press");
		}

		private void OnClicked(mg_pl_Button _button)
		{
			base.Screen.ChoosePuffle(Colors[Array.IndexOf(Puffles, _button)]);
		}
	}
}
