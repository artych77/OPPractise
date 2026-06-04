using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OPPractise
{
    internal interface IVehicle
    {
        string Model { get; set; }
        void Start();
        void Stop();
    }

    internal class Car : IVehicle
    {
        public int NumberOfDoors { get; set; }
        public string Model { get; set; }
         public void Start()
        {
            Console.WriteLine("Start");
        }
        public void Stop() 
        {
            Console.WriteLine("Stop");
        }
    }

    internal class Motorcycle : IVehicle
    {
        public bool HasSideCar { get; set; }
        public string Model { get; set; }
        public void Start() 
        {
            Console.WriteLine("Start");
        }
        public void Stop() 
        {
            Console.WriteLine("Stop");
        }
    }
}
