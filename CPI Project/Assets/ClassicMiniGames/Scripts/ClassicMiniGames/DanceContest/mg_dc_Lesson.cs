using System;
using UnityEngine;

namespace DanceContest
{
	public class mg_dc_Lesson : MonoBehaviour
	{
		[Serializable]
		public class Part
		{
			public string State;

			public int InputFrame;

			public mg_dc_EArrow[] Arrows;
		}

		[Serializable]
		public class Step
		{
			public mg_dc_Anim Anim;

			public GameObject[] Keys;

			public string Token;

			public int SpeechFrame;

			public Part[] Parts;
		}

		public Step[] Steps;

		private readonly bool[] m_pressed = new bool[mg_dc_Constants.ARROWS];

		private mg_dc_Input m_input;

		private int m_step;

		private int m_part;

		private bool m_talking;

		public event Action<string> Talked;

		public event Action Finished;

		public void Open(mg_dc_Input _input)
		{
			m_input = _input;
			base.gameObject.SetActive(true);
			ShowStep(0);
		}

		public void Close()
		{
			base.gameObject.SetActive(false);
		}

		public void Tick(float _deltaTime)
		{
			Step step = Steps[m_step];
			ShowKeys(step);
			step.Anim.Tick(_deltaTime);
			if (!m_talking && (m_part > 0 || step.Anim.Frame >= step.SpeechFrame))
			{
				m_talking = true;
				if (Talked != null)
				{
					Talked(step.Token);
				}
			}
			Part part = step.Parts[m_part];
			if (part.Arrows.Length == 0)
			{
				if (step.Anim.IsDone)
				{
					Advance();
				}
				return;
			}
			if (step.Anim.Frame < part.InputFrame)
			{
				return;
			}
			bool flag = true;
			foreach (mg_dc_EArrow arrow in part.Arrows)
			{
				m_pressed[(int)arrow] |= m_input.WasPressed(arrow);
				flag &= m_pressed[(int)arrow];
			}
			if (flag)
			{
				Advance();
			}
		}

		private void Advance()
		{
			if (m_part + 1 < Steps[m_step].Parts.Length)
			{
				ShowPart(m_part + 1);
			}
			else if (m_step + 1 < Steps.Length)
			{
				ShowStep(m_step + 1);
			}
			else
			{
				Close();
				if (Finished != null)
				{
					Finished();
				}
			}
		}

		private void ShowStep(int _step)
		{
			m_step = _step;
			m_talking = false;
			ShowKeys(Steps[_step]);
			for (int i = 0; i < Steps.Length; i++)
			{
				Steps[i].Anim.gameObject.SetActive(i == _step);
			}
			if (Talked != null)
			{
				Talked(null);
			}
			ShowPart(0);
		}

		private void ShowKeys(Step _step)
		{
			foreach (GameObject key in _step.Keys)
			{
				key.SetActive(m_input.Device == mg_dc_EDevice.KEYBOARD);
			}
		}

		private void ShowPart(int _part)
		{
			m_part = _part;
			for (int i = 0; i < m_pressed.Length; i++)
			{
				m_pressed[i] = false;
			}
			Steps[m_step].Anim.Play(Steps[m_step].Parts[_part].State);
		}
	}
}
