using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Mobile_Banners")]
public partial class MobileBanner
{
    [Key]
    public long BannerId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Caption { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Picture { get; set; }

    public string? Hyperlink { get; set; }

    public long? EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long? CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("MobileBanners")]
    public virtual Company? Company { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("MobileBanners")]
    public virtual SecurityUser? EntryByNavigation { get; set; }
}
