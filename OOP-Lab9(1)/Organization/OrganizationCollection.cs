using System;
using System.Collections;

namespace Lab9_Var4_Abstract
{
    public class OrganizationCollection : IEnumerable
    {
        private readonly Organization[] _organizations;

        public OrganizationCollection(Organization[] organizations)
        {
            _organizations = organizations ?? throw new ArgumentNullException(nameof(organizations));
        }

        public IEnumerator GetEnumerator()
        {
            foreach (Organization org in _organizations)
            {
                yield return org;
            }
        }
    }
}