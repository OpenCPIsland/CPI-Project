using System;
using UnityEngine;

namespace PuffleLaunch
{
	[Serializable]
	public class mg_pl_HitZone
	{
		public Vector2 Position;

		public Vector2 HalfSize;

		public float Radius;

		public string Part;

		public string Label;

		public bool Find(double _x, double _y, mg_pl_Player _player, bool _useLate, out double _hitX, out double _hitY)
		{
			_hitX = _player.X;
			_hitY = _player.Y;
			if (mg_pl_Math.Distance(_x, _y, _player.X, _player.Y) >= (double)Radius || !Contains(_x, _y, _hitX, _hitY))
			{
				return false;
			}
			if (Contains(_x, _y, _player.HalfX, _player.HalfY))
			{
				_hitX = _player.HalfX;
				_hitY = _player.HalfY;
				if (_useLate && Contains(_x, _y, _player.LateX, _player.LateY))
				{
					_hitX = _player.LateX;
					_hitY = _player.LateY;
				}
			}
			return true;
		}

		private bool Contains(double _x, double _y, double _pointX, double _pointY)
		{
			return Math.Abs(_pointX - _x) < (double)HalfSize.x && Math.Abs(_pointY - _y) < (double)HalfSize.y;
		}
	}
}
