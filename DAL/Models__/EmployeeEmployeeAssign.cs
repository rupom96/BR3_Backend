using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Employee_EmployeeAssign")]
public partial class EmployeeEmployeeAssign
{
    [Key]
    public long EmployeeAssignId { get; set; }

    public long UserId { get; set; }

    [Column("Employee_EmployeeId")]
    public long EmployeeEmployeeId { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateofEntry { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("EmployeeEmployeeAssigns")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EmployeeEmployeeId")]
    [InverseProperty("EmployeeEmployeeAssigns")]
    public virtual Employee EmployeeEmployee { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("EmployeeEmployeeAssignEntryByNavigations")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("EmployeeEmployeeAssigns")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("EmployeeEmployeeAssignUsers")]
    public virtual SecurityUser User { get; set; } = null!;
}
