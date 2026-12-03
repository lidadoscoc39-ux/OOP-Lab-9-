using System;

namespace Lab9_Var4_Abstract
{
    public class Sphere : TrigonometricFigureBase
    {
        public double Radius { get; }

        public Sphere(double radius) : base("Sphere")
        {
            if (radius <= 0)
                throw new ArgumentException("Радіус має бути додатним.");
            Radius = radius;
        }

        public override double GetVolume() => (4.0 / 3.0) * Math.PI * Math.Pow(Radius, 3);
    }
}