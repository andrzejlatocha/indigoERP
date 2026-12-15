using System.ComponentModel.DataAnnotations;

namespace indigoERP.Domain.Dtos._Slownik
{
    // Typ kontaktu do listy wyboru (enum.TypKontakt).
    public class TypKontaktLookupDto
    {
        public int tkoID { get; set; }
        public string tkoOpis { get; set; } = string.Empty;
    }
}