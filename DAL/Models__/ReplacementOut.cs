using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ReplacementOut")]
[Index("ReplacementOutNo", Name = "NonClusteredIndex-20150329-135930")]
[Index("ReplacementOutId", "ReplacementOutNo", "Date", "Approved", "ApprovedBy", "CompanyId", "LocationId", Name = "NonClusteredIndex-20150531-135738")]
public partial class ReplacementOut
{
    [Key]
    public long ReplacementOutId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string ReplacementOutNo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public long IssuedBy { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Approvaltime { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long SupplierId { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    public long? CurrierId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? AirWayNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CurrierDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfSending { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? RefNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? TentativeRefundDate { get; set; }

    public long? BearerId { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("ReplacementOutApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("BearerId")]
    [InverseProperty("ReplacementOuts")]
    public virtual Bearer? Bearer { get; set; }

    [ForeignKey("CancelledBy")]
    [InverseProperty("ReplacementOutCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("ReplacementOuts")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("CurrierId")]
    [InverseProperty("ReplacementOuts")]
    public virtual AllCompany? Currier { get; set; }

    [ForeignKey("IssuedBy")]
    [InverseProperty("ReplacementOutIssuedByNavigations")]
    public virtual SecurityUser IssuedByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("ReplacementOuts")]
    public virtual Location Location { get; set; } = null!;

    [InverseProperty("ReplacementOut")]
    public virtual ICollection<ReplacedProductInDetail> ReplacedProductInDetails { get; } = new List<ReplacedProductInDetail>();

    [InverseProperty("ReplacementOut")]
    public virtual ICollection<ReplacementOutDetail> ReplacementOutDetails { get; } = new List<ReplacementOutDetail>();

    [ForeignKey("SupplierId")]
    [InverseProperty("ReplacementOuts")]
    public virtual Supplier Supplier { get; set; } = null!;
}
