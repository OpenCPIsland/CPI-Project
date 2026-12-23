using System.Collections.Generic;
using UnityEngine;

namespace DanceContest
{
	public class mg_dc_NoteTrack : MonoBehaviour
	{
		private const float SEARCH_TIME = 10f;

		public mg_dc_NoteView[] NotePrefabs;

		public float[] ArrowX;

		public float StartY;

		public float TargetY;

		public float EndY;

		public RectTransform Layer;

		private readonly List<mg_dc_Note> m_notes = new List<mg_dc_Note>();

		private readonly List<mg_dc_NoteView>[] m_free = new List<mg_dc_NoteView>[mg_dc_Constants.ARROWS];

		private readonly mg_dc_Note[] m_held = new mg_dc_Note[mg_dc_Constants.ARROWS];

		private float m_noteTime;

		private int m_first;

		public int Count
		{
			get
			{
				return m_notes.Count;
			}
		}

		public void Begin(mg_dc_Song.NoteData[] _notes, float _secondsPerBeat, float _noteTime)
		{
			Clear();
			m_noteTime = _noteTime;
			m_first = 0;
			foreach (mg_dc_Song.NoteData noteData in _notes)
			{
				m_notes.Add(new mg_dc_Note(noteData.Arrow, noteData.Beat * _secondsPerBeat, noteData.Length * _secondsPerBeat));
			}
			m_notes.Sort((mg_dc_Note _a, mg_dc_Note _b) => _a.Time.CompareTo(_b.Time));
			base.gameObject.SetActive(true);
		}

		public void End()
		{
			Clear();
			base.gameObject.SetActive(false);
		}

		public int Tick(float _time, float _deltaTime)
		{
			int num = 0;
			bool flag = true;
			for (int i = m_first; i < m_notes.Count; i++)
			{
				mg_dc_Note mg_dc_Note2 = m_notes[i];
				float num2 = TargetY + GetDistance(mg_dc_Note2.Time - _time);
				if (num2 >= StartY)
				{
					break;
				}
				if (num2 + GetDistance(mg_dc_Note2.Length) > EndY)
				{
					flag = false;
					UpdateView(mg_dc_Note2, num2, _time, _deltaTime);
					continue;
				}
				if (!mg_dc_Note2.IsPressed && !mg_dc_Note2.IsMissed)
				{
					mg_dc_Note2.IsMissed = true;
					num++;
				}
				Free(mg_dc_Note2);
				if (flag)
				{
					m_first = i + 1;
				}
			}
			return num;
		}

		public mg_dc_Note GetClosest(mg_dc_EArrow _arrow, float _time)
		{
			int num = Mathf.FloorToInt(_time / SEARCH_TIME);
			mg_dc_Note result = null;
			float num2 = float.MaxValue;
			foreach (mg_dc_Note note in m_notes)
			{
				if (note.Arrow == _arrow && !note.IsPressed && Mathf.Abs(Mathf.FloorToInt(note.Time / SEARCH_TIME) - num) <= 1)
				{
					float num3 = Mathf.Abs(note.Time - _time);
					if (num3 < num2)
					{
						result = note;
						num2 = num3;
					}
				}
			}
			return result;
		}

		public float GetDistance(float _time)
		{
			return (StartY - TargetY) * _time / m_noteTime;
		}

		public void Hold(mg_dc_Note _note)
		{
			m_held[(int)_note.Arrow] = _note;
		}

		public mg_dc_Note Release(mg_dc_EArrow _arrow, float _time)
		{
			mg_dc_Note mg_dc_Note2 = m_held[(int)_arrow];
			m_held[(int)_arrow] = null;
			if (mg_dc_Note2 == null || !mg_dc_Note2.HasBonus)
			{
				return null;
			}
			mg_dc_Note2.HasBonus = false;
			if (!mg_dc_Note2.IsReleased)
			{
				mg_dc_Note2.Release(_time);
			}
			return mg_dc_Note2;
		}

		private void UpdateView(mg_dc_Note _note, float _y, float _time, float _deltaTime)
		{
			if (_note.View == null)
			{
				_note.View = Take(_note.Arrow);
				_note.View.Show(GetDistance(_note.Length));
				_note.View.transform.SetAsLastSibling();
			}
			if (!_note.IsPressed)
			{
				_note.View.SetPosition(ArrowX[(int)_note.Arrow], _y);
			}
			else if (_note.Length > 0f && !_note.IsReleased)
			{
				float holdLeft = _note.GetHoldLeft(_time);
				_note.View.SetHeight(GetDistance(Mathf.Max(0f, holdLeft)));
				if (holdLeft < 0f)
				{
					_note.Release(_time);
				}
			}
			_note.View.Tick(_deltaTime);
		}

		private mg_dc_NoteView Take(mg_dc_EArrow _arrow)
		{
			List<mg_dc_NoteView> list = m_free[(int)_arrow];
			if (list != null && list.Count > 0)
			{
				mg_dc_NoteView result = list[list.Count - 1];
				list.RemoveAt(list.Count - 1);
				return result;
			}
			return Instantiate(NotePrefabs[(int)_arrow], Layer, false);
		}

		private void Free(mg_dc_Note _note)
		{
			if (_note.View == null)
			{
				return;
			}
			if (m_free[(int)_note.Arrow] == null)
			{
				m_free[(int)_note.Arrow] = new List<mg_dc_NoteView>();
			}
			_note.View.gameObject.SetActive(false);
			m_free[(int)_note.Arrow].Add(_note.View);
			_note.View = null;
		}

		private void Clear()
		{
			foreach (mg_dc_Note note in m_notes)
			{
				Free(note);
			}
			m_notes.Clear();
			for (int i = 0; i < m_held.Length; i++)
			{
				m_held[i] = null;
			}
		}
	}
}
