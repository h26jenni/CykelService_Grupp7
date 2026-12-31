using System;
using System.Collections.Generic;
using System.Text;

namespace CykelService_Grupp7
{
    // Hanterar kundmenyn och kundens bokningsprocess
    internal class Kundmeny
    {

        // Lista över verkstadens bokningsbara tjänster
        private List<Tjänst> tjänster = new List<Tjänst>();

        // Hanterar bokningar och sökning efter lediga tider
        private Bokningshanterare bokningshanterare;

        // Ger kundmenyn tillgång till mekanikermenyn vid inloggning
        private Mekanikermeny mekanikermeny;

        // Ger tillgång till aktuella artikelpriser i lagret
        private Lagerhanterare lagerhanterare;

        // Läser in tjänster från CSV-filen när kundmenyn 
        // skapas och tar emot gemensamma objekt
        public Kundmeny(Bokningshanterare bokningshanterare, Mekanikermeny mekanikermeny, Lagerhanterare lagerhanterare)
        {
            this.bokningshanterare = bokningshanterare;
            this.mekanikermeny = mekanikermeny;
            this.lagerhanterare = lagerhanterare;
           
        }

        // Visar huvudmenyn och hanterar användarens menyval
        public void VisaMeny()
        {
            
            // Visar huvudmenyn upprepade gånger
            while (true)
            {

                Console.WriteLine("CYKELSERVICE");
                Console.WriteLine();
                Console.WriteLine("1. Boka Service");
                Console.WriteLine("2. Mekanikerinloggning");
                Console.WriteLine();
                Console.WriteLine("Ange siffran för ditt val:");
                string val = Console.ReadLine() ?? "";

                // Hanterar användarens val av funktion
                switch (val)
                {
                    case "1":
                        BokaService();
                        break;

                    case "2":
                        // Visar mekanikermenyn vid godkänd inloggning
                        if (mekanikermeny.LoggaIn())
                        {
                            mekanikermeny.VisaMeny(this);
                        }
                        break;

                    default:
                        Console.WriteLine("Ogiltigt val, försök igen.");
                        break;
                }
            }
        }


        // Hanterar kundens bokningsprocess
        public void BokaService()
        {
            // Läser in aktuella tjänster och priser inför varje bokning
            Filhanterare filhanterare = new Filhanterare();
            tjänster = filhanterare.LäsTjänster();

            Console.WriteLine("Är din cykel en elcykel?");
            Console.WriteLine("1. Ja");
            Console.WriteLine("2. Nej");
            Console.WriteLine("Ange siffran för ditt val:");

            string val = Console.ReadLine() ?? "";

            bool ärElcykel;

            // Kontrollerar vilken cykeltyp kunden har valt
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

            // Upprepar tjänstevalet tills kunden gör ett giltigt val eller avbryter
            while (true)
            {

                List<Tjänst> tillgängligaTjänster = VisaTjänster(ärElcykel);

                Console.WriteLine();
                Console.WriteLine("0. Avbryt bokning");
                Console.WriteLine("Ange siffran för önskad tjänst:");

                // Kontrollerar att inmatningen är ett heltal
                if (!int.TryParse(Console.ReadLine(), out int tjänsteval))
                {
                    Console.WriteLine("Ogiltigt val, försök igen.");
                    continue;
                }

                // Avbryter bokningen och återgåt till huvudmenyn
                if (tjänsteval == 0)
                {
                    return;
                }

                // Kontrollerar att kunden valt en tillgänglig tjänst
                if (tjänsteval < 1 || tjänsteval > tillgängligaTjänster.Count)
                {
                    Console.WriteLine("Ogiltigt val, försök igen.");
                    continue;
                }

                // Hämtar den valda tjänsten från listan
                valdTjänst = tillgängligaTjänster[tjänsteval - 1];
                break;
            }
           

                Console.WriteLine($"Du har valt {valdTjänst.Namn}");
                Console.WriteLine($"Tidsåtgång: {valdTjänst.Tidsåtgång} minuter");

            // Datumperiod som kunden vill söka lediga tider inom
            DateTime frånDatum;
            DateTime tillDatum;
            List<DateTime> ledigaTider;
            DateTime valdStarttid;

            while (true)
            {
                Console.WriteLine("Ange startdatum(ÅÅÅÅ-MM-DD) eller 0 för att avbryta:");

                string startdatum = Console.ReadLine() ?? "";

                // Avbryter bokningen
                if (startdatum == "0")
                {
                    return;
                }

                // Kontrollerar att datumet är giltigt
                if (!DateTime.TryParse(startdatum, out frånDatum))
                {
                    Console.WriteLine("Ogiltigt datum, försök igen.");
                    continue;
                }

                // Kontrollerar att startdatum inte har passerat
                if (frånDatum.Date < DateTime.Today)
                {
                    Console.WriteLine("Datumet har redan passerat, försök igen.");
                    continue;
                }

                Console.WriteLine("Ange slutdatum (ÅÅÅÅ-MM-DD) eller 0 för att avbryta:");

                string slutdatum = Console.ReadLine() ?? "";

                // Avbryter bokningen
                if (slutdatum == "0")
                {
                    return;
                }

                // Kontrollerar att slutdatum är giltigt
                if(!DateTime.TryParse(slutdatum, out tillDatum))
                {
                    Console.WriteLine("Ogiltigt slutdatum, försök igen.");
                    continue;
                }


                // Kontrollerar att slutdatum inte är före startdatum
                if (tillDatum.Date < frånDatum.Date)
                {
                    Console.WriteLine("Slutdatum får inte vara före startdatum, försök igen.");
                    continue;
                }

                //Hämtar lediga tider för vald tjänst och datumperiod
                ledigaTider = bokningshanterare.SökLedigaTider(
                    frånDatum, tillDatum, valdTjänst.Tidsåtgång);

                // Kontrollerar om det finns lediga tider
                if (ledigaTider.Count == 0)
                {
                    Console.WriteLine("Inga lediga tider hittades. Välj en annan datumperiod.");
                    continue;
                }

                int tidsval;

                // Upprepar tidsvalet vid ogiltig inmatning
                while (true)
                {

                    // Visar samtliga lediga bokningstider
                    Console.WriteLine("Tillgängliga tider:");

                    for (int i = 0; i < ledigaTider.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {ledigaTider[i]:yyyy-MM-dd HH:mm}");
                    }

                    Console.WriteLine($"{ledigaTider.Count + 1}. Välj en annan datumperiod");
                    Console.WriteLine("0. Avbryt bokning");
                    Console.WriteLine("Ange önskad tid:");

                    // Kontrollerar att inmatningen är ett heltal
                    if (!int.TryParse(Console.ReadLine(), out tidsval))
                    {
                        Console.WriteLine("Ogiltigt val, försök igen.");
                        continue;
                    }

                    // Avbryter bokningen
                    if (tidsval == 0)
                    {
                        return;
                    }

                    // Avslutar tidsvalet för att välja en ny datumperiod
                    if (tidsval == ledigaTider.Count + 1)
                    {
                        break;
                    }

                    // Kontrollerar att vald tid finns i listan
                    if (tidsval < 1 || tidsval > ledigaTider.Count)
                    {
                        Console.WriteLine("Ogiltigt val, försök igen.");
                        continue;
                    }

                    // Giltiga tidsval, avslutar tidsloopen
                    break;
                }

                // Återgår till datumvalet
                if (tidsval == ledigaTider.Count + 1)
                {
                    continue;
                }

                // Sparar kundens valda starttid
                valdStarttid = ledigaTider[tidsval - 1];


                    // Båda datumen är giltiga
                    break;
                
            }
            // Registrerar kundens kontaktuppgifter
            Kund kund = RegistreraKund();

            // Registrerar kundens cykeluppgifter
            Cykel cykel = RegistreraCykel(ärElcykel);

            // Läser in kundens önskemål eller problem (valfritt)
            Console.WriteLine("Ange eventuell notering:");
            string notering = Console.ReadLine() ?? "";

            // Skapar ett bokningsobjekt
            Bokning bokning = new Bokning();

            bokning.Kund = kund;
            bokning.Cykel = cykel;
            bokning.ValdTjänst = valdTjänst;
            bokning.Starttid = valdStarttid;
            bokning.Notering = notering;

            // Registrerar bokningen om tiden fortfarande är giltig och ledig
            if (!bokningshanterare.SkapaBokning(bokning))
            {
                Console.WriteLine("Bokningen kunde inte genomföras.");
                return;
            }
            VisaBokningsbekräftelse(bokning);

        }


        // Visar bekräftelse på en genomförd bokning
        public void VisaBokningsbekräftelse(Bokning bokning)
        {
            Console.WriteLine("Bokningsbekräftelse");
            Console.WriteLine();
            Console.WriteLine($"Bokningsnummer: {bokning.Bokningsnummer}");
            Console.WriteLine($"Tjänst: {bokning.ValdTjänst.Namn}");
            Console.WriteLine($"Kundens förnamn: {bokning.Kund.Förnamn}");
            Console.WriteLine($"Kundens efternamn: {bokning.Kund.Efternamn}");
            Console.WriteLine($"Cykelns märke: {bokning.Cykel.Märke}");
            Console.WriteLine($"Cykelns modell: {bokning.Cykel.Modell}");
            Console.WriteLine($"Starttid: {bokning.Starttid}");
            Console.WriteLine($"Sluttid: {bokning.Sluttid}");
            Console.WriteLine($"Notering: {bokning.Notering}");

            // Visar servicepriset inklusive eventuellt elcykeltillägg
            double pris = BeräknaPris(bokning.ValdTjänst, bokning.Cykel.ÄrElcykel);

            Console.WriteLine($"Servicepris: {pris} kr");

        }

        // Beräknar tjänstens pris inklusive eventuellt elcykeltillägg
        private double BeräknaPris(Tjänst tjänst, bool ärElcykel)
        {
            double pris = tjänst.Pris;

            // Beräknar pristillägg för elcyklar
            if (ärElcykel &&
                (tjänst.Artikelnummer == 2001 ||
                tjänst.Artikelnummer == 2002 ||
                tjänst.Artikelnummer == 2003))
            {

                Lagerartikel? tillägg = lagerhanterare.HittaArtikel(2005);

                if (tillägg != null)
                {
                    pris += tillägg.Pris;
                }
            }
            return pris;
        }


        // Registrerar och returnerar information om kundens cykel
        public Cykel RegistreraCykel (bool ärElcykel)
        {
            Cykel cykel = new Cykel();

            cykel.ÄrElcykel = ärElcykel;
            cykel.Märke = LäsInText("Ange cykelns märke:");
            cykel.Modell = LäsInText("Ange cykelns modell:");

            return cykel;
        }

        // Registrerar och returnerar kundens kontaktuppgifter
        public Kund RegistreraKund()
        {
            Kund kund = new Kund();

            kund.Förnamn = LäsInText("Ange ditt förnamn:");
            kund.Efternamn = LäsInText("Ange ditt efternamn:");
            kund.Telefonnummer = LäsInText("Ange ditt telefonnummer:");

            return kund;
        }

        // Upprepar frågan tills användaren angett ett värde
        private string LäsInText(string fråga)
        {
            string svar;

            do
            {
                Console.WriteLine(fråga);
                svar = Console.ReadLine() ?? "";
            } while (string.IsNullOrWhiteSpace(svar));

            return svar;
        }


        // Visar och returnerar tillgängliga tjänster utifrån cykeltyp
        public List<Tjänst> VisaTjänster(bool ärElcykel)
        {
            List<Tjänst> tillgängligaTjänster = new List<Tjänst>();

            Console.WriteLine("Tillgängliga tjänster");
            Console.WriteLine();

            // Numrerar tjänsterna som visas för kunden
            int menynummer = 1;

            // Går igenom verkstadens bokningsbara tjänster
            foreach (Tjänst tjänst in tjänster)
            {

                // Döljer elcykeluppdatering för vanliga cyklar
                if (tjänst.Artikelnummer == 2004 && !ärElcykel)
                {
                    continue;
                }

                // Hämtar beräknat pris för tjänsten
                double pris = BeräknaPris(tjänst, ärElcykel);

                Console.WriteLine($"{menynummer}. {tjänst.Namn} - {pris} kr - {tjänst.Tidsåtgång} min");

                menynummer++;

                // Lägger till tjänsten i listan över valbara tjänster
                tillgängligaTjänster.Add(tjänst);
            }

            return tillgängligaTjänster;
        }
    }
}
