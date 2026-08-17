using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class ChequeDetail
    {

        [Key]
        public Guid ChequeDetailId { get; set; }

        public Guid CollectionId { get; set; }

        [StringLength(30)]
        [Unicode(false)]
        public string ChequeNo { get; set; } = null!;

        public long BankId { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime ChequeDate { get; set; }

        public double ChequeAmount { get; set; }

        [StringLength(1)]
        [Unicode(false)]
        public string? CqdCollected { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? SendDate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? HonorDate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? Date { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime Dateofentry { get; set; }

        public long? SendBankId { get; set; }

        [StringLength(100)]
        [Unicode(false)]
        public string? Disreason { get; set; }

        [StringLength(100)]
        [Unicode(false)]
        public string? Remarks { get; set; }

        [Column(TypeName = "numeric(18, 0)")]
        public decimal? Frequency { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CommitmentDate { get; set; }

        [StringLength(20)]
        [Unicode(false)]
        public string? CardType { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ExpiryDate { get; set; }

        [StringLength(20)]
        [Unicode(false)]
        public string? AuthorizationNo { get; set; }

        [Column("EMIId")]
        public long? Emiid { get; set; }

        [Column("EMIDeductionPercentage")]
        public double? EmideductionPercentage { get; set; }

        [Column("POSMachineBankId")]
        public long? PosmachineBankId { get; set; }

        public double? BankCharge { get; set; }

        public double? CashBackAmount { get; set; }

    }
}
