using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using indigoERP.Domain.Common;

namespace indigoERP.Domain.Entities._Slownik
{
    // Tabela dbo.DaneFirmaKontakt: powiązanie firmy z kontaktem (dbo.Kontakt).
    public partial class DaneFirmaKontakt : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int fkoID { get; set; }
        public int? fkoDaneFirmaID { get; set; }
        public int? fkoKontaktID { get; set; }
        public string? fkoStatus { get; set; }
    }
}