using System;

namespace Lab9_Variant4
{
    public class AbstractCone : TrigonometricFigureBase
    {
        public double Radius { get; }
        public double Height { get; }

        public AbstractCone(double radius, double height) : base("Конус")
        {
            if (radius <= 0)
                throw new ArgumentOutOfRangeException(nameof(radius), "Радіус має бути додатним.");
            if (height <= 0)
                throw new ArgumentOutOfRangeException(nameof(height), "Висота має бути додатною.");
            Radius = radius;
            Height = height;
        }

        public override double GetVolume() => (1.0 / 3.0) * Math.PI * Math.Pow(Radius, 2) * Height;
    }
}