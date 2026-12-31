namespace CykelService_Grupp7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {


                // Skapar programmets gemensamma hanterare
                Filhanterare filhanterare = new Filhanterare();
                Bokningshanterare bokningshanterare = new Bokningshanterare();
                Lagerhanterare lagerhanterare = new Lagerhanterare();
                Servicehanterare servicehanterare = new Servicehanterare(bokningshanterare, lagerhanterare, filhanterare);

                // Skapar menyerna med gemensamma hanterare
                Mekanikermeny mekanikermeny = new Mekanikermeny(bokningshanterare, lagerhanterare, servicehanterare);
                Kundmeny kundmeny = new Kundmeny(bokningshanterare, mekanikermeny, lagerhanterare);
                // Startar kundmenyn
                kundmeny.VisaMeny();
            }

            // Fångar oväntade fel och visar ett felmeddelande
            catch (Exception fel)

            {
                Console.WriteLine("Ett fel har uppstått. Programmet avslutas.");
                Console.WriteLine(fel.Message);
            }
        }

    }
}