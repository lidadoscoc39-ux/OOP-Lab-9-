using System;

namespace Lab9_Variant4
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
                throw new ArgumentException("Об'єкт не є екземпляром класу Organization.", nameof(obj));

            return EmployeeCount.CompareTo(other.EmployeeCount);
        }

        public string RatingLevel => SuccessRating switch
        {
            >= 85 => "Високий (A)",
            >= 65 => "Добрий (B)",
            >= 40 => "Задовільний (C)",
            _ => "Низький (D)"
        };

        public override string ToString()
        {
            return $"\"{Title}\" | Співробітників: {EmployeeCount,4} | Рейтинг: {SuccessRating,5:F1}/100 ({RatingLevel})";
        }
    }
}