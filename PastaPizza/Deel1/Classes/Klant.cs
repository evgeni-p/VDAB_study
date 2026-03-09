using PastaPizza.Deel1.Data;

namespace PastaPizza.Deel1.Classes
{
    public class Klant
    {
        public int KlantID { get; set; }
        public string Naam { get; set; }

        public Klant(int klantID)
        {
            if (KlantenGegevens.KlantenDictionary.ContainsKey(klantID))
            {
                Naam = KlantenGegevens.KlantenDictionary[klantID];
                KlantID = klantID;
            }
            else
            {
                KlantID = 0;
                Naam = "Onbekende";
            }
        }
    }
}
