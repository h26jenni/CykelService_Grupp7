using System;
using System.Collections.Generic;
using System.Text;

namespace CykelService_Grupp7
{
    internal class Lagerhanterare
    {
        // Hanterar inläsning och sparning av lagerfilen
        private Filhanterare filhanterare = new Filhanterare();

        //Lista över verkstadens lagerartiklar
        private List<Lagerartikel> lagerartiklar;

        // Läser in lagret när lagerhanteraren skapas
        public Lagerhanterare()
        {
            lagerartiklar = filhanterare.LäsLager();
        }

        // Returnerar samtliga lagerartiklar
        public List<Lagerartikel> HämtaLagerartiklar()
        {
            return lagerartiklar;
        }

        // Söker efter en lagerartikel utifrån artikelnummer
        public Lagerartikel? HittaArtikel(int artikelnummer)
        {
            foreach (Lagerartikel artikel in lagerartiklar)
            {
                // Kontrollerar om artikelnumret stämmer överens
                if (artikel.Artikelnummer == artikelnummer)
                {
                    return artikel;
                }
            }

            // Ingen artikel med det artikelnumret hittades
            return null;
        }

        // Hämtar reservdelar med ett lagersaldo på tre eller färre
        public List<Lagerartikel> HämtaLågtLagersaldo()
        {
            List<Lagerartikel> lågtLagersaldo = new List<Lagerartikel>();

            foreach (Lagerartikel artikel in lagerartiklar)
            {
                if (artikel.Typ == "Del" && artikel.Saldo <= 3)
                {
                    lågtLagersaldo.Add(artikel);
                }
            }

            return lågtLagersaldo;
        }

        // Lägger till en ny artikel i lagret
        public bool LäggTillArtikel(Lagerartikel artikel)
        {
            //Kontrollerar att artikelnumret inte redan finns
            if (HittaArtikel(artikel.Artikelnummer) != null)
            {
                return false;
            }

            // Kontrollerar att pris och lagersaldo inte är negativa
            if (artikel.Pris < 0 || artikel.Saldo < 0)
            {
                return false;
            }

            // Lägger till artikeln i lagerlistan
            lagerartiklar.Add(artikel);

            // Sparar det uppdaterade lagret i CSV-filen
            filhanterare.SparaLager(lagerartiklar);

            return true;

        }

        // Ändrar priset på en befintlig lagerartikel
        public bool ÄndraPris(int artikelnummer, double nyttPris)
        {
            Lagerartikel? artikel = HittaArtikel(artikelnummer);
            
            // Kontrollerar att artikeln finns och att priset inte är negativt
            if (artikel == null || nyttPris < 0)
            {
                return false;
            }

            // Uppdaterar artikelns pris
            artikel.Pris = nyttPris;

            // Sparar det uppdaterade lagret i CSV-filen
            filhanterare.SparaLager(lagerartiklar);

            return true;
        }

        // Ändrar lagersaldot på en befintlig artikel
        public bool ÄndraSaldo(int artikelnummer, double nyttSaldo)
        {
            Lagerartikel? artikel = HittaArtikel(artikelnummer);

            // Kontrollerar att artikeln finns, är en reservdel och att det nya saldot inte är negativt
            if (artikel == null || artikel.Typ != "Del" || nyttSaldo < 0)
            {
                return false;
            }

            // Uppdaterar artikelns lagersaldo
            artikel.Saldo = nyttSaldo;

            // Sparar det uppdaterade lagret i CSV-filen
            filhanterare.SparaLager(lagerartiklar);

            return true;
        }

        // Tar bort en befintlig artikel från lagret
        public bool TaBortArtikel(int artikelnummer)
        {
            Lagerartikel? artikel = HittaArtikel(artikelnummer);

            // Kontrollerar att artikeln finns i lagret
            if (artikel == null) 
            {
                return false;
            }

            // Tar bort artikel
            lagerartiklar.Remove(artikel);

            // Sparar det uppdaterade lagret i CSV-filen
            filhanterare.SparaLager(lagerartiklar);

            return true;
        }

        // Kontrollerar om tillräckligt antal reservdelar finns i lagret
        public bool FinnsTillräckligtSaldo(int artikelnummer, double antal)
        {
            Lagerartikel? artikel = HittaArtikel(artikelnummer);

            // Kontrollerar att artikeln finns, är en reservdel och att antalet är giltigt
            if (artikel == null || artikel.Typ != "Del" || antal <= 0)
            {
                return false;
            }

            // Kontrollerar att artikeln har ett registrerat lagersaldo
            if (artikel.Saldo == null)
            {
                return false;
            }

            // Returnerar true om lagersaldot räcker
            return artikel.Saldo >= antal;
        }
        
        // Minskar lagersaldot när en reservdel har använts
        public bool MinskaSaldo(int artikelnummer, double antal)
        {
            // Kontrollerar att tillräckligt lagersaldo finns
            if(!FinnsTillräckligtSaldo(artikelnummer, antal))
            {
                return false;
            }

            // Hämtar reservdelen från lagret
            Lagerartikel? artikel = HittaArtikel(artikelnummer);

            if(artikel == null)
            {
                return false;
            }

            // Minskar lagersaldot med antalet använda reservdelar
            artikel.Saldo -= antal;

            // Sparar det uppdaterade lagret i CSV-filen
            filhanterare.SparaLager(lagerartiklar);

            return true;
        }

        // Ökar antalet utförda tillfällen för en tjänst
        public bool ÖkaAntaletUtfördaTjänster(int artikelnummer)
        {
            Lagerartikel? artikel = HittaArtikel(artikelnummer);

            // Kontrollerar att artikeln finns och är en tjänst
            if (artikel == null || artikel.Typ != "Tjänst" || artikelnummer == 2005)
            {
                return false;
            }

            // Sätter saldot till noll om det saknas
            if (artikel.Saldo == null)
            {
                artikel.Saldo = 0;
            }

            // Räknar upp antalet utförda tjänster
            artikel.Saldo++;

            // Sparar det uppdaterade lagret i CSV-filen
            filhanterare.SparaLager(lagerartiklar);

            return true;
        }
    }
}
