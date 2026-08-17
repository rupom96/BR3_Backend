using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("LPurchaseIn_Additional")]
public partial class LpurchaseInAdditional
{
    [Key]
    [Column("LPurchaseInAdditionalId")]
    public long LpurchaseInAdditionalId { get; set; }

    public Guid LpurchaseId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? VesselNo { get; set; }

    public long? AgentId { get; set; }

    public long? ImporterId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? GatePassNo { get; set; }

    public long? BearerId { get; set; }

    [Column(TypeName = "date")]
    public DateTime? ShipmentDate { get; set; }

    [Column(TypeName = "date")]
    public DateTime? ArrivalDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    [ForeignKey("AgentId")]
    [InverseProperty("LpurchaseInAdditionalAgents")]
    public virtual AllCompany? Agent { get; set; }

    [ForeignKey("BearerId")]
    [InverseProperty("LpurchaseInAdditionals")]
    public virtual Bearer? Bearer { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("LpurchaseInAdditionals")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("ImporterId")]
    [InverseProperty("LpurchaseInAdditionalImporters")]
    public virtual AllCompany? Importer { get; set; }

    [ForeignKey("LpurchaseId")]
    [InverseProperty("LpurchaseInAdditionals")]
    public virtual LpurchaseIn Lpurchase { get; set; } = null!;
}
