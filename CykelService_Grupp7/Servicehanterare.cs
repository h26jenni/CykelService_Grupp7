using System;
using System.Collections.Generic;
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
    }
    
}
