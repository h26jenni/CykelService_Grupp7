using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Numerics;

namespace CykelService_Grupp7
{
    internal class Filhanterare
    {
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
    }
}
