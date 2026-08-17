using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Project_Inventory")]
public partial class ProjectInventory
{
    [Key]
    public long ProjectInventoryId { get; set; }

    public long ProjectTaskId { get; set; }

    public long ProjectId { get; set; }

    public long ProjectCostPhaseId { get; set; }

    public long ProductId { get; set; }

    [Column("UOM")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Uom { get; set; }

    public double? CostUnit { get; set; }

    public double? Qty { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LatestPossibleTime { get; set; }

    public long? PreferredSupplierdId { get; set; }

    public long? PreferredBrandId { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? InventorySource { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("ProjectInventories")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("ProjectId")]
    [InverseProperty("ProjectInventories")]
    public virtual Project Project { get; set; } = null!;

    [ForeignKey("ProjectCostPhaseId")]
    [InverseProperty("ProjectInventories")]
    public virtual ProjectCostPhase ProjectCostPhase { get; set; } = null!;

    [ForeignKey("ProjectTaskId")]
    [InverseProperty("ProjectInventories")]
    public virtual ProjectTask ProjectTask { get; set; } = null!;
}
