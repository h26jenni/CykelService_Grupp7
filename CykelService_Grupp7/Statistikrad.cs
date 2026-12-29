using System;
using System.Collections.Generic;
using System.Text;

namespace CykelService_Grupp7
{
    // Represeterar en tjänst och antalet utförda tillfällen
    internal class Statistikrad
    {
        public int Artikelnummer { get; set; }
        public string Namn { get; set; } = "";
        public int Antal { get; set; }
    }
}
