namespace Domain.Entities
{
    public class UpdateReservationResponse
    {
        public long BerFoglalasId { get; set; }
        public required string TeljesNev { get; set; }
        public required string Email { get; set; }
        public string Rendszam { get; set; } = string.Empty;
        public required string Marka { get; set; }
        public required string Modell { get; set; }
        public required DateOnly AtvetelDatuma { get; set; }
        public required DateOnly VisszaadasDatuma { get; set; }
        public required string AtvetHelyszine { get; set; }
    }
}
