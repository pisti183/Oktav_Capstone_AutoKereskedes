namespace Domain.Entities
{
    public class NewCarRequest
    {
        public KerAutoTeljes Teljes { get; set; } = null!;
        public KerAutoFelszereltseg Felszereltseg { get; set; } = null!;
    }
}
