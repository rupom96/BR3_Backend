using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Project_InventoryExe")]
public partial class ProjectInventoryExe
{
    [Key]
    public long ProjectInventoryExeId { get; set; }

    public long ProductId { get; set; }

    public long ProjectTaskId { get; set; }

    public long ProjectCostPhaseId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfConsumption { get; set; }

    public long? UnitId { get; set; }

    public double UnitCostActual { get; set; }

    public double ActualQuantity { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? PurchaseRef { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EntryTime { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("ProjectInventoryExes")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("ProjectInventoryExes")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("ProjectCostPhaseId")]
    [InverseProperty("ProjectInventoryExes")]
    public virtual ProjectCostPhase ProjectCostPhase { get; set; } = null!;

    [ForeignKey("ProjectTaskId")]
    [InverseProperty("ProjectInventoryExes")]
    public virtual ProjectTask ProjectTask { get; set; } = null!;
}
