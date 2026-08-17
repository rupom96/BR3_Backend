using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Mobile_MyList")]
public partial class MobileMyList
{
    [Key]
    public long MyListId { get; set; }

    public long BuyerId { get; set; }

    public long ProductId { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("MobileMyLists")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("MobileMyLists")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("MobileMyLists")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("MobileMyLists")]
    public virtual Product Product { get; set; } = null!;
}
