using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Employee_LocationAssign")]
public partial class EmployeeLocationAssign
{
    [Key]
    public long LocationAssignId { get; set; }

    public long UserId { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "date")]
    public DateTime DateofEntry { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("EmployeeLocationAssigns")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("EmployeeLocationAssignEntryByNavigations")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("EmployeeLocationAssigns")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("EmployeeLocationAssignUsers")]
    public virtual SecurityUser User { get; set; } = null!;
}
