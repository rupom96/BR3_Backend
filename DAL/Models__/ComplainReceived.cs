using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ComplainReceived")]
[Index("LocationId", "Approved", "ComplainReceivedId", "BuyerId", Name = "_dta_index_ComplainReceived_20_1410104064__K15_K6_K1_K13_2_3_5")]
[Index("Approved", "Date", "BuyerId", Name = "cmp1")]
[Index("ComplainNo", Name = "complain")]
[Index("Approved", "CompanyId", "Date", Name = "new111")]
public partial class ComplainReceived
{
    [Key]
    public long ComplainReceivedId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string ComplainNo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public long ReceivedBy { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Approvaltime { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? AllFixed { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? OnCondition { get; set; }

    [Column("ETD", TypeName = "datetime")]
    public DateTime? Etd { get; set; }

    public long BuyerId { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Complainer { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? MobileNo { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("ComplainReceivedApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("ComplainReceiveds")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CancelledBy")]
    [InverseProperty("ComplainReceivedCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("ComplainReceiveds")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("ComplainReceived")]
    public virtual ICollection<ComplainReceivedDetailProblem> ComplainReceivedDetailProblems { get; } = new List<ComplainReceivedDetailProblem>();

    [InverseProperty("ComplainReceived")]
    public virtual ICollection<ComplainReceivedDetail> ComplainReceivedDetails { get; } = new List<ComplainReceivedDetail>();

    [InverseProperty("Complain")]
    public virtual ICollection<CustomerDeliveryDetail> CustomerDeliveryDetails { get; } = new List<CustomerDeliveryDetail>();

    [ForeignKey("LocationId")]
    [InverseProperty("ComplainReceiveds")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("ReceivedBy")]
    [InverseProperty("ComplainReceivedReceivedByNavigations")]
    public virtual SecurityUser ReceivedByNavigation { get; set; } = null!;

    [InverseProperty("ComplainReceived")]
    public virtual ICollection<ReplacementOutDetail> ReplacementOutDetails { get; } = new List<ReplacementOutDetail>();
}
