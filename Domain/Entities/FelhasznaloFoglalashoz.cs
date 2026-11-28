namespace Domain.Entities
{
    public class FelhasznaloFoglalashoz
    {
        private FelhasznaloFoglalashoz() { }

        public long FelhasznaloId { get; private set; }
        public required Felhasznalo Felhasznalo { get; set; }
        public string TeljesNev { get; private set; } = string.Empty;
        public string Telefonszam { get; private set; } = string.Empty;

        public FelhasznaloFoglalashoz(Felhasznalo felhasznalo)
        {
            FelhasznaloId = felhasznalo.Id;
            Felhasznalo = felhasznalo;
            TeljesNev = $"{felhasznalo.VezetekNev} {felhasznalo.KeresztNev}";
            Telefonszam = felhasznalo.Telefonszam;
        }
    }
}
