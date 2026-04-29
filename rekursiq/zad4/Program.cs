using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad4
{
    internal class Program
    {
        static double Stepen(double a, int n)
        {
            if (n == 0) return 1;
            return a * Stepen(a, n - 1);
        }

        static void Main(string[] args)
        {
            Console.WriteLine("vuvedi");
            double a=double.Parse(Console.ReadLine());
            int n =int.Parse(Console.ReadLine());
            Console.WriteLine(Stepen(a,n));

        }
    }
}
