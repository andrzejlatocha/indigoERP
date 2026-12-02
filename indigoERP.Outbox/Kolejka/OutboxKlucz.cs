using System.Security.Cryptography;
using System.Text;

namespace HCZ.Integracja.Outbox;

// Klucz idempotencji: ten sam zapis biznesowy zawsze daje ten sam klucz, więc ponowna wysyłka nie tworzy duplikatu.
public static class OutboxKlucz
{
    private const int MaxDlugosc = 64;

    public static string Utworz(string typ, string dokumentTyp, long dokumentId, string zdarzenie)
    {
        var surowy = $"{typ}:{dokumentTyp}:{dokumentId}:{zdarzenie}";
        if (surowy.Length <= MaxDlugosc) return surowy;
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(surowy))).ToLowerInvariant();
    }
}
