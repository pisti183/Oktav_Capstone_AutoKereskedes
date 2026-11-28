using Application.Repositries;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class AutoKereskedesRepository(ApplicationDbContext context) : IAutoKereskedesRepository
    {
        public async Task<IEnumerable<KerAutoTeljes>> GetAllKerAutoTeljesAsync(CancellationToken cancellationToken)
        {
            return await context.KerAutoTeljesek.ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<KerAutoTeljes>> GetKerAutoKartyaByFiltersAsync(Filter filter, CancellationToken cancellationToken)
        {
            return await context.KerAutoTeljesek
                .Where(k => (string.IsNullOrEmpty(filter.Marka) || k.Marka == filter.Marka) &&
                            (string.IsNullOrEmpty(filter.Tipus) || k.Modell == filter.Tipus) &&
                            (string.IsNullOrEmpty(filter.Uzemanyag) || k.Uzemanyag == filter.Uzemanyag) &&
                            (filter.MinAr == 0 || k.Ar >= filter.MinAr) &&
                            (filter.MaxAr == 0 || k.Ar <= filter.MaxAr) &&
                            (string.IsNullOrEmpty(filter.GyartasiEv) || k.GyartasiEv == filter.GyartasiEv))
                .ToListAsync(cancellationToken);
        }
    }
}
