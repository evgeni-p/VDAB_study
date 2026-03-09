using Bibliotheek.Interfaces;

namespace Bibliotheek.Classes.Abstract
{
    internal abstract class BoekBase : VoorwerpBase, IVoorwerpen
    {
        internal string Titel { get; }
        internal string Auteur { get; }
        internal string Eigenaar { get => "VDAB"; }
        internal Genre Genre { get; }

        public virtual float Winst => throw new NotImplementedException();

        internal BoekBase (string titel, string auteur, string genreNaam, int leeftijd, float aankoopprijs) : base(aankoopprijs)
        {
            Titel= titel;
            Auteur= auteur;
            Genre=new Genre(genreNaam, leeftijd);
        }

        public virtual void GegevensTonen()
        {
            Console.WriteLine("Titel: {0}", Titel);
            Console.WriteLine("Auteur: {0}", Auteur);
            Console.WriteLine("Eigenaar: {0}", Eigenaar);
            Console.WriteLine("Prijs: {0} euro", Aankoopprijs);
            Console.WriteLine("Winst: {0} euro", Winst);
            Console.WriteLine("Genregegevens:");
            Console.WriteLine("\tGenrenaam: {0}", Genre.Naam);
            Console.WriteLine("Doelgroepgegevens:");
            Console.WriteLine("\tLeeftijd: {0}", Genre.Doelgroep.Leeftijd);
            Console.WriteLine("\tCategorie: {0}", Genre.Doelgroep.Categorie);
        }
    }
}
