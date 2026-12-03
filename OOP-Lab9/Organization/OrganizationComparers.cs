using System;
using System.Collections;

namespace Lab9_Variant4
{
    public class OrganizationByEmployeesAndRatingComparer : IComparer
    {
        public int Compare(object? x, object? y)
        {
            if (ReferenceEquals(x, y)) return 0;
            if (x is null) return -1;
            if (y is null) return 1;

            if (x is not Organization a || y is not Organization b)
                throw new ArgumentException("Обидва об'єкти мають бути типу Organization.");

            int empCmp = a.EmployeeCount.CompareTo(b.EmployeeCount);
            if (empCmp != 0) return empCmp;

            return a.SuccessRating.CompareTo(b.SuccessRating);
        }
    }

    public class OrganizationByRatingComparer : IComparer
    {
        public int Compare(object? x, object? y)
        {
            if (ReferenceEquals(x, y)) return 0;
            if (x is null) return 1;
            if (y is null) return -1;

            if (x is not Organization a || y is not Organization b)
                throw new ArgumentException("Обидва об'єкти мають бути типу Organization.");

            int ratingCmp = b.SuccessRating.CompareTo(a.SuccessRating);
            if (ratingCmp != 0) return ratingCmp;

            return a.Title.CompareTo(b.Title);
        }
    }
}