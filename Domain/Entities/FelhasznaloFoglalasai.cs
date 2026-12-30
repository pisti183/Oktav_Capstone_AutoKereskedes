namespace Domain.Entities
{
    public class FelhasznaloFoglalasai
    {
        private FelhasznaloFoglalasai() {}

        public string Auto { get; set; } = string.Empty;
        public DateOnly AtvetelDatuma { get; private set; }
        public DateOnly VisszahozasDatuma { get; private set; }
        public string AtvetelHelyszine { get; private set; } = string.Empty;
         
        public FelhasznaloFoglalasai(BerFoglalas berFoglalas)
        {
            Auto = berFoglalas.BerAuto != null ? $"{berFoglalas.BerAuto.Marka} {berFoglalas.BerAuto.Modell}" : string.Empty;
            AtvetelDatuma = berFoglalas.AtvetelDatuma;
            VisszahozasDatuma = berFoglalas.VisszaadasDatuma;
            AtvetelHelyszine = berFoglalas.AtvetelHelyszine;
        }
    }
}
