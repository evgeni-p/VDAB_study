using Bibliotheek.Classes.Abstract;
using Bibliotheek.Interfaces;

namespace Bibliotheek.Classes
{
    internal class Boekenrek : VoorwerpBase, IVoorwerpen
    {
        public float Hoogte { get; }
        public float Breedte { get; }
        public float Winst => Aankoopprijs*2;

        public Boekenrek(float hoogte, float breedte, float aankoopprijs) : base(aankoopprijs)
        {
            Hoogte = hoogte;
            Breedte = breedte;
        }

        public void GegevensTonen()
        {
            Console.WriteLine("Boekenrek");
            Console.WriteLine("-------------------");
            Console.WriteLine("Breedte: {0}",Breedte);
            Console.WriteLine("Hoogte: {0}", Hoogte);
            Console.WriteLine("Aankoopprijs: {0} euro", Aankoopprijs);
            Console.WriteLine("Winst: {0} euro", Winst);
        }
    }
}
