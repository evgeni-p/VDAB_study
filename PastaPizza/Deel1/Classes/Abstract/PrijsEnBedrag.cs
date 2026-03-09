using PastaPizza.Deel1.Interfaces;

namespace PastaPizza.Deel1.Classes.Abstract
{
    /// <summary>
    /// De base class voor alle classes Drank en Gerecht
    /// </summary>
    public abstract class PrijsEnBedrag : IBedrag
    {
        public decimal Prijs { get; protected set; }

        protected virtual void LezenGegevens()
        {
            Prijs=BerekenBedrag();
        }

        public abstract decimal BerekenBedrag();

    }
}
