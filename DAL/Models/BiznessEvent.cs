using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace DAL.Models
{
    [Table("BiznessEvent")]
    public class BiznessEvent
    {

        [Key]
        public long BiznessEventId { get; set; }
        [StringLength(30)]
        [Unicode(false)]
        public string Name { get; set; } = null!;
        public long MenuId { get; set; }
        public bool StockInvolved { get; set; }
        public bool? AccVoucherInvolved { get; set; }
        public bool? Approval { get; set; }
        public bool? DataImport { get; set; }
        [StringLength(200)]
        [Unicode(false)]
        public string? DataImportTableString { get; set; }
        [StringLength(200)]
        [Unicode(false)]
        public string? DataImportFieldConversionString { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime DateOfEntry { get; set; }
        public bool? ActionSpecificEvent { get; set; }

    }
}
