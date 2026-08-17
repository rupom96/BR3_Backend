using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("BuyerDesignation")]
public partial class BuyerDesignation
{
    [Key]
    public long BuyerDesignationId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    public long? EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long? CompanyId { get; set; }

    [StringLength(50)]
    public string? NativeNameBangla { get; set; }

    [InverseProperty("BuyerDesignation")]
    public virtual ICollection<BuyerAdditional> BuyerAdditionals { get; } = new List<BuyerAdditional>();

    [ForeignKey("CompanyId")]
    [InverseProperty("BuyerDesignations")]
    public virtual Company? Company { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("BuyerDesignations")]
    public virtual SecurityUser? EntryByNavigation { get; set; }
}
