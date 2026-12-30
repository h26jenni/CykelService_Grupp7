using System;
using System.Collections.Generic;
using System.Text;

namespace CykelService_Grupp7
{
    //Klassen Kvitto används för att skapa objekt som motsvarar hela kvitton
    //med tillhörande kvittorader och totalsumma.
    internal class Kvitto
    {
        //Här deklarerar vi de properties som beskriver kvittots egenskaper.
        //De innehåller information om kvittonummer, bokningsnummer, datum, kundduppgifter
        //cykeluppgifter och en lista med tillhörande kvittorader.
        //Vi använder get för att hämta värden och set för att tilldela värden.
        public int Kvittonummer { get; set; }
        public int Bokningsnummer { get; set; }
        public Kund Kund { get; set; } = new Kund();
        public Cykel Cykel { get; set; } = new Cykel();
        public DateTime Datum { get; set; }
        public List<Kvittorad> Kvittorader { get; set; } = new List<Kvittorad>();


        //Metoden beräknar kundens totala kostnad för utförda 
        //tjänster och använda reservdelar.
        //Samtliga kvittorader räknas samman.
        public double BeräknaTotalsumma()
        {
            double totalsumma = 0;
            foreach (Kvittorad kvittorad in Kvittorader)
            {
                totalsumma = totalsumma + kvittorad.BeräknaSumma();
            }
            return totalsumma;
        }
    }
}
