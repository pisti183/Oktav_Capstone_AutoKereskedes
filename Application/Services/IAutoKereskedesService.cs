using Domain.Entities;

namespace Application.Services
{
    public interface IAutoKereskedesService
    {
        public Task<IEnumerable<KartyaRequest>> GetAutoCardsByFiltersAsync(Filter filter, CancellationToken cancellationToken);
        public Task<IEnumerable<KartyaRequest>> GetAllAutoCardAsync(CancellationToken cancellationToken);
        public Task<Dictionary<KerAutoTeljes, KerAutoFelszereltseg>> GetCompleteAutoInfoAsync(KartyaRequest kartya, CancellationToken cancellationToken);
        public Task<KerAutoTeljes?> AddCar(KerAutoTeljes teljes, CancellationToken cancellationToken);
        public Task<KerAutoFelszereltseg?> AddEquipment(KerAutoFelszereltseg felszereltseg, CancellationToken cancellationToken);
        public Task<bool> DeleteCar(KerAutoTeljes teljes, CancellationToken cancellationToken);
    }
}
