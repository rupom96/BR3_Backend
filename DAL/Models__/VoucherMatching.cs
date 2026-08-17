using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("VoucherMatching")]
[Index("VoucherMatchingId", "Initial", Name = "NonClusteredIndex-20150531-141309")]
public partial class VoucherMatching
{
    [Key]
    public long VoucherMatchingId { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string Initial { get; set; } = null!;

    [StringLength(100)]
    public string NumberFormat { get; set; } = null!;

    [StringLength(500)]
    public string Description { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long VoucherSeqNo { get; set; }

    [InverseProperty("VoucherMatching")]
    public virtual ICollection<BiznessEventDetailSubEvent> BiznessEventDetailSubEvents { get; } = new List<BiznessEventDetailSubEvent>();

    [InverseProperty("VoucherMatching")]
    public virtual ICollection<BiznessEventDetail> BiznessEventDetails { get; } = new List<BiznessEventDetail>();

    [InverseProperty("VoucherMatching")]
    public virtual ICollection<BiznessEventTypeDetail> BiznessEventTypeDetails { get; } = new List<BiznessEventTypeDetail>();

    [InverseProperty("VoucherMatching")]
    public virtual ICollection<MultipleVoucherMatching> MultipleVoucherMatchings { get; } = new List<MultipleVoucherMatching>();

    [InverseProperty("VoucherMatching")]
    public virtual ICollection<VoucherMatchingDetail> VoucherMatchingDetails { get; } = new List<VoucherMatchingDetail>();
}
