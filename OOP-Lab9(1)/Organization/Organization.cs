using System;

namespace Lab9_Var4_Abstract
{
    public class Organization : IComparable
    {
        public string Title { get; set; }
        public int EmployeeCount { get; set; }
        public double SuccessRating { get; set; } 

        public Organization(string title, int employeeCount, double successRating)
        {
            Title = title;
            EmployeeCount = employeeCount;
            SuccessRating = successRating;
        }

        public int CompareTo(object? obj)
        {
            if (obj == null) return 1;
            if (obj is not Organization other)
                throw new ArgumentException("Об'єкт не є екземпляром класу Organization.");

            return EmployeeCount.CompareTo(other.EmployeeCount);
        }

        public string RatingScale => SuccessRating switch
        {
            >= 85 => "A (Високий)",
            >= 65 => "B (Добрий)",
            >= 40 => "C (Задовільний)",
            _ => "D (Низький)"
        };

        public override string ToString() =>
            $"\"{Title}\" | Співробітників: {EmployeeCount,4} | Рейтинг: {SuccessRating,5:F1}/100 [{RatingScale}]";
    }
}