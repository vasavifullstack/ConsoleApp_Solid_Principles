using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_Solid_Principles.SRP_principle
{
    class OrderPlace
    {
        public void OrderService()
        {
            OrderProcess();
            OrderRepository();
            EmailService();

        }
        public void OrderProcess()
        {
            Console.WriteLine($"order process");
        }
        public void OrderRepository()
        {
            Console.WriteLine("save the database as a order");
        }
        public void EmailService() {
            Console.WriteLine("send the mail");
        }
        class Program {
            public static void Main() {
                


                OrderPlace orderplace = new OrderPlace();

                orderplace.OrderService();
                orderplace.OrderRepository();
                orderplace.EmailService();




            }
        }
    }
}