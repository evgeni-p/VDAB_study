using PastaPizza.Deel1.Classes.Abstract;
using PastaPizza.Deel1.Data;
using PastaPizza.Deel1.Enums;

namespace PastaPizza.Deel1.Classes
{
    public class Warmedrank : Drank
    {
        public Warmedrank(DrankEnum naam) : base(naam)
        { 
            if (naam< DrankEnum.Koffie)
            {
                throw new ArgumentException($"{naam} is geen warme drank.");
            }
        }

        public override decimal BerekenBedrag()
        {
            return DrankenPrijzen.Warme;
        }
    }
}
