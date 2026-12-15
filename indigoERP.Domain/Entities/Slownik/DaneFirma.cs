using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using indigoERP.Domain.Common;

namespace indigoERP.Domain.Entities._Slownik
{
    // Tabela dbo.DaneFirma (dane firm grupy).
    public partial class DaneFirma : AuditableEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int stfID { get; set; }
        public string? stfOrganizacja { get; set; }
        public string? stfNip { get; set; }
        public string? stfRegon { get; set; }
        public string? stfKrs { get; set; }
        public string? stfBdo { get; set; }
        public string? stfNcage { get; set; }
        public string? stfNazwaKrotka { get; set; }
        public string? stfNazwa { get; set; }
        public string? stfNazwaPlatnik { get; set; }
        public byte[]? stfLogo { get; set; }
        public string? stfLogoUrl { get; set; }
        public string? stfStopka { get; set; }
        public string? stfStatus { get; set; }
    }
}