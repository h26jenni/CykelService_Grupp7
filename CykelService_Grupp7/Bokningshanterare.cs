using System;
using System.Collections.Generic;
using System.Text;

namespace CykelService_Grupp7
{
    // Hantering av bokningar och kontroll av lediga tider
    internal class Bokningshanterare
    {
        // Hanterar inläsning och sparning av bokningar
        private Filhanterare filhanterare = new Filhanterare();

        // Lista över registrerade bokningar
        private List<Bokning> bokningar;

        // Håller reda på nästa lediga bokningsnummer
        private int nästaBokningsnummer = 1;

        // Läser in sparade bokningar när bokningshanteraren skapat
        public Bokningshanterare()
        {
            bokningar = filhanterare.LäsBokningar();

            // Beräknar nästa bokningsnummer utifrån sparade bokningar
            foreach (Bokning bokning in bokningar)
            {
                if (bokning.Bokningsnummer >= nästaBokningsnummer)
                {
                    nästaBokningsnummer = bokning.Bokningsnummer + 1;
                }
            }
        }

        // Skapar en bokning om tiden är giltig och ledig
        public bool SkapaBokning(Bokning bokning)
        {

            if (ÄrBokningstidGiltig(bokning.Starttid, bokning.Sluttid) &&
                ÄrTidLedig(bokning.Starttid, bokning.Sluttid))
            {
                // Tilldelar bokningen ett unikt bokningsnummer
                bokning.Bokningsnummer = nästaBokningsnummer;
                nästaBokningsnummer++;

                // Lägg till bokningen
                bokningar.Add(bokning);

                // Sparar den uppdaterade bokningslistan
                filhanterare.SparaBokningar(bokningar);

                return true;
            }

                return false;
            
        }

        //Mekanikern kan ändra tiden på en befintlig bokning genom att bokningen 
        //identifieras med hjälp av sitt bokningsnummer.
        //Den nya tiden måste vara giltig och ledig för att ändringen ska kunna genomföras.
        public bool ÄndraBokning(int bokningsnummer, DateTime nyStarttid)
        {

            //Här går vi igenom listan med registrerade bokningar.
            //Vi jämför bokningsnumren för att hitta den bokning som mekanikern vill ändra.
            //Vi kontrollerar bokningens status så att vi inte ändrar 
            //en bokning som redan är avslutad eller avbokad.
            foreach (Bokning bokning in bokningar)
            {
                if (bokning.Bokningsnummer == bokningsnummer && bokning.Status == Bokningsstatus.Bokad)
                {
                    //Vi beräknar den nya sluttiden utifrån den nya starttiden.
                    //Vi lägger till den valda servicetjänstens tidsåtgång i minuter.
                    DateTime nySluttid = nyStarttid.AddMinutes(bokning.ValdTjänst.Tidsåtgång);
                    //Här kontrollerar vi att den nya bokningstiden följer verkstadens befintliga bokningsregler.
                    if (ÄrBokningstidGiltig(nyStarttid, nySluttid))
                    {
                        //Här går vi igenom de registrerade bokningarna igen för att undersöka
                        //om den nya bokningstiden överlappar någon annan bokning.
                        foreach (Bokning annanBokning in bokningar)
                        {
                            //Vi jämför bokningsnumren för att med säkerhet veta att vi undersöker en annan bokning.
                            //Vi bortser från den bokning som mekanikern vill ändra, 
                            //så att den inte orsakar en tidskonflikt med sig själv.
                            if (annanBokning.Bokningsnummer != bokningsnummer)
                            {
                                //Här kontrollerar vi om den nya bokningstiden överlappar en annan bokning.
                                //Vi bortser från avbokade bokningar eftersom de inte längre upptar någon bokningstid.
                                //Om samtliga villkor är uppfyllda finns det en tidskonflikt och ombokningen går inte igenom.
                                //Metoden avslutas då utan att bokningen ändras.
                                if (nyStarttid < annanBokning.Sluttid &&
                                    nySluttid > annanBokning.Starttid &&
                                    annanBokning.Status != Bokningsstatus.Avbokad)
                                {
                                    return false;

                                }
                            }
                        }
                        //Här tilldelar vi bokningen en ny starttid eftersom den 
                        //nya bokningstiden är ledig och giltig.
                        //Vi returnerar true för att bekräfta att ändringen har genomförts.
                        bokning.Starttid = nyStarttid;

                        // Sparar ändringen i JSON-filen
                        filhanterare.SparaBokningar(bokningar);
                        return true;


                    }
                }
            }
            //Vi returnerar false om bokningsnumret inte hittas, om bokningen inte har statusen Bokad
            //eller om den nya bokningstiden inte följer verkstadens bokningsregler.
            //Den nya tiden måste vara ledig och inte överlappa en annan befintlig bokning.
            return false;
        }
        //Mekanikern kan ta bort en befintlig bokning genom att bokningen identifieras med 
        //hjälp av sitt bokningsnummer. Endast bokningar med statusen Bokad får tas bort,
        //eftersom genomförda servicar ska sparas för att kunna visas i servicehistoriken.
        public bool TaBortBokning(int bokningsnummer)
        {
            //Här går vi igenom listan med registrerade bokningar.
            //Vi jämför bokningsnumren för att hitta den bokning som mekanikern vill ta bort.
            //Vi kontrollerar även bokningens status så att vi inte tar bort en
            //bokning som redan är avslutad eller avbokad.
            foreach (Bokning bokning in bokningar)
            {
                if (bokning.Bokningsnummer == bokningsnummer && bokning.Status == Bokningsstatus.Bokad)
                {
                    //Bokningens status ändras till Avbokad och bokningen tas bort från listan så att tiden 
                    //blir tillgänglig igen.
                    //Vi returnerar true för att bekräfta att bokningen är borttagen.
                    bokning.Status = Bokningsstatus.Avbokad;
                    bokningar.Remove(bokning);

                    // Sparar bokningslistan efter borttagning
                    filhanterare.SparaBokningar(bokningar);

                    return true;
                }
            }
            //Vi returnerar false om bokningsnumret inte hittas eller om bokningen
            //inte har statusen Bokad. Detta för att vi ska kunna veta med säkerhet att 
            //endast befintliga bokningar som ännu inte har avslutats
            //eller avbokats kan tas bort från listan.

            return false;
        }
        
        // Returnerar listan med registrerade bokningar
        public List<Bokning> HämtaBokningar()
        {
            return bokningar;
        }

        // Kontrollerar om vald tid överlappar befintliga bokningar
        public bool ÄrTidLedig(DateTime starttid, DateTime sluttid)
        {
            foreach (Bokning bokning in bokningar)
            {
                // Kontrollerar överlappande tider och bortser från avbokade bokningar
                if (starttid < bokning.Sluttid && sluttid > bokning.Starttid && bokning.Status != Bokningsstatus.Avbokad)
                {
                    return false;
                }
            }

            // Ingen överlappande bokning hittades
            return true;
        }

        // Hämtar bokningar för morgondagens datum
        public List<Bokning> HämtaMorgondagensBokningar()
        {
            List<Bokning> morgondagensBokningar = new List<Bokning>();

            DateTime imorgon = DateTime.Today.AddDays(1);

            // Går igenom samtliga registrerade bokningar
            foreach (Bokning bokning in bokningar)
            {
                // Filtrerar fram morgondagens bokningar och bortser från avbokade
                if (bokning.Starttid.Date == imorgon &&
                    bokning.Status != Bokningsstatus.Avbokad)
                {
                    morgondagensBokningar.Add(bokning);
                }
            }

            // Sorterar bokningarna efter starttid
            morgondagensBokningar.Sort((bokning1, bokning2) =>
            bokning1.Starttid.CompareTo(bokning2.Starttid));

            return morgondagensBokningar;
        }

        // Kontrollerar att bokningstiden följer verkstadens bokningsregler
        public bool ÄrBokningstidGiltig(DateTime starttid, DateTime sluttid)
        {

            // Verkstaden är stängd på helger
            if (starttid.DayOfWeek == DayOfWeek.Saturday ||
            starttid.DayOfWeek == DayOfWeek.Sunday)
            {
                return false;
            }

            // Kontrollerar verkstadens öppettider, 08-17 
            if (starttid.TimeOfDay < TimeSpan.FromHours(8) || sluttid.TimeOfDay > TimeSpan.FromHours(17))
            {
                return false;
            }

            // Bokningar får endast börja på hel eller halvtimme
            if (starttid.Minute != 0 && starttid.Minute != 30)
            {
                return false;
            }

            // Bokningen måste påbörjas och avslutas samma dag
            if (starttid.Date != sluttid.Date)
            {
                return false;
            }

            // Sluttiden måste vara senare än starttiden
            if (sluttid <= starttid)
            {
                return false;
            }

            // Starttiden kan inte vara bakåt i tiden
            if (starttid < DateTime.Now)
            {
                return false;
            }

            // Alla bokningsregler är uppfyllda
            return true;

        }

        // Söker efter lediga tider
        public List<DateTime> SökLedigaTider(DateTime frånDatum, DateTime tillDatum, int tidsåtgång)
        {
            List<DateTime> ledigaTider = new List<DateTime>();

            // Går igenom varje datum i perioden
            for (DateTime dag = frånDatum.Date; dag <= tillDatum.Date; dag = dag.AddDays(1))
            {

                // Går igenom möjliga starttider med 30 minuters intervall
                for (DateTime starttid = dag.AddHours(8);
                    starttid < dag.AddHours(17);
                    starttid = starttid.AddMinutes(30))
                {

                    // Beräknar sluttiden utifrån tjänstens tidsåtgång
                    DateTime sluttid = starttid.AddMinutes(tidsåtgång);

                    // Kontrollerar att tiden är giltig och ledig
                    if (ÄrBokningstidGiltig(starttid, sluttid) &&
                    ÄrTidLedig(starttid, sluttid))
                    {
                        ledigaTider.Add(starttid);
                    }
                }
            }

            // Returnerar alla lediga starttider
            return ledigaTider;
        }


    }
}

