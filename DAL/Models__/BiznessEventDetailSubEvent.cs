using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("BiznessEventDetailSubEvent")]
[Index("BiznessEventDetailSubEventId", "BiznessEventId", "SubEventName", Name = "NonClusteredIndex-20190212-111638")]
public partial class BiznessEventDetailSubEvent
{
    [Key]
    public long BiznessEventDetailSubEventId { get; set; }

    public long? BiznessEventId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? SubEventName { get; set; }

    public long? VoucherMatchingId { get; set; }

    [ForeignKey("BiznessEventId")]
    [InverseProperty("BiznessEventDetailSubEvents")]
    public virtual BiznessEvent? BiznessEvent { get; set; }

    [InverseProperty("Subevent")]
    public virtual ICollection<PostedTransaction> PostedTransactions { get; } = new List<PostedTransaction>();

    [InverseProperty("BiznessEventDetailSubEvent")]
    public virtual ICollection<ProductTax> ProductTaxes { get; } = new List<ProductTax>();

    [InverseProperty("Subevent")]
    public virtual ICollection<VoucherDetail> VoucherDetails { get; } = new List<VoucherDetail>();

    [ForeignKey("VoucherMatchingId")]
    [InverseProperty("BiznessEventDetailSubEvents")]
    public virtual VoucherMatching? VoucherMatching { get; set; }
}
