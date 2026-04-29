using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad3
{
    internal class Program
    {
        static int Fakt(int n)
        {
            if (n <= 1)
            {
                return 1;
                
            }
            return n * Fakt(n - 1);
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Vuvedi 4islo za faktoriel");
            int n = int.Parse(Console.ReadLine());
            Console.WriteLine(Fakt(n));
        }
    }
}
