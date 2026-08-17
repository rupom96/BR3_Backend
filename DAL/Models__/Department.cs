using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Department")]
public partial class Department
{
    [Key]
    public long DepartmentId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [StringLength(2)]
    [Unicode(false)]
    public string Code { get; set; } = null!;

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long? EntryBy { get; set; }

    [InverseProperty("PreviousDepartmentNavigation")]
    public virtual ICollection<AssetStatusChange> AssetStatusChangePreviousDepartmentNavigations { get; } = new List<AssetStatusChange>();

    [InverseProperty("RequiredDepartmentNavigation")]
    public virtual ICollection<AssetStatusChange> AssetStatusChangeRequiredDepartmentNavigations { get; } = new List<AssetStatusChange>();

    [InverseProperty("Department")]
    public virtual ICollection<BiznessEventActionRole> BiznessEventActionRoles { get; } = new List<BiznessEventActionRole>();

    [InverseProperty("Department")]
    public virtual ICollection<CampaignDetail> CampaignDetails { get; } = new List<CampaignDetail>();

    [ForeignKey("CompanyId")]
    [InverseProperty("Departments")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("Department")]
    public virtual ICollection<Employee> Employees { get; } = new List<Employee>();

    [ForeignKey("EntryBy")]
    [InverseProperty("Departments")]
    public virtual SecurityUser? EntryByNavigation { get; set; }

    [InverseProperty("Department")]
    public virtual ICollection<FixedAsset> FixedAssets { get; } = new List<FixedAsset>();

    [InverseProperty("RequestedDeptToNavigation")]
    public virtual ICollection<PaymentRequisition> PaymentRequisitions { get; } = new List<PaymentRequisition>();

    [InverseProperty("Department")]
    public virtual ICollection<ProjectRole> ProjectRoles { get; } = new List<ProjectRole>();

    [InverseProperty("Department")]
    public virtual ICollection<SecurityUser> SecurityUsers { get; } = new List<SecurityUser>();
}
