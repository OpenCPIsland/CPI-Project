using UnityEngine;

namespace SmoothieSmashClassic
{
	public class mg_sc_ResultPage : mg_sc_Page
	{
		public mg_sc_Button DoneButton;

		public GameObject NormalTitle;

		public GameObject SurvivalTitle;

		public mg_sc_Label Score;

		public mg_sc_Label Coins;

		public override void Init(Color _penguinColor)
		{
			base.Init(_penguinColor);
			DoneButton.Clicked += delegate
			{
				Exit();
			};
		}

		public override void ReadInput(mg_sc_Input _input)
		{
			if (_input.Clicked)
			{
				Exit();
				return;
			}
			base.ReadInput(_input);
		}

		public void Open(mg_sc_EDevice _device, mg_sc_EMode _mode, int _score, int _coins)
		{
			Open(_device);
			NormalTitle.SetActive(_mode == mg_sc_EMode.NORMAL);
			SurvivalTitle.SetActive(_mode == mg_sc_EMode.SURVIVAL);
			Score.Show(_score.ToString());
			Coins.Show(_coins.ToString());
		}
	}
}
