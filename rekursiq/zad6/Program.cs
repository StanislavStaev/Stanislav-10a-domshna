using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad6
{
    internal class Program
    {
        static void Progresiq(int n, int stost)
        {
            if (n == 0) return;

            Console.Write(stost + " ");
            Progresiq(n - 1, stost * 3);
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Kolko elementa da se otpe4atvat");
            int n = int.Parse(Console.ReadLine());

            Console.WriteLine("geometri4na progresiq  ");
            Progresiq(n, 2);
        }
    }
}
