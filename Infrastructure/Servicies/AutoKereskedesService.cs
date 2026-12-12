using Application.Repositries;
using Application.Services;
using Domain.Entities;

namespace Infrastructure.Servicies
{
    public class AutoKereskedesService(IAutoKereskedesRepository autoKereskedesRepository) : IAutoKereskedesService
    {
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

        public async Task<Dictionary<KerAutoTeljes, KerAutoFelszereltseg>> GetCompleteAutoInfoAsync(KartyaRequest kartya, CancellationToken cancellationToken)
        {
            if (kartya == null) { throw new InvalidDataException("Érvénytelen kártya adatok"); }
            
            IEnumerable<KerAutoTeljes> autos = await autoKereskedesRepository.GetKerAutoKartyaByFiltersAsync(new Filter
            {
                Marka = kartya.Marka,
                Tipus = kartya.Tipus,
                GyartasiEv = kartya.Evjarat
            }, cancellationToken);

            Dictionary<KerAutoTeljes, KerAutoFelszereltseg> completeInfo = new Dictionary<KerAutoTeljes, KerAutoFelszereltseg>();
            foreach (var auto in autos)
            {
                completeInfo.Add(auto, auto.KerAutoFelszereltseg);
            }
            return completeInfo;
        }

        public async Task<KerAutoTeljes?> AddCar(KerAutoTeljes teljes, CancellationToken cancellationToken)
        {
            if (teljes == null) { throw new InvalidDataException("Érvénytelen jármű adatok jármű létrehozáshoz!"); }

            return await autoKereskedesRepository.AddCar(teljes, cancellationToken);
        }

        public async Task<KerAutoFelszereltseg?> AddEquipment(KerAutoFelszereltseg felszereltseg, CancellationToken cancellationToken)
        {
            if (felszereltseg == null) { throw new InvalidDataException("Érvénytelen jármű adatok a felszereltséghez!"); }

            return await autoKereskedesRepository.AddEquipment(felszereltseg, cancellationToken);
        }

        public async Task<bool> DeleteCar(KerAutoTeljes teljes, CancellationToken cancellationToken)
        {
            if (teljes == null) { throw new InvalidDataException("Érvénytelen jármű adatok a törléshez!"); }

            return await autoKereskedesRepository.DeleteCar(teljes, cancellationToken);
        }
    }
}
