using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("PDT_BatchDetail")]
public partial class PdtBatchDetail
{
    [Key]
    public long BatchDetailId { get; set; }

    public long BatchId { get; set; }

    public Guid? JobOrderDetailId { get; set; }

    public long ProductId { get; set; }

    [Column("ChainID")]
    [StringLength(50)]
    [Unicode(false)]
    public string ChainId { get; set; } = null!;

    public double? EstimatedQuantity { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EntryDate { get; set; }

    public long? EntryBy { get; set; }

    [ForeignKey("BatchId")]
    [InverseProperty("PdtBatchDetails")]
    public virtual PdtBatch Batch { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("PdtBatchDetails")]
    public virtual SecurityUser? EntryByNavigation { get; set; }
}
