using System;

namespace Lab9_Variant4
{
    public abstract class TrigonometricFigureBase
    {
        public string Name { get; }

        protected TrigonometricFigureBase(string name)
        {
            Name = name;
        }

        public abstract double GetVolume();

        public virtual void PrintInfo()
        {
            Console.WriteLine($"  {Name}: Об'єм = {GetVolume():F4}");
        }
    }
}