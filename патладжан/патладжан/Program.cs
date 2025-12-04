using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace патладжан
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayList ime = new ArrayList();
            ArrayList kol = new ArrayList();
            ArrayList cena = new ArrayList();
            Console.Write("Брой продукти: ");
            int n = int.Parse(Console.ReadLine());
           for (int i = 0; i < n; i++)
            {
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine($"Продукт {i + 1}");
                Console.ResetColor();
                Console.Write("Име ");
                ime.Add(Console.ReadLine());
                Console.Write("Количество ");
                kol.Add(int.Parse(Console.ReadLine()));
                Console.Write("Цена ");
                cena.Add(double.Parse(Console.ReadLine()));
            }
            Console.WriteLine("--- СПИСЪК ---");
            double total = 0;
            for (int i = 0; i < n; i++)
            {
                string name = (string)ime[i];
                 int q = (int)kol[i];
                double p = (double)cena[i];
                double sum = q * p;
                total += sum;
               Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write($"{name} |");
                  Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write($"{q} бр ");
               Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write($"| {p:F2} лв | ");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"{sum:F2} лв");
               Console.ResetColor();
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Обща сума: {total:F2} лв");
        
        }
    }
}
