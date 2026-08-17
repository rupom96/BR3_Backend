using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("AMC")]
public partial class Amc
{
    [Key]
    [Column("AMCId")]
    public long Amcid { get; set; }

    [Column("AMCNo")]
    [StringLength(30)]
    [Unicode(false)]
    public string Amcno { get; set; } = null!;

    public long? VendorId { get; set; }

    [Column("AMCDate", TypeName = "datetime")]
    public DateTime? Amcdate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ContractNo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ContractDate { get; set; }

    public long? EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateofEntry { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancelledDate { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ApprovalDate { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long FixedAssetId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? SerialNo { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? AdditionalSerial { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("AmcApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("CancelledBy")]
    [InverseProperty("AmcCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("AmcEntryByNavigations")]
    public virtual SecurityUser? EntryByNavigation { get; set; }

    [ForeignKey("FixedAssetId")]
    [InverseProperty("Amcs")]
    public virtual FixedAsset FixedAsset { get; set; } = null!;

    [ForeignKey("VendorId")]
    [InverseProperty("Amcs")]
    public virtual Supplier? Vendor { get; set; }
}
