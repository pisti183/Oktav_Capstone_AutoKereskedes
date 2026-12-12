using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Auto_kereskedes.Controllers
{
    [ApiController]
    [Route("api/autoBerles")]
    public class AutoBerlesController(IAutoBerlesService autoBerlesService) : ControllerBase
    {
        [Authorize]
        [HttpGet("dates")]
        public async Task<ActionResult<Dictionary<DateOnly, DateOnly>>> GetReservedDates([FromQuery] long berAutoId, CancellationToken cancellationToken)
        {
            try
            {
                IEnumerable<FoglalasiIdoszak> result = await autoBerlesService.GetCarsReservationsByCarIdForCalendarFilterAsync(berAutoId, cancellationToken);

                return result switch
                {
                    _ when !result.Any() => NotFound(),
                    _ => Ok(result)
                };
            }
            catch (InvalidDataException invEx)
            {
                return BadRequest(invEx.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"Ismeretlen hiba a legfoglalt időszakok lekérdezése során: {ex.Message}");
            }
        }

        [Authorize]
        [HttpPost("reserve")]
        public async Task<ActionResult> ReserveCar([FromBody] BerFoglalas foglalas, CancellationToken cancellationToken)
        {
            try
            {
                bool isReserved = await autoBerlesService.ReserveCarAsync(foglalas, cancellationToken);

                return isReserved switch
                {
                    true => Ok("Az autó sikeresen lefoglalva!"),
                    false => BadRequest("Sikertelen foglalás, kérem vegye fel a kapcsolatot a kereskedéssel!"),
                };
            }
            catch (ArgumentException argEx)
            {
                return BadRequest($"Mezőkitöltési hiba: {argEx.Message}");
            }
            catch (InvalidDataException dataEx)
            {
                return BadRequest($"Dátumhiba: {dataEx.Message}");
            }
            catch (Exception ex)
            {
                return BadRequest($"Ismeretlen hiba a foglalás során: {ex.Message}");
            }

        }

        [Authorize]
        [HttpGet("reservationsByUser")]
        public async Task<ActionResult<IEnumerable<FelhasznaloFoglalasai>>> GetAllReservationsByUser(CancellationToken cancellationToken)
        {
            try
            {
                FelhasznaloAzonositashoz felhasznalo = new(User);

                IEnumerable<FelhasznaloFoglalasai> result = await autoBerlesService.GetCarsReservationsByUserIdAsync(felhasznalo.Id, cancellationToken);

                return result switch
                {
                    _ when !result.Any() => NotFound("A felhasználó számára nincs foglalás rögzítve!"),
                    _ => Ok(result)
                };

            }
            catch (InvalidDataException invEx)
            {
                return BadRequest(invEx.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"Ismeretlen hiba a foglalások lekérdezésében: {ex.Message}");
            }
        }

        [Authorize(Roles = "Adminisztrátor")]
        [HttpGet("allreservations")]
        public async Task<ActionResult<IEnumerable<FelhasznaloFoglalasai>>> GetAllReservations([FromQuery] CancellationToken cancellationToken)
        {
            try
            {
                IEnumerable<BerFoglalas> foglalasok = await autoBerlesService.GetCarsReservationsdAsync(cancellationToken);

                return Ok(foglalasok.Select(b => new
                {
                    b.Felhasznalo.VezetekNev,
                    b.Felhasznalo.KeresztNev,
                    b.Felhasznalo.Email,
                    b.Felhasznalo.Telefonszam,
                    Auto = $"{b.Marka} {b.Modell}",
                    b.AtvetelDatuma,
                    b.VisszaadasDatuma,
                    b.AtvetelHelyszine
                }).ToList());
            }
            catch (Exception ex)
            {
                return BadRequest($"Ismeretlen hiba az összes foglalás lekérdezése közben: {ex.Message}");
            }
        }

        [Authorize(Roles = "Adminisztrátor")]
        [HttpPost("addreservation")]
        public async Task<ActionResult<FelhasznaloFoglalasai>> AddNewReservation([FromBody] NewReservationRequest request, CancellationToken cancellationToken)
        {
            try
            {
                BerAuto auto = request.Auto;

                BerFoglalas foglalas = request.Foglalas;

                FelhasznaloAzonositashoz felhasznalo = new(User);

                FelhasznaloFoglalasai? result = await autoBerlesService.AddReservation(felhasznalo, auto, foglalas, cancellationToken);

                return result switch
                {
                    _ when result is null => Conflict("A foglalás rögzítése sikertelen!"),
                    _ => Ok(result)
                };
            }
            catch (InvalidDataException invEx)
            {
                return BadRequest(invEx.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"Ismeretlen hiba a foglalás létrehozása közben: {ex.Message}");
            }
        }

        [Authorize]
        [HttpGet("reservationForUpdate")]
        public async Task<ActionResult<BerFoglalas>> GetReservationForUpdate([FromQuery] long berFoglalasId, CancellationToken cancellationToken)
        {
            try
            {
                BerFoglalas result = await autoBerlesService.GetCarsReservationByReservationIdForUpdateAsync(berFoglalasId, cancellationToken);

                return result switch
                {
                    _ when result == null => NotFound("A foglalas nem található a rendszerben!"),
                    _ => Ok(result)
                };
            }
            catch (ArgumentException argEx)
            {
                return BadRequest(argEx.Message);
            }
            catch (InvalidDataException invEx)
            {
                return BadRequest(invEx.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"Ismeretlen hiba a foglalás lekérdezése során: {ex.Message}");
            }
        }

        [Authorize]
        [HttpPost("updateReservation")]
        public async Task<ActionResult<BerFoglalas>> UpdateReservation([FromBody] BerFoglalas berFoglalas, CancellationToken cancellation)
        {
            try
            {
                BerFoglalas result = await autoBerlesService.UpdateCarsReservationAsync(berFoglalas, cancellation);

                return result switch
                {
                    _ when result == null => NotFound("A foglalas módosítása sikertelen!"),
                    _ => Ok(result)
                };
            }
            catch (ArgumentException argEx)
            {
                return BadRequest($"{argEx.Message}");
            }
            catch (Exception ex)
            {
                return BadRequest($"Ismeretlen hiba a módosítás során: {ex.Message}");
            }
        }

        [Authorize]
        [HttpPost("deleteReservation")]
        public async Task<ActionResult> DeleteReservation([FromBody] long berFoglalasId, CancellationToken cancellation)
        {
            try
            {
                bool isDeleted = await autoBerlesService.DeleteCarsReservationAsync(berFoglalasId, cancellation);

                return isDeleted switch
                {
                    true => Ok("Az foglalás sikeresen törölve!"),
                    false => BadRequest("Sikertelen törlés, kérem vegy fel a kapcsolatot a kereskedéssel!"),
                };
            }
            catch (InvalidDataException dataEx)
            {
                return BadRequest(dataEx.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"Ismeretlen hiba a törlés során: {ex.Message}");
            }
        }
    }
}
