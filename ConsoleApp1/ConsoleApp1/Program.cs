using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("введите значение X =");
            string s = Console.ReadLine();
            double x = double.Parse(s);
            Console.WriteLine("привет мир");
            Console.ReadKey();
        }
    }
}
