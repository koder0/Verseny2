using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Verseny
{
    public class Versenyzo
    {
        public Versenyzo(string sor)
        {
            string[] parts = sor.Split(';');
            Versenyszam = parts[0];
            VersenyzoNev = parts[1];
            Nem = char.Parse(parts[2]);
            Nemzet = parts[3];
            Eredmeny = parts[4];
            Helyezes = int.Parse(parts[5]);
            Csucs = parts[6];
        }

        public string Versenyszam { get; set; }
        public string VersenyzoNev { get; set; }
        public char Nem { get; set; }
        public string Nemzet { get; set; }
        public string Eredmeny { get; set; }
        public int Helyezes { get; set; }
        public string Csucs { get; set; }

        public bool No()
        {
            return Nem == 'N';
        }

        public bool Dij()
        {
            return (Nemzet == "Németország" && Helyezes < 4);
        }


    }
}
