using System;
using System.Collections.Generic;
using System.Text;

namespace Inheritance.Backend;

public class Square : GeometricFigures
{

    private double _a;

    public double A
    {
        get { return _a; }
        set
        {
            ValidateA(value);
            _a = value;
        }
    }

     public Square (string name, double a) 

        {
        Name = "Square";
        A = a;  
    }
    public override double GetArea()
    {
        return _a * _a;
    }

    public override double GetPerimeter()
    {
        return 4 * _a;  
    }

    private void ValidateA(double value)
    {
        if (value <= 0)
            throw new ArgumentException("El lado A debe ser mayor que 0");
    }
}
