using System;

namespace Lab9_Var4_Abstract
{
    public class Cone : TrigonometricFigureBase
    {
        public double Radius { get; }
        public double Height { get; }

        public Cone(double radius, double height) : base("Cone")
        {
            if (radius <= 0)
                throw new ArgumentException("Радіус має бути додатним.");
            if (height <= 0)
                throw new ArgumentException("Висота має бути додатною.");
            Radius = radius;
            Height = height;
        }

        public override double GetVolume() => (1.0 / 3.0) * Math.PI * Math.Pow(Radius, 2) * Height;
    }
}