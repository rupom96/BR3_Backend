using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("VisitConvence")]
public partial class VisitConvence
{
    [Key]
    public long VisitConvenceId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string VisitConvenceBillNo { get; set; } = null!;

    public double TotalAmount { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string Approved { get; set; } = null!;

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovedDate { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancelledDate { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("VisitConvenceApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("CancelledBy")]
    [InverseProperty("VisitConvenceCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("VisitConvences")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("VisitConvenceEntryByNavigations")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("VisitConvences")]
    public virtual Location Location { get; set; } = null!;

    [InverseProperty("VisitConvence")]
    public virtual ICollection<VisitConvenceDetail> VisitConvenceDetails { get; } = new List<VisitConvenceDetail>();
}
