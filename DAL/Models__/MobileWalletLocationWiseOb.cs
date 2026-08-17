using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("MobileWalletLocationWiseOB")]
public partial class MobileWalletLocationWiseOb
{
    [Key]
    [Column("MobileWalletLocationWiseOBId")]
    public long MobileWalletLocationWiseObid { get; set; }

    public long? LocationId { get; set; }

    public long? WalletId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? OpeningDate { get; set; }

    [Column(TypeName = "decimal(18, 0)")]
    public decimal? OpeningBalance { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("MobileWalletLocationWiseObs")]
    public virtual Company Company { get; set; } = null!;
}
