using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace CykelService_Grupp7
{
    //Den här klassen hanterar mekanikerns inloggning och meny.
    internal class Mekanikermeny
    {
        //Här deklareras lösenordet och de fält som mekanikermenyn behöver för att
        //hantera bokningar, lager och service.

        private string Lösenord = "Cykeldäck";
        private Bokningshanterare Bokningshanterare;
        private Lagerhanterare Lagerhanterare;
        private Servicehanterare Servicehanterare;

        // Tar emot programmets gemensamma hanterare
        public Mekanikermeny(Bokningshanterare bokningshanterare, Lagerhanterare lagerhanterare, Servicehanterare servicehanterare)
        {
            this.Bokningshanterare = bokningshanterare;
            this.Lagerhanterare = lagerhanterare;
            this.Servicehanterare = servicehanterare;
        }

        //Här kontrolleras om mekanikern har angett rätt lösenord.
        public bool LoggaIn()
        {

            Console.WriteLine("Ange ditt lösenord");
            //Vi läser in lösenordet som mekanikern skriver och sparar det i en variabel.
            string? angivetLösenord = Console.ReadLine();
            //Här jämför vi det angivna lösenordet med det korrekta lösenordet.
            //Om lösenorden är lika returneras true, annars returneras false.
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
        //Den här metoden visar mekanikerns meny och hanterar de olika menyvalen.
        public void VisaMeny(Kundmeny kundmeny)
        {
            //Den här variabeln styr om mekanikermenyn ska fortsätta visas eller avslutas.
            bool fortsattMeny = true;

            //Menyn visas upprepade gånger tills mekanikern väljer att logga ut.
            while (fortsattMeny)
            {


                //Här visas de olika alternativen som mekanikern kan välja mellan.
                Console.WriteLine("Mekanikermeny");
                Console.WriteLine("1.Visa bokningar");
                Console.WriteLine("2.Hantera bokningar");
                Console.WriteLine("3.Dagens bokningar");
                Console.WriteLine("4.Morgondagens bokningar");
                Console.WriteLine("5.Avsluta service");
                Console.WriteLine("6.Logg och historik");
                Console.WriteLine("7.Hantera lager");
                Console.WriteLine("8.Servicestatistik");
                Console.WriteLine("9.logga ut");
                Console.WriteLine("Ange ditt menyval (1-9).");
                //Här använder vi TryParse för att kontrollera om mekanikern har angett ett heltal.
                //Om inmatningen inte kan omvandlas till ett heltal visas ett felmeddelande.
                if (!int.TryParse(Console.ReadLine(), out int menyval))
                {
                    Console.WriteLine("Ogiltigt menyval. Ange en siffra mellan 1 och 9");
                    continue;
                }
                //Här kontrollerar vi att mekanikern har valt ett av de åtta menyalternativen.
                //Vid ett ogiltigt val visas ett felmeddelande och mekanikern får försöka igen.
                if (menyval > 9 || menyval < 1)
                {
                    Console.WriteLine("Ogiltigt menyval.Ange en siffra mellan 1 och 9");
                    continue;
                }
                //Här avgörs vilken funktion som ska utföras utifrån mekanikerns menyval.
                switch (menyval)
                {

                    case 1:
                        VisaBokningar();
                        break;

                    case 2:
                        HanteraBokningar(kundmeny);
                        break;

                    case 3:
                        DagensBokningar();
                        break;

                    case 4:
                        MorgondagensBokningar();
                        break;

                    case 5:
                        HanteraService();
                        break;

                    case 6:
                        VisaHistorik();
                        break;

                    case 7:
                        HanteraLager();
                        break;

                    case 8:
                        VisaServicestatistik();
                        break;

                    case 9:
                        //Om mekanikern bekräftar utloggningen avslutas mekanikermenyn.
                        //Annars fortsätter menyn att visas.

                        if (LoggaUt())
                        {
                            fortsattMeny = false;
                        }
                        break;





                }


            }


        }


        //För att mekanikern ska kunna logga ut korrekt har vi lagt till 
        //felhantering så att utloggning inte sker vid ogiltig inmatning.
        public bool LoggaUt()
        {
            Console.WriteLine("Vill du logga ut? (J/N)");
            Console.WriteLine("J = Ja, N = Nej");
            string? svar = Console.ReadLine();
            if (svar == "j" || svar == "J")
            {
                return true;
            }
            else if (svar == "n" || svar == "N")
            {
                return false;
            }

            else
            {
                Console.WriteLine("Ogiltigt svar. Ange J eller N");
                return false;
            }



        }
        //Metoden hämtar alla registrerade bokningar och ger mekanikern 
        //information om kunden, cykeln, vald servicetjänst, start- och 
        //sluttid, bokningens status samt kundens eventuella notering.
        public void VisaBokningar()
        {
            //Här hämtar vi alla bokningar från listan som finns
            //deklarerad i klassen Bokningshanterare.
            List<Bokning> bokningar;
            bokningar = Bokningshanterare.HämtaBokningar();
            //Här kontrollerar vi med hjälp av en villkorssats om det finns
            //några registrerade bokningar. Om listan är tom visas ett
            //meddelande och mekanikern återgår till menyn.
            if (bokningar.Count == 0)
            {
                Console.WriteLine("Det finns inga registrerade bokningar.");
                return;
            }
            //Här går vi igenom alla registrerade bokningar och skriver ut
            //bokningsinformation så att mekanikern får en tydlig överblick.
            foreach (Bokning bokning in bokningar)
            {
                SkrivUtBokning(bokning);
            }
        }
        //Den här metoden ger mekanikern tillgång till en undermeny
        //där bara mekanikern kan lägga till, ändra och ta bort bokningar.
        public void HanteraBokningar(Kundmeny kundmeny)
        {
            //Den här variabeln styr om undermenyn ska fortsätta visas eller avslutas.
            bool fortsattUndermeny = true;
            //Undermenyn visas upprepade gånger tills mekanikern väljer att återgå till huvudmenyn.
            while (fortsattUndermeny)
            {
                //Här visas de olika alternativen för hur mekanikern kan hantera sina bokningar.
                Console.WriteLine("Hantera bokningar");
                Console.WriteLine("1. Lägg till bokning");
                Console.WriteLine("2. Ändra bokning");
                Console.WriteLine("3. Ta bort bokning");
                Console.WriteLine("4. Sök lediga tider");
                Console.WriteLine("5. Återgå till mekanikermenyn");
                Console.WriteLine("Ange ditt menyval (1-5).");

                //Här använder vi TryParse för att kontrollera om mekanikern har angett ett heltal.
                //Om inmatningen inte kan omvandlas till ett heltal visas ett felmeddelande.
                if (!int.TryParse(Console.ReadLine(), out int menyval))
                {
                    Console.WriteLine("Ogiltigt menyval. Ange en siffra mellan 1 och 5.");
                    continue;

                }
                //Här kontrollerar vi att mekanikern har valt ett av de fyra undermenyalternativen.
                //Vid ogiltigt val visas ett felmeddelande och mekanikern får försöka igen.
                if (menyval > 5 || menyval < 1)
                {

                    Console.WriteLine("Ogiltigt menyval. Ange en siffra mellan 1 och 5.");
                    continue;
                }
                //Här avgörs vilken funktion som ska utföras utifrån mekanikerns menyval.
                switch (menyval)
                {
                    case 1:
                        // Kundens bokningsprocess återanvänds
                        kundmeny.BokaService();
                        break;
                    //Här ändrar mekanikern en befintlig bokning.
                    //Bokningen identifieras genom sitt bokningsnummer och mekanikern
                    //får ange en ny starttid.
                    case 2:
                        Console.WriteLine("Ange bokningsnumret för bokningen som du vill ändra:");
                        //Här använder vi Tryparse för att kontrollera  om mekanikern har angett ett heltal.
                        //Om det angivna bokningsnumret inte kan omvandlas till ett heltal
                        //visas ett felmeddelande och mekainkern återgår till undermenyn.
                        if (!int.TryParse(Console.ReadLine(), out int bokningsnummer))
                        {
                            Console.WriteLine("Ogiltigt bokningsnummer, försök igen");
                            continue;
                        }

                        Console.WriteLine("Ange den nya starttiden (ÅÅÅÅ-MM-DD TT:MM):");
                        //Här använder vi TryParse för att kontrollera att den angivna starttiden
                        //kan omvandlas till ett datum och klockslag.
                        //Om det inte går visas ett felmeddelande och mekanikern återgår till undermenyn.
                        if (!DateTime.TryParse(Console.ReadLine(), out DateTime nyStarttid))
                        {

                            Console.WriteLine("Starttiden du valt är ogiltig, försök igen");
                            continue;

                        }
                        //Här gör vi ett metodanrop. Vi anropar metoden ÄndraBokning() i klassen Bokningshanterare.
                        //Vi skickar med bokningsnumret och den nya starttiden som argument.
                        //Ett bekräftelsemeddelande visas om returvärdet är true.
                        //Ett felmeddelande visas om returvärdet är false.
                        if (Bokningshanterare.ÄndraBokning(bokningsnummer, nyStarttid))
                        {
                            Console.WriteLine("Bokningen är ändrad");
                        }
                        else
                        {
                            Console.WriteLine("Bokningen kunde inte ändras. Kontrollera bokningsnumret, " +
                                "bokningens status och att den nya tiden är giltig och ledig.");

                        }

                        break;

                    //Här tar mekanikern bort en befintlig bokning.
                    //Bokningen identifieras genom sitt bokningsnummer.

                    case 3:
                        Console.WriteLine("Ange bokningsnumret för bokningen som du vill ta bort:");
                        //Här använder vi TryParse för att kontrollera om mekanikern har angett ett heltal.
                        //Om det angivna bokningsnumret inte kan omvandlas till ett heltal visas ett
                        //felmeddelande och mekanikern återgår till undermenyn.
                        if (!int.TryParse(Console.ReadLine(), out int bokningsnummerAttTaBort))
                        {
                            Console.WriteLine("Ogiltigt bokningsnummer, försök igen.");
                            continue;
                        }
                        //Här gör vi ett metodanrop. Vi anropar metoden TaBortBokning() i Bokningshanterare.
                        //Vi skickar med bokningsnumret som argument.
                        //Ett bekräftelsemeddelande visas om returvärdet är true.
                        //Ett felmeddelande visas om returvärdet är false.
                        if (Bokningshanterare.TaBortBokning(bokningsnummerAttTaBort))
                        {
                            Console.WriteLine("Bokningen är borttagen och tiden finns nu tillgänglig igen.");

                        }
                        else
                        {
                            Console.WriteLine("Bokningen kunde inte tas bort. Kontrollera bokningsnumret och bokningens status");
                        }

                        break;

                        // Söker lediga tider
                    case 4:
                        VisaLedigaTider();
                        break;


                    //Undermenyn avslutas när mekanikern väljer alternativ 5.
                    case 5:
                        fortsattUndermeny = false;

                        break;

                }


            }
        }

        // Visar lediga bokningstider inom en vald datumperiod
        public void VisaLedigaTider()
        {
            Console.WriteLine("Ange startdatum ÅÅÅÅ-MM-DD:");
            // Kontrollerar om startdatumet är giltigt
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime frånDatum))
            {
                Console.WriteLine("Ogiltigt startdatum, försök igen");
                return;
            }

            Console.WriteLine("Ange slutdatum ÅÅÅÅ-MM-DD");
            // Kontrollerar om slutdatumet är giltigt
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime tillDatum))
            {
                Console.WriteLine("Ogiltigt slutdatum, försök igen");
                return;
            }

            // Kontrollerar att startdatumet inte passerat
            if (frånDatum.Date < DateTime.Today)
            {
                Console.WriteLine("Ange ett startdatum framåt i tiden");
                return;
            }

            // Kontrollerar att slutdatum inte är före startdatum
            if (tillDatum.Date < frånDatum.Date)
            {
                Console.WriteLine("Ange ett slutdatum som är samma som eller senare än startdatum");
                return;
            }

            Console.WriteLine("Ange önskad tidsåtgång (30, 60 eller 90 minuter):");

            // Kontrollerar att tidsåtgången anges som heltal
            if (!int.TryParse(Console.ReadLine(), out int tidsåtgång))
            {
                Console.WriteLine("Ogiltig tidsåtgång");
                return;
            }

            // Kontrollerar att tidsåtgången är 30, 60 eller 90 minuter
            if (tidsåtgång != 30 && tidsåtgång != 60 && tidsåtgång!= 90)
            {
                Console.WriteLine("Ange en giltig tidsåtgång i minuter");
                return;
            }
            
            // Hämtar lediga tider utifrån datumperiod och tidsåtgång
            List<DateTime> ledigaTider;
            ledigaTider = Bokningshanterare.SökLedigaTider(frånDatum, tillDatum, tidsåtgång);
            
            if (ledigaTider.Count == 0)
            {
                Console.WriteLine("Inga lediga tider hittades inom den valda perioden");
                return;
            }

            // Visar samtliga lediga tider
            foreach (DateTime tid in ledigaTider)
            {
                Console.WriteLine($"{tid:yyyy-MM-dd HH:mm}");
            }

        }

        //Mekanikern kan se dagens bokningar.
        //Metoden hämtar registrerade bokningar och jämför deras startdatum med dagens datum. 
        //Ett meddelande visas om det inte finns några bokningar för dagen.
        public void DagensBokningar()
        {
            List<Bokning> bokningar;
            bokningar = Bokningshanterare.HämtaBokningar();

            //Här använder vi variabeln bokningHittad för att hålla reda på
            //om någon bokning för dagens datum har hittats.
            //Startvärdet är false eftersom vi ännu inte har kontrollerat bokningarna.
            bool bokningHittad = false;

            //Här går vi igenom alla registrerade bokningar och jämför varje boknings startdatum med dagens datum.
            //Om datumen stämmer överens anropar vi skrivUtBokning().
            //Variabeln bokningHittad ändras till true för att markera att en bokning har hittats.
            foreach (Bokning bokning in bokningar)
            {
                //Här kontrollerar vi om bokning hittad fortfarande är false.
                //Om så är fallet visas ett meddelande om att det inte finns några bokningar för dagens datum.

                if (bokning.Starttid.Date == DateTime.Today)
                {
                    SkrivUtBokning(bokning);

                    bokningHittad = true;
                }
            }
            if (!bokningHittad)
            {
                Console.WriteLine("Det finns inga bokningar för dagens datum");
            }

        }

        // Visar morgondagens bokningar i kronologisk ordning
        public void MorgondagensBokningar()
        {
            List<Bokning> bokningar = Bokningshanterare.HämtaMorgondagensBokningar();

            // Kontrollerar om det finns bokningar för morgondagen
            if (bokningar.Count == 0)
            {
                Console.WriteLine("Det finns inga bokningar för morgondagen.");
                return;
            }

            Console.WriteLine("Morgondagens bokningar");

            // Skriver ut information om varje bokning
            foreach (Bokning bokning in bokningar)
            {
                SkrivUtBokning(bokning);
            }

        }

        //Metoden tar emot ett bokningsobjekt som parameter och skriver ut
        //information om bokningen.
        //Metoden anropas från VisaBokningar(), DagensBokningar() och MorgondagensBokningar().
        //Genom att använda en gemensam metod undviker vi att upprepa samma kod.
        private void SkrivUtBokning(Bokning bokning)
        {

            Console.WriteLine("Bokningsnummer: " + bokning.Bokningsnummer);
            Console.WriteLine("Kund: " + bokning.Kund.Förnamn + " " + bokning.Kund.Efternamn);
            Console.WriteLine("Telefonnummer: " + bokning.Kund.Telefonnummer);
            Console.WriteLine("Cykel: " + bokning.Cykel.Märke + " " + bokning.Cykel.Modell);
            Console.WriteLine("Servicetjänst: " + bokning.ValdTjänst.Namn);
            Console.WriteLine("Starttid: " + bokning.Starttid);
            Console.WriteLine("Sluttid: " + bokning.Sluttid);
            Console.WriteLine("Status: " + bokning.Status);
            Console.WriteLine("Notering: " + bokning.Notering);
            Console.WriteLine("--------------------------------------------------------------");
        }
        public void HanteraService()
        {

            List<Bokning> bokningar = Bokningshanterare.HämtaBokningar();
            bool bokningHittad = false;
            foreach (Bokning bokning in bokningar)
            {
                if (bokning.Status == Bokningsstatus.Bokad)
                {
                    SkrivUtBokning(bokning);
                    bokningHittad = true;

                }
            }
            if (bokningHittad == false)
            {
                Console.WriteLine("Det finns inga bokade servicar att avsluta.");
                return;
            }
            Console.WriteLine("Ange bokningsnumret för den service du vill avsluta.");
            if (!int.TryParse(Console.ReadLine(), out int bokningsnummer))
            {
                Console.WriteLine("Bokningsnumret är ogiltigt");
                return;

            }
            Bokning? valdBokning = null;
            foreach (Bokning bokning in bokningar)
            {
                if (bokning.Bokningsnummer == bokningsnummer && bokning.Status == Bokningsstatus.Bokad)
                {
                    valdBokning = bokning;
                    break;
                }
            }
            if (valdBokning == null)
            {
                Console.WriteLine("Ingen aktiv bokning hittades med det angivna bokningsnumret");
                return;
            }
            Kvitto kvitto;
            kvitto = Servicehanterare.SkapaKvitto(valdBokning);
            bool fortsattService = true;
            while (fortsattService)
            {
                Console.WriteLine("--- HANTERA SERVICE ---");
                Console.WriteLine("1. Lägg till reservdel");
                Console.WriteLine("2. Lägg till tjänst");
                Console.WriteLine("3. Lägg till extraarbete");
                Console.WriteLine("4. Visa aktuellt kvitto");
                Console.WriteLine("5. Avsluta service");
                Console.WriteLine("6. Avbryt\n");
                Console.WriteLine("Ange ditt menyval (1-6):");
                if (!int.TryParse(Console.ReadLine(), out int menyval))
                {
                    Console.WriteLine("Menyvalet är ogiltigt");
                    continue;
                }
                if (menyval < 1 || menyval > 6)
                {
                    Console.WriteLine("Menyvalet måste vara en siffra mellan 1 och 6.");
                    continue;
                }
                switch (menyval)
                {
                    case 1:
                        List<Lagerartikel> lagerartiklar = Lagerhanterare.HämtaLagerartiklar();
                        foreach (Lagerartikel artikel in lagerartiklar)
                        {
                            if (artikel.Typ == "Del")
                            {
                                Console.WriteLine($"Artikelnummer: {artikel.Artikelnummer}");
                                Console.WriteLine($"Benämning: {artikel.Benämning}");
                                Console.WriteLine($"Styckpris: {artikel.Pris} kr");
                                Console.WriteLine($"Lagersaldo: {artikel.Saldo} {artikel.Enhet}");

                            }
                        }
                        Console.WriteLine("Ange artikelnumret på den reservdel som ska läggas till");
                        if (!int.TryParse(Console.ReadLine(), out int artikelnummer))
                        {
                            Console.WriteLine("Artikelnumret är ogiltigt");
                            continue;
                        }
                        break;


                }

            }

        }
        //Metoden gör det möjligt för mekanikern att söka i servicehistoriken.
        //Mekanikern kan själv välja vilka sökuppgifter som ska anges vilket gör det
        //enkelt för mekanikern att hitta historiken.
        //De kvitton som hittas vid sökningen visas med kunduppgifter, cykeluppgifter, 
        //utförda tjänster, reservdelar, eventuellt extraarbete och totalsumma.
        public void VisaHistorik()
        {
            //Här får mekanikern ange förnamn, efternamn, telefonnummer eller servicedatum.
            //De sökuppgifter som mekanikern inte vill använda kan lämnas tomma
            //genom att trycka på Enter.
            Console.WriteLine("--- LOGG OCH HISTORIK ---\n");
            Console.WriteLine("Ange de uppgifter du vill söka på.");
            Console.WriteLine("Lämna övriga fält tomma genom att trycka enter\n");
            Console.Write("Förnamn: ");
            string? förnamn = Console.ReadLine();
            Console.Write("Efternamn: ");
            string? efternamn = Console.ReadLine();
            Console.Write("Telefonnummer: ");
            string? telefonnummer = Console.ReadLine();
            Console.Write("Servicedatum (ÅÅÅÅ-MM-DD): ");
            string? angivetDatum = Console.ReadLine();
            //Servicedatum är en sökuppgift som mekanikern kan välja om hen vill.
            //Om mekanikern anger ett datum kontrollerar vi att det är giltigt.
            //Om datumet är ogiltigt visas ett felmeddelande och metoden avbryts.
            DateTime? servicedatum = null;
            if (angivetDatum != "" && angivetDatum != null)
            {
                if (DateTime.TryParse(angivetDatum, out DateTime tolkatDatum))
                {
                    servicedatum = tolkatDatum;

                }
                else
                {
                    Console.WriteLine("Datumet är ogiltigt.");
                    return;
                }


            }
            //Här hämtar vi de kvitton som stämmer överens med mekanikerns
            //angivna sökuppgifter. Kvittona samlas i en lista.
            //Om inga kvitton hittas visas ett meddelande och metoden avbryts.
            List<Kvitto> sökresultat;
            sökresultat = Servicehanterare.SökHistorik(förnamn, efternamn, telefonnummer, servicedatum);
            if (sökresultat.Count == 0)
            {
                Console.WriteLine("Inga kvitton hittades.");
                return;
            }
            //Här går vi igenom de kvitton som hittades vid sökningen, ett i taget.
            //För varje kvitto skriver vi ut kvittonummer, bokningsnummer, servicedatum
            //samt kund- och cykeluppgifter.
            foreach (Kvitto kvitto in sökresultat)
            {
                Console.WriteLine($"Kvittonummer: {kvitto.Kvittonummer}");
                Console.WriteLine($"Bokningsnummer: {kvitto.Bokningsnummer}");
                Console.WriteLine($"Servicedatum: {kvitto.Datum:yyyy-MM-dd}");
                Console.WriteLine($"Kund: {kvitto.Kund.Förnamn} {kvitto.Kund.Efternamn}");
                Console.WriteLine($"Telefonnummer: {kvitto.Kund.Telefonnummer}");
                Console.WriteLine($"Cykel: {kvitto.Cykel.Märke}, {kvitto.Cykel.Modell}\n");
                Console.WriteLine("-- Utförda tjänster, reservdelar och extraarbete --");

                //Här går vi igenom varje kvittorad för det aktuella kvittot.
                //Vi skriver ut benämning, antal, typ, styckpris och kvittoradens summa.
                //När alla kvittorader har skrivits ut beräknar och visar vi kvittots totalsumma.
                foreach (Kvittorad kvittorad in kvitto.Kvittorader)
                {
                    Console.WriteLine($"Benämning: {kvittorad.Benämning}");
                    Console.WriteLine($"Antal: {kvittorad.Antal}");
                    Console.WriteLine($"Typ: {kvittorad.Typ}");
                    Console.WriteLine($"Styckpris: {kvittorad.Styckpris} kr");
                    Console.WriteLine($"Summa: {kvittorad.BeräknaSumma()} kr");
                }
                Console.WriteLine($"Totalsumma: {kvitto.BeräknaTotalsumma()} kr");
                Console.WriteLine("-----------------------------------------------------------------------\n");


            }
        }

        // Öppnar lagermeny med programmets gemensamma lagerhanterare
        public void HanteraLager()
        {
            Lagermeny lagermeny = new Lagermeny(Lagerhanterare);
            lagermeny.VisaMeny();

        }

        // Visar statistik över utförda tjänster utifrån servicehistoriken
        public void VisaServicestatistik()
        {
            List<Kvitto> historik = Servicehanterare.HämtaHistorik();
            Servicestatistik servicestatistik = new Servicestatistik();
            servicestatistik.VisaStatistik(historik);
        }
    }
}
