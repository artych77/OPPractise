using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OPPractise
{
    internal class MultiFunctionlDivice : IPrintable, IScannable
    {
        public void Print()
        {
            Console.WriteLine(" MultiFunctionlDivice Drukuje");
        }
        public void Scan()
        {
            Console.WriteLine("MultiFunctionlDivice Skanuje");
        }
    }
    internal class Printer : IPrintable
    {
        public void Print()
        {
            Console.WriteLine("Printer Drukuje");
        }
    }
    internal class Scanner : IScannable
    {
        public void Scan()
        {
            Console.WriteLine("Scanner Skanuje");
        }
    }
}

