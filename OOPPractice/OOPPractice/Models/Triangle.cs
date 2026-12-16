namespace OOPPractice.Models
{
    public class Triangle : Shape
    {
        public double Base { get; set; }
        public double Height { get; set; }

        public Triangle(double baseValue, double height)
        {
            Base = baseValue;
            Height = height;
        }

        public override double Area()
        {
            return 0.5 * Base * Height;
        }
    }
}