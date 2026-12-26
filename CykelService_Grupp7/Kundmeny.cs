using System;
using System.Collections.Generic;
using System.Text;

namespace CykelService_Grupp7
{
    internal class Kundmeny
    {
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
        }
    }
}
