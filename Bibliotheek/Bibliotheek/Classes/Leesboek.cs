using Bibliotheek.Classes.Abstract;

namespace Bibliotheek.Classes
{
    internal class Leesboek : BoekBase
    {
        public string Onderwerp { get; }

        public override float Winst => Aankoopprijs*1.5F;

        public Leesboek(string titel, string auteur, string genreNaam, string onderwerp, int leeftijd, float aankoopprijs) : base(titel, auteur, genreNaam, leeftijd, aankoopprijs)
        {
            Onderwerp = onderwerp;
        }

        public override void GegevensTonen()
        {
            Console.WriteLine("Leesboek");
            Console.WriteLine("-------------------");
            base.GegevensTonen();
            Console.WriteLine("Onderwerp: {0}",Onderwerp);
        }
    }
}
