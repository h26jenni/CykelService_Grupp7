using System;
using System.Collections.Generic;
using System.Text;

namespace CykelService_Grupp7
{
    // Representerar cykeln som kunden bokar service för
    internal class Cykel
    {
        public string Märke { get; set; } = "";
        public string Modell { get; set; } = "";
        
        // Används för att avgöra vilka tjänster och elxykeltillägg som gäller
        public bool ÄrElcykel { get; set; } 
    }
}
