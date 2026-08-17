using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("AdjustmentNo")]
public partial class AdjustmentNo
{
    [Key]
    public long AdjustmentNoId { get; set; }

    [Column("AdjustmentNo")]
    [StringLength(50)]
    public string AdjustmentNo1 { get; set; } = null!;

    [StringLength(4)]
    public string Year { get; set; } = null!;

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("AdjustmentNos")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("AdjustmentNos")]
    public virtual Location Location { get; set; } = null!;
}
