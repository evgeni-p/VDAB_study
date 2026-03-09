using PastaPizza.Deel1.Enums;

namespace PastaPizza.Deel1.Classes.Abstract
{
    /// <summary>
    /// De base class voor Pizza en Pasta classes
    /// </summary>
    public abstract class Gerecht : PrijsEnBedrag
    {
        public GerechtEnum Naam { get; protected set; }
        public Enum GerechtType { get; protected set; }

        public Gerecht(GerechtEnum Naam, Enum gerechtType)
        {
            GerechtType = gerechtType;
            LezenGegevens();
        }
    }
}
