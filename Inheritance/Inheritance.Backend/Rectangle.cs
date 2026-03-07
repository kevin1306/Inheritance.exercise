using System;
using System.Collections.Generic;
using System.Text;

namespace Inheritance.Backend
{
    public class Rectangle : Square
    {

        private double _b;

        public double B
        {
            get { return _b; }
            set
            {
                ValidateB(value);
                _b = value;
            }
        }

        public  Rectangle(string name,double a, double b) : base (name,a)

        {
            Name = "Rectangle";
            B = b;
        }
        public override double GetArea()
        {
            return A * B;
        }

        public override double GetPerimeter()
        {
            return 2 * (A + B);
        }
        private void ValidateB(double value)
        {
            if (value <= 0)
                throw new ArgumentException("El lado B debe ser mayor que 0");
        }
    }
}
