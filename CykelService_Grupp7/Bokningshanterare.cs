using System;
using System.Collections.Generic;
using System.Text;

namespace CykelService_Grupp7
{
    // Hantering av bokningar och kontroll av lediga tider
    internal class Bokningshanterare
    {
        // Lista över registrerade bokningar
        private List<Bokning> bokningar = new List<Bokning>();

        // Skapar en bokning om tiden är giltig och ledig
        public bool SkapaBokning(Bokning bokning)
        {

            if (ÄrBokningstidGiltig(bokning.Starttid, bokning.Sluttid) &&
                ÄrTidLedig(bokning.Starttid, bokning.Sluttid))
            {
                // Lägg till bokningen
                bokningar.Add(bokning);
                return true;
            }
            else
            {
                return false;
            }
        }
        //Mekanikern kan ändra tiden på en befintlig bokning genom att bokningen 
        //identifieras med hjälp av sitt bokningsnummer.
        //Den nya tiden måste vara giltig och ledig för att ändringen ska kunna genomföras.
        public bool ÄndraBokning(int bokningsnummer, DateTime nyStarttid)
        {

            //Här går vi igenom listan med registrerade bokningar.
            //Vi jämför bokningsnumren för att hitta den bokning som mekanikern vill ändra.
            foreach (Bokning bokning in bokningar)
            {
                if (bokning.Bokningsnummer == bokningsnummer)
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
                        return true;


                    }
                }
            }
            //Vi returnerar false om bokningsnumret inte hittas eller
            //om den nya bokningstiden inte följer verkstadens bokningsregler.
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

