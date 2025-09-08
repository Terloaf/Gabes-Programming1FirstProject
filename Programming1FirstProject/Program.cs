using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programming1FirstProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Red;

            int health = 100;
            Console.WriteLine("My Health Is: ");
            Console.WriteLine(health);
            Console.WriteLine("press a button");
            Console.ReadKey();
            Console.Clear();



            health = health - 20;
            Console.WriteLine("ouch, you got hit!");
            Console.WriteLine("My Health Is: ");
            Console.WriteLine(health);
            Console.ReadKey();

            











        }
    }
}
