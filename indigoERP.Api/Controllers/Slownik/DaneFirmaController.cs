using indigoERP.Api.Data;
using indigoERP.Domain.Dtos._Slownik;
using indigoERP.Domain.Entities._Slownik;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace indigoERP.Api.Controllers._Slownik
{
    // Dane firm grupy (dbo.DaneFirma). Odczyt i zapis wymagają roli HCZ-indigoERP-Administrator.
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class DaneFirmaController : ControllerBase
    {
        private const string AdministratorRole = "HCZ-indigoERP-Administrator";
        private const string BearerScheme = "Bearer";

        private readonly indigoERPContext _context;

        public DaneFirmaController(indigoERPContext context)
        {
            _context = context;
        }

        // GET: api/DaneFirma/Select?stfStatus=2 (lub * = wszystkie)
        [HttpGet]
        [Authorize(Roles = AdministratorRole, AuthenticationSchemes = BearerScheme)]
        public async Task<ActionResult<IEnumerable<DaneFirmaDto>>> Select(string stfStatus = "*")
        {
            var firmy = await _context.DaneFirma
                .Where(w => stfStatus == "*" || w.stfStatus == stfStatus)
                .OrderBy(w => w.stfID)
                .ToListAsync();

            return firmy.Adapt<List<DaneFirmaDto>>();
        }

        // GET: api/DaneFirma/Get/5
        [HttpGet("{stfID}")]
        [Authorize(Roles = AdministratorRole, AuthenticationSchemes = BearerScheme)]
        public async Task<ActionResult<DaneFirmaDto>> Get(int stfID)
        {
            var firma = await _context.DaneFirma.FindAsync(stfID);

            if (firma == null)
            {
                return NotFound();
            }

            return firma.Adapt<DaneFirmaDto>();
        }

        // PUT: api/DaneFirma/Update/5
        [HttpPut("{stfID}")]
        [Authorize(Roles = AdministratorRole, AuthenticationSchemes = BearerScheme)]
        public async Task<IActionResult> Update(int stfID, DaneFirmaDto firmaDto)
        {
            if (stfID != firmaDto.stfID)
            {
                return BadRequest("Nie można zmienić symbolu istniejącej firmy.");
            }

            var firma = await _context.DaneFirma.FindAsync(stfID);

            if (firma == null)
            {
                return NotFound();
            }

            firmaDto.Adapt(firma);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // POST: api/DaneFirma/Insert
        [HttpPost]
        [Authorize(Roles = AdministratorRole, AuthenticationSchemes = BearerScheme)]
        public async Task<ActionResult<DaneFirmaDto>> Insert(DaneFirmaDto firmaDto)
        {
            var firma = firmaDto.Adapt<DaneFirma>();
            firma.stfID = 0;

            _context.DaneFirma.Add(firma);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { stfID = firma.stfID }, firma.Adapt<DaneFirmaDto>());
        }
    }
}