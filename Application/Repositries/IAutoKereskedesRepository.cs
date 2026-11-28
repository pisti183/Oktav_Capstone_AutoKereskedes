using Domain.Entities;

namespace Application.Repositries
{
    public interface IAutoKereskedesRepository
    {
        public Task<IEnumerable<KerAutoTeljes>> GetAllKerAutoTeljesAsync(CancellationToken cancellationToken);
        public Task<IEnumerable<KerAutoTeljes>> GetKerAutoKartyaByFiltersAsync(Filter filter, CancellationToken cancellationToken);
    }
}
