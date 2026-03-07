using System;
using System.Collections.Generic;
using System.Text;

namespace Inheritance.Backend
{
    public class Trapeze : Triangle
    {
        protected double _d;
        protected double D { get; set; }

        public Trapeze(string name,double a, double b, double c, double d, double h) : base (name, a, b, c, h)
        {
            Name = "Trapeze";
            D = d;  
        }

        public override double GetArea()
        {
            return (B + D) * H / 2;
        }
        public override double GetPerimeter()
        {
            return A + B + C + D;
        }
        private void ValidateD(double value)
        {
            if (value <= 0)
                throw new ArgumentException("");
        }
    }
}
