using Domain.Entities;

namespace Application.Services
{
    public interface IFelhasznaloKezelesService
    {
        public Task<bool> RegisterUserAsync(NewUserRequest request, CancellationToken cancellationToken);
        public Task<UserResponse> GetUserAccountByIdAsync(long userId, CancellationToken cancellationToken);
        public Task<IEnumerable<Felhasznalo>> GetAllUsersAsync(CancellationToken cancellationToken);
        public Task<UserResponse> UpdateUserAccountAsync(UserRequestForUpdate request, CancellationToken cancellationToken);
        public Task<FelhasznaloFoglalashoz> GetUserDataForReservationAsync(long userId, CancellationToken cancellationToken);
        public Task<bool> DeleteUserAccountAsync(long userId, CancellationToken cancellationToken);
    }
}
