using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OPPractise
{
    internal interface INotificationService
    {
        void SendEmail(string recipient, string message) { }
        void SendSMS(string phoneNumber, string message) { }
        void SendNotification(string recipient, string message) 
        {
            SendEmail(recipient, message);
        }
    }
    internal class EmailService : INotificationService
    {
        public void SendEmail(string recipient, string message) 
        {
            Console.WriteLine("Wysyłam email!");
        }
        public void SendSMS(string phoneNumber, string message) 
        { 
            throw new NotImplementedException("Nie obsługuje SMS!");
        }

    }
    internal class SMSService : INotificationService
    {
        public void SendEmail(string recipient, string message)
        {
            throw new NotImplementedException("Nie obsługuje email!");
            
        }
        public void SendSMS(string phoneNumber, string message)
        {
            Console.WriteLine("Wysyłam SMS!");
        }

    }
}
