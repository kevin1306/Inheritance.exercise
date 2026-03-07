using System;
using System.Collections.Generic;
using System.Text;

namespace Inheritance.Backend
{
    public class Rhombus : Square
    {
        protected double _d1;
        protected double _d2;

        public double D1
        {
            get { return _d1; }
            set
            {
                ValidateD1(value);
                _d1 = value;
            }
        }
        public double D2
        {
            get { return _d2; }
            set
            {
                ValidateD2(value);
                _d2 = value;
            }
        }
        public Rhombus(string name,double a, double d1, double d2) : base (name,a)
        {
            Name = "Rhombus";
            D1 = d1;    
            D2 = d2;    
        }
        public override double GetArea()
        {
            return (D1 * D2) / 2;
        }
        public override double GetPerimeter()
        {
            return 4 * A;
        }
        private void ValidateD1(double value)
        {
            if (value <= 0)
                throw new ArgumentException("D1 debe ser mayor que 0");
        }
        private void ValidateD2(double value)
        {
            if (value <= 0)
                throw new ArgumentException("D2 debe ser mayor que 0");
        }
    }
}
