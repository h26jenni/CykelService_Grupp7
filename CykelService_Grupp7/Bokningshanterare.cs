using System;
using System.Collections.Generic;
using System.Text;

namespace CykelService_Grupp7
{
    // Hantering av bokningar och kontroll av lediga tider
    internal class Bokningshanterare
    {
        // Lista över registrerade bokningar
        private List<Bokning> bokningar = new List<Bokning>();

        // Skapar en bokning om den valda tiden är ledig
        public bool SkapaBokning(Bokning bokning)
        {
            
            if (ÄrTidLedig(bokning.Starttid, bokning.Sluttid))
            {
                // Lägg till bokningen
                bokningar.Add(bokning);
                return true;
            }
            else
            {
                return false;
            }
        }
       
        // Returnerar listan med registrerade bokningar
        public List<Bokning> HämtaBokningar()
        {
            return bokningar;
        }

        // Kontrollerar om vald tid överlappar befintliga bokningar
        public bool ÄrTidLedig(DateTime starttid, DateTime sluttid)
        {
            foreach (Bokning bokning in bokningar)
            {
                // Kontrollerar överlappande tider och bortser från avbokade bokningar
                if (starttid < bokning.Sluttid && sluttid > bokning.Starttid && bokning.Status != Bokningsstatus.Avbokad)
                {
                    return false;
                }
            }

            // Ingen överlappande bokning hittades
            return true;
        }
    }
}

