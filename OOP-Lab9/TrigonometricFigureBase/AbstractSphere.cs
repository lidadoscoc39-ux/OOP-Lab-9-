using System;

namespace Lab9_Variant4
{
    public class AbstractSphere : TrigonometricFigureBase
    {
        public double Radius { get; }

        public AbstractSphere(double radius) : base("Куля")
        {
            if (radius <= 0)
                throw new ArgumentOutOfRangeException(nameof(radius), "Радіус має бути додатним.");
            Radius = radius;
        }

        public override double GetVolume() => (4.0 / 3.0) * Math.PI * Math.Pow(Radius, 3);
    }
}