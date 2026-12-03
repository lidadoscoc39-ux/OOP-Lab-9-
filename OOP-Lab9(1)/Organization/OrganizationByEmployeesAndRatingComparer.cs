using System;
using System.Collections;

namespace Lab9_Var4_Abstract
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

            int empResult = a.EmployeeCount.CompareTo(b.EmployeeCount);
            return empResult != 0 ? empResult : a.SuccessRating.CompareTo(b.SuccessRating);
        }
    }
}