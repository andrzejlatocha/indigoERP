namespace HCZ.Integracja.Outbox;

// Rekord kolejki wysyłki do indigoERP (odpowiada tabeli app.IndigoOutbox w bazie aplikacji).
public sealed record OutboxWiersz(
    long Id,
    string Typ,
    string Klucz,
    string Ladunek,
    int Proba,
    int Wersja,
    int? AplikacjaId,
    string? DokumentTyp,
    long? DokumentId);

public static class OutboxTypy
{
    public const string Zadanie = "ZADANIE";
    public const string Wiadomosc = "WIADOMOSC";
    public const string Powiadomienie = "POWIADOMIENIE";

    public static bool Poprawny(string typ) => typ is Zadanie or Wiadomosc or Powiadomienie;
}
