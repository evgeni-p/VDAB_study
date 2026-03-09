using PastaPizza.Deel1.Enums;

namespace PastaPizza.Deel1.Classes.Abstract
{
    /// <summary>
    /// De base class voor Frisdrank en Warmedrank classes
    /// </summary>
    public abstract class Drank : PrijsEnBedrag
    {
        public DrankEnum Naam { get;protected set; }

        public Drank(DrankEnum naam) 
        {
            Naam=naam;
            Prijs = BerekenBedrag();
        }

        public override string ToString()
        {
            return $"{Naam} ({Prijs} euro)";
        }
    }
}
