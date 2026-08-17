using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.VMModel
{
    public class AccountCustom_VM
    {
        public long AccountsId { get; set; }

        public int AccGroupId { get; set; }

        public long AccSubGroupId { get; set; }

        public long ControlAccountIdBank { get; set; }

        public long ControlAccountIdCash { get; set; }


        public long SubsidiaryAccountIdBank { get; set; }

        public long SubsidiaryAccountIdCash { get; set; }

        public List<long?>? SubsidiaryAccountIdsCash { get; set; }
        public List<long?>? SubsidiaryAccountIdsBank { get; set; }
        public List<long?>? ControlAccountIdsBank { get; set; }
        public List<long?>? ControlAccountIdsCash { get; set; }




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
