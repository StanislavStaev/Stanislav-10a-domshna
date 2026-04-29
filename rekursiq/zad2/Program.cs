using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad2
{
    internal class Program
    {
        static int a_podto4ka(int n)
        {
            if (n == 1) {
                
                return 1; }

            if (n == 2) return 2;
            int n1 = 1
                ; int n2 = 2;
            int chislo = 0;
            for (int i = 3; i <= n; i++)
            {
                chislo = 3 * n2 - n1;
                n1 = n2;
                n2 = chislo;
            }
            return chislo;
        }
        static int b_podtochka(int n)
        {
            if (n == 1)
            {
                return 1;
            }
            if (n == 2)
            { return 2; }
            return 3 * b_podtochka(n - 1) - b_podtochka(n - 2);
        }
        static void Main(string[] args)
        {
            Console.Write("Vuvedi n  ");
            int n = int.Parse(Console.ReadLine());
            Console.WriteLine("a podto4ka  "+a_podto4ka(n));
            Console.WriteLine("b podto4ka  " + b_podtochka(n));
        }
    }
}
