using System.Collections;
using System.Collections.Generic;

namespace CardJitsu
{
	public class mg_cj_Routine
	{
		private readonly Stack<IEnumerator> m_stack = new Stack<IEnumerator>();

		private float m_wait;

		public bool IsRunning
		{
			get
			{
				return m_stack.Count > 0;
			}
		}

		public void Start(IEnumerator _routine)
		{
			Stop();
			m_stack.Push(_routine);
		}

		public void Stop()
		{
			m_stack.Clear();
			m_wait = 0f;
		}

		public void Tick(float _deltaTime)
		{
			if (m_wait > 0f)
			{
				m_wait -= _deltaTime;
				if (m_wait > 0f)
				{
					return;
				}
			}
			while (m_stack.Count > 0)
			{
				IEnumerator enumerator = m_stack.Peek();
				if (!enumerator.MoveNext())
				{
					if (m_stack.Count > 0 && m_stack.Peek() == enumerator)
					{
						m_stack.Pop();
					}
					continue;
				}
				object current = enumerator.Current;
				if (current is IEnumerator)
				{
					m_stack.Push((IEnumerator)current);
				}
				else if (current is float)
				{
					m_wait += (float)current;
					if (m_wait > 0f)
					{
						return;
					}
				}
				else
				{
					return;
				}
			}
		}
	}
}
