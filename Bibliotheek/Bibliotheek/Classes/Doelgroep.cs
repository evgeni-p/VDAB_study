using Bibliotheek.Enums;

namespace Bibliotheek.Classes
{
    internal class Doelgroep
    {
        internal int Leeftijd { get; }
        internal CategorieEnum Categorie { get; }
        internal Doelgroep(int leeftijd)
        {
            Leeftijd = leeftijd;
            Categorie = leeftijd>=18 ? CategorieEnum.Volwassen : CategorieEnum.Jeugd;
        }
    }
}
