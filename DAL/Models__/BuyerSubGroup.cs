using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("BuyerSubGroup")]
public partial class BuyerSubGroup
{
    [Key]
    public long BuyerSubGroupId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    public long BuyerGroupId { get; set; }

    public long? EnteredBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long? CompanyId { get; set; }

    public long? LocationId { get; set; }

    [ForeignKey("BuyerGroupId")]
    [InverseProperty("BuyerSubGroups")]
    public virtual BuyerGroup BuyerGroup { get; set; } = null!;

    [InverseProperty("BuyerSubGroup")]
    public virtual ICollection<Buyer> Buyers { get; } = new List<Buyer>();

    [ForeignKey("CompanyId")]
    [InverseProperty("BuyerSubGroups")]
    public virtual Company? Company { get; set; }

    [ForeignKey("EnteredBy")]
    [InverseProperty("BuyerSubGroups")]
    public virtual SecurityUser? EnteredByNavigation { get; set; }

    [ForeignKey("LocationId")]
    [InverseProperty("BuyerSubGroups")]
    public virtual Location? Location { get; set; }
}
