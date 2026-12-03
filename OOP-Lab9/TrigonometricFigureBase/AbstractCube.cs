using System;

namespace Lab9_Variant4
{
    public class AbstractCube : TrigonometricFigureBase
    {
        public double Side { get; }

        public AbstractCube(double side) : base("Куб")
        {
            if (side <= 0)
                throw new ArgumentOutOfRangeException(nameof(side), "Довжина ребра має бути додатною.");
            Side = side;
        }

        public override double GetVolume() => Math.Pow(Side, 3);
    }
}