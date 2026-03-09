using Bibliotheek.Classes.Abstract;

namespace Bibliotheek.Classes
{
    internal class Woordenboek : BoekBase
    {
        public string Taal { get; }

        public override float Winst => Aankoopprijs*1.75F;

        public Woordenboek(string taal, string titel, string auteur, string genreNaam, int leeftijd, float aankoopprijs) : base(titel, auteur, genreNaam, leeftijd, aankoopprijs)
        {
            Taal=taal;
        }

        public override void GegevensTonen()
        {
            Console.WriteLine("Woordenboek");
            Console.WriteLine("-------------------");
            base.GegevensTonen();
            Console.WriteLine("Taal: {0}",Taal);
        }
    }
}
