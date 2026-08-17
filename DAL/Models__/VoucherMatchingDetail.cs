using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("VoucherMatchingDetail")]
public partial class VoucherMatchingDetail
{
    [Key]
    public long VoucherMatchingDetailId { get; set; }

    public long VoucherMatchingId { get; set; }

    [StringLength(10)]
    public string VoucherSeqNo { get; set; } = null!;

    [StringLength(200)]
    public string Particulars { get; set; } = null!;

    public long AccountsId { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string DrCr { get; set; } = null!;

    [StringLength(2000)]
    [Unicode(false)]
    public string? DataSourse { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? AccountSource { get; set; }

    [ForeignKey("AccountsId")]
    [InverseProperty("VoucherMatchingDetails")]
    public virtual Account Accounts { get; set; } = null!;

    [ForeignKey("VoucherMatchingId")]
    [InverseProperty("VoucherMatchingDetails")]
    public virtual VoucherMatching VoucherMatching { get; set; } = null!;
}
