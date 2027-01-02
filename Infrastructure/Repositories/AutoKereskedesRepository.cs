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

        public async Task<KerAutoTeljes?> GetKerAutoTeljesByIdAsync(long kerAutoTeljesId, CancellationToken cancellationToken)
        {
            return await context.KerAutoTeljesek.Include(k => k.KerAutoFelszereltseg).Where(k => k.Id == kerAutoTeljesId).SingleOrDefaultAsync(cancellationToken);
        }

        public async Task<KerAutoTeljes> AddCarAsync(NewCarRequest request, CancellationToken cancellationToken)
        {

            KerAutoTeljes teljes = new KerAutoTeljes
            {
                Rendszam = request.Rendszam,
                Marka = request.Marka,
                Modell = request.Modell,
                GyartasiEv = request.GyartasiEv,
                Ar = request.Ar,
                MotorTipus = request.MotorTipus,
                TeljesitmenyKw = request.TeljesitmenyKw,
                TeljesitmenyLe = request.TeljesitmenyLe,
                KilometerOraAllas = request.KilometerOraAllas,
                Uzemanyag = request.Uzemanyag,
                ValtoTipus = request.ValtoTipus,
                MuszakiVizsga = request.MuszakiVizsga,
                Szin = request.Szin,
                Hengerurtartalom = request.Hengerurtartalom,
                AjtokSzama = request.AjtokSzama,
                SzallithatoSzemelyekSzama = request.SzallithatoSzemelyekSzama,
                OkmanyokJellege = request.OkmanyokJellege,
                Leiras = request.Leiras
            };

            KerAutoFelszereltseg felszereltseg = new KerAutoFelszereltseg
            {
                FuthetoUles = request.FuthetoUles,
                FuthetoKormany = request.FuthetoKormany,
                ElektromosUlesAllitas = request.ElektromosUlesAllitas,
                AllithatoKormany = request.AllithatoKormany,
                KikapcsolhatoLegzsak = request.KikapcsolhatoLegzsak,
                VezetoOldaliLegzsak = request.VezetoOldaliLegzsak,
                UtasoldaliLegzsak = request.UtasoldaliLegzsak,
                OldalLegzsak = request.OldalLegzsak,
                KozepsoKartamasz = request.KozepsoKartamasz,
                DerekTamasz = request.DerekTamasz,
                IsofixRendszer = request.IsofixRendszer,
                TolatoKamera = request.TolatoKamera,
                TolatoRadar = request.TolatoRadar,
                ElsoHatsoParkoloradar = request.ElsoHatsoParkoloradar,
                Asr = request.Asr,
                Esp = request.Esp,
                Abs = request.Abs,
                VisszagurulasGatlo = request.VisszagurulasGatlo,
                Szervokormany = request.Szervokormany,
                HoltterFigyelo = request.HoltterFigyelo,
                Tempomat = request.Tempomat,
                InditasGatlo = request.InditasGatlo,
                Riaszto = request.Riaszto,
                ElektromosAblak = request.ElektromosAblak,
                FuthetoTukor = request.FuthetoTukor,
                ToloTeto = request.ToloTeto,
                EsoSzenzor = request.EsoSzenzor,
                KonnyufemFelni = request.KonnyufemFelni,
                Gps = request.Gps,
                ErintoKijelzo = request.ErintoKijelzo,
                BluetotthosKihangosito = request.BluetotthosKihangosito,
                UsbCsatlakozo = request.UsbCsatlakozo,
                VezetekNelkuliTelefonToltes = request.VezetekNelkuliTelefonToltes,
                AfaVisszaigenyelheto = request.AfaVisszaigenyelheto,
                Garancialis = request.Garancialis
            };

            await context.KerAutoFelszereltsegek.AddAsync(felszereltseg, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            teljes.KerAutoFelszereltsegId = felszereltseg.Id;

            await context.KerAutoTeljesek.AddAsync(teljes, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            return teljes;
        }

        public async Task<KerAutoFelszereltseg> AddEquipmentAsync(KerAutoFelszereltseg felszereltseg, CancellationToken cancellationToken)
        {
            await context.KerAutoFelszereltsegek.AddAsync(felszereltseg, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            return felszereltseg;
        }

        public async Task<bool> DeleteCarAsync(long kerAutoTeljesId, CancellationToken cancellationToken)
        {
            KerAutoTeljes? kerAutoTeljes = await context.KerAutoTeljesek.Where(t => t.Id == kerAutoTeljesId).SingleOrDefaultAsync(cancellationToken);
            if (kerAutoTeljes != null)
            {
                KerAutoFelszereltseg? felszereltseg = await context.KerAutoFelszereltsegek.Where(f => f.Id == kerAutoTeljes.KerAutoFelszereltsegId).SingleOrDefaultAsync(cancellationToken);

                if (felszereltseg != null)
                {
                    context.KerAutoTeljesek.Remove(kerAutoTeljes);
                    await context.SaveChangesAsync(cancellationToken);

                    context.KerAutoFelszereltsegek.Remove(felszereltseg);
                    await context.SaveChangesAsync(cancellationToken);

                    return true;
                }
            }

            throw new InvalidDataException("Érvénytelen jármű adatok!");
        }
    }
}
