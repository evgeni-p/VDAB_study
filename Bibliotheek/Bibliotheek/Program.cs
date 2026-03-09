using Bibliotheek.Classes;
using Bibliotheek.Interfaces;
using System.Globalization;

internal class Program
{
    private static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = new CultureInfo("be-NL",true);
        var voorwerpenList=CreateVoorwerpenList();
        VoorwerpenTonen(voorwerpenList);
    }

    private static List<IVoorwerpen> CreateVoorwerpenList()
    {
        return new List<IVoorwerpen>()
        {
            new Leesboek("Harry Potter", "J. K. Rowling", "fictie", "toveren", 15, 20F),
            new Woordenboek("NL-E", "Vandale", "Kramers", "vreemd", 20, 100F),
            new Boekenrek(3F,2.5F,  200F) };
    }

    private static void VoorwerpenTonen(List<IVoorwerpen> voorwerpenList)
    {
        Console.WriteLine();
        foreach (IVoorwerpen voorwerp in voorwerpenList)
        {
            voorwerp.GegevensTonen();
        }
        Console.WriteLine();
        Console.WriteLine("--------------------");
    }
}