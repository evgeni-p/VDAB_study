using PastaPizza.Deel1.Classes;
using PastaPizza.Deel1.Classes.Abstract;
using PastaPizza.Deel1.Enums;

namespace PastaPizza.Deel1.Factories
{
    public class DrankFactory
    {
        public static Drank CreateDrank<T>(DrankEnum drank) where T:Drank
        {
            if (typeof(T) == typeof(Frisdrank))
            {
                return new Frisdrank(drank);
            }
            else if (typeof(T) == typeof(Warmedrank))
            {
                return new Warmedrank(drank);
            }
            else
            {
                throw new ArgumentException($"Type of {typeof(T)} is not supported");
            }
        }
    }
}
