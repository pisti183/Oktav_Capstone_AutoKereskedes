using Domain.Entities;

namespace Application.Repositries
{
    public interface IAutoBerlesRepository
    {
        public Task<IEnumerable<BerFoglalas>> GetReservationByCarIdAsync(long berAutoId, CancellationToken cancellationToken);
        public Task<BerFoglalas?> ReserveCarAsync(BerFoglalas berFoglalas, CancellationToken cancellationToken);
        public Task<IEnumerable<BerFoglalas>> GetReservationsByUserIdAsync(long userId, CancellationToken cancellationToken);
        public Task<IEnumerable<BerFoglalas>> GetAllReservationsAsync(CancellationToken cancellationToken);
        public Task<BerFoglalas?> GetReservationByReservationIdAsync(long berFoglalasId, CancellationToken cancellationToken);
        public Task<BerFoglalas> UpdateReservationAsync(BerFoglalas berFoglalas, CancellationToken cancellationToken);
        public Task<bool> GetReservationIdExistAsync(long berFoglalasId, CancellationToken cancellationToken);
        public Task<bool> DeleteReservationAsync(long berFoglalasId, CancellationToken cancellationToken);
    }
}
