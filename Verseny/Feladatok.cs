using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Verseny
{
    public class Feladatok
    {
        List<Versenyzo> versenyzok = new List<Versenyzo>();
        public void Beolvasas()
        {
            foreach (var sor in File.ReadAllLines("verseny.csv", Encoding.UTF8).Skip(1))
            {
                versenyzok.Add(new Versenyzo(sor));
            }
        }

        public void Feladat4()
        {
            Console.WriteLine($"4. feladat: A versenyzők száma: {versenyzok.Count()} fő");
        }

        public void Feladat5()
        {
            Console.WriteLine("5. feladat: Az egyéni csúcsot elért versenyzők:");
            var egyeniCsucsok = versenyzok.Where(v => v.Csucs == "SB").ToList();
            foreach (var versenyzo in egyeniCsucsok)
            {
                Console.WriteLine($"{versenyzo.VersenyzoNev}");
            }
        }
        public void Feladat7()
        {
            Console.WriteLine("7. feladat: Kérem a csúcs azonosítóját:");
            string csucsAzonosito = Console.ReadLine();
            var csucsVersenyzo = versenyzok.FirstOrDefault(v => v.Csucs.ToString() == csucsAzonosito);
            if (csucsVersenyzo != null)
            {
                Console.WriteLine($"A versenyzők átlagos helyezése: {csucsVersenyzo.Helyezes}");
            }
            else
            {
                Console.WriteLine("Nincs található ilyen azonosító.");
            }
        }
    }
}
