using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Product_Accounts")]
public partial class ProductAccount
{
    [Key]
    public long ProductAccountsId { get; set; }

    public long ProductId { get; set; }

    public long BiznessEventId { get; set; }

    public long BiznessEventTypeId { get; set; }

    public long AccountsId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("ProductAccounts")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("ProductAccounts")]
    public virtual Product Product { get; set; } = null!;
}
