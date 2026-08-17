using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Location")]
[Index("LocationId", "Code", "Name", "CompanyId", Name = "NonClusteredIndex-20150531-134756")]
public partial class Location
{
    [Key]
    public long LocationId { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    [StringLength(100)]
    public string Name { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime DateofEntry { get; set; }

    public bool LoginLocation { get; set; }

    public long CompanyId { get; set; }

    public bool? PipeLineStockLocation { get; set; }

    public long? EntryBy { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Address { get; set; }

    public long? ParentLocation { get; set; }

    [StringLength(100)]
    public string? NativeNameBangla { get; set; }

  

    [ForeignKey("CompanyId")]
    [InverseProperty("Locations")]
    public virtual Company Company { get; set; } = null!;

   

    [ForeignKey("EntryBy")]
    [InverseProperty("Locations")]
    public virtual SecurityUser? EntryByNavigation { get; set; }

   

    [ForeignKey("ParentLocation")]
    [InverseProperty("InverseParentLocationNavigation")]
    public virtual Location? ParentLocationNavigation { get; set; }

   
   
}
