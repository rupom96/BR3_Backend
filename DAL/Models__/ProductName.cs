using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Product_Name")]
public partial class ProductName
{
    [Key]
    public long ProductNameId { get; set; }

    public long ProductId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? ShortName { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? WebName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? CallCenterName { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? PublishToWeb { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("ProductNames")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("ProductNames")]
    public virtual Product Product { get; set; } = null!;
}
