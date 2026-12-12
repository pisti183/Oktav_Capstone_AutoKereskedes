using Application.Repositries;
using Application.Services;
using Domain.Entities;

namespace Infrastructure.Servicies
{
    public class AutoBerlesService(IAutoBerlesRepository autoBerlesRepository, IFelhasznaloKezelesRepository felhasznaloKezelesRepository) : IAutoBerlesService
    {
        public async Task<IEnumerable<FoglalasiIdoszak>> GetCarsReservationsByCarIdForCalendarFilterAsync(long berAutoId, CancellationToken cancellationToken)
        {
            if (long.TryParse(berAutoId.ToString(), out long id))
            {
                IEnumerable<BerFoglalas> foglalasok = await autoBerlesRepository.GetReservationByCarIdAsync(id, cancellationToken);

                List<FoglalasiIdoszak> dates = new List<FoglalasiIdoszak>();

                if (foglalasok.Any())
                {
                    foreach (BerFoglalas foglalas in foglalasok)
                    {
                        dates.Add(new FoglalasiIdoszak { IdoszakKezdete = foglalas.AtvetelDatuma, IdoszakVege = foglalas.VisszaadasDatuma });
                    }
                }

                return dates;
            }

            throw new InvalidDataException("Érvénytelen azonosító!");
        }

        public async Task<bool> ReserveCarAsync(BerFoglalas berFoglalas, CancellationToken cancellationToken)
        {
            if (berFoglalas.VisszaadasDatuma <= berFoglalas.AtvetelDatuma || berFoglalas == null)
            {
                throw new ArgumentException("Hibás foglalás, kérem ellenőrizze a kitöltött mezőket és dátumokat, a visszahozás dátuma legalább 1 nappal meg kell haladja az átvétel dátumát!");
            }

            IEnumerable<FoglalasiIdoszak> dates = await GetCarsReservationsByCarIdForCalendarFilterAsync(berFoglalas.BerAutoId, cancellationToken);

            if (dates.Any())
            {
                DateOnly ujFoglalasKezdete = berFoglalas.AtvetelDatuma;
                DateOnly ujFoglalasVege = berFoglalas.VisszaadasDatuma;

                foreach (var date in dates)
                {
                    if (ujFoglalasKezdete <= date.IdoszakVege && date.IdoszakKezdete <= ujFoglalasVege)
                    {
                        throw new InvalidDataException("A foglalás sikertelen, a megadott időszakra már van érvényes foglalás a kiválasztott gépjárműre");
                    }
                }
            }

            BerFoglalas? foglalas = await autoBerlesRepository.ReserveCarAsync(berFoglalas, cancellationToken);

            if (foglalas == null) { return false; }

            return true;
        }

        public async Task<IEnumerable<FelhasznaloFoglalasai>> GetCarsReservationsByUserIdAsync(long userId, CancellationToken cancellationToken)
        {
            if (long.TryParse(userId.ToString(), out long id))
            {
                IEnumerable<BerFoglalas> foglalasok = await autoBerlesRepository.GetReservationsByUserIdAsync(id, cancellationToken);

                IEnumerable<FelhasznaloFoglalasai> felhasznaloFoglalasai = foglalasok.Any() ? foglalasok.Select(f => new FelhasznaloFoglalasai(f) { BerFoglalas = f }).ToList()
                    : new List<FelhasznaloFoglalasai>();

                return felhasznaloFoglalasai;
            }

            throw new InvalidDataException("Érvénytelen azonosító!");
        }

        public async Task<IEnumerable<BerFoglalas>> GetCarsReservationsdAsync(CancellationToken cancellationToken)
        {
            return await autoBerlesRepository.GetAllReservationsAsync(cancellationToken);            
        }

        public async Task<FelhasznaloFoglalasai> AddReservation(FelhasznaloAzonositashoz felhasznalo, BerAuto auto, BerFoglalas foglalas, CancellationToken cancellationToken)
        {
            if (felhasznalo != null && auto != null && foglalas != null)
            {
                Felhasznalo? user = await felhasznaloKezelesRepository.GetUserAccountAsync(felhasznalo.Id, cancellationToken);

                BerAuto? car = await autoBerlesRepository.GetCarById(auto.Id, cancellationToken);

                if (user != null && car != null)
                {
                    BerFoglalas ujFoglalas = new BerFoglalas(car, user, foglalas.AtvetelDatuma, foglalas.VisszaadasDatuma, foglalas.AtvetelHelyszine);

                    bool berFoglalas = await autoBerlesRepository.IsReservationExist(ujFoglalas, cancellationToken);

                    if (!berFoglalas)
                    {
                        FelhasznaloFoglalasai? result =  await autoBerlesRepository.AddReservation(ujFoglalas, cancellationToken);

                        if (result != null) { return result; }
                    }
                }

                throw new ArgumentException("A foglaláshoz szükséges adatok nem egyeznek vagy a foglalás már létezik!");
            }

            throw new InvalidDataException("Érvénytelen azonosító!");
        }

        public async Task<BerFoglalas> GetCarsReservationByReservationIdForUpdateAsync(long berFoglalasId, CancellationToken cancellationToken)
        {
            if (long.TryParse(berFoglalasId.ToString(), out long id))
            {
                BerFoglalas? foglalas = await autoBerlesRepository.GetReservationByReservationIdAsync(id, cancellationToken);

                foglalas = foglalas ?? throw new ArgumentException("Foglalás lekérdezése sikertelen!");

                return foglalas;
            }

            throw new InvalidDataException("Érvénytelen azonosító!");
        }

        public async Task<BerFoglalas> UpdateCarsReservationAsync(BerFoglalas berFoglalas, CancellationToken cancellationToken)
        {
            if (berFoglalas == null) { throw new ArgumentException("Érvénytelen foglalás!"); }

            return await autoBerlesRepository.UpdateReservationAsync(berFoglalas, cancellationToken);
        }

        public async Task<bool> DeleteCarsReservationAsync(long berFoglalasId, CancellationToken cancellationToken)
        {
            if (long.TryParse(berFoglalasId.ToString(), out long id))
            {
                bool exist = await autoBerlesRepository.GetReservationIdExistAsync(id, cancellationToken);

                if (!exist) { throw new ArgumentException("A foglalás nem létezik!"); }

                return await autoBerlesRepository.DeleteReservationAsync(id, cancellationToken);
            }

            throw new InvalidDataException("Érvénytelen azonosító!");
        }
    }
}
