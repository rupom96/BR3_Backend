using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("AdjustmentRequisitionDetail")]
[Index("Date", Name = "Ind")]
public partial class AdjustmentRequisitionDetail
{
    [Key]
    public Guid AdjustmentRequisitionDetailId { get; set; }

    public Guid AdjustmentRequisitionId { get; set; }

    public long? BiznessEventTypeId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? AddOrDeduct { get; set; }

    public double? Amount { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Date { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Reason { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? RefNo { get; set; }

    [ForeignKey("AdjustmentRequisitionId")]
    [InverseProperty("AdjustmentRequisitionDetails")]
    public virtual AdjustmentRequisition AdjustmentRequisition { get; set; } = null!;

    [InverseProperty("AdjustmentRequisitionDetail")]
    public virtual ICollection<Adjustment> Adjustments { get; } = new List<Adjustment>();

    [ForeignKey("BiznessEventTypeId")]
    [InverseProperty("AdjustmentRequisitionDetails")]
    public virtual BiznessEventType? BiznessEventType { get; set; }
}
