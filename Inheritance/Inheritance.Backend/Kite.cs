using System;
using System.Collections.Generic;
using System.Text;

namespace Inheritance.Backend
{
    public class Kite : Rhombus
    {
        protected double _b;

        public double B
        {
            get { return _b; }
            set
            {
                ValidateB(value);
                _b = value;
            }
        }
        public Kite(string name,double a, double d1, double d2, double b) : base(name, a, d1, d2)
        {
            Name = "Kite";
            B = b;
        }
        public override double GetArea()
        {
            return (D1 * D2 )/2 ;
        }

        public override double GetPerimeter()
        {
            return 2 * (A + B);
        }

        private void ValidateB(double value)
        {
            if (value <= 0)
                throw new ArgumentException("B debe ser mayor que 0");
        }
    }
}