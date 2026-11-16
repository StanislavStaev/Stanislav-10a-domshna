using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOMASHNA
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                List<Staq> stai = new List<Staq>()
                {
                new Staq("Ivan ivanov", 4,120, new DateTime(2026,6,20),2),
                 new Staq("Gaco bacov",3,90,new DateTime(2026,6,10),3),
                new Staq("Zdravko Kiselov", 2,70,new DateTime(2026,6,15), 1), 
                new Staq("Koco dryvara", 5, 150,new DateTime(2026,6,25),0)
                };
                // b izvejdane na danni
                Console.WriteLine("vsi4ki stai");
                stai.ForEach(x => Console.WriteLine(x));
                //v svobodni stai
                Console.Write("vuvedi data ");
                   DateTime data = DateTime.Parse(Console.ReadLine());
                var svobodni = stai.Where(s => s.ZaetaDo < data);
                Console.WriteLine("svobodni stai");
             foreach (var s in svobodni)
                 Console.WriteLine(s);
                //g svobodni mesta
                int obshtoSvobodni = stai.Where(s => s.ZaetaDo < data).Sum(s => s.SvobodniLegla);
                Console.WriteLine($"svobodni mesta {obshtoSvobodni}");
          //d naj eftina nosht
               var naiEvtina = stai.OrderBy(s => s.Cena).First();
              Console.WriteLine("naj eftino");
                   Console.WriteLine(naiEvtina);
                //e sort po cena
                var sortirani = stai.OrderBy(s => s.Cena).ThenBy(s => s.Sobstvenik);
                   Console.WriteLine("sortirane na stai");
                foreach (var s in sortirani)
                {
                    Console.WriteLine(s);
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("gre6na data");
            }
            catch (Exception ex)
            {
                Console.WriteLine("grashka" + ex.Message);
            }
        }
    }
}
