using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("BuyerLedgerGroup")]
public partial class BuyerLedgerGroup
{
    [Key]
    public long BuyerLedgerGroupId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string? LedgerDetail { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EntryDate { get; set; }

    public long CompanyId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ContactNo { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? ContactPerson { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Address { get; set; }

    [InverseProperty("BuyerLedgerGroup")]
    public virtual ICollection<BuyerLedgerGroupAssign> BuyerLedgerGroupAssigns { get; } = new List<BuyerLedgerGroupAssign>();

    [ForeignKey("CompanyId")]
    [InverseProperty("BuyerLedgerGroups")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("BuyerLedgerGroups")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [InverseProperty("BuyerLedgerGroup")]
    public virtual ICollection<InvoiceTemplate> InvoiceTemplates { get; } = new List<InvoiceTemplate>();
}
