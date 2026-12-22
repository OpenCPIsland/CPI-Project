namespace CatchinWaves
{
	internal struct mg_cw_M
	{
		public double A;

		public double B;

		public double C;

		public double D;

		public double TX;

		public double TY;

		public static readonly mg_cw_M Identity = new mg_cw_M(1.0, 0.0, 0.0, 1.0, 0.0, 0.0);

		public mg_cw_M(double _a, double _b, double _c, double _d, double _tx, double _ty)
		{
			A = _a;
			B = _b;
			C = _c;
			D = _d;
			TX = _tx;
			TY = _ty;
		}

		public static mg_cw_M Concat(mg_cw_M _child, mg_cw_M _parent)
		{
			return new mg_cw_M(_parent.A * _child.A + _parent.C * _child.B, _parent.B * _child.A + _parent.D * _child.B, _parent.A * _child.C + _parent.C * _child.D, _parent.B * _child.C + _parent.D * _child.D, _parent.A * _child.TX + _parent.C * _child.TY + _parent.TX, _parent.B * _child.TX + _parent.D * _child.TY + _parent.TY);
		}

		public void Apply(double _x, double _y, out double _ox, out double _oy)
		{
			_ox = A * _x + C * _y + TX;
			_oy = B * _x + D * _y + TY;
		}

		public mg_cw_M Inverse()
		{
			double num = A * D - B * C;
			if (num == 0.0)
			{
				return Identity;
			}
			double num2 = 1.0 / num;
			double num3 = D * num2;
			double num4 = (0.0 - B) * num2;
			double num5 = (0.0 - C) * num2;
			double num6 = A * num2;
			return new mg_cw_M(num3, num4, num5, num6, 0.0 - (num3 * TX + num5 * TY), 0.0 - (num4 * TX + num6 * TY));
		}

		public static mg_cw_M FromProps(double _x, double _y, double _rotation, double _xscale, double _yscale)
		{
			double num = _rotation * 0.017453292519943295;
			double num2 = System.Math.Cos(num);
			double num3 = System.Math.Sin(num);
			double num4 = _xscale * 0.01;
			double num5 = _yscale * 0.01;
			return new mg_cw_M(num4 * num2, num4 * num3, (0.0 - num5) * num3, num5 * num2, _x, _y);
		}

		public void ToProps(out double _x, out double _y, out double _rotation, out double _xscale, out double _yscale)
		{
			_x = TX;
			_y = TY;
			double num = System.Math.Sqrt(A * A + B * B);
			double num2 = System.Math.Sqrt(C * C + D * D);
			if (A * D - B * C < 0.0)
			{
				num2 = 0.0 - num2;
			}
			_rotation = System.Math.Atan2(B, A) * 57.29577951308232;
			_xscale = num * 100.0;
			_yscale = num2 * 100.0;
		}
	}
}
