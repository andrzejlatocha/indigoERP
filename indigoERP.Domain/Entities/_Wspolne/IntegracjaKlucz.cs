using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace indigoERP.Domain.Entities._Wspolne
{
    /// <summary>Tabela dbo.IntegracjaKlucz: klucz idempotencji zapisów z integracji (np. kaizenITSM). Zapobiega duplikatom przy ponowieniu.</summary>
    [Table("IntegracjaKlucz", Schema = "dbo")]
    public class IntegracjaKlucz
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ikzID { get; set; }
        public string ikzKlucz { get; set; } = string.Empty;
        public string ikzTyp { get; set; } = string.Empty;
        public int ikzRekordID { get; set; }
        public DateTime DataUtworzenie { get; set; }
    }
}
