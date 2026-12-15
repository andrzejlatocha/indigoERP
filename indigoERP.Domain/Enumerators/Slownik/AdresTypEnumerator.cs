using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace indigoERP.Domain.Enumerators._Slownik
{
    // Typ adresu (dic.AdresTyp) - tylko odczyt, lista wyboru w formularzach.
    [Table("AdresTyp", Schema = "dic")]
    public class AdresTypEnumerator
    {
        [Key]
        public int atpID { get; set; }
        public string atpNazwa { get; set; } = string.Empty;
        public string atpStatus { get; set; } = string.Empty;
    }
}