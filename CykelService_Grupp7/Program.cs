namespace CykelService_Grupp7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Skapar programmets gemensamma hanterare
            Filhanterare filhanterare = new Filhanterare();
            Bokningshanterare bokningshanterare = new Bokningshanterare();
            Lagerhanterare lagerhanterare = new Lagerhanterare();
            Servicehanterare servicehanterare = new Servicehanterare(bokningshanterare, lagerhanterare, filhanterare);

            // Skapar menyerna med gemensamma hanterare
            Mekanikermeny mekanikermeny = new Mekanikermeny(bokningshanterare, lagerhanterare, servicehanterare);
            Kundmeny kundmeny = new Kundmeny(bokningshanterare, mekanikermeny);
            // Startar kundmenyn
            kundmeny.VisaMeny();
        }

    }
}