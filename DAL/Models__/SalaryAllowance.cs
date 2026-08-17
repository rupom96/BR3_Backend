using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SalaryAllowance")]
public partial class SalaryAllowance
{
    [Key]
    public long Id { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [StringLength(300)]
    [Unicode(false)]
    public string? Description { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Type { get; set; } = null!;

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long CompanyId { get; set; }

    public int SequenceNo { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("SalaryAllowances")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("Allowance")]
    public virtual ICollection<EmployeeGeneratedSalaryDetail> EmployeeGeneratedSalaryDetails { get; } = new List<EmployeeGeneratedSalaryDetail>();

    [ForeignKey("EntryBy")]
    [InverseProperty("SalaryAllowances")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;
}
