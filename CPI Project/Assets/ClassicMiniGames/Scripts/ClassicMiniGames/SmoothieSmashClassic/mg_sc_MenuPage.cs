using System;
using UnityEngine;

namespace SmoothieSmashClassic
{
	public class mg_sc_MenuPage : mg_sc_Page
	{
		public mg_sc_Button PlayNormalButton;

		public mg_sc_Button PlaySurvivalButton;

		public mg_sc_Button NormalPageButton;

		public mg_sc_Button SurvivalPageButton;

		public event Action<mg_sc_EMode> PlayChosen;

		public event Action<mg_sc_EMode> PageChosen;

		public override void Init(Color _penguinColor)
		{
			base.Init(_penguinColor);
			Listen(PlayNormalButton, mg_sc_EMode.NORMAL, true);
			Listen(PlaySurvivalButton, mg_sc_EMode.SURVIVAL, true);
			Listen(NormalPageButton, mg_sc_EMode.NORMAL, false);
			Listen(SurvivalPageButton, mg_sc_EMode.SURVIVAL, false);
		}

		private void Listen(mg_sc_Button _button, mg_sc_EMode _mode, bool _plays)
		{
			if (_button != null)
			{
				_button.Clicked += delegate
				{
					Action<mg_sc_EMode> action = _plays ? PlayChosen : PageChosen;
					if (action != null)
					{
						action(_mode);
					}
				};
			}
		}
	}
}
