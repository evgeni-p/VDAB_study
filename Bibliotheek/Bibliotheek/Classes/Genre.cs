namespace Bibliotheek.Classes
{
    internal class Genre
    {
        internal string Naam { get; }
        internal Doelgroep Doelgroep { get; }
        public Genre(string naam, int leeftijd) 
        {
            Naam=naam;
            Doelgroep=new Doelgroep(leeftijd);
        }
    }
}
