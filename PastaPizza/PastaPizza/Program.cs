using PastaPizza.Deel1.Classes;
using PastaPizza.Deel1.Classes.Abstract;
using PastaPizza.Deel1.Enums;
using PastaPizza.Deel1.Factories;

internal class Program
{
    private static List<Bestelling> _bestellingen=new List<Bestelling>();
    private static int _counter = 0;
    private static void Main(string[] args)
    {
        bool repeat= true;
        while (repeat)
        {
            Bestelling? bestelling = CreateBestelling();
            if (bestelling != null)
            {
                _counter++;
                _bestellingen.Add(bestelling);
                Console.WriteLine();
                BestellingTonen(bestelling);
            }
            Console.WriteLine();
            Console.Write("Repeat ");
            repeat = JaNeeAnwoord();
        }
    }

    private static Bestelling? CreateBestelling()
    {
        Console.Write("Klant: 1 - Jan Janssen, 2 - Piet Peeters, 0 - Onbekende ");
        int klantId = IntAnwoord();
        BesteldGerecht? gerecht = GerechtLezen();
        Drank? drank = DrankLezen();
        Dessert? dessert = DessertLezen();

        if (gerecht == null && drank == null && dessert == null) return null;

        Console.Write("Aantal bestellingen: ");
        int aantal = IntAnwoord(1);
        return new Bestelling(klantId, gerecht, drank, dessert, aantal);
    }

    private static bool JaNeeAnwoord()
    {
        Console.Write("(J/N)?: ");
        string? input = Console.ReadLine();
        return !string.IsNullOrEmpty(input) && input.ToLower().StartsWith("j");
    }

    private static int IntAnwoord(int defaultValue=0)
    {
        Console.Write("===> ");
        string? input = Console.ReadLine();
        int result;
        if (int.TryParse(input, out result))
        {
            return result;
        }
        return defaultValue;
    }

    private static BesteldGerecht? GerechtLezen()
    {
        Console.WriteLine("Gerecht kiezen:");
        Console.WriteLine("\t1 - Pasta");
        Console.WriteLine("\t2 - Pizza");
        Console.WriteLine("\t0 - Geen gerecht");
        int gerechtNr = IntAnwoord();

        if (gerechtNr == 0) return null;

        Enum gerechtTypeEnum = PastaTypeEnum.Geen;
        if (gerechtNr == 1)
        {
            Console.WriteLine("Welk?");
            Console.WriteLine("\t1 - Spaghetti Bolognese");
            Console.WriteLine("\t2 - Spaghetti Carbonara");
            Console.WriteLine("\t3 - Lasagna");
            Console.WriteLine("\t0 - Geen gerecht");
            gerechtTypeEnum = (PastaTypeEnum)IntAnwoord();

            if ((PastaTypeEnum)gerechtTypeEnum == PastaTypeEnum.Geen) return null;
        }
        else if (gerechtNr == 2)
        {
            Console.WriteLine("Welk?");
            Console.WriteLine("\t1 - Margherita");
            Console.WriteLine("\t2 - Napoli");
            Console.WriteLine("\t0 - Geen gerecht");
            gerechtTypeEnum = (PizzaTypeEnum)IntAnwoord();

            if ((PizzaTypeEnum)gerechtTypeEnum == PizzaTypeEnum.Geen) return null;
        }

        Console.Write("Groot ");
        GrootteEnum grootteEnum= JaNeeAnwoord() ? GrootteEnum.Groot : GrootteEnum.Klein;

        Console.Write("Extra toevoegen ");
        List<ExtraEnum>? extrasEnumList= new List<ExtraEnum>();
        int extraNr = 0;
        if (JaNeeAnwoord())
        {
            do
            {
                Console.WriteLine("Kies nog:");
                Console.WriteLine("\t1 - Brood");
                Console.WriteLine("\t2 - Kaas");
                Console.WriteLine("\t3 - Look");
                Console.WriteLine("\t0 - Geen extra");
                extraNr = IntAnwoord();
                if (extraNr > 0)
                {
                    extrasEnumList.Add((ExtraEnum)extraNr);
                }
            }
            while (extraNr > 0);
        }

        switch (gerechtNr)
        {
            case 1: return GerechtFactory.CreateGerecht<Pasta>(gerechtTypeEnum, grootteEnum, extrasEnumList);
            case 2: return GerechtFactory.CreateGerecht<Pizza>(gerechtTypeEnum, grootteEnum, extrasEnumList);
            default: return null;
        }
    }

    private static Drank? DrankLezen()
    {
        Console.WriteLine("Drank kiezen:");
        Console.WriteLine("\t1 - Water");
        Console.WriteLine("\t2 - Limonade");
        Console.WriteLine("\t3 - Coca Cola");
        Console.WriteLine("\t4 - Koffie");
        Console.WriteLine("\t5 - Thee");
        Console.WriteLine("\t0 - Geen drank");
        int drankNr = IntAnwoord();

        if (drankNr == 0) return null;
        DrankEnum drankEnum = (DrankEnum)drankNr;
        switch (drankNr<4)
        {
            case true: return DrankFactory.CreateDrank<Frisdrank>(drankEnum);
            case false: return DrankFactory.CreateDrank<Warmedrank>(drankEnum);
        }
    }

    private static Dessert? DessertLezen()
    {
        Console.WriteLine("Dessert kiezen:");
        Console.WriteLine("\t1 - Tiramisu");
        Console.WriteLine("\t2 - Ijs");
        Console.WriteLine("\t3 - Cake");
        Console.WriteLine("\t0 - Geen dessert");
        int drankNr = IntAnwoord();

        if (drankNr == 0) return null;
        DessertEnum dessertEnum = (DessertEnum)drankNr;
        return new Dessert(dessertEnum);
    }

    private static void BestellingTonen(Bestelling bestelling)
    {
        Console.WriteLine($"Bestelling {_counter}");
        Console.WriteLine($"Klant: {bestelling.Klant.Naam}");
        if (bestelling.BesteldGerecht!=null)
        {
            Console.WriteLine($"Gerecht: {bestelling.BesteldGerecht}");
        }
        if (bestelling.Drank != null)
        {
            Console.WriteLine($"Drank: {bestelling.Drank}");
        }
        if (bestelling.Dessert != null)
        {
            Console.WriteLine($"Dessert: {bestelling.Dessert}");
        }
        Console.WriteLine($"Aantal: {bestelling.Aantal}");
        Console.WriteLine($"Bedrag van deze bestelling: {bestelling.Prijs:F2} euro");
        Console.WriteLine();
        Console.WriteLine("******************************,*******************");
    }
}