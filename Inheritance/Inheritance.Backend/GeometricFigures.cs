namespace Inheritance.Backend
{
    public  abstract class GeometricFigures
    {
        public string Name { get; set; } = null!;
       
        public abstract double GetArea();
        public abstract double GetPerimeter();

        public override string ToString()
        {
            return $" {Name,-15} =>  Área.....:  {GetArea(),12:n5}     Perimeter: {GetPerimeter(),12:f5}";
        }

       
        
    }
}
