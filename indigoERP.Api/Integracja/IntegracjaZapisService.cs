using System.Security.Cryptography;
using System.Text;
using indigoERP.Api.Data;
using indigoERP.Domain.Dtos._Wspolne;
using indigoERP.Domain.Entities._Wspolne;
using Microsoft.EntityFrameworkCore;

namespace indigoERP.Api.Integracja
{
    public sealed class IntegracjaBladWalidacji(string komunikat) : Exception(komunikat);

    // Zapis rekordów i kluczy idempotencji. Odbiorcę rozwiązujemy tutaj: usrID, login (usrNazwa) albo rola (srlNazwa)
    // rozwijana do aktywnych członków. Każdy odbiorca ma własny klucz i własną transakcję, więc powtórka po przerwaniu
    // domyka tylko brakujące rekordy, a powtórzony klucz zwraca istniejący rekord.
    public sealed class IntegracjaZapisService(indigoERPContext context)
    {
        private const string StatusAktywny = "2";
        private const int MaxKlucz = 64;

        private sealed record Odbiorcy(bool Rola, IReadOnlyList<int> UsrIDs);

        public async Task<IntegracjaZapisWynikDto> ZapiszAsync(IntegracjaZapisDto dto, CancellationToken ct)
        {
            if (!await context.Aplikacja.AnyAsync(a => a.appID == dto.AplikacjaID, ct))
                throw new IntegracjaBladWalidacji("Nieznana aplikacja.");

            var odbiorcy = await RozwiazOdbiorcowAsync(dto, ct);
            int? pierwszyRekord = null;
            var nowy = false;
            foreach (var usrID in odbiorcy.UsrIDs)
            {
                var klucz = odbiorcy.Rola ? KluczOdbiorcy(dto.Klucz, usrID) : dto.Klucz;
                var wynik = await ZapiszOdbiorceAsync(dto, usrID, klucz, ct);
                pierwszyRekord ??= wynik.RekordID;
                nowy |= wynik.Nowy;
            }
            return new(pierwszyRekord!.Value, nowy);
        }

        // Klucz rekordu dla członka roli: klucz zdarzenia + identyfikator członka; powyżej 64 znaków skrót SHA-256.
        public static string KluczOdbiorcy(string klucz, int usrID)
        {
            var surowy = $"{klucz}#{usrID}";
            if (surowy.Length <= MaxKlucz) return surowy;
            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(surowy))).ToLowerInvariant();
        }

        private async Task<Odbiorcy> RozwiazOdbiorcowAsync(IntegracjaZapisDto dto, CancellationToken ct)
        {
            var l = dto.Ladunek!;
            if (l.UsrID > 0)
            {
                if (!await context.Uzytkownik.AnyAsync(u => u.usrID == l.UsrID, ct))
                    throw new IntegracjaBladWalidacji("Nieznany użytkownik.");
                return new(false, [l.UsrID]);
            }

            if (!string.IsNullOrWhiteSpace(l.UsrNazwa))
            {
                var usrID = await context.Uzytkownik.AsNoTracking()
                    .Where(u => u.usrNazwa == l.UsrNazwa)
                    .Select(u => (int?)u.usrID)
                    .FirstOrDefaultAsync(ct);
                return new(false, [usrID ?? throw new IntegracjaBladWalidacji("Nieznany użytkownik.")]);
            }

            var rolaID = await context.Rola.AsNoTracking()
                .Where(r => r.srlNazwa == l.SrlNazwa && r.srlAplikacjaID == dto.AplikacjaID)
                .Select(r => (int?)r.srlID)
                .FirstOrDefaultAsync(ct) ?? throw new IntegracjaBladWalidacji("Nieznana rola w tej aplikacji.");
            var czlonkowie = await context.UzytkownikRolaEfektywnaViewModel.AsNoTracking()
                .Where(w => w.srlID == rolaID && w.appID == dto.AplikacjaID && w.usrStatus == StatusAktywny)
                .Select(w => w.usrID)
                .Distinct()
                .OrderBy(id => id)
                .ToListAsync(ct);
            if (czlonkowie.Count == 0) throw new IntegracjaBladWalidacji("Rola nie ma aktywnych członków.");
            return new(true, czlonkowie);
        }

        private async Task<IntegracjaZapisWynikDto> ZapiszOdbiorceAsync(IntegracjaZapisDto dto, int usrID, string klucz,
            CancellationToken ct)
        {
            var istniejacy = await PobierzRekordAsync(klucz, ct);
            if (istniejacy is not null) return new(istniejacy.Value, false);

            await using var tx = await context.Database.BeginTransactionAsync(ct);
            try
            {
                var rekordID = dto.Typ switch
                {
                    IntegracjaTypy.Zadanie => await DodajZadanieAsync(dto, usrID, ct),
                    IntegracjaTypy.Wiadomosc => await DodajWiadomoscAsync(dto, usrID, ct),
                    _ => await DodajPowiadomienieAsync(dto, usrID, ct)
                };
                context.IntegracjaKlucz.Add(new IntegracjaKlucz
                {
                    ikzKlucz = klucz,
                    ikzTyp = dto.Typ,
                    ikzRekordID = rekordID,
                    DataUtworzenie = DateTime.Now
                });
                await context.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);
                return new(rekordID, true);
            }
            catch (DbUpdateException)
            {
                // Ten sam klucz zapisany równolegle: unikalny indeks odrzuca drugi zapis.
                await tx.RollbackAsync(ct);
                context.ChangeTracker.Clear();
                var powtorzony = await PobierzRekordAsync(klucz, ct);
                if (powtorzony is null) throw;
                return new(powtorzony.Value, false);
            }
        }

        private async Task<int?> PobierzRekordAsync(string klucz, CancellationToken ct) =>
            await context.IntegracjaKlucz.AsNoTracking()
                .Where(x => x.ikzKlucz == klucz)
                .Select(x => (int?)x.ikzRekordID)
                .FirstOrDefaultAsync(ct);

        private async Task<int> DodajZadanieAsync(IntegracjaZapisDto dto, int usrID, CancellationToken ct)
        {
            var l = dto.Ladunek!;
            var zadanie = new Zadanie
            {
                tskAplikacjaID = dto.AplikacjaID,
                tskUzytkownikID = usrID,
                tskTemat = l.Temat,
                tskTresc = l.Tresc,
                tskStatus = "2",
                tskPubliczny = false,
                tskRodzic = false,
                tskData = DateTime.Now
            };
            context.Zadanie.Add(zadanie);
            await context.SaveChangesAsync(ct);

            context.ZadanieUzytkownik.Add(new ZadanieUzytkownik
            {
                tusZadanieID = zadanie.tskID,
                tusUzytkownikID = usrID,
                tusOdczyt = false,
                tusAkceptacja = false,
                tusStatus = "2"
            });
            await context.SaveChangesAsync(ct);
            return zadanie.tskID;
        }

        private async Task<int> DodajWiadomoscAsync(IntegracjaZapisDto dto, int usrID, CancellationToken ct)
        {
            var l = dto.Ladunek!;
            var wiadomosc = new Wiadomosc
            {
                wiaAplikacjaID = dto.AplikacjaID,
                wiaUzytkownikID = usrID,
                wiaTemat = l.Temat,
                wiaTresc = l.Tresc,
                wiaData = DateTime.Now,
                wiaStatus = "2",
                wiaPubliczna = false,
                wiaHarmonogramAktywny = false
            };
            context.Wiadomosc.Add(wiadomosc);
            await context.SaveChangesAsync(ct);
            return wiadomosc.wiaID;
        }

        private async Task<int> DodajPowiadomienieAsync(IntegracjaZapisDto dto, int usrID, CancellationToken ct)
        {
            var l = dto.Ladunek!;
            var powiadomienie = new Powiadomienie
            {
                powAplikacjaID = dto.AplikacjaID,
                powUzytkownikID = usrID,
                powKodRodzaj = string.IsNullOrWhiteSpace(l.KodRodzaj) ? "INTEGRACJA" : l.KodRodzaj,
                powTytul = l.Temat!,
                powTresc = l.Tresc,
                powLink = l.Link,
                powDataPowiadomienia = DateTime.Now,
                powOdczyt = false
            };
            context.Powiadomienie.Add(powiadomienie);
            await context.SaveChangesAsync(ct);
            return powiadomienie.powID;
        }
    }
}
