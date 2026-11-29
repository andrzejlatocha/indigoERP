using System.Security.Cryptography;
using System.Text;
using indigoERP.Domain.Dtos._Wspolne;

namespace indigoERP.Api.Integracja
{
    public static class IntegracjaZapisValidator
    {
        private const int MaxKlucz = 64;

        // Zwraca opis błędu albo null, gdy zapis jest poprawny.
        public static string? Blad(IntegracjaZapisDto dto)
        {
            if (dto.Wersja != 1) return "Nieobsługiwana wersja ładunku.";
            if (!IntegracjaTypy.Poprawny(dto.Typ)) return "Nieznany typ zapisu.";
            if (string.IsNullOrWhiteSpace(dto.Klucz) || dto.Klucz.Length > MaxKlucz) return "Klucz idempotencji musi mieć od 1 do 64 znaków.";
            if (dto.AplikacjaID <= 0) return "Brak identyfikatora aplikacji.";
            if (dto.Ladunek is null) return "Brak ładunku.";
            var l = dto.Ladunek;
            if (l.UsrID <= 0 && string.IsNullOrWhiteSpace(l.UsrNazwa) && string.IsNullOrWhiteSpace(l.SrlNazwa))
                return "Brak odbiorcy (usrID, usrNazwa albo srlNazwa).";
            if (string.IsNullOrWhiteSpace(dto.Ladunek.Temat)) return "Brak tematu.";
            return null;
        }
    }

    // Porównanie klucza w stałym czasie. Pusty klucz konfiguracji zawsze odrzuca żądanie.
    public static class IntegracjaApiKey
    {
        public static bool Poprawny(string? podany, string? oczekiwany)
        {
            if (string.IsNullOrEmpty(oczekiwany) || string.IsNullOrEmpty(podany)) return false;
            var a = Encoding.UTF8.GetBytes(podany);
            var b = Encoding.UTF8.GetBytes(oczekiwany);
            return a.Length == b.Length && CryptographicOperations.FixedTimeEquals(a, b);
        }
    }
}
