using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OPPractise
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Car car = new Car();
            car.Model = "Toyota";
            car.NumberOfDoors = 5;

            Motorcycle motorcycle = new Motorcycle();
            motorcycle.Model = "Yamaha";
            motorcycle.HasSideCar = false;

            MultiFunctionlDivice multiFunctionlDivice = new MultiFunctionlDivice();
            Printer printer = new Printer();
            Scanner Scanner = new Scanner();
            List<object> devices = new List<object>();
            devices.Add(new MultiFunctionlDivice());
            devices.Add(new Printer());
            devices.Add(new Scanner());
            foreach (object device in devices)
            {
                if (device is IPrintable printable)
                {
                    printable.Print();
                }

                if (device is IScannable scannable)
                {
                    scannable.Scan();
                }

                Console.WriteLine();
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        
        void DisplayVehicleInfo (IVehicle vehicle)
        {
            Console.WriteLine(vehicle.Model);
            if (vehicle is Car car)
            {
                Console.WriteLine(car.NumberOfDoors);
            }
            if (vehicle is Motorcycle motorcycle)
            {
                Console.WriteLine(motorcycle.HasSideCar);
            }

        }
    }
}
