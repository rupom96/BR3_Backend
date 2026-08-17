using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Project_User")]
public partial class ProjectUser
{
    [Key]
    public long ProjectUserId { get; set; }

    [StringLength(20)]
    public string NameInProject { get; set; } = null!;

    public long? UnitId { get; set; }

    public double? Cost { get; set; }

    [Column("OTCost")]
    public double? Otcost { get; set; }

    public double? CurrencyRate { get; set; }

    public long? UserId { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("ProjectUsers")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("ProjectUsers")]
    public virtual SecurityUser? User { get; set; }
}
