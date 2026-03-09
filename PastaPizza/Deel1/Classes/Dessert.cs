using PastaPizza.Deel1.Classes.Abstract;
using PastaPizza.Deel1.Data;
using PastaPizza.Deel1.Enums;

namespace PastaPizza.Deel1.Classes
{
    public class Dessert : PrijsEnBedrag
    {
        public DessertEnum Naam { get; }
        public Dessert(DessertEnum naam)
        {
            Naam=naam;
            LezenGegevens();
        }

        public override decimal BerekenBedrag()
        {
            return Naam == DessertEnum.Cake
                ? DessertenPrijzen.Cake
                : Naam == DessertEnum.Ijs
                    ? DessertenPrijzen.Ijs
                    : DessertenPrijzen.Tiramisu;
        }

        public override string ToString()
        {
            return $"{Naam} ({Prijs} euro)";
        }
    }
}
