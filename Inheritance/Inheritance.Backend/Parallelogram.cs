using System;
using System.Collections.Generic;
using System.Text;

namespace Inheritance.Backend
{
    public class Parallelogram : Rectangle
    {

        private double _h;

        public double H
        {
            get { return _h; }
            set
            {
                ValidateH(value);
                _h = value;
            }
        }
        public Parallelogram(string name,double a, double b, double h) : base(name,a, b)
        {
            Name = "Parallelogram";
            H = h;
        }

        public override double GetArea()
        {
            return B * H ;
        }
        public override double GetPerimeter()
        {
            return 2 * (A + B) ;
        }
        private void ValidateH (double value)
        {
            if (value <= 0)
                throw new ArgumentException("La altura debe ser mayor que 0");
        }
    }
}
