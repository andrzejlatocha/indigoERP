using indigoERP.Api.Integracja;
using indigoERP.Domain.Dtos._Wspolne;
using Xunit;

namespace indigoERP.Api.Tests
{
    public class IntegracjaZapisTests
    {
        private static IntegracjaZapisDto Poprawny() => new()
        {
            Typ = IntegracjaTypy.Zadanie,
            Klucz = "ZADANIE:ZGLOSZENIE:15:KROK_2",
            Wersja = 1,
            AplikacjaID = 360,
            Ladunek = new IntegracjaLadunekDto { UsrID = 42, Temat = "Zatwierdź zgłoszenie", Tresc = "Treść" }
        };

        [Fact]
        public void PoprawnyZapisNieMaBledu()
        {
            Assert.Null(IntegracjaZapisValidator.Blad(Poprawny()));
        }

        [Fact]
        public void NieznanyTypJestOdrzucany()
        {
            var dto = Poprawny();
            dto.Typ = "ZDARZENIE";
            Assert.Equal("Nieznany typ zapisu.", IntegracjaZapisValidator.Blad(dto));
        }

        [Fact]
        public void ZbytDlugiKluczJestOdrzucany()
        {
            var dto = Poprawny();
            dto.Klucz = new string('k', 65);
            Assert.Equal("Klucz idempotencji musi mieć od 1 do 64 znaków.", IntegracjaZapisValidator.Blad(dto));
        }

        [Fact]
        public void BrakOdbiorcyJestOdrzucany()
        {
            var dto = Poprawny();
            dto.Ladunek!.UsrID = 0;
            Assert.Equal("Brak odbiorcy (usrID, usrNazwa albo srlNazwa).", IntegracjaZapisValidator.Blad(dto));
        }

        [Fact]
        public void OdbiorcaPoLoginieAlboRoliJestAkceptowany()
        {
            var poLoginie = Poprawny();
            poLoginie.Ladunek!.UsrID = 0;
            poLoginie.Ladunek.UsrNazwa = "alatocha";
            Assert.Null(IntegracjaZapisValidator.Blad(poLoginie));

            var poRoli = Poprawny();
            poRoli.Ladunek!.UsrID = 0;
            poRoli.Ladunek.SrlNazwa = "HCZ-kaizenITSM-Rejestr-Administrator";
            Assert.Null(IntegracjaZapisValidator.Blad(poRoli));
        }

        [Fact]
        public void KluczCzlonkaRoliJestUnikalnyNaOdbiorce()
        {
            var a = IntegracjaZapisService.KluczOdbiorcy("ZADANIE:ZGLOSZENIE:15:KROK_2", 42);
            var b = IntegracjaZapisService.KluczOdbiorcy("ZADANIE:ZGLOSZENIE:15:KROK_2", 43);
            Assert.Equal("ZADANIE:ZGLOSZENIE:15:KROK_2#42", a);
            Assert.NotEqual(a, b);
        }

        [Fact]
        public void KluczCzlonkaRoliDlugiJestSkrotem()
        {
            var klucz = IntegracjaZapisService.KluczOdbiorcy(new string('k', 64), 42);
            Assert.Equal(64, klucz.Length);
            Assert.Equal(klucz, IntegracjaZapisService.KluczOdbiorcy(new string('k', 64), 42));
        }

        [Fact]
        public void NieobslugiwanaWersjaJestOdrzucana()
        {
            var dto = Poprawny();
            dto.Wersja = 2;
            Assert.Equal("Nieobsługiwana wersja ładunku.", IntegracjaZapisValidator.Blad(dto));
        }

        [Fact]
        public void KluczApiPusteOczekiwanieOdrzuca()
        {
            Assert.False(IntegracjaApiKey.Poprawny("cokolwiek", null));
            Assert.False(IntegracjaApiKey.Poprawny("cokolwiek", ""));
        }

        [Fact]
        public void KluczApiZlyLubInnejDlugosciOdrzuca()
        {
            Assert.False(IntegracjaApiKey.Poprawny("zly-klucz", "dobry-klucz-123"));
            Assert.False(IntegracjaApiKey.Poprawny("", "dobry-klucz-123"));
        }

        [Fact]
        public void KluczApiZgodnyAkceptuje()
        {
            Assert.True(IntegracjaApiKey.Poprawny("dobry-klucz-123", "dobry-klucz-123"));
        }
    }
}
