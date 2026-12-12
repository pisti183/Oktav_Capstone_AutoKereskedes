namespace Domain.Entities
{
    public class BerFoglalas
    {
        private BerFoglalas() { }

        public long Id { get; set; }
        public long BerAutoId { get; set; }
        public BerAuto BerAuto { get; set; }
        public long FelhasznaloId { get; set; }
        public Felhasznalo Felhasznalo { get; set; }
        public  string TeljesNev { get; private set; } = string.Empty;
        public  string TelefonSzam { get; private set; } = string.Empty;
        public string Marka { get; private set; } = string.Empty;
        public string Modell { get; private set; } = string.Empty;
        public int BerlesNapiAra { get; private set; }
        public DateOnly AtvetelDatuma { get; set; }
        public DateOnly VisszaadasDatuma { get; set; }
        public string AtvetelHelyszine { get; set; }

        public BerFoglalas(BerAuto berAuto, Felhasznalo felhasznalo, DateOnly atvetelDatuma, DateOnly visszaadasDatuma, string atvetelHelyszine)
        {
            BerAuto = berAuto;
            BerAutoId = berAuto.Id;
            FelhasznaloId = felhasznalo.Id;
            Felhasznalo = felhasznalo;
            TeljesNev = $"{felhasznalo.VezetekNev} {felhasznalo.KeresztNev}";
            TelefonSzam = felhasznalo.Telefonszam;
            Marka = berAuto.Marka;
            Modell = berAuto.Modell;
            BerlesNapiAra = berAuto.BerlesNapiAra;
            AtvetelDatuma = atvetelDatuma;
            VisszaadasDatuma = visszaadasDatuma;
            AtvetelHelyszine = atvetelHelyszine;
        }
    }
}
