using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad5
{
    internal class Program
    {
        static int MinRec(int[] arr, int indeks)
        {
            if (indeks == arr.Length - 1)
            {
                return arr[indeks];
            }
            int next = MinRec(arr, indeks + 1);
            if (arr[indeks] < next)
            {
                return arr[indeks]; 
            }
            return next;
        }
        static void Main(string[] args)
        {
            Console.Write("kolko 4isla 6te vuvejda6 ");
            int n = int.Parse(Console.ReadLine());
            int[] arr = new int[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write("vuvedi 4islo  ");
                arr[i] = int.Parse(Console.ReadLine());
            }
            int min = MinRec(arr, 0);

            Console.WriteLine("Naj-malkoto 4islo e "+ min);
        }
    }
}
