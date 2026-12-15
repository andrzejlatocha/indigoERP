using System.ComponentModel.DataAnnotations;

namespace indigoERP.Domain.Dtos._Slownik
{
    public class DaneFirmaKontaktDto
    {
        public int fkoID { get; set; }

        public int fkoDaneFirmaID { get; set; }

        public int kntID { get; set; }

        [Required(ErrorMessage = "Typ kontaktu jest wymagany.")]
        public int kntTypKontaktID { get; set; }

        public string? kntTypOpis { get; set; }

        [Required(ErrorMessage = "Kontakt jest wymagany.")]
        [StringLength(100)]
        public string kntKontakt { get; set; } = string.Empty;

        [StringLength(100)]
        public string? kntMaska { get; set; }

        [StringLength(500)]
        public string? kntUwaga { get; set; }
    }
}