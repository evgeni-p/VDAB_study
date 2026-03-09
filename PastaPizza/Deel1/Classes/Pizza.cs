using PastaPizza.Deel1.Classes.Abstract;
using PastaPizza.Deel1.Data;
using PastaPizza.Deel1.Enums;

namespace PastaPizza.Deel1.Classes
{
    public class Pizza : Gerecht
    {
        public List<string> Onderdelen { get; private set; }
        public Pizza(Enum pizzaType) : base(GerechtEnum.Pizza, pizzaType){}

        protected override void LezenGegevens()
        {
            base.LezenGegevens();
            Onderdelen = (PizzaTypeEnum)GerechtType == PizzaTypeEnum.Margherita
                ? new List<string>(PizzasOnderdelen.MarheritaOnderdelen)
                : new List<string>(PizzasOnderdelen.MarheritaOnderdelen.Concat(PizzasOnderdelen.NapoliOnderdelen));
        }

        public override string ToString()
        {
            return $"{Naam} {GerechtType} ({Prijs} euro) {string.Join(" - ", Onderdelen)}";
        }

        public override decimal BerekenBedrag()
        {
            return ((PizzaTypeEnum)GerechtType == PizzaTypeEnum.Margherita
                ? GerechtenPrijzen.PizzaMargherita
                : GerechtenPrijzen.PizzaNapoli);
        }
    }
}