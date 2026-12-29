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

            //Elcykeltillägget på 200 kronor gäller bara elcyklar som bokats för
            //BasService, StandardService eller PremiumService.
            //Vi jämför artikelnumret på den bokade tjänsten med artikelnumren
            //för dessa servicar för att avgöra om elcykeltillägget ska läggas till.
            if (bokning.Cykel.ÄrElcykel &&
                (bokning.ValdTjänst.Artikelnummer == 2001 ||
                bokning.ValdTjänst.Artikelnummer == 2002 ||
                bokning.ValdTjänst.Artikelnummer == 2003))
            {
                tillägg = 200;
            }
            return tillägg;



        }
        //Metoden skapar ett kvitto utifrån en bokning.
        //Om ett elcykeltillägg ska debiteras finns även tillägget med på kvittot.
        public Kvitto SkapaKvitto(Bokning bokning)
        {
            //Här skapar vi ett kvittoobjekt.
            //Kvittot får bokningsnummer, datum och ett kvittonummer som
            //räknas upp inför nästa kvitto.
            Kvitto kvitto = new Kvitto();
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
            //Här kontrolleras om kunden ska debiteras ett elcykeltillägg.
            //Om tillägget ska debiteras skapas en ny kvittorad (en tilläggsrad)
            //som läggs till i kvittot.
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
            //Här hämtar vi reservdelen genom klassen Lagerhanterare utifrån artikelnumret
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
            //som behövs för att utföra tjänsten.
            //Metoden avbryts om lagersaldot är otillräckligt.
            if (!Lagerhanterare.FinnsTillräckligtSaldo(artikelnummer, sammanlagtAntal))
            {
                return false;
            }
            //Vi skapar en ny kvittorad för reservdelen.
            //Vi hämtar uppgifter från lagerartikeln och tilldelar kvittoradens egenskaper värden
            //samt lägger till reservdelsraden i kvittot.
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
            //Här hämtar vi lagerartikeln genom klassen Lagerhanterare utifrån artikelnumret.
            //Vi kontrollerar att artikeln finns och är en tjänst.
            //Metoden avbryts om någon av kontrollerna inte godkänns.
            Lagerartikel? artikel = Lagerhanterare.HittaArtikel(artikelnummer);
            if (artikel == null || artikel.Typ != "Tjänst")
            {
                return false;

            }
            //Vi skapar en kvittorad för tjänsten.
            //Vi hämtar uppgifter från lagerartikeln och tilldelar kvittoradens egenskaper värden
            //samt lägger till tjänsteraden i kvittot.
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
    }

}
