namespace PastaPizza.Deel1.Data
{
    public static class KlantenGegevens
    {
        private static Dictionary<int, string>? _klantenDictionary;
        public static Dictionary<int, string> KlantenDictionary
        {
            get
            {
                if (_klantenDictionary == null)
                {
                    _klantenDictionary = new Dictionary<int, string>()
                    {
                        { 0, "Onbekende" },
                        { 1, "Jan Janssen" },
                        { 2, "Piet Peeters" }
                    };
                }
                return _klantenDictionary;
            }
        }

    }
}
