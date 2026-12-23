using System;

namespace PuffleLaunch
{
	public static class mg_pl_Math
	{
		public const double DEG = System.Math.PI / 180.0;

		public static double Round(double _value)
		{
			return System.Math.Floor(_value + 0.5);
		}

		public static double Angle(double _fromX, double _fromY, double _toX, double _toY)
		{
			return Round(System.Math.Atan2(_toY - _fromY, _toX - _fromX) / System.Math.PI * 180.0);
		}

		public static double Distance(double _fromX, double _fromY, double _toX, double _toY)
		{
			double num = Round(_toX - _fromX);
			double num2 = Round(_toY - _fromY);
			return Round(System.Math.Sqrt(num * num + num2 * num2));
		}

		public static double MotionX(double _angle, double _strength)
		{
			return System.Math.Cos(_angle * DEG) * _strength;
		}

		public static double MotionY(double _angle, double _strength)
		{
			return System.Math.Sin(_angle * DEG) * _strength;
		}

		public static double Wrap(double _angle)
		{
			double num = _angle % 360.0;
			if (num > 180.0)
			{
				return num - 360.0;
			}
			if (num < -180.0)
			{
				return num + 360.0;
			}
			return num;
		}

		public static double Toward(double _value, double _target, double _step)
		{
			if (_value < _target)
			{
				return System.Math.Min(_value + _step, _target);
			}
			return System.Math.Max(_value - _step, _target);
		}
	}
}
