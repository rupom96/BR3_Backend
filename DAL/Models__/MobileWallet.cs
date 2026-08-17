using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("MobileWallet")]
public partial class MobileWallet
{
    [Key]
    public long MobileWalletId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("MobileWallets")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("MobileWallets")]
    public virtual Location Location { get; set; } = null!;

    [InverseProperty("Wallet")]
    public virtual ICollection<MobileWalletTransaction> MobileWalletTransactions { get; } = new List<MobileWalletTransaction>();
}
