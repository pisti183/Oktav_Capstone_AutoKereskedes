using Application.Repositries;
using Application.Services;
using Domain.Entities;
using System.Security.Cryptography;

namespace Infrastructure.Servicies
{
    public class FelhasznaloKezelesService(IFelhasznaloKezelesRepository felhasznaloKezelesRepository) : IFelhasznaloKezelesService
    {
        public async Task<bool> RegisterUserAsync(NewUserRequest request, CancellationToken cancellationToken)
        {
            if (request != null)
            {
                bool aktiv = await felhasznaloKezelesRepository.GetActiveUserAsync(request.Email, cancellationToken);

                if (!aktiv)
                {
                    Felhasznalo? regisztraltFelhasznalo = await felhasznaloKezelesRepository.RegisterUserAsync(request, cancellationToken);
                    if (regisztraltFelhasznalo == null) { throw new ArgumentException("Felhasználó regisztrálása sikertelen!"); }
                    return true;
                }

                throw new ArgumentException("A megadott email címmel már létezik felhasználó!");
            }

            throw new InvalidDataException("Érvénytelen felhasználói adatok!");
        }

        public async Task<UserResponse> GetUserAccountByIdAsync(long userId, CancellationToken cancellationToken)
        {
            if (long.TryParse(userId.ToString(), out long id))
            {
                Felhasznalo? felhasznalo = await felhasznaloKezelesRepository.GetUserAccountAsync(id, cancellationToken);
                if (felhasznalo != null)
                {
                    UserResponse response = new UserResponse
                    {
                        VezetekNev = felhasznalo.VezetekNev,
                        KeresztNev = felhasznalo.KeresztNev,
                        Email = felhasznalo.Email,
                        Telefonszam = felhasznalo.Telefonszam,
                        JogosultsagiCsoport = felhasznalo.JogosultsagiCsoport
                    };
                    return response;
                }

                throw new ArgumentException("Felhasználói fiók lekérdezése sikertelen!");
            }

            throw new InvalidDataException("Érvénytelen azonosító!");
        }

        public async Task<IEnumerable<Felhasznalo>> GetAllUsersAsync(CancellationToken cancellationToken)
        {
            return await felhasznaloKezelesRepository.GetAllUsersAsync(cancellationToken);
        }

        public async Task<UserResponse> UpdateUserAccountAsync(UserRequestForUpdate request, CancellationToken cancellationToken)
        {
            if (request != null)
            {
                Felhasznalo? felhasznalo = await felhasznaloKezelesRepository.GetUserAccountAsync(request.FelhasznaloId, cancellationToken);
                if (felhasznalo != null)
                {
                    bool aktiv = await felhasznaloKezelesRepository.GetActiveUserAsync(felhasznalo.Email, cancellationToken);
                    if (aktiv)
                    {
                        felhasznalo.VezetekNev = !string.IsNullOrEmpty(request.VezetekNev) ? request.VezetekNev : felhasznalo.VezetekNev;
                        felhasznalo.KeresztNev = !string.IsNullOrEmpty(request.KeresztNev) ? request.KeresztNev : felhasznalo.KeresztNev;
                        felhasznalo.Email = !string.IsNullOrEmpty(request.Email) ? request.Email : felhasznalo.Email;
                        felhasznalo.Telefonszam = !string.IsNullOrEmpty(request.Telefonszam) ? request.Telefonszam : felhasznalo.Telefonszam;
                        felhasznalo.Jelszo = !string.IsNullOrEmpty(request.Jelszo) ? request.Jelszo : felhasznalo.Jelszo;
                        felhasznalo.JogosultsagiCsoport = !string.IsNullOrEmpty(request.JogosultsagiCsoport) ? request.JogosultsagiCsoport : felhasznalo.JogosultsagiCsoport;

                        Felhasznalo? modositottFelhasznalo = await felhasznaloKezelesRepository.UpdateUserAccountAsync(felhasznalo, cancellationToken);
                        if (modositottFelhasznalo != null)
                        {
                            UserResponse response = new UserResponse
                            {
                                VezetekNev = modositottFelhasznalo.VezetekNev,
                                KeresztNev = modositottFelhasznalo.KeresztNev,
                                Email = modositottFelhasznalo.Email,
                                Telefonszam = modositottFelhasznalo.Telefonszam,
                                JogosultsagiCsoport = modositottFelhasznalo.JogosultsagiCsoport
                            };
                            return response;
                        }

                        throw new ArgumentException("A módosítás sikertelen!");
                    }

                    throw new ArgumentException("A felhasználó már törlésre került!");
                }

                throw new ArgumentException("A felhasználó nem létezik!");
            }

            throw new InvalidDataException("A módosítási kérés érvénytelen!");
        }

        public async Task<FelhasznaloFoglalashoz> GetUserDataForReservationAsync(long userId, CancellationToken cancellationToken)
        {
            if (long.TryParse(userId.ToString(), out long id))
            {
                Felhasznalo? felhasznalo = await felhasznaloKezelesRepository.GetUserAccountAsync(id, cancellationToken);
                if (felhasznalo != null)
                {
                    FelhasznaloFoglalashoz felhFoglalashoz = new FelhasznaloFoglalashoz(felhasznalo);
                    return felhFoglalashoz;
                }

                throw new ArgumentException("Felhasználói fiók lekérdezése sikertelen!");
            }

            throw new InvalidDataException("Érvénytelen azonosító!");
        }

        public async Task<bool> DeleteUserAccountAsync(long userId, CancellationToken cancellationToken)
        {
            if (long.TryParse(userId.ToString(), out long id))
            {
                return await felhasznaloKezelesRepository.DeleteUserAccountAsync(id, cancellationToken);
            }

            throw new InvalidDataException("Érvénytelen azonosító!");
        }
    }
}
