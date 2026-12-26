using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace CykelService_Grupp7
{
    internal class Mekanikermeny
    {
        private string Lösenord = "Cykeldäck";
        private Bokningshanterare Bokningshanterare;
        private Lagerhanterare Lagerhanterare;
        private Servicehanterare Servicehanterare;
        public bool LoggaIn()
        {
          
            Console.WriteLine("Ange ditt lösenord");
            string? angivetLösenord = Console.ReadLine();
            if (angivetLösenord == Lösenord)
            {
                return true;
            }
            else
            {
                Console.WriteLine("Ogiltigt lösenord, försök igen.");
                return false;
            }
        }
        public void VisaMeny()
        {
            Console.WriteLine("Mekanikermeny");
            Console.WriteLine("1.Visa bokningar");
            Console.WriteLine("2.Hantera bokningar");
            Console.WriteLine("3.Dagens bokningar");
            Console.WriteLine("4.Avsluta service");
            Console.WriteLine("5.Logg och historik");
            Console.WriteLine("6.Hantera lager");
            Console.WriteLine("7.logga ut");
        }

    }
}
