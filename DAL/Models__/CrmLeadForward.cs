using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CRM_LeadForward")]
public partial class CrmLeadForward
{
    [Key]
    public long SerialNo { get; set; }

    public long BuyerId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ForwardDate { get; set; }

    public long ForwardFrom { get; set; }

    public long ForwardTo { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Reason { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime EntryDate { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("CrmLeadForwards")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("CrmLeadForwards")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("CrmLeadForwardEntryByNavigations")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("ForwardFrom")]
    [InverseProperty("CrmLeadForwardForwardFromNavigations")]
    public virtual SecurityUser ForwardFromNavigation { get; set; } = null!;

    [ForeignKey("ForwardTo")]
    [InverseProperty("CrmLeadForwardForwardToNavigations")]
    public virtual SecurityUser ForwardToNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("CrmLeadForwards")]
    public virtual Location Location { get; set; } = null!;
}
