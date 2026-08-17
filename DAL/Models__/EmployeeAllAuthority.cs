using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Employee_AllAuthority")]
public partial class EmployeeAllAuthority
{
    [Key]
    public long AllAuthoirityId { get; set; }

    public long UserId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateFrom { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateTo { get; set; }

    public bool AllLocation { get; set; }

    public bool AllEmployee { get; set; }

    public long CompanyId { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateofEntry { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("EmployeeAllAuthorities")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("EntryBy")]
    [InverseProperty("EmployeeAllAuthorityEntryByNavigations")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("EmployeeAllAuthorityUsers")]
    public virtual SecurityUser User { get; set; } = null!;
}
