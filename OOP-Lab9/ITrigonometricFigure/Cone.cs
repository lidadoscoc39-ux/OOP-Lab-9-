using System;

namespace Lab9_Variant4
{
    public class Cone : ITrigonometricFigure
    {
        public double Radius { get; }
        public double Height { get; }

        public Cone(double radius, double height)
        {
            if (radius <= 0)
                throw new ArgumentOutOfRangeException(nameof(radius), "Радіус має бути додатним.");
            if (height <= 0)
                throw new ArgumentOutOfRangeException(nameof(height), "Висота має бути додатною.");
            Radius = radius;
            Height = height;
        }

        public double GetVolume() => (1.0 / 3.0) * Math.PI * Math.Pow(Radius, 2) * Height;
    }
}