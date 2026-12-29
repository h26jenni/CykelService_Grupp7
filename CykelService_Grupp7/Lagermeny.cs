using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace CykelService_Grupp7
{
    internal class Lagermeny
    {
        private Lagerhanterare lagerhanterare;

        // Tar emot verkstadens gemensamma lagerhanterare
        public Lagermeny(Lagerhanterare lagerhanterare)
        {
            this.lagerhanterare = lagerhanterare;
        }

        public void VisaMeny()
        {
            while (true)
            {
                Console.WriteLine("Hantera lager");
                Console.WriteLine();
                Console.WriteLine("1. Visa samtliga lagerartiklar");
                Console.WriteLine("2. Lägg till artikel");
                Console.WriteLine("3. Ändra pris");
                Console.WriteLine("4. Ändra lagersaldo");
                Console.WriteLine("5. Ta bort artikel");
                Console.WriteLine("6. Visa lågt lagersaldo");
                Console.WriteLine("0. Återgå till mekanikermeny");
                Console.WriteLine();
                Console.WriteLine("Ange siffran för ditt val:");

                string val = Console.ReadLine() ?? "";

                switch (val)
                {
                    case "1":
                        VisaLagerartiklar();
                        break;

                    case "2":
                        LäggTillArtikel();
                        break;

                    case "3":
                        ÄndraPris();
                        break;

                    case "4":
                        ÄndraSaldo();
                        break;

                    case "5":
                        TaBortArtikel();
                        break;

                    case "6":
                        VisaLågtLagersaldo();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Ogiltigt val, försök igen.");
                        break;
                }
            }
        }

        // Visar samtliga artiklar i verkstadens lager
        public void VisaLagerartiklar()
        {
            List<Lagerartikel> artiklar = lagerhanterare.HämtaLagerartiklar();

            // Kontrollerar om lagret är tomt
            if (artiklar.Count == 0)
            {
                Console.WriteLine("Det finns inga lagerartiklar.");
                return;
            }

            Console.WriteLine("Samtliga lagerartiklar");
            Console.WriteLine();

            foreach (Lagerartikel artikel in artiklar)
            {
                Console.WriteLine($"Artikelnummer: {artikel.Artikelnummer}");
                Console.WriteLine($"Benämning: {artikel.Benämning}");
                Console.WriteLine($"Typ: {artikel.Typ}");
                Console.WriteLine($"Enhet: {artikel.Enhet}");
                Console.WriteLine($"Pris: {artikel.Pris} kr");
                // Visar lagersaldo om artikeln har ett saldo
                if (artikel.Saldo != null)
                {
                    Console.WriteLine($"Saldo: {artikel.Saldo} {artikel.Enhet}");
                }
                // Visar tidsåtgång om artikeln har en registrerad tid
                if (artikel.Tid != null)
                {
                    Console.WriteLine($"Tid: {artikel.Tid} min");
                }
                Console.WriteLine();
            }
        }

        // Visar reservdelar med lågt lagersaldo
        public void VisaLågtLagersaldo()
        {
            List<Lagerartikel> artiklar = lagerhanterare.HämtaLågtLagersaldo();

            // Kontrollerar om det finns reservdelar med lågt lagersaldo
            if (artiklar.Count == 0)
            {
                Console.WriteLine("Inga reservdelar har lågt lagersaldo");
                    return;
            }

            Console.WriteLine("Reservdelar med lågt lagersaldo");
            Console.WriteLine();

            foreach (Lagerartikel artikel in artiklar)
            {
                Console.WriteLine($"Arikelnummer: {artikel.Artikelnummer}");
                Console.WriteLine($"Benämning: {artikel.Benämning}");
                Console.WriteLine($"Saldo: {artikel.Saldo} {artikel.Enhet}");
                Console.WriteLine();
            }
        }

        // Läser in uppgifter för en ny lagerartikel
        public void LäggTillArtikel()
        {
            Lagerartikel artikel = new Lagerartikel();

            Console.WriteLine("Ange artikelnummer:");

            // Kontrollerar att artikelnumret är ett positivt heltal
            if (!int.TryParse(Console.ReadLine(), out int artikelnummer) || artikelnummer <= 0)
            {
                Console.WriteLine("Ogiltigt artikelnummer.");
                return;
            }

            artikel.Artikelnummer = artikelnummer;

            Console.WriteLine("Ange benämning:");
            artikel.Benämning = Console.ReadLine() ?? "";

            // Kontrollerar att benämningen inte är tom eller innehåller CSV-avgränsaren
            if (string.IsNullOrWhiteSpace(artikel.Benämning) || artikel.Benämning.Contains(';'))
            {
                Console.WriteLine("Ogiltig benämning.");
                return;
            }

            Console.WriteLine("Ange artikeltyp (Del, Tjänst eller Arbete):");
            artikel.Typ = Console.ReadLine() ?? "";

            // Kontrollerar att artikeltypen är giltig
            if (artikel.Typ != "Del" && artikel.Typ != "Tjänst" && artikel.Typ != "Arbete")
            {
                Console.WriteLine("Ogiltig artikeltyp.");
                return;
            }

            Console.WriteLine("Ange enhet (st, par, m eller tim):");
            artikel.Enhet = Console.ReadLine() ?? "";

            // Kontrollerar att enheten är giltig
            if (artikel.Enhet != "st" && artikel.Enhet != "par" &&
                artikel.Enhet != "m" && artikel.Enhet != "tim")
            {
                Console.WriteLine("Ogiltig enhet.");
                return;
            }

            Console.WriteLine("Ange pris:");

            // Kontrollerar att priset är ett giltigt, icke-negativt tal
            if (!double.TryParse(Console.ReadLine(), out double pris) ||
                !double.IsFinite(pris) || pris < 0)
            {
                Console.WriteLine("Ogiltigt pris.");
                return;
            }

            artikel.Pris = pris;

            // Registrerar lagersaldo för reservdelar
            if (artikel.Typ == "Del")
            {
                Console.WriteLine("Ange lagersaldo:");

                if (!double.TryParse(Console.ReadLine(), out double saldo) || 
                    !double.IsFinite(saldo) || saldo < 0)
                {
                    Console.WriteLine("Ogiltigt lagersaldo.");
                    return;
                }

                artikel.Saldo = saldo;
            }

            // Registrerar tidsåtgång för tjänster
            if (artikel.Typ == "Tjänst")
            {
                Console.WriteLine("Ange tidsåtgång i minuter:");

                if (!int.TryParse(Console.ReadLine(), out int tid) || tid <= 0)
                {
                    Console.WriteLine("Ogiltig tidsåtgång.");
                    return;
                }

                artikel.Tid = tid;
            }

            // Registrerar och sparar den nya artikeln
            if (lagerhanterare.LäggTillArtikel(artikel))
            {
                Console.WriteLine("Artikeln har lagts till i lagret.");
            }
            else
            {
                Console.WriteLine("Artikeln kunde inte läggas till. Kontrollera artikelnumret.");
            }

        }

        // Hanterar mekanikerns ändring av artikelpris
        public void ÄndraPris()
        {
            Console.WriteLine("Ange artikelnummer:");

            // Kontrollerar att artikelnumret är giltigt
            if (!int.TryParse(Console.ReadLine(), out int artikelnummer))
            {
                Console.WriteLine("Ogiltigt artikelnummer.");
                return;
            }

            Console.WriteLine("Ange nytt pris:");

            // Kontrollerar att priset är giltigt
            if (!double.TryParse(Console.ReadLine(), out double nyttPris) ||
                !double.IsFinite(nyttPris) || nyttPris < 0)
            {
                Console.WriteLine("Ogiltigt pris.");
                return;
            }

            // Uppdaterar artikelns pris och sparar förändringen
            if (lagerhanterare.ÄndraPris(artikelnummer, nyttPris))
            {
                Console.WriteLine("Priset har uppdaterats.");
            }
            else
            {
                Console.WriteLine("Artikeln hittades inte.");
            }
        }

        // Hanterar mekanikerns ändring av lagersaldo
        public void ÄndraSaldo()
        {
            Console.WriteLine("Ange artikelnummer:");

            // Kontrollerar att artikelnumret är giltigt
            if (!int.TryParse(Console.ReadLine(), out int artikelnummer))
            {
                Console.WriteLine("Ogiltigt artikelnummer.");
                return;
            }

            Console.WriteLine("Ange nytt lagersaldo:");

            // Kontrollerar att lagersaldot är giltigt
            if (!double.TryParse(Console.ReadLine(), out double nyttSaldo) || 
                !double.IsFinite(nyttSaldo) || nyttSaldo < 0)
            {
                Console.WriteLine("Ogiltigt lagersaldo.");
                return;
            }

            // Uppdaterar lagersaldot och sparar förändringen
            if (lagerhanterare.ÄndraSaldo(artikelnummer, nyttSaldo))
            {
                Console.WriteLine("Lagersaldot har uppdaterats.");
            }
            else
            {
                Console.WriteLine("Artikeln saknas eller är inte en reservdel.");
            }
        }

        public void TaBortArtikel()
        {
            Console.WriteLine("Ange artikelnumret för artikeln som ska tas bort:");

            // Kontrollera att artikelnumret är giltigt
            if (!int.TryParse(Console.ReadLine(), out int artikelnummer))
            {
                Console.WriteLine("Ogiltigt artikelnummer.");
                return;
            }

            Console.WriteLine("Är du säker på att du vill ta bort artikeln? (J/N)");
            string svar = Console.ReadLine() ?? "";

            // Avbryter borttagningen om mekanikern inte bekräftar
            if (svar.ToUpper() != "J")
            {
                Console.WriteLine("Borttagningen avbröts.");
                return;
            }

            // Tar bort artikeln och sparar det uppdaterade lagret
            if (lagerhanterare.TaBortArtikel(artikelnummer))
            {
                Console.WriteLine("Artikeln har tagits bort.");
            }
            else
            {
                Console.WriteLine("Artikeln hittades inte.");
            }
        }

    }
}
