using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BiryaniZone_withSRP
{
    class Chef
    {
        public void CookMeals()
        {
            Console.WriteLine("Cooking meals for me");
        }
    }

    class Accountant
    {
        public void ManageAccounting()
        {
            Console.WriteLine("Handling accounting to my bill");
        }
    }

    class Cleaner
    {
        public void CleanTables()
        {
            Console.WriteLine("Clean my table ");
        }
    }

    class OrderTaker
    {
        public void TakeOrders()
        {
            Console.WriteLine("Taking customer order");
        }

    }

    class Server
    {
        public void ServeFood()
        {
            Console.WriteLine("Serving food...");
        }
    }

    class Program
    {
        public static void Main()
        {
            Chef chef =new Chef();
            chef.CookMeals();

            Accountant accountant = new Accountant();
            accountant.ManageAccounting();
            
            Cleaner cleaner = new Cleaner();
            cleaner.CleanTables();

            OrderTaker orderTaker = new OrderTaker();
            orderTaker.TakeOrders();
            
            Server server = new Server();
            server.ServeFood();







        }
}
}