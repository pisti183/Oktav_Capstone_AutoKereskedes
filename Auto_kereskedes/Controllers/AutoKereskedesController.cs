using Application.Services;
using Azure;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Auto_kereskedes.Controllers
{
    [ApiController]
    [Route("api/autoKereskedes")]
    public class AutoKereskedesController(IAutoKereskedesService autoKereskedesService) : ControllerBase
    {
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<KartyaRequest>>> FilterForTopFour([FromQuery] Filter filter, CancellationToken cancellationToken)
        {
            try
            {
                IEnumerable<KartyaRequest> resultAll = await autoKereskedesService.GetAutoCardsByFiltersAsync(filter, cancellationToken);

                IEnumerable<KartyaRequest> result = resultAll.OrderByDescending(x => x.Evjarat).Take(4);

                return result switch
                {
                    _ when !result.Any() => NotFound("Nem található autó a kereskedésben!"),
                    _ => Ok(result)
                };
            }
            catch (InvalidDataException invEx)
            {
                return BadRequest(invEx.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"Ismeretlen hiba a 4 legfiatalabb jármű lekérdezésében: {ex.Message}");
            }
        }

        [AllowAnonymous]
        [HttpGet("filters/all")]
        public async Task<ActionResult<IEnumerable<KartyaRequest>>> FilterForAll([FromQuery] CancellationToken cancellationToken)
        {
            IEnumerable<KartyaRequest> resultAll = await autoKereskedesService.GetAllAutoCardAsync(cancellationToken);

            return resultAll switch
            {
                _ when !resultAll.Any() => NotFound("Nem található ilyen autó a kereskedésben!"),
                _ => Ok(resultAll)
            };
        }

        [AllowAnonymous]
        [HttpGet("complete")]
        public async Task<IActionResult> GetCompleteAutoInfo([FromQuery] KartyaRequest kartya, CancellationToken cancellationToken)
        {
            try
            {
                Dictionary<KerAutoTeljes, KerAutoFelszereltseg> result = await autoKereskedesService.GetCompleteAutoInfoAsync(kartya, cancellationToken);

                //var response = result.Select(r => new
                //{
                //    Marka = r.Key.Marka,
                //    Modell = r.Key.Modell,
                //    GyartasiEv = r.Key.GyartasiEv,
                //    Ar = r.Key.Ar,
                //    MotorTipus = r.Key.MotorTipus,
                //    TeljesitmenyKw = r.Key.TeljesitmenyKw,
                //    TeljesitmenyLe = r.Key.TeljesitmenyLe,
                //    KilometerOraAllas = r.Key.KilometerOraAllas,
                //    Uzemanyag = r.Key.Uzemanyag,
                //    ValtoTipus = r.Key.ValtoTipus,
                //    MuszakiVizsga = r.Key.MuszakiVizsga,
                //    Szin = r.Key.Szin,
                //    Hengerurtartalom = r.Key.Hengerurtartalom,
                //    AjtokSzama = r.Key.AjtokSzama,
                //    SzallithatoSzemelyekSzama = r.Key.SzallithatoSzemelyekSzama,
                //    OkmanyokJellege = r.Key.OkmanyokJellege,
                //    Leiras = r.Key.Leiras,

                //    FuthetoUles = r.Value.FuthetoUles,
                //    FuthetoKormany = r.Value.FuthetoKormany,
                //    ElektromosUlesAllitas = r.Value.ElektromosUlesAllitas,
                //    AllithatoKormany = r.Value.AllithatoKormany,
                //    KikapcsolhatoLegzsak = r.Value.KikapcsolhatoLegzsak,
                //    VezetoOldaliLegzsak = r.Value.VezetoOldaliLegzsak,
                //    UtasoldaliLegzsak = r.Value.UtasoldaliLegzsak,
                //    OldalLegzsak = r.Value.OldalLegzsak,
                //    KozepsoKartamasz = r.Value.KozepsoKartamasz,
                //    DerekTamasz = r.Value.DerekTamasz,
                //    IsofixRendszer = r.Value.IsofixRendszer,
                //    TolatoKamera = r.Value.TolatoKamera,
                //    TolatoRadar = r.Value.TolatoRadar,
                //    ElsoHatsoParkoloradar = r.Value.ElsoHatsoParkoloradar,
                //    Asr = r.Value.Asr,
                //    Esp = r.Value.Esp,
                //    Abs = r.Value.Abs,
                //    VisszagurulasGatlo = r.Value.VisszagurulasGatlo,
                //    Szervokormany = r.Value.Szervokormany,
                //    HoltterFigyelo = r.Value.HoltterFigyelo,
                //    Tempomat = r.Value.Tempomat,
                //    InditasGatlo = r.Value.InditasGatlo,
                //    Riaszto = r.Value.Riaszto,
                //    ElektromosAblak = r.Value.ElektromosAblak,
                //    FuthetoTukor = r.Value.FuthetoTukor,
                //    ToloTeto = r.Value.ToloTeto,
                //    EsoSzenzor = r.Value.EsoSzenzor,
                //    KonnyufemFelni = r.Value.KonnyufemFelni,
                //    Gps = r.Value.Gps,
                //    ErintoKijelzo = r.Value.ErintoKijelzo,
                //    BluetotthosKihangosito = r.Value.BluetotthosKihangosito,
                //    UsbCsatlakozo = r.Value.UsbCsatlakozo,
                //    VezetekNelkuliTelefonToltes = r.Value.VezetekNelkuliTelefonToltes,
                //    AfaVisszaigenyelheto = r.Value.AfaVisszaigenyelheto,
                //    Garancialis = r.Value.Garancialis
                //});

                var response = result.Select(r => new
                {
                    Auto = r.Key,
                    Felszereltseg = r.Value
                });

                return result switch
                {
                    _ when !response.Any() => NotFound("Lekérdezési hiba!"),
                    _ => Ok(response)
                };

            }
            catch (InvalidDataException invEx)
            {
                return BadRequest(invEx.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"Ismeretlen hiba a jármű adatainak lekérdezése közben: {ex.Message}");
            }
        }

        [Authorize(Roles = "Adminisztrátor")]
        [HttpPost("newcar")]
        public async Task<ActionResult> AddNewCar([FromBody] NewCarRequest request, CancellationToken cancellation)
        {
            try
            {
                KerAutoTeljes? ujTeljes = await autoKereskedesService.AddCar(request.Teljes, cancellation);

                if (ujTeljes != null)
                {
                    request.Felszereltseg.KerAutoTeljesId = ujTeljes.Id;

                    KerAutoFelszereltseg? ujFelszereltseg = await autoKereskedesService.AddEquipment(request.Felszereltseg, cancellation);

                    if (ujFelszereltseg != null) { return Ok(); }
                }

                return BadRequest("Jármű létrehozása sikertelen");
            }
            catch (InvalidDataException invEx)
            {
                return BadRequest(invEx.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"Ismeretlen hiba új jármű létrehozása közben: {ex.Message}");
            }
        }

        [Authorize(Roles = "Adminisztrátor")]
        [HttpPost("deletecar")]
        public async Task<ActionResult> DeleteCar([FromBody] KerAutoTeljes teljes, CancellationToken cancellationToken)
        {
            try
            {
                bool result = await autoKereskedesService.DeleteCar(teljes, cancellationToken);

                return result switch
                {
                    _ when !result => Conflict("Törlési hiba!"),
                    _ => Ok()
                };
            }
            catch (InvalidDataException invEx)
            {
                return BadRequest(invEx.Message);
            }
            catch (Exception ex)
            {
                return BadRequest($"Ismeretlen hiba új jármű törlése során: {ex.Message}");
            }
        }
    }
}
