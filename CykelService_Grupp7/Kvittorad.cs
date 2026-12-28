using System;
using System.Collections.Generic;
using System.Text;

namespace CykelService_Grupp7
{
    //Klassen Kvittorad används för skapa objekt som representerar varsin rad på ett kvitto.
    internal class Kvittorad
    {
        //Här deklarerar vi de properties som beskriver kvittoradens egenskaper.
        //De innehåller information om artikeln eller tjänsten,
        //antal, pris och eventuell tidsåtgång för tjänsten.
        //Vi använder get för att hämta värden och set för att tilldela värden.
        public int Artikelnummer { get; set; }
        public string Benämning { get; set; } = "";
        public string Typ { get; set; } = "";
        
        public double Antal { get; set; }
        public double Styckpris { get; set; }
        public int? Tid { get; set; }

        //Den här metoden beräknar summan för en enskild kvittorad. 
        //Om kunden bokat in en sevice men mekanikern behöver byta två cykelslangar 
        //istället för en, multipliceras antalet med styckpriset.
        //Resultatet returneras som en double.
        public double BeräknaSumma()
        {
            return Antal * Styckpris;
          
        }
    }
}
