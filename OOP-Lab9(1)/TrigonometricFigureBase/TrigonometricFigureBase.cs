namespace Lab9_Var4_Abstract
{
    public abstract class TrigonometricFigureBase
    {
        public string FigureName { get; }

        protected TrigonometricFigureBase(string figureName)
        {
            FigureName = figureName;
        }

        public abstract double GetVolume();
    }
}