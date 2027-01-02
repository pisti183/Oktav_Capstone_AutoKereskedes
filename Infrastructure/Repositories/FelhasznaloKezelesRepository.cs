using Application.Repositries;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class FelhasznaloKezelesRepository(ApplicationDbContext dbContext, IPasswordHasher<Felhasznalo> passwordHasher) : IFelhasznaloKezelesRepository
    {
        public async Task<bool> GetActiveUserAsync(string felhasznaloEmail, CancellationToken cancellationToken)
        {
            bool letezikEmail = await dbContext.Felhasznalok.AnyAsync(f => f.Email == felhasznaloEmail, cancellationToken);

            if (letezikEmail)
            {
                bool aktiv = await dbContext.Felhasznalok.Where(f => f.Email == felhasznaloEmail).Select(f => f.Torles).FirstAsync(cancellationToken) != null ? false : true;
                return aktiv;
            }

            return false;
        }

        public async Task<Felhasznalo?> RegisterUserAsync(NewUserRequest request, CancellationToken cancellationToken)
        {
            Felhasznalo felhasznalo = new Felhasznalo
            {
                VezetekNev = request.VezetekNev,
                KeresztNev = request.KeresztNev,
                Email = request.Email,
                Telefonszam = request.Telefonszam,
                Jelszo = request.Jelszo,
                JogosultsagiCsoport = !string.IsNullOrEmpty(request.JogosultsagiCsoport) ? "Adminisztrátor" : "Felhasználó",
            };

            felhasznalo.Jelszo = passwordHasher.HashPassword(felhasznalo, felhasznalo.Jelszo);

            await dbContext.Felhasznalok.AddAsync(felhasznalo, cancellationToken);
            await dbContext.SaveChangesAsync();

            return felhasznalo;
        }

        public async Task<Felhasznalo?> GetUserAccountAsync(long userId, CancellationToken cancellationToken)
        {
            return await dbContext.Felhasznalok.Where(f => f.Id == userId).SingleOrDefaultAsync(cancellationToken);
        }

        public async Task<IEnumerable<Felhasznalo>> GetAllUsersAsync(CancellationToken cancellationToken)
        {
            return await dbContext.Felhasznalok.ToListAsync(cancellationToken);
        }

        public async Task<Felhasznalo?> GetUserAccountByNameAndEmailAsync(string name, string email, CancellationToken cancellationToken)
        {
            return await dbContext.Felhasznalok
                .Where(f => f.VezetekNev == name.Split(" ").ToArray()[0] && f.KeresztNev == name.Split(" ").ToArray()[1] && f.Email == email)
                .SingleOrDefaultAsync(cancellationToken);
        }

        public async Task<Felhasznalo?> GetUserAccountByEmailAsync(string email, CancellationToken cancellationToken)
        {
            return await dbContext.Felhasznalok.Where(f => f.Email == email).SingleOrDefaultAsync(cancellationToken);
        }

        public async Task<Felhasznalo?> UpdateUserAccountAsync(Felhasznalo felhasznalo, CancellationToken cancellationToken)
        {
            felhasznalo.Jelszo = passwordHasher.HashPassword(felhasznalo, felhasznalo.Jelszo);
            dbContext.Felhasznalok.Update(felhasznalo);
            await dbContext.SaveChangesAsync(cancellationToken);
            Felhasznalo? modositottFelhasznalo = await dbContext.Felhasznalok.Where(f => f.Id == felhasznalo.Id).SingleOrDefaultAsync(cancellationToken);

            if (felhasznalo.Equals(modositottFelhasznalo)) { return modositottFelhasznalo; }

            throw new ArgumentException("Sikertelen módosítás a felhasználó adataiban!");
        }

        public async Task<bool> DeleteUserAccountAsync(long userId, CancellationToken cancellationToken)
        {
            Felhasznalo? felhasznalo = await dbContext.Felhasznalok.FirstOrDefaultAsync(f => f.Id == userId, cancellationToken);
            if (felhasznalo != null)
            {
                felhasznalo.Torles = DateTime.Now;
                dbContext.Felhasznalok.Update(felhasznalo);
                await dbContext.SaveChangesAsync(cancellationToken);

                if (dbContext.Felhasznalok.Where(b => b.Id == userId).Select(b => b.Torles) != null) { return true; }

                return false;
            }

            throw new InvalidDataException("A felhasználó nem létezik!");
        }
    }
}
