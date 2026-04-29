using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace rekursiq
{
    internal class Program
    {
        static void N_chisla(int n, List<int> list)
        {
            if (n == 0)
            {
                return;
                         }
     Console.WriteLine("Vuvedi 4isla");
                int k=int.Parse(Console.ReadLine());
                list.Add(k);
           N_chisla(n-1, list);
        }
        static void Main(string[] args)
        {
       
            int n=int.Parse(Console.ReadLine());
            List<int> chisla = new List<int>();
            N_chisla(n, chisla);
            Console.WriteLine(string.Join(">>" ,n));
        }
    }
}
