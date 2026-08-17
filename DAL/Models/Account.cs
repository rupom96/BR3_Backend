using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DAL.Models
{
    [Index("Name", Name = "NonClusteredIndex-20150601-141934")]
    [Index("AccountsId", "CompanyId", "LocationId", Name = "NonClusteredIndex-20150601-141947")]
    public partial class Account
    {
        [Key]
        public long AccountsId { get; set; }

        public int AccGroupId { get; set; }

        public long AccSubGroupId { get; set; }

        public long ControlAccountId { get; set; }

        public long SubsidiaryAccountId { get; set; }

        [StringLength(30)]
        [Unicode(false)]
        public string? Code { get; set; }

        [StringLength(100)]
        [Unicode(false)]
        public string Name { get; set; } = null!;

        [Column(TypeName = "datetime")]
        public DateTime OpeningDate { get; set; }

        public double OpeningBalance { get; set; }

        [StringLength(6)]
        [Unicode(false)]
        public string BalanceType { get; set; } = null!;

        [StringLength(16)]
        [Unicode(false)]
        public string StatementType { get; set; } = null!;

        public long CompanyId { get; set; }

        [StringLength(255)]
        [Unicode(false)]
        public string? Notes { get; set; }

        public long LocationId { get; set; }

        public long EnteredBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime DateOfEntry { get; set; }

        public double? CurrencyRate { get; set; }

        [Required]
        public bool? IsActive { get; set; }

        [StringLength(1)]
        [Unicode(false)]
        public string? AccountsAnalysis { get; set; }

        [Column("CashFlowCatID")]
        public long? CashFlowCatId { get; set; }

        [StringLength(50)]
        [Unicode(false)]
        public string? BalancingOnCashFlow { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ReSetCurrencyDate { get; set; }

        public double? ReSetCurrencyRate { get; set; }


    }

}
