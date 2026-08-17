using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("CashFlowCategorySetup")]
public partial class CashFlowCategorySetup
{
    [Key]
    [Column("CashFlowCatID")]
    public long CashFlowCatId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string CategoryName { get; set; } = null!;

    public int SortingSerial { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    public long CompanyId { get; set; }

    [InverseProperty("CashFlowCat")]
    public virtual ICollection<Account> Accounts { get; } = new List<Account>();

    [ForeignKey("CompanyId")]
    [InverseProperty("CashFlowCategorySetups")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("CashFlowCategorySetups")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;
}
