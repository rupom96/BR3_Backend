using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CreditManagementLog")]
public partial class CreditManagementLog
{
    [Key]
    public Guid CreditManagementLogId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public long BuyerId { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string Description { get; set; } = null!;

    [StringLength(10)]
    [Unicode(false)]
    public string? Status { get; set; }

    public long EnteredBy { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("CreditManagementLogs")]
    public virtual Buyer Buyer { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("CreditManagementLogs")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EnteredBy")]
    [InverseProperty("CreditManagementLogs")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;
}
