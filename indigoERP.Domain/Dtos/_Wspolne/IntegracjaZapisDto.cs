namespace indigoERP.Domain.Dtos._Wspolne
{
    // Zapis z integracji: jeden endpoint dla zadań, wiadomości i powiadomień.
    public class IntegracjaZapisDto
    {
        public string Typ { get; set; } = string.Empty;
        public string Klucz { get; set; } = string.Empty;
        public int Wersja { get; set; } = 1;
        public int AplikacjaID { get; set; }
        public IntegracjaLadunekDto? Ladunek { get; set; }
    }

    // Odbiorca: UsrID (gdy znany), albo UsrNazwa (login), albo SrlNazwa (rola w aplikacji AplikacjaID).
    // Rola rozwijana jest po stronie indigoERP do aktywnych członków; każdy członek dostaje własny rekord.
    public class IntegracjaLadunekDto
    {
        public int UsrID { get; set; }
        public string? UsrNazwa { get; set; }
        public string? SrlNazwa { get; set; }
        public string? Temat { get; set; }
        public string? Tresc { get; set; }
        public string? KodRodzaj { get; set; }
        public string? Link { get; set; }
    }

    public sealed record IntegracjaZapisWynikDto(int RekordID, bool Nowy);

    public static class IntegracjaTypy
    {
        public const string Zadanie = "ZADANIE";
        public const string Wiadomosc = "WIADOMOSC";
        public const string Powiadomienie = "POWIADOMIENIE";

        public static bool Poprawny(string typ) => typ is Zadanie or Wiadomosc or Powiadomienie;
    }
}
