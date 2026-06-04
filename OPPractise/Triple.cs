using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPPractise
{
    internal class Triple<T, U, V>
    {
        T t;
        U u;
        V v;

        T GetFirst() { return t; }
        U GetSecond() { return u; }
        V GetThird() { return v; }
    }
}
