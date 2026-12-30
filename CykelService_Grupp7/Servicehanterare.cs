using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace CykelService_Grupp7
{
    //Klassen ansvarar för att hantera genomförda servicar, skapa kvitton,
    //uppdatera lagret och hantera servicehistoriken.
    internal class Servicehanterare
    {
        //De tre första fälten ger klassen tillgång till bokningar, lager och filhantering.
        //Listan Historik används för att lagra kvitton från genomförda servicar.
        private Bokningshanterare Bokningshanterare;
        private Lagerhanterare Lagerhanterare;
        private Filhanterare Filhanterare;
        private int nästaKvittonummer = 1;
        private List<Kvitto> Historik = new List<Kvitto>();

        //Här är konstruktorn som gör att Servicehanteraren får tillgång till bokningar, lager 
        //och filhantering.
        public Servicehanterare(Bokningshanterare bokningshanterare, Lagerhanterare lagerhanterare, Filhanterare filhanterare)
        {
            Bokningshanterare = bokningshanterare;
            Lagerhanterare = lagerhanterare;
            Filhanterare = filhanterare;

            //Vi anropar en metod i klassen Filhanterare eftersom det är där den är deklarerad.
            //Metoden returnerar en lista med tidigare kvitton som vi tilldelar fältet historik.
            Historik = Filhanterare.LäsHistorik();

            //Vi går igenom tidigare kvitton för att hitta det högsta kvittonumret.
            //Vi lägger till ett för att nästa kvitto ska få ett unikt nummer, 
            //även efter att programmet har startats om.
            foreach (Kvitto kvitto in Historik)
            {
                if (kvitto.Kvittonummer >= nästaKvittonummer)
                {
                    nästaKvittonummer = kvitto.Kvittonummer + 1;
                }

            }
        }


        //Metoden hämtar listan med kvitton från genomförda servicar.
        public List<Kvitto> HämtaHistorik()
        {
            return Historik;
        }
        //Metoden kontrollerar om elcykeltillägget ska läggas till
        //genom att kontrollera vilken typ av cykel och tjänst kunden har bokat.
        public double BeräknaElCykeltillägg(Bokning bokning)
        {
            double tillägg = 0;

            //Elcykeltillägget gäller bara elcyklar som bokats för
            //BasService, StandardService eller PremiumService.
            //Vi jämför artikelnumret på den bokade tjänsten med artikelnumren
            //för dessa servicar för att avgöra om elcykeltillägget ska läggas till.
            if (bokning.Cykel.ÄrElcykel &&
                (bokning.ValdTjänst.Artikelnummer == 2001 ||
                bokning.ValdTjänst.Artikelnummer == 2002 ||
                bokning.ValdTjänst.Artikelnummer == 2003))
            {
                //Här anropar vi en metod i lagerhanteraren för att hitta lagerartikeln som
                //motsvarar elcykeltillägget, så att vi kan använda artikelns aktuella pris.
                Lagerartikel? artikel = Lagerhanterare.HittaArtikel(2005);
                if (artikel != null)
                {
                    tillägg = artikel.Pris;
                }
            }
            return tillägg;




        }
        //Den här metoden gör det möjligt för mekanikern att söka i servicehistoriken.
        //Mekanikern kan söka på förnamn, efternamn, telefonnummer och servicedatum.
        //Det går att söka på en eller flera uppgifter samtidigt.
        //Metoden returnerar en lista med matchande kvitton.
        public List<Kvitto> SökHistorik(string förnamn, string efternamn, string telefonnummer, DateTime? servicedatum)
        {
            //Här skapar vi en tom lista för att samla de kvitton som matchar mekanikerns sökning.
            //På så sätt förändrar vi inte den ursprungliga servicehistoriken.
            List<Kvitto> sökresultat = new List<Kvitto>();
            //Vi går igenom alla kvitton i servicehistoriken för att kontrollera vilka som 
            //matchar mekanikerns angivna sökuppgifter.
            foreach (Kvitto kvitto in Historik)
            {
                //Mekanikern ska kunna välja att söka på förnamn, efternamn, telefonnummer 
                //eller servicedatum. Om mekanikern inte anger en sökuppgift bortser vi från det.
                //Om mekanikern anger en sökuppgift jämför vi den med uppgiften på kvittot.
                //Resultatet av varje kontoll blir true eller false.
                bool förnamnMatchar;
                if (förnamn == "" || förnamn == null)
                {
                    förnamnMatchar = true;

                }
                else
                {
                    förnamnMatchar = förnamn == kvitto.Kund.Förnamn;
                }
                bool efternamnMatchar;
                if (efternamn == "" || efternamn == null)
                {
                    efternamnMatchar = true;
                }
                else
                {
                    efternamnMatchar = efternamn == kvitto.Kund.Efternamn;
                }
                bool telefonnummerMatchar;
                if (telefonnummer == "" || telefonnummer == null)
                {
                    telefonnummerMatchar = true;
                }
                else
                {
                    telefonnummerMatchar = telefonnummer == kvitto.Kund.Telefonnummer;
                }
                //Här jämför vi endast datumen och inte klockslagen.
                bool servicedatumMatchar;

                if (servicedatum == null)
                {
                    servicedatumMatchar = true;
                }
                else
                {
                    servicedatumMatchar = servicedatum.Value.Date == kvitto.Datum.Date;


                }
                //Vi anropar listans metod Add() så att kvittot läggs till i resultatlistan
                //när samtliga angivna sökuppgifter stämmer överens 
                //med uppgifterna på kvittot.
                if (förnamnMatchar && efternamnMatchar && telefonnummerMatchar && servicedatumMatchar)
                {
                    sökresultat.Add(kvitto);
                }
            }
            //Vi returnerar listan med matchande kvitton när samtliga kvitton i 
            //servicehistoriken har kontrollerats.
            return sökresultat;
        }
        //Metoden skapar ett kvitto utifrån en bokning.
        //Om ett elcykeltillägg ska debiteras finns även tillägget med på kvittot.
        public Kvitto SkapaKvitto(Bokning bokning)
        {
            //Här skapar vi ett kvittoobjekt.
            //Vi hämtar uppgifterna för kund och cykel från bokningsobjektet och överför dem
            //till kvittot för att bevara de ursprungliga uppgifterna i servicehistoriken,
            //även om bokningen senare ändras.
            //Kvittot får bokningsnummer, datum och ett kvittonummer som
            //räknas upp inför nästa kvitto.
            Kvitto kvitto = new Kvitto();
            kvitto.Kund.Förnamn = bokning.Kund.Förnamn;
            kvitto.Kund.Efternamn = bokning.Kund.Efternamn;
            kvitto.Kund.Telefonnummer = bokning.Kund.Telefonnummer;
            kvitto.Cykel.Märke = bokning.Cykel.Märke;
            kvitto.Cykel.Modell = bokning.Cykel.Modell;
            kvitto.Cykel.ÄrElcykel = bokning.Cykel.ÄrElcykel;
            kvitto.Bokningsnummer = bokning.Bokningsnummer;
            kvitto.Datum = DateTime.Today;
            kvitto.Kvittonummer = nästaKvittonummer;
            nästaKvittonummer++;
            //Här skapar vi en kvittorad, hämtar uppgifter från den bokade
            //tjänsten och lägger till kvittoraden i kvittot.
            Kvittorad kvittorad = new Kvittorad();
            kvittorad.Artikelnummer = bokning.ValdTjänst.Artikelnummer;
            kvittorad.Benämning = bokning.ValdTjänst.Namn;
            kvittorad.Styckpris = bokning.ValdTjänst.Pris;
            kvittorad.Tid = bokning.ValdTjänst.Tidsåtgång;
            kvittorad.Antal = 1;
            kvittorad.Typ = "Tjänst";
            kvitto.Kvittorader.Add(kvittorad);
            //Här anropar vi BeräknaElCykelTillägg() för att kontrollera om kunden
            //ska debiteras ett tillägg.
            //Om tillägget ska debiteras skapas en ny kvittorad (en tilläggsrad)
            //som läggs till i kvittot genom metodanropet Add().
            double tillägg = BeräknaElCykeltillägg(bokning);
            if (tillägg > 0)
            {
                Kvittorad tilläggsrad = new Kvittorad();
                tilläggsrad.Benämning = "ElcykelTillägg";
                tilläggsrad.Styckpris = tillägg;
                tilläggsrad.Tid = 15;
                tilläggsrad.Antal = 1;
                tilläggsrad.Typ = "Tjänst";
                tilläggsrad.Artikelnummer = 2005;
                kvitto.Kvittorader.Add(tilläggsrad);

            }

            return kvitto;


        }
        //Metoden kontrollerar att reservdelen finns och att lagersaldot räcker.
        //Om kontrollerna godkänns skapas en kvittorad (en reservdelsrad) för den använda
        //reservdelen som sedan läggs till i kvittot.
        public bool LäggTillReservdel(Kvitto kvitto, int artikelnummer, double antal)
        {
            //Här hämtar vi reservdelen genom klassen Lagerhanterare genom att anropa metoden HittaArtikel()
            //för att söka efter reservdelen utifrån artikelnumret.
            //och kontrollerar att reservdelen finns och att antalet är större än noll.
            Lagerartikel? artikel = Lagerhanterare.HittaArtikel(artikelnummer);
            if (artikel == null || antal <= 0)
            {
                return false;
            }
            //Här räknar vi samman antalet av samma resrevdel på kvittot
            //för att kontrollera att lagret har det antal reservdelar som behövs för tjänsten.
            double sammanlagtAntal = antal;
            foreach (Kvittorad kvittorad in kvitto.Kvittorader)
            {
                if (kvittorad.Artikelnummer == artikelnummer)
                {
                    sammanlagtAntal = sammanlagtAntal + kvittorad.Antal;

                }
            }
            //Här kontrollerar vi om lagersaldot räcker för det sammanlagda antalet reservdelar
            //som behövs för att utföra tjänsten. Vi anropar FinnsTillräckligtSaldo() för att göra kontrollen.
            //Metoden avbryts om lagersaldot är otillräckligt.
            if (!Lagerhanterare.FinnsTillräckligtSaldo(artikelnummer, sammanlagtAntal))
            {
                return false;
            }

            //Vi skapar en ny kvittorad för reservdelen.
            //Vi hämtar uppgifter från lagerartikeln och tilldelar kvittoradens egenskaper värden
            //samt lägger till reservdelsraden i kvittot genom metodanropet Add().
            Kvittorad reservdelsrad = new Kvittorad();
            reservdelsrad.Artikelnummer = artikel.Artikelnummer;
            reservdelsrad.Benämning = artikel.Benämning;
            reservdelsrad.Styckpris = artikel.Pris;
            reservdelsrad.Antal = antal;
            reservdelsrad.Typ = artikel.Typ;
            reservdelsrad.Tid = null;
            kvitto.Kvittorader.Add(reservdelsrad);
            return true;

        }
        //Metoden kontrollerar att den valda artikeln finns och är en tjänst.
        //Vi skapar en kvittorad för tjänsten (en tjänsterad) 
        //samt lägger till tjänsteraden i kvittot.
        public bool LäggTillTjänst(Kvitto kvitto, int artikelnummer)
        {
            //Här anropar vi metoden HittaArtikel() genom klassen Lagerhanterare utifrån artikelnumret.
            //Vi kontrollerar att artikeln finns och är en tjänst.
            //Metoden avbryts om någon av kontrollerna inte godkänns.
            Lagerartikel? artikel = Lagerhanterare.HittaArtikel(artikelnummer);
            if (artikel == null || artikel.Typ != "Tjänst")
            {
                return false;

            }
            //Här kontrollerar vi att elcykeluppdatering inte kan göras på en vanlig cykel.
            if (artikelnummer == 2004 && !kvitto.Cykel.ÄrElcykel)
            {
                return false;
            }
            //Här kontrollerar vi att inte elcykeltillägget inte kan läggas till manuellt
            //eftersomm att tillägget läggs till automatiskt.
            //Syftet är att undvika dubbeldebitering.
            if (artikelnummer == 2005)
            {
                return false;
            }
            //Vi skapar en kvittorad för tjänsten.
            //Vi hämtar uppgifter från lagerartikeln och tilldelar kvittoradens egenskaper värden
            //samt lägger till tjänsteraden i kvittot genom metodanropet Add().
            Kvittorad tjänsterad = new Kvittorad();
            tjänsterad.Artikelnummer = artikel.Artikelnummer;
            tjänsterad.Benämning = artikel.Benämning;
            tjänsterad.Styckpris = artikel.Pris;
            tjänsterad.Antal = 1;
            tjänsterad.Typ = artikel.Typ;
            tjänsterad.Tid = artikel.Tid;
            kvitto.Kvittorader.Add(tjänsterad);
            return true;



        }
        //Metoden kontrollerar arbetstiden och beräknar antalet påbörjade timmar.
        //Vi hämtar timpriset från klassen Lagerhanterare och skapar en kvittorad
        //(en arbetsrad) som läggs till i kvittot.
        public bool LäggTillExtraArbete(Kvitto kvitto, int minuter)
        {
            //Här kontrollerar vi att arbetstiden är större än 0.
            //Metoden avbryts om kontrollen inte godkänns.
            if (minuter <= 0)
            {
                return false;
            }
            //Här omvandlar vi minuter till hela timmar och använder modulooperatorn % för att
            //kontrollera om det finns minuter kvar. Om det finns en rest ökar antalet timmar med ett.
            //Det betyder att kunden debiteras för varje påbörjad timme av extraarbete, även om
            //endast en minut av den timmen har utnyttjats.
            int timmar = minuter / 60;
            if (minuter % 60 > 0)
            {
                timmar++;
            }
            //Här hämtar vi lagerartikeln för extraarbete genom att anropa
            //HittaArtikel() i klassen Lagerhanterare.Syftet är att få tillgång
            //till verkstadens aktuella timpris.
            //Vi kontrollerar att artikeln finns och har rätt typ.
            //Metoden avbryts om någon av kontrollerna inte godkänns.
            Lagerartikel? artikel = Lagerhanterare.HittaArtikel(3001);
            if (artikel == null || artikel.Typ != "Arbete")
            {
                return false;
            }

            //Här skapar vi en kvittorad för extraarbete och 
            //tilldelar arbetsradens egenskaper värden.
            //Vi tilldelar antalet debiterade timmar och den faktiska arbetstiden samt lägger
            //till arbetsraden i kvittot genom metodanropet Add().
            Kvittorad arbetsrad = new Kvittorad();
            arbetsrad.Artikelnummer = artikel.Artikelnummer;
            arbetsrad.Benämning = artikel.Benämning;
            arbetsrad.Styckpris = artikel.Pris;
            arbetsrad.Antal = timmar;
            arbetsrad.Typ = artikel.Typ;
            arbetsrad.Tid = minuter;
            kvitto.Kvittorader.Add(arbetsrad);
            return true;




        }
        //Metoden kontrollerar att bokningen kan avslutas och att det 
        //finns tillräckligt med reservdelar i lagret.
        //Därefter uppdaterar vi lagret, ändrar bokningens status till
        //avslutad och lägger till kvittot i servicehistoriken.
        public bool AvslutaService(Bokning bokning, Kvitto kvitto)
        {
            //Här kontrollerar vi att bokningen fortfarande är aktiv så att vi inte
            //avslutar en service som redan är avslutad eller avbokad
            //Vi kontrollerar att kvittot tillhör rätt bokning.
            //Metoden avbryts om någon av kontrollerna inte godkänns.
            if (bokning.Status != Bokningsstatus.Bokad)
            {
                return false;
            }
            if (bokning.Bokningsnummer != kvitto.Bokningsnummer)
            {
                return false;
            }
            //Här går vi igenom kvittoraderna.
            //Vi använder en nästlad foreach-loop för att jämföra artikelnumren och summera antalet av
            //samma reservdel, eftersom samma reservdel kan förekomma på flera kvittorader.
            //På så sätt får vi fram det sammanlagda antalet som behövs av reservdelen.

            foreach (Kvittorad kvittorad in kvitto.Kvittorader)
            {
                if (kvittorad.Typ == "Del")
                {
                    double sammanlagtAntal = 0;
                    foreach (Kvittorad annanKvittorad in kvitto.Kvittorader)
                    {
                        if (kvittorad.Artikelnummer == annanKvittorad.Artikelnummer)
                        {
                            sammanlagtAntal = sammanlagtAntal + annanKvittorad.Antal;
                        }
                    }



                    //Här kontrollerar vi att det finns tillräckligt med reservdelar i lagret
                    //genom att anropa metoden FinnsTillräckligtSaldo().
                    //Vi vill vara säkra på att alla reservdelar som behövs finns i lagret
                    //innan vi börjar minska på lagersaldot.
                    //Metoden avbryts om det saknas reservdelar.
                    if (!Lagerhanterare.FinnsTillräckligtSaldo(kvittorad.Artikelnummer, sammanlagtAntal))
                    {
                        return false;
                    }
                }
                else if (kvittorad.Typ == "Tjänst")
                {

                    //Här anropar vi metoden HittaArtikel() för att kontrollera att tjänsten
                    //fortfarande finns registrerad i lagret och har rätt typ, 
                    //innan vi börjar uppdatera lagret.
                    Lagerartikel? artikel = Lagerhanterare.HittaArtikel(kvittorad.Artikelnummer);
                    if (artikel == null || artikel.Typ != "Tjänst")
                    {
                        return false;
                    }
                }



            }
            //När vi har kontrollerat att alla reservdelar och tjänster finns i lagret
            //går vi igenom kvittoraderna igen.
            //Vi drar av de reservdelar som använts vid servicen från lagersaldot
            //genom att anropa metoden MinskaSaldo().
            //Om lagersaldot inte kan uppdateras avbryts metoden.
            foreach (Kvittorad kvittorad in kvitto.Kvittorader)
            {
                if (kvittorad.Typ == "Del")
                {
                    if (!Lagerhanterare.MinskaSaldo(kvittorad.Artikelnummer, kvittorad.Antal))
                    {
                        return false;
                    }
                }
                else if (kvittorad.Typ == "Tjänst")
                {
                    //Vi anropar metoden ÖkaAntaletUtfördaTjänster() för att registrera att
                    //tjänsten har utförts ytterligare en gång samt att metoden avbryts om 
                    //uppdateringen inte lyckas.
                    if (!Lagerhanterare.ÖkaAntaletUtfördaTjänster(kvittorad.Artikelnummer))
                    {
                        return false;
                    }
                }


            }
            //Här ändrar vi bokningens status till Avslutad för att visa att 
            //servicen är färdig.
            //Vi lägger till kvittot i servicehistoriken genom metodanropet Add()
            //för att senare kunna söka efter utförda servicetillfällen.
            //Vi returnerar true för att visa att metoden har genomförts.
            bokning.Status = Bokningsstatus.Avslutad;

            Historik.Add(kvitto);

            //Här anropar vi metoden SparaHistorik() för att spara hela listan med kvitton 
            //i historikfilen så att informationen finns kvar även efter
            //att programmet stängts av.
            Filhanterare.SparaHistorik(Historik);

            //Vi anropar metoden HämtaBokningar() för att få tillgång till 
            //samtliga registrerade bokningar, även bokningen vars status
            //vi precis har ändrat till Avslutad.Syftet är att vi därefter ska kunna
            //spara den uppdaterade bokningslistan i filen.
            List<Bokning> bokningar;
            bokningar = Bokningshanterare.HämtaBokningar();

            //Vi anropar SparaBokningar() för att spara bokningslistan i JSON-filen.
            Filhanterare.SparaBokningar(bokningar);



            return true;

        }


    }


}
