using indigoERP.Api.Controllers._Slownik;
using indigoERP.Domain.Dtos._Slownik;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace indigoERP.Api.Tests;

public sealed class DaneFirmaKontaktControllerTests
{
    [Fact]
    public async Task Update_zwraca_BadRequest_gdy_symbol_powiazania_nie_zgadza_sie()
    {
        var konfiguracja = new ConfigurationBuilder().Build();
        var kontroler = new DaneFirmaKontaktController(null!, konfiguracja);
        var dto = new DaneFirmaKontaktDto { fkoID = 2, kntTypKontaktID = 1, kntKontakt = "biuro@hcz.pl" };

        var wynik = await kontroler.Update(1, dto);

        Assert.IsType<BadRequestObjectResult>(wynik);
    }
}