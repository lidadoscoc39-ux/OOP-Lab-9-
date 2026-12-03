using System;

namespace Lab9_Variant4
{
    public class Cube : ITrigonometricFigure
    {
        public double Side { get; }

        public Cube(double side)
        {
            if (side <= 0)
                throw new ArgumentOutOfRangeException(nameof(side), "Довжина ребра має бути додатною.");
            Side = side;
        }

        public double GetVolume() => Math.Pow(Side, 3);
    }
}