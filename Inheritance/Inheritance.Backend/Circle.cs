using System;
using System.Collections.Generic;
using System.Text;

namespace Inheritance.Backend
{
    public class Circle : GeometricFigures
    {

        private double _r;

        public double R
        {
            get { return _r; }
            set
            {
                ValidateR(value);
                _r = value;
            }
        }

        public Circle( string name, double r)

        {
            Name = "Circle";
            R = r;
        }
        public override double GetArea()
        {
            return Math.PI * R * R;
        }

        public override double GetPerimeter()
        {
           return 2 * Math.PI * R ;
        }

        private void ValidateR (double value )
        {
            if (value <= 0)
                throw new ArgumentException("El radio debe ser mayor que 0");
        }
    }
}
