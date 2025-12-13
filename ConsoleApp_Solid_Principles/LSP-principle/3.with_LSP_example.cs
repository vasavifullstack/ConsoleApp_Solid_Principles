using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_Solid_Principles.LSP_principle
{
    interface IWorkable
    {
        void PerformHelpTask();
    }

    class Chef : IWorkable
    {
        public void PerformHelpTask()
        {
            Console.WriteLine("Cooking food...");
        }
    }

    class Cleaner : IWorkable
    {
        public void PerformHelpTask()
        {
            Console.WriteLine("Cleaning Desk...");
        }
    }

    class Member
    {
        public void OrderFood()
        {
            Console.WriteLine("order food");
        }
    }
    class Program
    {
        public static void Main(string[] args)
        {
            Chef chef = new Chef();
            chef.PerformHelpTask();

            Cleaner cleaner = new Cleaner();
            cleaner.PerformHelpTask();

            Member member = new Member();
            member.OrderFood();

        }

    }
}