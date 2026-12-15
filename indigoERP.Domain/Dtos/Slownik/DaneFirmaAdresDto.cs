using System.ComponentModel.DataAnnotations;

namespace indigoERP.Domain.Dtos._Slownik
{
    public class DaneFirmaAdresDto
    {
        public int fadID { get; set; }

        public int fadDaneFirmaID { get; set; }

        public int adrID { get; set; }

        [Required(ErrorMessage = "Typ adresu jest wymagany.")]
        public int adrAdresTypID { get; set; }

        public string? adrAdresTypNazwa { get; set; }

        public int adrKrajID { get; set; }

        public string? adrKrajNazwa { get; set; }

        [Required(ErrorMessage = "Miejscowość jest wymagana.")]
        public int adrMiejscowoscID { get; set; }

        public string? adrMiejscowoscNazwa { get; set; }

        public int? adrPocztaID { get; set; }

        public string? adrPocztaNazwa { get; set; }

        [StringLength(20)]
        public string? adrKodPoczta { get; set; }

        [StringLength(100)]
        public string? adrUlica { get; set; }

        [Required(ErrorMessage = "Numer domu jest wymagany.")]
        [StringLength(10)]
        public string adrDom { get; set; } = string.Empty;

        [StringLength(10)]
        public string? adrLokal { get; set; }

        public DateTime adrDataRozpoczecie { get; set; } = DateTime.Today;

        public DateTime adrDataZakonczenie { get; set; } = new DateTime(2099, 12, 31);
    }
}