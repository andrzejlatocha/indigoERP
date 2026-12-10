using indigoERP.Domain.ViewModels._Administracja;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace indigoERP.Api.Controllers._Administrator
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class SerwerController : ControllerBase
    {
        private const string BearerScheme = "Bearer";

        private readonly IConfiguration _configuration;

        public SerwerController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // Informacja o środowisku (wersja API / serwer SQL / baza) — dostępna dla każdego zalogowanego użytkownika,
        // wykorzystywana przez panel w stopce.
        [HttpGet]
        [Authorize(AuthenticationSchemes = BearerScheme)]
        public ActionResult<SerwerInfoViewModel> GetInfo()
        {
            var connectionString = _configuration.GetConnectionString("indigoERPConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                return Problem("Brak connection stringa indigoERPConnection.", statusCode: StatusCodes.Status500InternalServerError);
            }

            SqlConnectionStringBuilder builder;

            try
            {
                builder = new SqlConnectionStringBuilder(connectionString);
            }
            catch (ArgumentException)
            {
                return Problem("Connection string indigoERPConnection ma nieprawidłowy format.", statusCode: StatusCodes.Status500InternalServerError);
            }

            return Ok(new SerwerInfoViewModel
            {
                WersjaApi = _configuration["appSettings:Version"],
                SerwerSql = builder.DataSource,
                BazaDanych = builder.InitialCatalog
            });
        }
    }
}