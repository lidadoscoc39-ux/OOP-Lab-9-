using System;

namespace Lab9_Variant4
{
    public class Sphere : ITrigonometricFigure
    {
        public double Radius { get; }

        public Sphere(double radius)
        {
            if (radius <= 0)
                throw new ArgumentOutOfRangeException(nameof(radius), "Радіус має бути додатним.");
            Radius = radius;
        }

        public double GetVolume() => (4.0 / 3.0) * Math.PI * Math.Pow(Radius, 3);
    }
}