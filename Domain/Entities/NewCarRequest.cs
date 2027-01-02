namespace Domain.Entities
{
    public class NewCarRequest
    {
        private int ar;
        private int teljesitmenyKw;
        private int teljesitmenyLe;
        private int kilometerOraAllas;
        private int hengerurtartalom;
        private int ajtokSzama;
        private int szallithatoSzemelyekSzama;

        public required string Rendszam { get; set; }
        public required string Marka { get; set; }
        public required string Modell { get; set; }
        public required string GyartasiEv { get; set; }
        public required int Ar
        {
            get { return ar; }
            set
            {
                if (value < 0) { ar = 0; }
                else { ar = value; }
            }
        }
        public required string MotorTipus { get; set; }
        public required int TeljesitmenyKw
        {
            get { return teljesitmenyKw; }
            set
            {
                if (value < 0) { teljesitmenyKw = 0; }
                else { teljesitmenyKw = value; }
            }
        }
        public required int TeljesitmenyLe
        {
            get { return teljesitmenyLe; }
            set
            {
                if (value < 0) { teljesitmenyLe = 0; }
                else { teljesitmenyLe = value; }
            }
        }
        public required int KilometerOraAllas
        {
            get { return kilometerOraAllas; }
            set
            {
                if (value < 0) { kilometerOraAllas = 0; }
                else { kilometerOraAllas = value; }
            }
        }
        public required string Uzemanyag { get; set; }
        public required string ValtoTipus { get; set; }
        public required DateOnly MuszakiVizsga { get; set; }
        public required string Szin { get; set; }
        public required int Hengerurtartalom
        {
            get { return hengerurtartalom; }
            set
            {
                if (value < 0) { hengerurtartalom = 0; }
                else { hengerurtartalom = value; }
            }
        }
        public required int AjtokSzama
        {
            get { return ajtokSzama; }
            set
            {
                if (value < 0) { ajtokSzama = 0; }
                else { ajtokSzama = value; }
            }
        }
        public required int SzallithatoSzemelyekSzama
        {
            get { return szallithatoSzemelyekSzama; }
            set
            {
                if (value < 0) { szallithatoSzemelyekSzama = 0; }
                else { szallithatoSzemelyekSzama = value; }
            }
        }
        public required string OkmanyokJellege { get; set; }
        public required string Leiras { get; set; }
        public required bool FuthetoUles { get; set; } = false;
        public required bool FuthetoKormany { get; set; } = false;
        public required bool ElektromosUlesAllitas { get; set; } = false;
        public required bool AllithatoKormany { get; set; } = false;
        public required bool KikapcsolhatoLegzsak { get; set; } = false;
        public required bool VezetoOldaliLegzsak { get; set; } = false;
        public required bool UtasoldaliLegzsak { get; set; } = false;
        public required bool OldalLegzsak { get; set; } = false;
        public required bool KozepsoKartamasz { get; set; } = false;
        public required bool DerekTamasz { get; set; } = false;
        public required bool IsofixRendszer { get; set; } = false;
        public required bool TolatoKamera { get; set; } = false;
        public required bool TolatoRadar { get; set; } = false;
        public required bool ElsoHatsoParkoloradar { get; set; } = false;
        public required bool Asr { get; set; } = false;
        public required bool Esp { get; set; } = false;
        public required bool Abs { get; set; } = false;
        public required bool VisszagurulasGatlo { get; set; } = false;
        public required bool Szervokormany { get; set; } = false;
        public required bool HoltterFigyelo { get; set; } = false;
        public required bool Tempomat { get; set; } = false;
        public required bool InditasGatlo { get; set; } = false;
        public required bool Riaszto { get; set; } = false;
        public required bool ElektromosAblak { get; set; } = false;
        public required bool FuthetoTukor { get; set; } = false;
        public required bool ToloTeto { get; set; } = false;
        public required bool EsoSzenzor { get; set; } = false;
        public required bool KonnyufemFelni { get; set; } = false;
        public required bool Gps { get; set; } = false;
        public required bool ErintoKijelzo { get; set; } = false;
        public required bool BluetotthosKihangosito { get; set; } = false;
        public required bool UsbCsatlakozo { get; set; } = false;
        public required bool VezetekNelkuliTelefonToltes { get; set; } = false;
        public required bool AfaVisszaigenyelheto { get; set; } = false;
        public required bool Garancialis { get; set; } = false;
    }
}
