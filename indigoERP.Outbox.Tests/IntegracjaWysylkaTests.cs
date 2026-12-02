using HCZ.Integracja.Outbox;
using Xunit;

namespace HCZ.Integracja.Outbox.Tests;

public sealed class IntegracjaWysylkaTests
{
    private static readonly DateTime Teraz = new(2026, 11, 29, 10, 0, 0);

    [Fact]
    public async Task SukcesOznaczaWyslane()
    {
        var store = new FakeStore(Wiersz(1, 0));
        var wysylka = new IntegracjaWysylka(store, new FakeKlient(), new IntegracjaOpcje(), () => Teraz);

        var wynik = await wysylka.WyslijOczekujaceAsync(TestContext.Current.CancellationToken);

        Assert.Equal(new IntegracjaWynik(1, 0, 0), wynik);
        Assert.Equal(new[] { 1L }, store.Wyslane);
        Assert.Empty(store.Bledy);
    }

    [Fact]
    public async Task BladPrzejsciowyPlanujePonowienie()
    {
        var store = new FakeStore(Wiersz(2, 0));
        var wysylka = new IntegracjaWysylka(store, new FakeKlient(new InvalidOperationException("sieć")), new IntegracjaOpcje(), () => Teraz);

        var wynik = await wysylka.WyslijOczekujaceAsync(TestContext.Current.CancellationToken);

        Assert.Equal(new IntegracjaWynik(0, 1, 0), wynik);
        var blad = Assert.Single(store.Bledy);
        Assert.Equal(2L, blad.Id);
        Assert.Equal(1, blad.Proba);
        // Pierwsza próba: 2^1 = 2 minuty.
        Assert.Equal(Teraz.AddMinutes(2), blad.NastepnaProba);
    }

    [Fact]
    public async Task PoLimicieProbOznaczaBlad()
    {
        var opcje = new IntegracjaOpcje { MaxProb = 3 };
        var store = new FakeStore(Wiersz(3, 2));
        var wysylka = new IntegracjaWysylka(store, new FakeKlient(new InvalidOperationException("sieć")), opcje, () => Teraz);

        var wynik = await wysylka.WyslijOczekujaceAsync(TestContext.Current.CancellationToken);

        Assert.Equal(new IntegracjaWynik(0, 0, 1), wynik);
        var blad = Assert.Single(store.Bledy);
        Assert.Equal(3, blad.Proba);
        Assert.Null(blad.NastepnaProba);
    }

    [Fact]
    public async Task BladTrwalnyOznaczaBladOdrazu()
    {
        var store = new FakeStore(Wiersz(4, 0));
        var wysylka = new IntegracjaWysylka(store, new FakeKlient(new IntegracjaTrwalnyBlad("odrzucony ładunek")), new IntegracjaOpcje(), () => Teraz);

        var wynik = await wysylka.WyslijOczekujaceAsync(TestContext.Current.CancellationToken);

        Assert.Equal(new IntegracjaWynik(0, 0, 1), wynik);
        var blad = Assert.Single(store.Bledy);
        Assert.Null(blad.NastepnaProba);
        Assert.StartsWith("IntegracjaTrwalnyBlad", blad.Opis);
    }

    [Fact]
    public void OpoznienieJestOgraniczone()
    {
        var wysylka = new IntegracjaWysylka(new FakeStore(), new FakeKlient(), new IntegracjaOpcje { MaxOpoznienieMinut = 60 }, () => Teraz);

        Assert.Equal(TimeSpan.FromMinutes(60), wysylka.Opoznienie(20));
    }

    [Fact]
    public void KluczJestDeterministycznyIMieściSieWLimicie()
    {
        var krotki = OutboxKlucz.Utworz(OutboxTypy.Zadanie, "ZGLOSZENIE", 15, "KROK_2");
        Assert.Equal(krotki, OutboxKlucz.Utworz(OutboxTypy.Zadanie, "ZGLOSZENIE", 15, "KROK_2"));

        var dlugi = OutboxKlucz.Utworz(OutboxTypy.Wiadomosc, new string('x', 100), 1, "y");
        Assert.Equal(64, dlugi.Length);
    }

    private static OutboxWiersz Wiersz(long id, int proba) =>
        new(id, OutboxTypy.Zadanie, $"klucz-{id}", "{}", proba, 1, 360, "ZGLOSZENIE", id);

    private sealed record Blad(long Id, int Proba, DateTime? NastepnaProba, string Opis);

    private sealed class FakeStore(params OutboxWiersz[] wiersze) : IKolejkaStore
    {
        public List<long> Wyslane { get; } = [];
        public List<Blad> Bledy { get; } = [];

        public Task<IReadOnlyList<OutboxWiersz>> PobierzDoWysylkiAsync(int limit, DateTime teraz, CancellationToken ct) =>
            Task.FromResult<IReadOnlyList<OutboxWiersz>>(wiersze.Take(limit).ToArray());

        public Task OznaczWyslaneAsync(long id, DateTime teraz, CancellationToken ct)
        {
            Wyslane.Add(id);
            return Task.CompletedTask;
        }

        public Task OznaczBladAsync(long id, int proba, DateTime? nastepnaProba, string blad, CancellationToken ct)
        {
            Bledy.Add(new Blad(id, proba, nastepnaProba, blad));
            return Task.CompletedTask;
        }
    }

    private sealed class FakeKlient(Exception? wyjatek = null) : IIndigoIntegracjaClient
    {
        public Task WyslijAsync(OutboxWiersz wiersz, CancellationToken ct) =>
            wyjatek is null ? Task.CompletedTask : Task.FromException(wyjatek);
    }
}
