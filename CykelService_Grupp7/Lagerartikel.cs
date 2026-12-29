using System;
using System.Collections.Generic;
using System.Text;

namespace CykelService_Grupp7
{
    // Representerar en artikel i verkstadens lager
    internal class Lagerartikel
    {
        public int Artikelnummer { get; set; }
        public string Benämning { get; set; } = "";
        public string Typ { get; set; } = "";
        public string Enhet { get; set; } = "";
        public double Pris { get; set; }
        public double? Saldo { get; set; }
        public int? Tid { get; set; }
    }
}
