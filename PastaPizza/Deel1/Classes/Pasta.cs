using PastaPizza.Deel1.Classes.Abstract;
using PastaPizza.Deel1.Data;
using PastaPizza.Deel1.Enums;
using System.ComponentModel.DataAnnotations;

namespace PastaPizza.Deel1.Classes
{
    public class Pasta : Gerecht
    {
        public string Omschrijving { get; private set; }
        public Pasta(Enum pastaType) : base(GerechtEnum.Pasta, pastaType) { }
        protected override void LezenGegevens()
        {
            base.LezenGegevens();
            Omschrijving = (PastaTypeEnum)GerechtType == PastaTypeEnum.Spaghetti_Bolognese
                ? PastaOmschrijving.SpaghettiBologneseOmschrijving
                : (PastaTypeEnum)GerechtType == PastaTypeEnum.Spaghetti_Carbonara
                    ? PastaOmschrijving.SpaghettiCarbonaraOmschrijving
                    : PastaOmschrijving.LasagneOmschrijving;
        }
        public override decimal BerekenBedrag()
        {
            return ((PastaTypeEnum)GerechtType == PastaTypeEnum.Spaghetti_Bolognese
                ? GerechtenPrijzen.SpaghettiBolognese
                : (PastaTypeEnum)GerechtType == PastaTypeEnum.Spaghetti_Bolognese
                    ? GerechtenPrijzen.SpaghettiCarbonara
                    : GerechtenPrijzen.Lasagne);
        }
        public override string ToString()
        {
            return $"{GerechtType.ToString().Replace("_", " ")} ({Prijs} euro) {Omschrijving}";
        }
    }
}
