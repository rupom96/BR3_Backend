using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("BuyerMedicalRequest")]
public partial class BuyerMedicalRequest
{
    [Key]
    public long BuyerMedicalRequestId { get; set; }

    public long BuyerId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Problem { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? ProblemDetail { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? FirstApproved { get; set; }

    public long? FirstApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FirstApprovalDateTime { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? SecondApproved { get; set; }

    public long? SecondApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? SecondApprovalDateTime { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? SecondApprovalNote { get; set; }

    public double TotalCost { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? ThirdApproved { get; set; }

    public long? ThirdApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ThirdApprovalDateTime { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? ThirdApprovalNote { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("BuyerMedicalRequests")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("BuyerMedicalRequests")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("BuyerMedicalRequestEntryByNavigations")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("FirstApprovedBy")]
    [InverseProperty("BuyerMedicalRequestFirstApprovedByNavigations")]
    public virtual SecurityUser? FirstApprovedByNavigation { get; set; }

    [ForeignKey("SecondApprovedBy")]
    [InverseProperty("BuyerMedicalRequestSecondApprovedByNavigations")]
    public virtual SecurityUser? SecondApprovedByNavigation { get; set; }

    [ForeignKey("ThirdApprovedBy")]
    [InverseProperty("BuyerMedicalRequestThirdApprovedByNavigations")]
    public virtual SecurityUser? ThirdApprovedByNavigation { get; set; }
}
