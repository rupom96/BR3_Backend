using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ChallanReturn")]
public partial class ChallanReturn
{
    [Key]
    [Column("ChallanReturnID")]
    public long ChallanReturnId { get; set; }

    [StringLength(35)]
    [Unicode(false)]
    public string ChallanReturnNo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public long BuyerId { get; set; }

    public long ChallanReturnTypeId { get; set; }

    public double? Total { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    public long UserId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovalTime { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    public Guid? VoucherId { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    public long ProjectId { get; set; }

    public double CurrencyRate { get; set; }

    public long? ReturnBy { get; set; }

    public long? ReceiveBy { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("ChallanReturnApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("ChallanReturns")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CancelledBy")]
    [InverseProperty("ChallanReturnCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [InverseProperty("ChallanReturn")]
    public virtual ICollection<ChallanReturnDetailSerial> ChallanReturnDetailSerials { get; } = new List<ChallanReturnDetailSerial>();

    [InverseProperty("ChallanReturn")]
    public virtual ICollection<ChallanReturnDetail> ChallanReturnDetails { get; } = new List<ChallanReturnDetail>();

    [ForeignKey("CompanyId")]
    [InverseProperty("ChallanReturns")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("ChallanReturns")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("ProjectId")]
    [InverseProperty("ChallanReturns")]
    public virtual Project Project { get; set; } = null!;

    [ForeignKey("ReceiveBy")]
    [InverseProperty("ChallanReturnReceiveByNavigations")]
    public virtual Employee? ReceiveByNavigation { get; set; }

    [ForeignKey("ReturnBy")]
    [InverseProperty("ChallanReturnReturnByNavigations")]
    public virtual Employee? ReturnByNavigation { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("ChallanReturnUsers")]
    public virtual SecurityUser User { get; set; } = null!;

    [ForeignKey("VoucherId")]
    [InverseProperty("ChallanReturns")]
    public virtual Voucher? Voucher { get; set; }
}
