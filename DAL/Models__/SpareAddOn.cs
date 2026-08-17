using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SpareAddOn")]
public partial class SpareAddOn
{
    [Key]
    public long SpareAddOnId { get; set; }

    public long FixedAssetId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? AddonDate { get; set; }

    public long? AccountsId { get; set; }

    public double? Amount { get; set; }

    public long? ProductId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string SerialNo { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string? AdditionalSerial { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    public double? Cost { get; set; }

    public long? EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateofEntry { get; set; }

    [ForeignKey("AccountsId")]
    [InverseProperty("SpareAddOns")]
    public virtual Account? Accounts { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("SpareAddOns")]
    public virtual SecurityUser? EntryByNavigation { get; set; }

    [ForeignKey("FixedAssetId")]
    [InverseProperty("SpareAddOns")]
    public virtual FixedAsset FixedAsset { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("SpareAddOns")]
    public virtual Product? Product { get; set; }
}
