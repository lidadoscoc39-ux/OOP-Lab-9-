using System;
using System.Collections;

namespace Lab9_Var4_Abstract
{
    public class OrganizationByRatingComparer : IComparer
    {
        public int Compare(object? x, object? y)
        {
            if (ReferenceEquals(x, y)) return 0;
            if (x is null) return 1;
            if (y is null) return -1;

            if (x is not Organization a || y is not Organization b)
                throw new ArgumentException("Обидва об'єкти мають бути типу Organization.");

            int ratingResult = b.SuccessRating.CompareTo(a.SuccessRating);
            return ratingResult != 0 ? ratingResult : a.Title.CompareTo(b.Title);
        }
    }
}