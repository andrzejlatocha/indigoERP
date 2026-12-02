namespace HCZ.Integracja.Outbox;

// Wysyłka jednego rekordu do uniwersalnego API indigoERP.
public interface IIndigoIntegracjaClient
{
    // Zwykły wyjątek = błąd przejściowy (ponowienie). IntegracjaTrwalnyBlad = bez ponowień (np. odrzucony ładunek).
    Task WyslijAsync(OutboxWiersz wiersz, CancellationToken ct);
}

public sealed class IntegracjaTrwalnyBlad(string komunikat) : Exception(komunikat);
