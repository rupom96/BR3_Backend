using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("RechargeManagement")]
public partial class RechargeManagement
{
    [Key]
    public long RechargeManagementId { get; set; }

    public long? CustomerId { get; set; }

    public long? ProductId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Serial { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Date { get; set; }

    public double? RechargeAmount { get; set; }

    public long? EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long? CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("RechargeManagements")]
    public virtual Company? Company { get; set; }

    [ForeignKey("CustomerId")]
    [InverseProperty("RechargeManagements")]
    public virtual Buyer? Customer { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("RechargeManagements")]
    public virtual SecurityUser? EntryByNavigation { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("RechargeManagements")]
    public virtual Product? Product { get; set; }
}
