using UnityEngine;

namespace SmoothieSmashClassic
{
	public class mg_sc_Customer : mg_sc_Actor
	{
		public mg_sc_Clip Art;

		public mg_sc_Skin Skin;

		private string m_state;

		public void Init(mg_sc_World _world, double _x, double _y, Color _color)
		{
			if (Skin != null)
			{
				Skin.SetColor(_color);
			}
			Place(_world, _x, _y);
			Art.Begin();
			SetState("approach");
		}

		private void SetState(string _state)
		{
			m_state = _state;
			Art.Goto(_state);
		}

		public void Drink()
		{
			SetState("drink");
		}

		public override void TickArt()
		{
			Art.Tick();
		}

		public override void Tick()
		{
			if (!Art.IsFinished)
			{
				return;
			}
			switch (m_state)
			{
			case "approach":
				SetState("wait");
				break;
			case "drink":
				SetState("leave");
				break;
			case "leave":
				Remove();
				break;
			}
		}
	}
}
