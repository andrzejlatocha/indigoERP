namespace HCZ.Integracja.Outbox;

// Magazyn kolejki. Implementacja w aplikacji (SQL), biblioteka nie zna bazy.
// PobierzDoWysylkiAsync ma ustawić dzierżawę rekordów (ioxBlokadaDo), żeby dwie instancje nie wysłały tego samego.
public interface IKolejkaStore
{
    Task<IReadOnlyList<OutboxWiersz>> PobierzDoWysylkiAsync(int limit, DateTime teraz, CancellationToken ct);

    Task OznaczWyslaneAsync(long id, DateTime teraz, CancellationToken ct);

    // nastepnaProba == null oznacza status BLAD (koniec prób).
    Task OznaczBladAsync(long id, int proba, DateTime? nastepnaProba, string blad, CancellationToken ct);
}
