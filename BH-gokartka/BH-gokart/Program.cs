using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using static System.Net.Mime.MediaTypeNames;
using System.Globalization;
using System.Security.Cryptography;

namespace BH_gokart
{
    internal class Program
    {
        public class Versenyzo
        {
            public string veznev;
            public string knev;
            private DateTime szulido;
            private bool elmult;
            private string azon;
            private string email;

            public Versenyzo(string veznev, string knev, DateTime szulido, bool elmult, string azon, string email)
            {
                this.veznev = veznev;
                this.knev = knev;
                this.szulido = szulido;
                this.elmult = elmult;
                this.azon = azon;
                this.email = email;
            }

            public static List<Versenyzo> Jatgen(string[] vezn, string[] kezn, DateTime mai, Random rnd)
            {
                List<Versenyzo> versenyzok = new List<Versenyzo>();
                List<string> betuk = new List<string>();
                int napokszama = DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month);
                int mennyijatekos = (napokszama - DateTime.Now.Day) * 11 / 2;

                for (int i = 0; i < rnd.Next(1, mennyijatekos); i++)
                {
                    string veznev = vezn[rnd.Next(0, vezn.Length)];
                    string knev = kezn[rnd.Next(0, kezn.Length)];
                    DateTime szulido = new DateTime(rnd.Next(1905, 2026), rnd.Next(1, 13), rnd.Next(1, 29));
                    bool elmult = (mai.Year - szulido.Year) >= 18 ? true : false;

                    var normalized = veznev.Normalize(NormalizationForm.FormD);
                    var normalized2 = knev.Normalize(NormalizationForm.FormD);
                    var ujrav = "";
                    var ujrak = "";
                    foreach (var c in normalized)
                    {
                        var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                        if (unicodeCategory != UnicodeCategory.NonSpacingMark && unicodeCategory != UnicodeCategory.SpaceSeparator)
                        {
                            ujrav += c;
                        }
                    }
                    foreach (var c in normalized2)
                    {
                        var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                        if (unicodeCategory != UnicodeCategory.NonSpacingMark && unicodeCategory != UnicodeCategory.SpaceSeparator)
                        {
                            ujrak += c;
                        }
                    }
                    string azon = "GO-" + ujrav + ujrak + "-" + szulido.ToString("yyyyMMdd");
                    string email = ujrak.ToLower() + "." + ujrav.ToLower() + "@gmail.com";

                    versenyzok.Add(new Versenyzo(veznev, knev, szulido, elmult, azon, email));
                }
                return versenyzok;
            }

            public override string ToString()
            {
                return $"{veznev} {knev}, szül.: {szulido:yyyy-MM-dd}, 18+: {elmult}, azon.: {azon}, email: {email}";
            }


        }

        public static void Tablazat(Dictionary<DateTime, string> foglalasok)
        {
            int mennyi = Convert.ToInt32(DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month));
            Console.WriteLine("| NAP|    8:00        |    9:00        |   10:00        |     11:00      |   12:00        |   13:00        |     14:00      |   15:00        |    16:00       |     17:00      |    18:00       |");
            Console.WriteLine("|----|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|");
            for (int nap = DateTime.Now.Day; nap <= mennyi; nap++)
            {
                Console.Write($"| {nap.ToString().PadLeft(2)}.|");
                for (int ora = 8; ora <= 18; ora++)
                {
                    DateTime slot = new DateTime(DateTime.Now.Year, DateTime.Now.Month, nap, ora, 0, 0);

                    if (foglalasok.ContainsKey(slot))
                    {
                        string nev = foglalasok[slot];
                        Console.Write($"{nev.PadRight(13)}   |");
                    }
                    else
                    {
                        string semmi = " ---";
                        Console.Write($"{semmi.PadRight(13)}   |");
                    }
                }
                Console.WriteLine();
            }
            Console.WriteLine("|----|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|");
        }

        static void Main(string[] args)
        {
            /*
            First program 
            BH - 2024.09.06.
            */
            string fejlec = "BH - Gokart időpont foglalás";
            Console.WriteLine(fejlec);
            for (int i = 0; i < fejlec.Length; i++) Console.Write("-");
            Console.WriteLine();

            Console.WriteLine("--------------------------------");
            Console.WriteLine("CSODÁS GOKART PÁLYA");
            Console.WriteLine("8600 Siófok, Szveg utca 67.");
            Console.WriteLine("Tel.: +36 30 676 7676");
            Console.WriteLine("--------------------------------");
            Console.WriteLine();

            string[] vnevek = File.ReadAllText("vezeteknevek.txt").Replace("'", "").Trim().Split(',');
            string[] knevek = File.ReadAllText("keresztnevek.txt").Replace("'", "").Trim().Split(','); ;
            DateTime ma = DateTime.Now;
            Random rnd = new Random();

            List<Versenyzo> versenyzok = Versenyzo.Jatgen(vnevek, knevek, ma, rnd);

            Console.WriteLine($"A versenyzők listája ({ma.Month}. hónap): ");
            Console.WriteLine();
            foreach (var item in versenyzok)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine();


            List<List<string>> idopontok = new List<List<string>>();
            List<DateTime> foglaltak = new List<DateTime>();

            for (int i = 0; i < versenyzok.Count; i++)
            {
                int ora = rnd.Next(1, 3);
                DateTime mikor;
                if (ora == 2)
                {
                    do
                    {
                        mikor = new DateTime(DateTime.Now.Year, DateTime.Now.Month, rnd.Next(ma.Day, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month)), rnd.Next(8, 18), 0, 0);

                    } while (foglaltak.Contains(mikor) && foglaltak.Contains(mikor.AddHours(1)));
                    idopontok.Add(new List<string> { versenyzok[i].veznev, mikor.ToString() });
                    idopontok.Add(new List<string> { versenyzok[i].veznev, mikor.AddHours(1).ToString() });

                    foglaltak.Add(mikor);
                    foglaltak.Add(mikor.AddHours(1));
                }
                else
                {
                    do
                    {
                        mikor = new DateTime(DateTime.Now.Year, DateTime.Now.Month, rnd.Next(ma.Day, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month)), rnd.Next(8, 18), 0, 0);

                    } while (foglaltak.Contains(mikor));
                    idopontok.Add(new List<string> { versenyzok[i].veznev, mikor.ToString() });
                    foglaltak.Add(mikor);
                }

            }

            
            Dictionary<DateTime, string> foglalasok = new Dictionary<DateTime, string>();
            foreach (var item in idopontok)
            {
                DateTime mikor = DateTime.Parse(item[1]);
                string nev = item[0];
                foglalasok[mikor] = nev;
            }
            Tablazat(foglalasok);

            /*int mennyi = Convert.ToInt32(DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month));
            Console.WriteLine("| NAP|    8:00        |    9:00        |   10:00        |     11:00      |   12:00        |   13:00        |     14:00      |   15:00        |    16:00       |     17:00      |    18:00       |");
            Console.WriteLine("|----|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|");
            for (int nap = ma.Day; nap <= mennyi; nap++)
            {
                Console.Write($"| {nap.ToString().PadLeft(2)}.|");
                for (int ora = 8; ora <= 18; ora++)
                {
                    DateTime slot = new DateTime(DateTime.Now.Year, DateTime.Now.Month, nap, ora, 0, 0);

                    if (foglalasok.ContainsKey(slot))
                    {
                        string nev = foglalasok[slot];
                        Console.Write($"{nev.PadRight(13)}   |");
                    }
                    else
                    {
                        string semmi = " ---";
                        Console.Write($"{semmi.PadRight(13)}   |");
                    }
                }
                Console.WriteLine();
            }
            Console.WriteLine("|----|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|");

            for (int i = 0; i < versenyzok.Count; i++)
            {
                int ora = rnd.Next(1, 3);
                DateTime mikor;
                if (ora == 2)
                {
                    mikor = new DateTime(DateTime.Now.Year, DateTime.Now.Month, rnd.Next(ma.Day, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month)), rnd.Next(8, 18), 0, 0);
                    idopontok.Add(new List<string> { versenyzok[i].ToString(), mikor.ToString() });
                    idopontok.Add(new List<string> { versenyzok[i].ToString(), mikor.AddHours(1).ToString() });
                }
                else
                {
                    mikor = new DateTime(DateTime.Now.Year, DateTime.Now.Month, rnd.Next(ma.Day, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month)), rnd.Next(8, 18), 0, 0);
                    idopontok.Add(new List<string> { versenyzok[i].ToString(), mikor.ToString() });
                }
            }
            
            foreach (var item in idopontok)
            {
                Console.WriteLine($"{item[0]} - foglalt időpont: {item[1]}");
            }*/


            Console.WriteLine();



            Console.WriteLine("Kilépéshez nyomja meg az ENTER billentyût!");
            Console.ReadLine();
        }
    }
}
