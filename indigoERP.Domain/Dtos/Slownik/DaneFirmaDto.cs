using System.ComponentModel.DataAnnotations;

namespace indigoERP.Domain.Dtos._Slownik
{
    public class DaneFirmaDto
    {
        public int stfID { get; set; }

        [StringLength(3)]
        public string? stfOrganizacja { get; set; }

        [StringLength(13)]
        public string? stfNip { get; set; }

        [StringLength(12)]
        public string? stfRegon { get; set; }

        [StringLength(10)]
        public string? stfKrs { get; set; }

        [StringLength(10)]
        public string? stfBdo { get; set; }

        [StringLength(10)]
        public string? stfNcage { get; set; }

        [Required(ErrorMessage = "Nazwa krótka jest wymagana.")]
        [StringLength(100)]
        public string stfNazwaKrotka { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nazwa firmy jest wymagana.")]
        [StringLength(500)]
        public string stfNazwa { get; set; } = string.Empty;

        [StringLength(30)]
        public string? stfNazwaPlatnik { get; set; }

        [StringLength(150)]
        [Url(ErrorMessage = "Adres logo musi być poprawnym adresem URL.")]
        public string? stfLogoUrl { get; set; }

        [StringLength(4000)]
        public string? stfStopka { get; set; }

        [Required(ErrorMessage = "Status jest wymagany.")]
        [StringLength(1)]
        public string stfStatus { get; set; } = "2";
    }
}