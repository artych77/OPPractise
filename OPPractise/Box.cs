using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPPractise
{
    internal class Box<T>
    {
        T Value;
        public Box() { }

        void SetValue(T value)
        {
            Value = value;
        }

        T GetValue(T value)
        {
            return Value;
        }

        public override string ToString()
        {
            return $"Zawiera wartosc: {Value}";
        }

        public override bool Equals(object obj)
        {
           // return base.Equals(obj);
           if (!(obj is Box<T> other)) return false;
           return EqualityComparer<T>.Default.Equals(Value, other.Value);
        }
        public override int GetHashCode()
        {
            return EqualityComparer<T>.Default.GetHashCode(Value);
        }
    }
}
