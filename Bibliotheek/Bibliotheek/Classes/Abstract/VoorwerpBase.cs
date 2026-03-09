namespace Bibliotheek.Classes.Abstract
{
    internal abstract class VoorwerpBase
    {
        internal float Aankoopprijs { get; }
        internal VoorwerpBase(float aankoopprijs)
        {
            Aankoopprijs=aankoopprijs;
        }
    }
}