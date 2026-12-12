namespace Domain.Entities
{
    public class NewReservationRequest
    {
        public BerAuto Auto { get; set; } = null!;
        public BerFoglalas Foglalas { get; set; } = null!;
    }
}
