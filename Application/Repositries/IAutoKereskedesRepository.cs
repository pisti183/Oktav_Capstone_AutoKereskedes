using Domain.Entities;

namespace Application.Repositries
{
    public interface IAutoKereskedesRepository
    {
        public Task<IEnumerable<KerAutoTeljes>> GetAllKerAutoTeljesAsync(CancellationToken cancellationToken);
        public Task<IEnumerable<KerAutoTeljes>> GetKerAutoKartyaByFiltersAsync(Filter filter, CancellationToken cancellationToken);
        public Task<KerAutoTeljes> AddCar(KerAutoTeljes teljes, CancellationToken cancellationToken);
        public Task<KerAutoFelszereltseg> AddEquipment(KerAutoFelszereltseg felszereltseg, CancellationToken cancellationToken);
        public Task<bool> DeleteCar(KerAutoTeljes teljes, CancellationToken cancellationToken);
    }
}
