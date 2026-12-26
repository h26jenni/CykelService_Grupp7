using System;
using System.Collections.Generic;
using System.Text;

namespace CykelService_Grupp7
{
    // Samlar information om en enskild servicebokning
    internal class Bokning
    {
        // Bokningens unika nummer
        public int Bokningsnummer { get; set; }
        
        // Kundens kontaktuppgifter
        public Kund Kund { get; set; } = new Kund();
        
        // Cykel som ska servas
        public Cykel Cykel { get; set; } = new Cykel();
        
        // Vald tjänst med pris och tidsåtgång
        public Tjänst ValdTjänst { get; set; } = new Tjänst(); 
        public DateTime Starttid { get; set; }
        
        // Beräknar sluttiden utifrån starttid och tidsåtgång
        public DateTime Sluttid => Starttid.AddMinutes(ValdTjänst.Tidsåtgång);
        
        // Definierar bokningens olika statusar
        public Bokningsstatus Status { get; set; } = Bokningsstatus.Bokad;
        
        // Önskemål från kund och/eller beskrivning av problem
        public string Notering { get; set; } = "";
    }

}
