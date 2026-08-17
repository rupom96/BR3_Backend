using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("MultipleVoucherMatching")]
public partial class MultipleVoucherMatching
{
    [Key]
    public long MultipleVoucherMatchingId { get; set; }

    public long BiznessEventTypeDetailId { get; set; }

    public long VoucherMatchingId { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("BiznessEventTypeDetailId")]
    [InverseProperty("MultipleVoucherMatchings")]
    public virtual BiznessEventTypeDetail BiznessEventTypeDetail { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("MultipleVoucherMatchings")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("VoucherMatchingId")]
    [InverseProperty("MultipleVoucherMatchings")]
    public virtual VoucherMatching VoucherMatching { get; set; } = null!;
}
