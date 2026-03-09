using PastaPizza.Deel1.Classes.Abstract;
using PastaPizza.Deel1.Data;
using PastaPizza.Deel1.Enums;

namespace PastaPizza.Deel1.Classes
{
    public class Frisdrank : Drank
    {
        public Frisdrank(DrankEnum naam) : base(naam)
        {
            if (naam >= DrankEnum.Koffie)
            {
                throw new ArgumentException($"{naam} is geen frisdrank.");
            }
        }

        public override decimal BerekenBedrag()
        {
            return DrankenPrijzen.Koude;
        }
    }
}
