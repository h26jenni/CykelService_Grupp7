using System;
using System.Collections.Generic;
using System.Text;

namespace CykelService_Grupp7
{
    internal class Tjänst
    {
        public int Artikelnummer { get; set; }
        public string Namn { get; set; } = "";
        public double Pris { get; set; } 
        public int Tidsåtgång { get; set; }
    }
}
