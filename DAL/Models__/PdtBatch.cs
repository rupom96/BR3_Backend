using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PDT_Batch")]
public partial class PdtBatch
{
    [Column("btcBatchID")]
    [StringLength(50)]
    [Unicode(false)]
    public string BtcBatchId { get; set; } = null!;

    [Column("btcBatchName")]
    [StringLength(150)]
    [Unicode(false)]
    public string? BtcBatchName { get; set; }

    [Column("btcChainID")]
    [StringLength(50)]
    [Unicode(false)]
    public string? BtcChainId { get; set; }

    [Column("btcEstimatedQuantity")]
    public double? BtcEstimatedQuantity { get; set; }

    [Column("btcStartDate", TypeName = "datetime")]
    public DateTime? BtcStartDate { get; set; }

    [Column("btcEndDate", TypeName = "datetime")]
    public DateTime? BtcEndDate { get; set; }

    [Column("btcEntryBy")]
    [StringLength(50)]
    [Unicode(false)]
    public string? BtcEntryBy { get; set; }

    [Column("btcApproved")]
    [StringLength(50)]
    [Unicode(false)]
    public string? BtcApproved { get; set; }

    [Column("btcApprovedBy")]
    [StringLength(50)]
    [Unicode(false)]
    public string? BtcApprovedBy { get; set; }

    [Column("btcApprovedDate", TypeName = "datetime")]
    public DateTime? BtcApprovedDate { get; set; }

    [Column("btcApprovedTime")]
    [StringLength(11)]
    [Unicode(false)]
    public string? BtcApprovedTime { get; set; }

    [Column("CompanyID")]
    public long? CompanyId { get; set; }

    [Column("CountryID")]
    [StringLength(10)]
    [Unicode(false)]
    public string? CountryId { get; set; }

    [Key]
    public long BatchId { get; set; }

    [InverseProperty("Batch")]
    public virtual ICollection<PdtBatchDetail> PdtBatchDetails { get; } = new List<PdtBatchDetail>();
}
