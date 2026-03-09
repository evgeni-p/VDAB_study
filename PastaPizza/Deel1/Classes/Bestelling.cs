using PastaPizza.Deel1.Classes.Abstract;
using PastaPizza.Deel1.Interfaces;

namespace PastaPizza.Deel1.Classes
{
    public class Bestelling : IBedrag
    {
        public int Aantal { get; private set; }
        public BesteldGerecht? BesteldGerecht { get; private set; }
        public Drank? Drank { get; private set; }
        public Dessert? Dessert { get; private set; }
        public decimal Prijs {  get; private set; }
        public Klant Klant { get; private set; }

        public Bestelling(int klantId, BesteldGerecht? besteldGerecht, Drank? drank, Dessert? dessert, int aantal) 
        {
            Klant = new Klant(klantId);
            BesteldGerecht = besteldGerecht;
            Drank=drank;
            Dessert=dessert;
            Aantal = aantal;
            Prijs = BerekenBedrag();
        }

        public decimal BerekenBedrag()
        {
            decimal result = (BesteldGerecht?.BerekenBedrag() ?? 0m) + (Drank?.Prijs ?? 0m) + (Dessert?.Prijs ?? 0m);
            if (BesteldGerecht != null && Drank!=null && Dessert!=null)
            {
                result *= 0.9m; // 10% korting
            }
            return result*Aantal;
        }
    }
}
