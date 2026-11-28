using Domain.Entities;

namespace Application.Services
{
    public interface IAutoKereskedesService
    {
        public Task<IEnumerable<KartyaRequest>> GetAutoCardsByFiltersAsync(Filter filter, CancellationToken cancellationToken);
        public Task<IEnumerable<KartyaRequest>> GetAllAutoCardAsync(CancellationToken cancellationToken);
        public Task<Dictionary<KerAutoTeljes, KerAutoFelszereltseg>> GetCompleteAutoInfoAsync(KartyaRequest kartya, CancellationToken cancellationToken);
    }
}
