using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ChargeType")]
public partial class ChargeType
{
    [Key]
    public long ChargeId { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    public long AccountsId { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("AccountsId")]
    [InverseProperty("ChargeTypes")]
    public virtual Account Accounts { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("ChargeTypes")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("ChargeTypes")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [InverseProperty("Charge")]
    public virtual ICollection<ProductCharge> ProductCharges { get; } = new List<ProductCharge>();

    [InverseProperty("Charge")]
    public virtual ICollection<SalesCharge> SalesCharges { get; } = new List<SalesCharge>();

    [InverseProperty("Charge")]
    public virtual ICollection<SalesOrderCharge> SalesOrderCharges { get; } = new List<SalesOrderCharge>();
}
