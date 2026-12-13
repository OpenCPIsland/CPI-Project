using System.Collections.Generic;
using HutongGames.Extensions;

namespace HutongGames.PlayMakerEditor
{
	internal static class ArrayUtility
	{
		public static T[] Resize<T>(T[] array, int newSize)
		{
			List<T> list = new List<T>(array);
			list.Resize(newSize);
			return list.ToArray();
		}

		public static T[] Copy<T>(T[] array)
		{
			return new List<T>(array).ToArray();
		}

		public static T[] Add<T>(T[] array, T item)
		{
			return new List<T>(array) { item }.ToArray();
		}

		public static T[] AddRange<T>(T[] array, T[] items)
		{
			List<T> list = new List<T>(array);
			list.AddRange(items);
			return list.ToArray();
		}

		public static T[] AddIfNotExists<T>(T[] array, T item)
		{
			List<T> list = new List<T>(array);
			if (list.Contains(item))
			{
				return array;
			}
			list.Add(item);
			return list.ToArray();
		}

		public static T[] AddAndSort<T>(T[] array, T item)
		{
			List<T> list = new List<T>(array);
			list.Add(item);
			list.Sort();
			return list.ToArray();
		}

		public static T[] Sort<T>(T[] array)
		{
			List<T> list = new List<T>(array);
			list.Sort();
			return list.ToArray();
		}

		public static T[] Insert<T>(T[] array, int index, T item)
		{
			List<T> list = new List<T>(array);
			list.Insert(index, item);
			return list.ToArray();
		}

		public static T[] RemoveAt<T>(T[] array, int index)
		{
			List<T> list = new List<T>(array);
			list.RemoveAt(index);
			return list.ToArray();
		}

		public static T[] Remove<T>(T[] array, T item)
		{
			List<T> list = new List<T>(array);
			list.Remove(item);
			return list.ToArray();
		}

		public static T[] MoveItem<T>(T[] array, int oldIndex, int newIndex)
		{
			List<T> list = new List<T>(array);
			T item = list[oldIndex];
			list.RemoveAt(oldIndex);
			list.Insert(newIndex, item);
			return list.ToArray();
		}

		public static string GetDebugString<T>(T[] array)
		{
			string text = "";
			foreach (T val in array)
			{
				string text2 = text;
				T val2 = val;
				text = text2 + val2?.ToString() + ",";
			}
			return text;
		}
	}
}
