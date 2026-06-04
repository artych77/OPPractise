using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPPractise
{
    internal class Counter<T>
    {
        private List<T> elements = new List<T>();
        public event Action ElementAdded;
        public void Add(T element)
        {
            elements.Add(element);

            ElementAdded?.Invoke();
        }
        int GetValue() 
        {
            return elements.Count;
        }
    }

    //Counter<string> counter = new Counter<string>();
    //counter.ElementAddded += OnElementAdded();
    //public void OnElementAdded() { Console.WriteLine("Alarm!!!"); }
}
