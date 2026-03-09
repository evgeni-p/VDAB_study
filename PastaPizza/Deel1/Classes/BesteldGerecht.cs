using PastaPizza.Deel1.Classes.Abstract;
using PastaPizza.Deel1.Data;
using PastaPizza.Deel1.Enums;
using PastaPizza.Deel1.Interfaces;

namespace PastaPizza.Deel1.Classes
{
    public class BesteldGerecht : IBedrag
    {
        Gerecht Gerecht { get; }
        public GrootteEnum Grootte { get; }
        public List<ExtraEnum>? Extras { get; }

        public BesteldGerecht(Gerecht gerecht, GrootteEnum? gerechtGrootte, List<ExtraEnum>? extras) 
        {
            Gerecht=gerecht;
            Grootte = gerechtGrootte ?? GrootteEnum.Klein;
            Extras = extras;
        }

        public decimal GetExtrasBedrag()
        {
            return (Extras?.Count ?? 0) * GerechtenPrijzen.MeerPrijsExtra;
        }

        public decimal BerekenBedrag()
        {
            return Gerecht.Prijs + (Grootte == GrootteEnum.Groot ? GerechtenPrijzen.MeerPrijsGroot : 0) + GetExtrasBedrag();
        }

        public override string ToString()
        {
            string extras = string.Empty;
            if (Extras!=null && Extras.Any())
            {
                extras = $" Extras: {string.Join(", ", Extras.Select(ext => ext.ToString()))}";
            }

            return $"{Gerecht.ToString()} ({Grootte}){extras} (bedrag: {(Gerecht.Prijs+ GetExtrasBedrag()):F2} euro)" ;
        }
    }
}
