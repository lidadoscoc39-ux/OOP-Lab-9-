using System;
using System.Collections;

namespace Lab9_Variant4
{
    public class OrganizationCollection : IEnumerable
    {
        private readonly Organization[] _items;

        public OrganizationCollection(Organization[] items)
        {
            _items = items ?? throw new ArgumentNullException(nameof(items));
        }

        public IEnumerator GetEnumerator()
        {
            foreach (Organization item in _items)
            {
                yield return item;
            }
        }
    }
}