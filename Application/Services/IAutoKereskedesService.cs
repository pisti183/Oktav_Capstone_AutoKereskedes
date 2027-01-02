using Domain.Entities;

namespace Application.Services
{
    public interface IAutoKereskedesService
    {
        public Task<IEnumerable<KartyaRequest>> GetTopFourCarsAsync(CancellationToken cancellationToken);
        public Task<IEnumerable<KartyaRequest>> GetAutoCardsByFiltersAsync(Filter filter, CancellationToken cancellationToken);
        public Task<IEnumerable<KartyaRequest>> GetAllAutoCardAsync(CancellationToken cancellationToken);
        public Task<KerAutoResponse> GetCompleteAutoInfoAsync(long kerAutoTeljesId, CancellationToken cancellationToken);
        public Task<KerAutoTeljes?> AddCarAsync(NewCarRequest request, CancellationToken cancellationToken);
        public Task<KerAutoFelszereltseg?> AddEquipmentAsync(KerAutoFelszereltseg felszereltseg, CancellationToken cancellationToken);
        public Task<bool> DeleteCarAsync(long kerAutoTeljesId, CancellationToken cancellationToken);
    }
}
