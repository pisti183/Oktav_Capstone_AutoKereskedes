namespace Domain.Entities
{
    public class UserRequestForUpdate
    {
        public long FelhasznaloId { get; set; } = -1;
        public string VezetekNev { get; set; } = string.Empty;
        public string KeresztNev { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefonszam { get; set; } = string.Empty;
        public string Jelszo { get; set; } = string.Empty;
        public string JogosultsagiCsoport { get; set; } = string.Empty;
    }
}
