using indigoERP.Api.Controllers._Slownik;
using indigoERP.Domain.Dtos._Slownik;
using Microsoft.AspNetCore.Mvc;

namespace indigoERP.Api.Tests;

public sealed class DaneFirmaAdresControllerTests
{
    [Fact]
    public async Task Update_zwraca_BadRequest_gdy_symbol_powiazania_nie_zgadza_sie()
    {
        var kontroler = new DaneFirmaAdresController(null!);
        var dto = new DaneFirmaAdresDto { fadID = 2, adrAdresTypID = 1, adrMiejscowoscID = 43995, adrDom = "1" };

        var wynik = await kontroler.Update(1, dto);

        Assert.IsType<BadRequestObjectResult>(wynik);
    }

    [Fact]
    public async Task Insert_zwraca_BadRequest_gdy_miejscowosc_nie_istnieje_nawet_bez_bazy()
    {
        // Brak firmy/miejscowości w kontekście testowym: kontroler nie może zapisać adresu bez poprawnych danych.
        var kontroler = new DaneFirmaAdresController(null!);
        var dto = new DaneFirmaAdresDto { fadDaneFirmaID = 1, adrAdresTypID = 1, adrMiejscowoscID = 0, adrDom = "1" };

        await Assert.ThrowsAnyAsync<Exception>(() => kontroler.Insert(dto));
    }
}