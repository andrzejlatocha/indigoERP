using indigoERP.Api.Controllers._Slownik;
using indigoERP.Domain.Dtos._Slownik;
using indigoERP.Domain.Entities._Slownik;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace indigoERP.Api.Tests;

public sealed class DaneFirmaControllerTests
{
    [Fact]
    public async Task Update_zwraca_BadRequest_gdy_symbol_w_adresie_nie_zgadza_sie_z_danymi()
    {
        var kontroler = new DaneFirmaController(null!);
        var dto = new DaneFirmaDto { stfID = 2, stfNazwaKrotka = "HCZ", stfNazwa = "Huta", stfStatus = "2" };

        var wynik = await kontroler.Update(1, dto);

        Assert.IsType<BadRequestObjectResult>(wynik);
    }

    [Fact]
    public void Mapowanie_Dto_na_encje_zachowuje_pola_firmy()
    {
        var dto = new DaneFirmaDto
        {
            stfID = 3,
            stfOrganizacja = "HCZ",
            stfNip = "6343048280",
            stfNazwaKrotka = "Huta Częstochowa",
            stfNazwa = "Huta Częstochowa Sp. z o.o.",
            stfLogoUrl = "https://intranet.hcz.com.pl/logo.png",
            stfStatus = "2"
        };

        var encja = dto.Adapt<DaneFirma>();

        Assert.Equal("6343048280", encja.stfNip);
        Assert.Equal("Huta Częstochowa Sp. z o.o.", encja.stfNazwa);
        Assert.Equal("https://intranet.hcz.com.pl/logo.png", encja.stfLogoUrl);
        Assert.Equal("2", encja.stfStatus);
    }
}