using System;
using System.Collections.Generic;
using System.Text;

namespace Inheritance.Backend
{
    public class Triangle : Rectangle
    {
        protected double _c;
        protected double _h;

        public double C { get; set; }
        public double H { get; set; }

        public Triangle(string name, double a, double b, double c, double h) : base(name, a, b)
        {
            Name = "Triangle";
            C = c;  
            H = h;  
        }
        public override double GetArea()
        {
            return (B * H) / 2;
        }
        public override double GetPerimeter()
        {
            return A + B + C;
        }
        private void ValidateC(double value)
        {
            if (value <= 0)
                throw new ArgumentException("C debe ser mayor que 0");
        }
        private void ValidateH(double value)
        {
            if (value <= 0)
                throw new ArgumentException("H debe ser mayor que 0");
        }
    }
}
