using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOMASHNA
{
    internal class Staq
    {
        private string sobstvenik;
        private int broilegla;
        private double cena;
        private int svobodnilegla;


        public string Sobstvenik { get; set; }
        public int BroiLegla { get; set; }
        public double Cena { get; set; }
        public DateTime ZaetaDo { get; set; }
        public int SvobodniLegla { get; set; }
        public Staq()
        {
        }
        public Staq(string sobstvenik, int broiLegla,double cena, DateTime zaetado, int svobodniLegla)
        {
            Sobstvenik = sobstvenik;
            BroiLegla = broiLegla;
            Cena = cena;
            ZaetaDo = zaetado;
            SvobodniLegla = svobodniLegla;
        }
        public override string ToString()
        {
            return($"{Sobstvenik} legla {BroiLegla} cena {Cena} lv zaeto do {ZaetaDo.ToShortDateString()} svobodni {SvobodniLegla}");
        }
    }
}

