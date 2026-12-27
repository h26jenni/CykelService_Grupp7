using System;
using System.Collections.Generic;
using System.Text;

namespace CykelService_Grupp7
{
    internal class Kundmeny
    {
        private List<Tjänst> tjänster = new List<Tjänst>();

        public Kundmeny()
        {
            Filhanterare filhanterare = new Filhanterare();
            tjänster = filhanterare.LäsTjänster();
        }

        public void VisaMeny()
        {
            bool körProgram = true;



            while (körProgram)
            {

                Console.WriteLine("CYKELSERVICE");
                Console.WriteLine();
                Console.WriteLine("1. Boka Service");
                Console.WriteLine("2. Mekanikerinloggning");
                Console.WriteLine();
                Console.WriteLine("Ange siffran för ditt val:");
                string val = Console.ReadLine() ?? "";

                switch (val)
                {
                    case "1":
                        BokaService();
                        break;

                    case "2":
                        Console.WriteLine("Du valde mekanikerinloggning");
                        break;

                    default:
                        Console.WriteLine("Ogiltigt val, försök igen.");
                        break;
                }
            }
        }
        public void BokaService()
        {
            Console.WriteLine("Är din cykel en elcykel?");
            Console.WriteLine("1. Ja");
            Console.WriteLine("2. Nej");
            Console.WriteLine("Ange siffran för ditt val:");

            string val = Console.ReadLine() ?? "";

            bool ärElcykel;

            if (val == "1")
            {
                ärElcykel = true;
            }

            else if (val == "2")
            {
                ärElcykel = false;
            }
            else
            {
                Console.WriteLine("Ogiltigt val, försök igen.");
                return;
            }

            Tjänst valdTjänst;

            while (true)
            {

                List<Tjänst> tillgängligaTjänster = VisaTjänster(ärElcykel);

                Console.WriteLine();
                Console.WriteLine("0. Avbryt bokning");
                Console.WriteLine("Ange siffran för önskad tjänst:");

                if (!int.TryParse(Console.ReadLine(), out int tjänsteval))
                {
                    Console.WriteLine("Ogiltigt val, försök igen.");
                    continue;
                }
                if (tjänsteval == 0)
                {
                    return;
                }
                if (tjänsteval < 1 || tjänsteval > tillgängligaTjänster.Count)
                {
                    Console.WriteLine("Ogiltigt val, försök igen.");
                    continue;
                }

                valdTjänst = tillgängligaTjänster[tjänsteval - 1];
                break;
            }
                Console.WriteLine($"Du har valt {valdTjänst.Namn}");
                Console.WriteLine($"Tidsåtgång: {valdTjänst.Tidsåtgång} minuter");
           
        }

        public List<Tjänst> VisaTjänster(bool ärElcykel)
        {
            List<Tjänst> tillgängligaTjänster = new List<Tjänst>();

            Console.WriteLine("Tillgängliga tjänster");
            Console.WriteLine();

            int menynummer = 1;


            foreach (Tjänst tjänst in tjänster)
            {
                if (tjänst.Artikelnummer == 2004 && !ärElcykel)
                {
                    continue;
                }

                double pris = tjänst.Pris;
                if (ärElcykel && 
                    (tjänst.Artikelnummer == 2001 ||
                    tjänst.Artikelnummer == 2002 ||
                    tjänst.Artikelnummer == 2003))
                {
                    pris += 200;
                }
                
                Console.WriteLine($"{menynummer}. {tjänst.Namn} - {pris} kr - {tjänst.Tidsåtgång} min");

                menynummer++;

                tillgängligaTjänster.Add(tjänst);
            }

            return tillgängligaTjänster;
        }
    }
}
