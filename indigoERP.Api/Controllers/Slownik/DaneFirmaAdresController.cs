using indigoERP.Api.Data;
using indigoERP.Domain.Dtos._Slownik;
using indigoERP.Domain.Entities._Slownik;
using indigoERP.Domain.Entities._Wspolne;
using indigoERP.Domain.Enumerators._Slownik;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace indigoERP.Api.Controllers._Slownik
{
    // Adresy firm grupy: powiązanie dbo.DaneFirmaAdres z dbo.Adres. Województwo, powiat i gmina wynikają z wybranej miejscowości.
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class DaneFirmaAdresController : ControllerBase
    {
        private const string AdministratorRole = "HCZ-indigoERP-Administrator";
        private const string BearerScheme = "Bearer";

        private readonly indigoERPContext _context;

        public DaneFirmaAdresController(indigoERPContext context)
        {
            _context = context;
        }

        // GET: api/DaneFirmaAdres/SelectByFirma/5
        [HttpGet("{stfID}")]
        [Authorize(Roles = AdministratorRole, AuthenticationSchemes = BearerScheme)]
        public async Task<ActionResult<IEnumerable<DaneFirmaAdresDto>>> SelectByFirma(int stfID)
        {
            var wynik = await (
                from fad in _context.DaneFirmaAdres
                join adr in _context.Adres on fad.fadAdresID equals adr.adrID
                join msc in _context.MiejscowoscEnumerator on adr.adrMiejscowoscID equals msc.mscID into mscs
                from msc in mscs.DefaultIfEmpty()
                join kraj in _context.KrajEnumerator on adr.adrKrajID equals kraj.kraID into kraje
                from kraj in kraje.DefaultIfEmpty()
                join typ in _context.AdresTypEnumerator on adr.adrAdresTypID equals typ.atpID into typy
                from typ in typy.DefaultIfEmpty()
                join poc in _context.PocztaEnumerator on adr.adrPocztaID equals (int?)poc.pczID into pocs
                from poc in pocs.DefaultIfEmpty()
                where fad.fadDaneFirmaID == stfID && fad.fadStatus == "2" && adr.Usuniety != true
                orderby adr.adrID
                select new DaneFirmaAdresDto
                {
                    fadID = fad.fadID,
                    fadDaneFirmaID = stfID,
                    adrID = adr.adrID,
                    adrAdresTypID = adr.adrAdresTypID ?? 0,
                    adrAdresTypNazwa = typ != null ? typ.atpNazwa : null,
                    adrKrajID = adr.adrKrajID ?? 0,
                    adrKrajNazwa = kraj != null ? kraj.kraOpis : null,
                    adrMiejscowoscID = adr.adrMiejscowoscID ?? 0,
                    adrMiejscowoscNazwa = msc != null ? msc.mscOpis : null,
                    adrPocztaID = adr.adrPocztaID,
                    adrPocztaNazwa = poc != null ? poc.pczOpis : null,
                    adrKodPoczta = adr.adrKodPoczta,
                    adrUlica = adr.adrUlica,
                    adrDom = adr.adrDom ?? string.Empty,
                    adrLokal = adr.adrLokal,
                    adrDataRozpoczecie = adr.adrDataRozpoczecie,
                    adrDataZakonczenie = adr.adrDataZakonczenie
                })
                .ToListAsync();

            return wynik;
        }

        // GET: api/DaneFirmaAdres/SelectAdresTypLookup
        [HttpGet]
        [Authorize(Roles = AdministratorRole, AuthenticationSchemes = BearerScheme)]
        public async Task<ActionResult<IEnumerable<LookupDto>>> SelectAdresTypLookup()
        {
            return await _context.AdresTypEnumerator
                .Where(t => t.atpStatus == "2")
                .OrderBy(t => t.atpNazwa)
                .Select(t => new LookupDto { Id = t.atpID, Nazwa = t.atpNazwa })
                .ToListAsync();
        }

        // GET: api/DaneFirmaAdres/SelectMiejscowoscLookup?fraza=abc (najwyżej 50 pozycji)
        [HttpGet]
        [Authorize(Roles = AdministratorRole, AuthenticationSchemes = BearerScheme)]
        public async Task<ActionResult<IEnumerable<LookupDto>>> SelectMiejscowoscLookup(string? fraza)
        {
            var szukane = (fraza ?? string.Empty).Trim();

            return await _context.MiejscowoscEnumerator
                .Where(m => m.mscStatus == "2" && m.mscOpis.Contains(szukane))
                .OrderBy(m => m.mscOpis)
                .Take(50)
                .Select(m => new LookupDto { Id = m.mscID, Nazwa = m.mscOpis })
                .ToListAsync();
        }

        // GET: api/DaneFirmaAdres/SelectPocztaLookup?fraza=abc (najwyżej 50 pozycji)
        [HttpGet]
        [Authorize(Roles = AdministratorRole, AuthenticationSchemes = BearerScheme)]
        public async Task<ActionResult<IEnumerable<LookupDto>>> SelectPocztaLookup(string? fraza)
        {
            var szukane = (fraza ?? string.Empty).Trim();

            return await _context.PocztaEnumerator
                .Where(p => p.pczStatus == "2" && p.pczOpis.Contains(szukane))
                .OrderBy(p => p.pczOpis)
                .Take(50)
                .Select(p => new LookupDto { Id = p.pczID, Nazwa = p.pczOpis })
                .ToListAsync();
        }

        // POST: api/DaneFirmaAdres/Insert
        [HttpPost]
        [Authorize(Roles = AdministratorRole, AuthenticationSchemes = BearerScheme)]
        public async Task<ActionResult<DaneFirmaAdresDto>> Insert(DaneFirmaAdresDto dto)
        {
            if (!await _context.DaneFirma.AnyAsync(f => f.stfID == dto.fadDaneFirmaID))
            {
                return BadRequest("Nie ma firmy o podanym symbolu.");
            }

            var msc = await _context.MiejscowoscEnumerator.FirstOrDefaultAsync(m => m.mscID == dto.adrMiejscowoscID);

            if (msc == null)
            {
                return BadRequest("Nieznana miejscowość.");
            }

            await using var transakcja = await _context.Database.BeginTransactionAsync();

            var adres = new Adres
            {
                adrStatus = "2"
            };
            UstawPola(adres, dto, msc);

            _context.Adres.Add(adres);
            await _context.SaveChangesAsync();

            var link = new DaneFirmaAdres
            {
                fadDaneFirmaID = dto.fadDaneFirmaID,
                fadAdresID = adres.adrID,
                fadStatus = "2"
            };

            _context.DaneFirmaAdres.Add(link);
            await _context.SaveChangesAsync();
            await transakcja.CommitAsync();

            dto.fadID = link.fadID;
            dto.adrID = adres.adrID;

            return CreatedAtAction(nameof(SelectByFirma), new { stfID = dto.fadDaneFirmaID }, dto);
        }

        // PUT: api/DaneFirmaAdres/Update/5 (5 = fadID powiązania)
        [HttpPut("{fadID}")]
        [Authorize(Roles = AdministratorRole, AuthenticationSchemes = BearerScheme)]
        public async Task<IActionResult> Update(int fadID, DaneFirmaAdresDto dto)
        {
            if (fadID != dto.fadID)
            {
                return BadRequest("Nie można zmienić symbolu powiązania.");
            }

            var link = await _context.DaneFirmaAdres.FindAsync(fadID);

            if (link == null || link.fadStatus != "2")
            {
                return NotFound();
            }

            var msc = await _context.MiejscowoscEnumerator.FirstOrDefaultAsync(m => m.mscID == dto.adrMiejscowoscID);

            if (msc == null)
            {
                return BadRequest("Nieznana miejscowość.");
            }

            var adres = await _context.Adres.FindAsync(link.fadAdresID);

            if (adres == null)
            {
                return NotFound();
            }

            UstawPola(adres, dto, msc);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/DaneFirmaAdres/Delete/5 (5 = fadID powiązania): powiązanie anulowane, adres oznaczony jako usunięty.
        [HttpDelete("{fadID}")]
        [Authorize(Roles = AdministratorRole, AuthenticationSchemes = BearerScheme)]
        public async Task<IActionResult> Delete(int fadID)
        {
            var link = await _context.DaneFirmaAdres.FindAsync(fadID);

            if (link == null)
            {
                return NotFound();
            }

            var adres = await _context.Adres.FindAsync(link.fadAdresID);

            link.fadStatus = "1";

            if (adres != null)
            {
                adres.Usuniety = true;
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }

        private static void UstawPola(Adres adres, DaneFirmaAdresDto dto, MiejscowoscEnumerator msc)
        {
            adres.adrAdresTypID = dto.adrAdresTypID;
            adres.adrKrajID = msc.kraID;
            adres.adrWojewodztwoID = msc.wojID;
            adres.adrPowiatID = msc.powID;
            adres.adrGminaID = msc.gmiID;
            adres.adrMiejscowoscID = msc.mscID;
            adres.adrPocztaID = dto.adrPocztaID;
            adres.adrKodPoczta = dto.adrKodPoczta;
            adres.adrUlica = dto.adrUlica;
            adres.adrDom = dto.adrDom;
            adres.adrLokal = dto.adrLokal;
            adres.adrDataRozpoczecie = dto.adrDataRozpoczecie;
            adres.adrDataZakonczenie = dto.adrDataZakonczenie;
        }
    }
}