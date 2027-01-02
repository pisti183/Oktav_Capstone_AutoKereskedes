using Application.Repositries;
using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Servicies
{
    public class AuthService(IFelhasznaloKezelesRepository felhasznaloKezelesRepository, IPasswordHasher<Felhasznalo> passwordHasher) : IAuthService
    {
        public async Task<Felhasznalo?> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
        {
            // Find user by username
            Felhasznalo? user = await felhasznaloKezelesRepository.GetUserAccountByEmailAsync(request.Email, cancellationToken);
            bool aktiv = await felhasznaloKezelesRepository.GetActiveUserAsync(request.Email, cancellationToken);
            if (user is null || !aktiv)
            {
                return null;
            }

            // Verify password using ASP.NET Core Identity's PasswordHasher
            if (passwordHasher.VerifyHashedPassword(user, user.Jelszo, request.Password) == PasswordVerificationResult.Failed)
            {
                throw new ArgumentException("Email vagy jelszó nem megfelelő!");
            }

            return user;
        }
    }
}
