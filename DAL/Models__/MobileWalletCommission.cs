using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("MobileWalletCommission")]
public partial class MobileWalletCommission
{
    [Key]
    public long CommissionId { get; set; }

    public long? WalletId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Date { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? Type { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [Column(TypeName = "decimal(18, 3)")]
    public decimal? CommissionRateApps { get; set; }

    [Column(TypeName = "decimal(18, 3)")]
    public decimal? CommissionRateManual { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("MobileWalletCommissions")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("MobileWalletCommissions")]
    public virtual Location Location { get; set; } = null!;
}
