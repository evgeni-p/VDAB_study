using PastaPizza.Deel1.Classes;
using PastaPizza.Deel1.Classes.Abstract;
using PastaPizza.Deel1.Enums;

namespace PastaPizza.Deel1.Factories
{
    public class GerechtFactory 
    {
        public static BesteldGerecht CreateGerecht<T>(Enum gerectType,GrootteEnum grotte, List<ExtraEnum>? extras) where T : Gerecht
        {
            Gerecht gerecht;
            if (typeof(T) == typeof(Pasta))
            {
                gerecht= new Pasta(gerectType);
            }
            else if (typeof(T) == typeof(Pizza))
            {
                gerecht= new Pizza(gerectType);
            }
            else
            {
                throw new ArgumentException($"Type of {typeof(T)} is not supported");
            }

            return new BesteldGerecht(gerecht,grotte,extras);
        }
    }
}
