namespace HCZ.Integracja.Outbox;

public sealed record IntegracjaOpcje
{
    public int Limit { get; init; } = 50;
    public int MaxProb { get; init; } = 10;
    public int MaxOpoznienieMinut { get; init; } = 60;

    public void Sprawdz()
    {
        if (Limit <= 0) throw new ArgumentOutOfRangeException(nameof(Limit), "Limit musi być dodatni.");
        if (MaxProb <= 0) throw new ArgumentOutOfRangeException(nameof(MaxProb), "MaxProb musi być dodatni.");
        if (MaxOpoznienieMinut <= 0) throw new ArgumentOutOfRangeException(nameof(MaxOpoznienieMinut), "MaxOpoznienieMinut musi być dodatni.");
    }
}

public sealed record IntegracjaWynik(int Wyslane, int Ponowienia, int Bledy);

// Jeden przebieg wysyłki: pobiera oczekujące rekordy i wysyła je po kolei.
// Błąd przejściowy: kolejna próba z wykładniczym opóźnieniem. Po MaxProb albo przy IntegracjaTrwalnyBlad: status BLAD.
public sealed class IntegracjaWysylka
{
    private readonly IKolejkaStore _store;
    private readonly IIndigoIntegracjaClient _klient;
    private readonly IntegracjaOpcje _opcje;
    private readonly Func<DateTime> _zegar;

    public IntegracjaWysylka(IKolejkaStore store, IIndigoIntegracjaClient klient, IntegracjaOpcje opcje, Func<DateTime>? zegar = null)
    {
        opcje.Sprawdz();
        _store = store;
        _klient = klient;
        _opcje = opcje;
        _zegar = zegar ?? (() => DateTime.Now);
    }

    public async Task<IntegracjaWynik> WyslijOczekujaceAsync(CancellationToken ct = default)
    {
        var wiersze = await _store.PobierzDoWysylkiAsync(_opcje.Limit, _zegar(), ct);
        int wyslane = 0, ponowienia = 0, bledy = 0;
        foreach (var wiersz in wiersze)
        {
            ct.ThrowIfCancellationRequested();
            var proba = wiersz.Proba + 1;
            try
            {
                await _klient.WyslijAsync(wiersz, ct);
                await _store.OznaczWyslaneAsync(wiersz.Id, _zegar(), ct);
                wyslane++;
            }
            catch (IntegracjaTrwalnyBlad ex)
            {
                await _store.OznaczBladAsync(wiersz.Id, proba, null, Opisz(ex), ct);
                bledy++;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                if (proba >= _opcje.MaxProb)
                {
                    await _store.OznaczBladAsync(wiersz.Id, proba, null, Opisz(ex), ct);
                    bledy++;
                }
                else
                {
                    await _store.OznaczBladAsync(wiersz.Id, proba, _zegar().Add(Opoznienie(proba)), Opisz(ex), ct);
                    ponowienia++;
                }
            }
        }
        return new IntegracjaWynik(wyslane, ponowienia, bledy);
    }

    // Opóźnienie 2^proba minut, ograniczone do MaxOpoznienieMinut.
    internal TimeSpan Opoznienie(int proba)
    {
        var minuty = Math.Min(Math.Pow(2, Math.Min(proba, 30)), _opcje.MaxOpoznienieMinut);
        return TimeSpan.FromMinutes(minuty);
    }

    private static string Opisz(Exception ex)
    {
        var opis = ex.GetType().Name + ": " + ex.Message;
        return opis.Length <= 1000 ? opis : opis[..1000];
    }
}
