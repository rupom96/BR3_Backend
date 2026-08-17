using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ChequeBook")]
public partial class ChequeBook
{
    [Key]
    public long ChequeBookId { get; set; }

    public long? BankId { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? LeafSerialFrom { get; set; }

    [Column(TypeName = "numeric(18, 0)")]
    public decimal? LeafSerialTo { get; set; }

    public long? EnterdBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EntryDate { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovalDate { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("ChequeBookApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("BankId")]
    [InverseProperty("ChequeBooks")]
    public virtual Bank? Bank { get; set; }

    [InverseProperty("ChequeBook")]
    public virtual ICollection<ChequeBookDetail> ChequeBookDetails { get; } = new List<ChequeBookDetail>();

    [ForeignKey("EnterdBy")]
    [InverseProperty("ChequeBookEnterdByNavigations")]
    public virtual SecurityUser? EnterdByNavigation { get; set; }
}
