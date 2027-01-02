using Application.Repositries;
using Application.Services;
using Domain.Entities;

namespace Infrastructure.Servicies
{
    public class AutoKereskedesService(IAutoKereskedesRepository autoKereskedesRepository) : IAutoKereskedesService
    {
        public async Task<IEnumerable<KartyaRequest>> GetTopFourCarsAsync(CancellationToken cancellationToken)
        {
            IEnumerable<KerAutoTeljes> autos = await autoKereskedesRepository.GetAllKerAutoTeljesAsync(cancellationToken);

            IEnumerable<KartyaRequest> kartyaRequst = autos.Select(auto => new KartyaRequest
            {
                Marka = auto.Marka,
                Tipus = auto.Modell,
                Ar = auto.Ar,
                KilometeroraAllas = auto.KilometerOraAllas,
                Evjarat = auto.GyartasiEv
            }).ToList()
            .OrderByDescending(k => k.Evjarat)
            .Take(4);

            return kartyaRequst;
        }

        public async Task<IEnumerable<KartyaRequest>> GetAutoCardsByFiltersAsync(Filter filter, CancellationToken cancellationToken)
        {
            if (filter == null) { throw new InvalidDataException("Érvénytelen szűrési feltétel"); }

            IEnumerable<KerAutoTeljes> autos = await autoKereskedesRepository.GetKerAutoKartyaByFiltersAsync(filter, cancellationToken);

            IEnumerable<KartyaRequest> kartyaRequst = autos.Select(auto => new KartyaRequest
            {
                Marka = auto.Marka,
                Tipus = auto.Modell,
                Ar = auto.Ar,
                KilometeroraAllas = auto.KilometerOraAllas,
                Evjarat = auto.GyartasiEv
            }).ToList();

            return kartyaRequst;
        }

        public async Task<IEnumerable<KartyaRequest>> GetAllAutoCardAsync(CancellationToken cancellationToken)
        {
            IEnumerable<KerAutoTeljes> autos = await autoKereskedesRepository.GetAllKerAutoTeljesAsync(cancellationToken);

            IEnumerable<KartyaRequest> kartyaRequst = autos.Select(auto => new KartyaRequest
            {
                Marka = auto.Marka,
                Tipus = auto.Modell,
                Ar = auto.Ar,
                KilometeroraAllas = auto.KilometerOraAllas,
                Evjarat = auto.GyartasiEv
            }).ToList();

            return kartyaRequst;
        }

        public async Task<KerAutoResponse> GetCompleteAutoInfoAsync(long kerAutoTeljesId, CancellationToken cancellationToken)
        {
            if (!long.TryParse(kerAutoTeljesId.ToString(), out long id)) { throw new InvalidDataException("Érvénytelen kártya adatok"); }
            
            KerAutoTeljes? auto = await autoKereskedesRepository.GetKerAutoTeljesByIdAsync(id, cancellationToken);

            if (auto != null) 
            {
                KerAutoResponse response = new KerAutoResponse
                {
                    KerAutoTeljesId = auto.Id,
                    KerAutoFelszereltsegId = auto.KerAutoFelszereltsegId,
                    Rendszam = auto.Rendszam,
                    Marka = auto.Marka,
                    Modell = auto.Modell,
                    GyartasiEv = auto.GyartasiEv,
                    Ar = auto.Ar,
                    MotorTipus = auto.MotorTipus,
                    TeljesitmenyKw = auto.TeljesitmenyKw,
                    TeljesitmenyLe = auto.TeljesitmenyLe,
                    KilometerOraAllas = auto.KilometerOraAllas,
                    Uzemanyag = auto.Uzemanyag,
                    ValtoTipus = auto.ValtoTipus,
                    MuszakiVizsga = auto.MuszakiVizsga,
                    Szin = auto.Szin,
                    Hengerurtartalom = auto.Hengerurtartalom,
                    AjtokSzama = auto.AjtokSzama,
                    SzallithatoSzemelyekSzama = auto.SzallithatoSzemelyekSzama,
                    OkmanyokJellege = auto.OkmanyokJellege,
                    Leiras = auto.Leiras,
                    FuthetoUles = auto.KerAutoFelszereltseg.FuthetoUles,
                    FuthetoKormany = auto.KerAutoFelszereltseg.FuthetoKormany,
                    ElektromosUlesAllitas = auto.KerAutoFelszereltseg.ElektromosUlesAllitas,
                    AllithatoKormany = auto.KerAutoFelszereltseg.AllithatoKormany,
                    KikapcsolhatoLegzsak = auto.KerAutoFelszereltseg.KikapcsolhatoLegzsak,
                    VezetoOldaliLegzsak = auto.KerAutoFelszereltseg.VezetoOldaliLegzsak,
                    UtasoldaliLegzsak = auto.KerAutoFelszereltseg.UtasoldaliLegzsak,
                    OldalLegzsak = auto.KerAutoFelszereltseg.OldalLegzsak,
                    KozepsoKartamasz = auto.KerAutoFelszereltseg.KozepsoKartamasz,
                    DerekTamasz = auto.KerAutoFelszereltseg.DerekTamasz,
                    IsofixRendszer = auto.KerAutoFelszereltseg.IsofixRendszer,
                    TolatoKamera = auto.KerAutoFelszereltseg.TolatoKamera,
                    TolatoRadar = auto.KerAutoFelszereltseg.TolatoRadar,
                    ElsoHatsoParkoloradar = auto.KerAutoFelszereltseg.ElsoHatsoParkoloradar,
                    Asr = auto.KerAutoFelszereltseg.Asr,
                    Esp = auto.KerAutoFelszereltseg.Esp,
                    Abs = auto.KerAutoFelszereltseg.Abs,
                    VisszagurulasGatlo = auto.KerAutoFelszereltseg.VisszagurulasGatlo,
                    Szervokormany = auto.KerAutoFelszereltseg.Szervokormany,
                    HoltterFigyelo = auto.KerAutoFelszereltseg.HoltterFigyelo,
                    Tempomat = auto.KerAutoFelszereltseg.Tempomat,
                    InditasGatlo = auto.KerAutoFelszereltseg.InditasGatlo,
                    Riaszto = auto.KerAutoFelszereltseg.Riaszto,
                    ElektromosAblak = auto.KerAutoFelszereltseg.ElektromosAblak,
                    FuthetoTukor = auto.KerAutoFelszereltseg.FuthetoTukor,
                    ToloTeto = auto.KerAutoFelszereltseg.ToloTeto,
                    EsoSzenzor = auto.KerAutoFelszereltseg.EsoSzenzor,
                    KonnyufemFelni = auto.KerAutoFelszereltseg.KonnyufemFelni,
                    Gps = auto.KerAutoFelszereltseg.Gps,
                    ErintoKijelzo = auto.KerAutoFelszereltseg.ErintoKijelzo,
                    BluetotthosKihangosito = auto.KerAutoFelszereltseg.BluetotthosKihangosito,
                    UsbCsatlakozo = auto.KerAutoFelszereltseg.UsbCsatlakozo,
                    VezetekNelkuliTelefonToltes = auto.KerAutoFelszereltseg.VezetekNelkuliTelefonToltes,
                    AfaVisszaigenyelheto = auto.KerAutoFelszereltseg.AfaVisszaigenyelheto,
                    Garancialis = auto.KerAutoFelszereltseg.Garancialis
                };

                return response;
            }

            throw new InvalidDataException("A keresett autó adatlapja nem elérhető!");
        }

        public async Task<KerAutoTeljes?> AddCarAsync(NewCarRequest request, CancellationToken cancellationToken)
        {
            if (request == null) { throw new InvalidDataException("Érvénytelen jármű adatok jármű létrehozáshoz!"); }

            return await autoKereskedesRepository.AddCarAsync(request, cancellationToken);
        }

        public async Task<KerAutoFelszereltseg?> AddEquipmentAsync(KerAutoFelszereltseg felszereltseg, CancellationToken cancellationToken)
        {
            if (felszereltseg == null) { throw new InvalidDataException("Érvénytelen jármű adatok a felszereltséghez!"); }

            return await autoKereskedesRepository.AddEquipmentAsync(felszereltseg, cancellationToken);
        }

        public async Task<bool> DeleteCarAsync(long kerAutoTeljesId, CancellationToken cancellationToken)
        {
            if (!long.TryParse(kerAutoTeljesId.ToString(), out long id)) { throw new InvalidDataException("Érvénytelen jármű adatok a törléshez!"); }

            return await autoKereskedesRepository.DeleteCarAsync(id, cancellationToken);
        }
    }
}
