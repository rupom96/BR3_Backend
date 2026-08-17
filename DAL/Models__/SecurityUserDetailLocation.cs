using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SecurityUserDetailLocation")]
public partial class SecurityUserDetailLocation
{
    [Key]
    public long SecurityUserDetailLocationId { get; set; }

    public long SecurityUserId { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("SecurityUserDetailLocations")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("SecurityUserDetailLocations")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("SecurityUserId")]
    [InverseProperty("SecurityUserDetailLocations")]
    public virtual SecurityUser SecurityUser { get; set; } = null!;
}
