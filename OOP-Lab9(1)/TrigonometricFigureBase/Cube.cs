using System;

namespace Lab9_Var4_Abstract
{
    public class Cube : TrigonometricFigureBase
    {
        public double Side { get; }

        public Cube(double side) : base("Cube")
        {
            if (side <= 0)
                throw new ArgumentException("Довжина ребра має бути додатною.");
            Side = side;
        }

        public override double GetVolume() => Math.Pow(Side, 3);
    }
}