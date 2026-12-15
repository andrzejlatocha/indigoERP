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
    // Kontakty firm grupy: powiązanie dbo.DaneFirmaKontakt z dbo.Kontakt. Odczyt i zapis: rola HCZ-indigoERP-Administrator.
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class DaneFirmaKontaktController : ControllerBase
    {
        private const string AdministratorRole = "HCZ-indigoERP-Administrator";
        private const string BearerScheme = "Bearer";

        private readonly indigoERPContext _context;
        private readonly IConfiguration _configuration;

        public DaneFirmaKontaktController(indigoERPContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // GET: api/DaneFirmaKontakt/SelectByFirma/5
        [HttpGet("{stfID}")]
        [Authorize(Roles = AdministratorRole, AuthenticationSchemes = BearerScheme)]
        public async Task<ActionResult<IEnumerable<DaneFirmaKontaktDto>>> SelectByFirma(int stfID)
        {
            var wynik = await (
                from fko in _context.DaneFirmaKontakt
                join knt in _context.Kontakt on fko.fkoKontaktID equals knt.kntID
                join typ in _context.TypKontaktEnumerator on knt.kntTypKontaktID equals typ.tkoID into typy
                from typ in typy.DefaultIfEmpty()
                where fko.fkoDaneFirmaID == stfID && fko.fkoStatus == "2" && knt.Usuniety != true
                orderby knt.kntID
                select new DaneFirmaKontaktDto
                {
                    fkoID = fko.fkoID,
                    fkoDaneFirmaID = stfID,
                    kntID = knt.kntID,
                    kntTypKontaktID = knt.kntTypKontaktID,
                    kntTypOpis = typ != null ? typ.tkoOpis : null,
                    kntKontakt = knt.kntKontakt,
                    kntMaska = knt.kntMaska,
                    kntUwaga = knt.kntUwaga
                })
                .ToListAsync();

            return wynik;
        }

        // GET: api/DaneFirmaKontakt/SelectTypKontaktLookup
        [HttpGet]
        [Authorize(Roles = AdministratorRole, AuthenticationSchemes = BearerScheme)]
        public async Task<ActionResult<IEnumerable<TypKontaktLookupDto>>> SelectTypKontaktLookup()
        {
            var appID = _configuration.GetValue<int>("appSettings:AppID");

            return await _context.TypKontaktEnumerator
                .Where(t => t.tkoAplikacjaID == appID && t.tkoStatus == "2")
                .OrderBy(t => t.tkoOpis)
                .Select(t => new TypKontaktLookupDto { tkoID = t.tkoID, tkoOpis = t.tkoOpis })
                .ToListAsync();
        }

        // POST: api/DaneFirmaKontakt/Insert
        [HttpPost]
        [Authorize(Roles = AdministratorRole, AuthenticationSchemes = BearerScheme)]
        public async Task<ActionResult<DaneFirmaKontaktDto>> Insert(DaneFirmaKontaktDto dto)
        {
            if (!await _context.DaneFirma.AnyAsync(f => f.stfID == dto.fkoDaneFirmaID))
            {
                return BadRequest("Nie ma firmy o podanym symbolu.");
            }

            var appID = _configuration.GetValue<int>("appSettings:AppID");

            await using var transakcja = await _context.Database.BeginTransactionAsync();

            var kontakt = new Kontakt
            {
                kntAplikacjaID = appID,
                kntTypKontaktID = dto.kntTypKontaktID,
                kntKontakt = dto.kntKontakt,
                kntMaska = dto.kntMaska ?? string.Empty,
                kntUwaga = dto.kntUwaga ?? string.Empty,
                kntStatus = "2"
            };

            _context.Kontakt.Add(kontakt);
            await _context.SaveChangesAsync();

            var link = new DaneFirmaKontakt
            {
                fkoDaneFirmaID = dto.fkoDaneFirmaID,
                fkoKontaktID = kontakt.kntID,
                fkoStatus = "2"
            };

            _context.DaneFirmaKontakt.Add(link);
            await _context.SaveChangesAsync();
            await transakcja.CommitAsync();

            dto.fkoID = link.fkoID;
            dto.kntID = kontakt.kntID;

            return CreatedAtAction(nameof(SelectByFirma), new { stfID = dto.fkoDaneFirmaID }, dto);
        }

        // PUT: api/DaneFirmaKontakt/Update/5 (5 = fkoID powiązania)
        [HttpPut("{fkoID}")]
        [Authorize(Roles = AdministratorRole, AuthenticationSchemes = BearerScheme)]
        public async Task<IActionResult> Update(int fkoID, DaneFirmaKontaktDto dto)
        {
            if (fkoID != dto.fkoID)
            {
                return BadRequest("Nie można zmienić symbolu powiązania.");
            }

            var link = await _context.DaneFirmaKontakt.FindAsync(fkoID);

            if (link == null || link.fkoStatus != "2")
            {
                return NotFound();
            }

            var kontakt = await _context.Kontakt.FindAsync(link.fkoKontaktID);

            if (kontakt == null)
            {
                return NotFound();
            }

            kontakt.kntTypKontaktID = dto.kntTypKontaktID;
            kontakt.kntKontakt = dto.kntKontakt;
            kontakt.kntMaska = dto.kntMaska ?? string.Empty;
            kontakt.kntUwaga = dto.kntUwaga ?? string.Empty;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/DaneFirmaKontakt/Delete/5 (5 = fkoID powiązania): powiązanie anulowane, kontakt oznaczony jako usunięty.
        [HttpDelete("{fkoID}")]
        [Authorize(Roles = AdministratorRole, AuthenticationSchemes = BearerScheme)]
        public async Task<IActionResult> Delete(int fkoID)
        {
            var link = await _context.DaneFirmaKontakt.FindAsync(fkoID);

            if (link == null)
            {
                return NotFound();
            }

            var kontakt = await _context.Kontakt.FindAsync(link.fkoKontaktID);

            link.fkoStatus = "1";

            if (kontakt != null)
            {
                kontakt.Usuniety = true;
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}