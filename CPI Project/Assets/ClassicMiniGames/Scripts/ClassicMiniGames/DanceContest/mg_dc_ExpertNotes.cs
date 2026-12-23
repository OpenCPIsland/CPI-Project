using System.Collections.Generic;
using UnityEngine;

namespace DanceContest
{
	public static class mg_dc_ExpertNotes
	{
		public static mg_dc_Song.NoteData[] Create(int _beats)
		{
			List<mg_dc_Song.NoteData> list = new List<mg_dc_Song.NoteData>();
			float[] ends = new float[mg_dc_Constants.ARROWS];
			for (int i = 4; i < _beats; i++)
			{
				if (i % 4 == 0)
				{
					Add(list, ends, i, 4);
					if (Random.Range(0, (i % 8 == 0) ? 2 : 4) == 0)
					{
						Add(list, ends, i, 0);
					}
				}
				else if (i % 2 == 0)
				{
					Add(list, ends, i, 2);
				}
				else if (Random.Range(0, 4) > 0)
				{
					Add(list, ends, i, 0);
					if (Random.Range(0, 4) == 0)
					{
						Add(list, ends, i + 0.5f, 0);
					}
				}
			}
			Add(list, ends, _beats, 0);
			return list.ToArray();
		}

		private static void Add(List<mg_dc_Song.NoteData> _notes, float[] _ends, float _beat, int _maxLength)
		{
			int num = Random.Range(0, _maxLength);
			int num2 = Random.Range(0, mg_dc_Constants.ARROWS);
			if (_beat > _ends[num2])
			{
				mg_dc_Song.NoteData item = default(mg_dc_Song.NoteData);
				item.Arrow = (mg_dc_EArrow)num2;
				item.Beat = _beat;
				item.Length = num;
				_notes.Add(item);
				_ends[num2] = _beat + num;
			}
		}
	}
}
