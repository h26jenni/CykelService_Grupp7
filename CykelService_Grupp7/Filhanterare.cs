using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Numerics;
using System.Text.Json;

namespace CykelService_Grupp7
{
    internal class Filhanterare
    {
        // Lägger till mappen Data om den saknas
        public Filhanterare()
        {
            Directory.CreateDirectory("Data");
            // Återskapar lagerfil från startlager om den saknas
            if (!File.Exists("Data/VerkstadsLager.csv"))
            {
                File.Copy("Data/Startlager.csv", "Data/VerkstadsLager.csv");
            }
        }



        public List<Tjänst> LäsTjänster()
        {

            string[] rader = File.ReadAllLines("Data/VerkstadsLager.csv");

            List <Tjänst> tjänster = new List<Tjänst>();
            

            for (int i = 1; i < rader.Length; i++)
            {
                string[] kolumner = rader[i].Split(';');
                
                if (kolumner[2] == "Tjänst" && kolumner[0] != "2005")
                {
                    Tjänst tjänst = new Tjänst();
                    tjänst.Artikelnummer = int.Parse(kolumner[0]);
                    tjänst.Namn = kolumner[1];
                    tjänst.Pris = double.Parse(kolumner[4]);
                    tjänst.Tidsåtgång = int.Parse(kolumner[6]);

                    tjänster.Add(tjänst);
                }
               
            }
        return tjänster; 


        }

        // Läser in samtliga artiklar från verkstadens CSV-fil
        public List<Lagerartikel> LäsLager()
        {
            string[] rader = File.ReadAllLines("Data/VerkstadsLager.csv");

            List<Lagerartikel> lagerartiklar = new List<Lagerartikel>();

            for (int i = 1; i < rader.Length; i++)
            {
                string[] kolumner = rader[i].Split(';');

                // Skapar en lagerartikel från CSV-raden
                Lagerartikel artikel = new Lagerartikel();

                artikel.Artikelnummer = int.Parse(kolumner[0]);
                artikel.Benämning = kolumner[1];
                artikel.Typ = kolumner[2];
                artikel.Enhet = kolumner[3];
                artikel.Pris = double.Parse(kolumner[4]);

                // Läser in saldo om kolumnen innehåller ett värde
                if (!string.IsNullOrWhiteSpace(kolumner[5]))
                {
                    artikel.Saldo = double.Parse(kolumner[5]);
                }

                // Läser in tidsåtgång om kolumnen innehåller ett värde
                if (!string.IsNullOrWhiteSpace(kolumner[6]))
                {
                    artikel.Tid = int.Parse(kolumner[6]);
                }

                // Lägger till artikeln i lagerlistan
                lagerartiklar.Add(artikel);
            }
            return lagerartiklar;
        }

        // Sparar samtliga lagerartiklar i CSV-filen
        public void SparaLager(List<Lagerartikel> lagerartiklar)
        {
            List<string> rader = new List<string>();

            // Lägger till CSV-filens kolumnrubriker
            rader.Add("Artikelnummer;Benämning;Typ;Enhet;Pris;Saldo;Tid");

            // Går igenom samtliga lagerartiklar
            foreach (Lagerartikel artikel in lagerartiklar)
            {
                // Omvandlar artikelns uppgifter till en CSV-rad
                string rad = $"{artikel.Artikelnummer};{artikel.Benämning};{artikel.Typ};{artikel.Enhet};{artikel.Pris};{artikel.Saldo};{artikel.Tid}";

                // Lägger till raden i listan
                rader.Add(rad);
            }

            // Sparar samtliga rader i CSV-filen
            File.WriteAllLines("Data/VerkstadsLager.csv", rader);
        }

        // Sparar registrerade bokningar i en JSON-fil
        public void SparaBokningar(List<Bokning> bokningar)
        {
            //Omvandlar bokningslistan till JSON-format
            string json = JsonSerializer.Serialize(bokningar);

            // Skriver bokningarna till filen
            File.WriteAllText("Data/Bokningar.json", json);
        }

        // Läser in tidigare sparade bokningar
        public List<Bokning> LäsBokningar()
        {
            // Returnerar en tom lista om filen inte finns
            if (!File.Exists("Data/Bokningar.json"))
            {
                // Filen skapas om den saknas
                File.WriteAllText("Data/Bokningar.json", "[]");
                return new List<Bokning>();
            }

            // Läser in innehållet från JSON-filen
            string json = File.ReadAllText("Data/Bokningar.json");

            // Omvandlar JSON-texten till en lista med bokningsobjekt
            List<Bokning> bokningar =
                JsonSerializer.Deserialize<List<Bokning>>(json) ?? new List<Bokning>();

            return bokningar;
        }

        // Sparar kvitton från avslutade servicar
        public void SparaHistorik(List<Kvitto> historik)
        {
            string json = JsonSerializer.Serialize(historik);

            File.WriteAllText("Data/Servicehistorik.json", json);
        }

        // Läser in tidigare sparad servicehistorik
        public List<Kvitto> LäsHistorik()
        {
            if (!File.Exists("Data/Servicehistorik.json"))
            {
                // Skapar filen om den saknas och returnerar en tom lista
                File.WriteAllText("Data/Servicehistorik.json", "[]");
                return new List<Kvitto>();
            }

            string json = File.ReadAllText("Data/Servicehistorik.json");

            List<Kvitto> historik =
                JsonSerializer.Deserialize<List<Kvitto>>(json) ?? new List<Kvitto>();

            return historik;
        }
    }
}
