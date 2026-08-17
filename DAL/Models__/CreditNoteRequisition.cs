using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CreditNoteRequisition")]
[Index("CreditNoteRequisitionId", "RequisitionNo", "Date", "Approved", "CompanyId", "LocationId", Name = "NonClusteredIndex-20150531-134234")]
public partial class CreditNoteRequisition
{
    [Key]
    public long CreditNoteRequisitionId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string RequisitionNo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? Date { get; set; }

    public long BuyerId { get; set; }

    public double Total { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    public long RequsitionBy { get; set; }

    public long? RequisitionRequestedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("CreditNoteRequisitionApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("CreditNoteRequisitions")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("CreditNoteRequistion")]
    public virtual ICollection<CreditNoteRequistionDetail> CreditNoteRequistionDetails { get; } = new List<CreditNoteRequistionDetail>();

    [ForeignKey("LocationId")]
    [InverseProperty("CreditNoteRequisitions")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("RequisitionRequestedBy")]
    [InverseProperty("CreditNoteRequisitions")]
    public virtual Employee? RequisitionRequestedByNavigation { get; set; }

    [ForeignKey("RequsitionBy")]
    [InverseProperty("CreditNoteRequisitionRequsitionByNavigations")]
    public virtual SecurityUser RequsitionByNavigation { get; set; } = null!;
}
