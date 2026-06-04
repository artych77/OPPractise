using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPPractise
{
    internal static class GenericMethos
    {
        public static T Max<T>(T[] elements) where T : IComparable<T>
        { 
            if (elements == null) throw new ArgumentNullException(nameof(elements));
            
            T max = elements[0];

            for (int i = 1; i < elements.Length; i++)
           { 
                if (elements[i].CompareTo(max) > 0)
                {
                    max = elements[i];
                }
           }
            return max;
        }

    }
}
