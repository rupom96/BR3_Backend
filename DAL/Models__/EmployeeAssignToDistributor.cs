using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("EmployeeAssignToDistributor")]
public partial class EmployeeAssignToDistributor
{
    [Key]
    public long EmployeeAssignToDistributorId { get; set; }

    public long? MasterEmployeeId { get; set; }

    public long? DistributorId { get; set; }

    public long? CompanyId { get; set; }

    public long? EntryBy { get; set; }

    [Column(TypeName = "date")]
    public DateTime? DateOfEntry { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("EmployeeAssignToDistributors")]
    public virtual Company? Company { get; set; }

    [ForeignKey("DistributorId")]
    [InverseProperty("EmployeeAssignToDistributors")]
    public virtual Buyer? Distributor { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("EmployeeAssignToDistributors")]
    public virtual SecurityUser? EntryByNavigation { get; set; }

    [ForeignKey("MasterEmployeeId")]
    [InverseProperty("EmployeeAssignToDistributors")]
    public virtual Employee? MasterEmployee { get; set; }
}
