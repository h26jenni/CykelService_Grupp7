using System;
using System.Collections.Generic;
using System.Text;

namespace CykelService_Grupp7
{
    internal class Servicestatistik
    {
        // Beräknar statistik utifrån genomförda servicar
        public void VisaStatistik(List<Kvitto> historik)
            {

            // Lista över utförda tjänster och deras antal
            List<Statistikrad> statistik = new List<Statistikrad>();


            foreach (Kvitto kvitto in historik)
            {
                foreach (Kvittorad kvittorad in kvitto.Kvittorader)
                {
                    // Bortser från reservdelar, arbete och elcykeltillägg
                    if (kvittorad.Typ != "Tjänst" || kvittorad.Artikelnummer == 2005)
                    {
                        continue;
                    }

                    bool tjänstHittad = false;

                    // Kontrollerar om tjänsten redan finns i statistiklistan
                    foreach (Statistikrad rad in statistik)
                    {
                        if (rad.Artikelnummer == kvittorad.Artikelnummer)
                        {
                            rad.Antal++;
                            tjänstHittad = true;
                            break;
                        }
                    }

                    // Skapar en ny statistikrad om tjänsten inte redan finns
                    if (!tjänstHittad)
                    {
                        Statistikrad nyRad = new Statistikrad();

                        nyRad.Artikelnummer = kvittorad.Artikelnummer;
                        nyRad.Namn = kvittorad.Benämning;
                        nyRad.Antal = 1;

                        statistik.Add(nyRad);
                    }

                }
            }

            // Kontrollerar om det finns statistik att visa
            if (statistik.Count == 0)
            {
                Console.WriteLine("Ingen servicestatistik finns.");
                return;
            }

            // Sorterar tjänsterna från flest till minst antal utförda tillfällen
            statistik.Sort((rad1, rad2) => rad2.Antal.CompareTo(rad1.Antal));

            Console.WriteLine("Servicestatistik");
            Console.WriteLine();

            // Visar tjänstens namn och antal utförda tillfällen
            foreach (Statistikrad rad in statistik)
            {
                Console.WriteLine($"{rad.Namn}: {rad.Antal} tillfällen");
            }


        }

    }
}
