namespace Domain.Entities
{
    public class FelhasznaloFoglalasai
    {
        private FelhasznaloFoglalasai() {}

        public long BerFoglalasId { get; private set; }
        public required BerFoglalas BerFoglalas { get; set; }
        public string Auto { get; private set; } = string.Empty;
        public DateOnly AtvetelDatuma { get; private set; }
        public DateOnly VisszahozasDatuma { get; private set; }
        public string AtvetelHelyszine { get; private set; } = string.Empty;
         
        public FelhasznaloFoglalasai(BerFoglalas berFoglalas)
        {
            BerFoglalasId = berFoglalas.Id;
            BerFoglalas = berFoglalas;
            Auto = $"{berFoglalas.Marka} {berFoglalas.Modell}";
            AtvetelDatuma = berFoglalas.AtvetelDatuma;
            VisszahozasDatuma = berFoglalas.VisszaadasDatuma;
            AtvetelHelyszine = berFoglalas.AtvetelHelyszine;
        }
    }
}
