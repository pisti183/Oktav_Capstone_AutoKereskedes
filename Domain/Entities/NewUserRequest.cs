namespace Domain.Entities
{
    public class NewUserRequest
    {
        public required string VezetekNev { get; set; }
        public required string KeresztNev { get; set; }
        public required string Email { get; set; }
        public required string Telefonszam { get; set; }
        public required string Jelszo { get; set; }
        public string JogosultsagiCsoport { get; set; } = "Felhasználó";
    }
}
