using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_Solid_Principles.SRP_principles
{
    class OrderPlace
    {
        public void OrderProcess()
        {
            Console.WriteLine("place the order");
        }
    }
    class OrderDb
    {
        public void OrderRepository()
        {
            Console.WriteLine("save the order");

        }
    }
    class EmailService
    {
        public void EmailRepository()
        {
            Console.WriteLine("sent the message");
        }
        class Program
        {
            public static void Main()
            {
                OrderPlace orderPlace = new OrderPlace();
                orderPlace.OrderProcess();

                OrderDb orderDb = new OrderDb();
                orderDb.OrderRepository();

                EmailService emailService = new EmailService();
                emailService.EmailRepository();
            }
        }
    }
}