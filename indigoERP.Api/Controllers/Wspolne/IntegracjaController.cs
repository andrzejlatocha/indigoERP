using indigoERP.Api.Integracja;
using indigoERP.Domain.Dtos._Wspolne;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace indigoERP.Api.Controllers._Wspolne
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class IntegracjaController(IntegracjaZapisService service, IConfiguration configuration) : ControllerBase
    {
        private const string ApiKeyHeader = "X-Api-Key";

        // POST: api/Integracja/Zapisz - zapis zadania, wiadomości lub powiadomienia z integracji (kolejka wysyłki kaizenITSM).
        // Autoryzacja: nagłówek X-Api-Key zgodny z appSettings:IntegracjaKaizenKey (sekret po stronie serwera).
        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult<IntegracjaZapisWynikDto>> Zapisz(IntegracjaZapisDto dto, CancellationToken ct)
        {
            var oczekiwany = configuration["appSettings:IntegracjaKaizenKey"];
            if (!IntegracjaApiKey.Poprawny(Request.Headers[ApiKeyHeader].ToString(), oczekiwany))
            {
                return Unauthorized();
            }

            var blad = IntegracjaZapisValidator.Blad(dto);
            if (blad is not null)
            {
                return BadRequest(blad);
            }

            try
            {
                return Ok(await service.ZapiszAsync(dto, ct));
            }
            catch (IntegracjaBladWalidacji ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
