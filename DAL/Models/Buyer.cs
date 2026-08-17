using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Buyer")]
[Index("Name", Name = "Buy1")]
[Index("CompanyId", "GroupId", Name = "Buy2")]
[Index("Active", Name = "Buy3")]
public partial class Buyer
{
    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [Key]
    public long BuyerId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? Code { get; set; }

    public long GroupId { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string Initial { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string? Address { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Phone { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Email { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? ContactPerson { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Designation { get; set; }

    public long? ProfessionId { get; set; }

    [Column("CPPhone")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Cpphone { get; set; }

    [Column("CPEmail")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Cpemail { get; set; }

    [Column("CPNID")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Cpnid { get; set; }

    public long EmployeeId { get; set; }

    public long? DealingDepartmentId { get; set; }

    public long? AreaId { get; set; }

    public double? Lat { get; set; }

    public double? Longitude { get; set; }

    public bool Active { get; set; }

    public bool Combind { get; set; }

    public long? BuyerGradingId { get; set; }

    public long EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long? AsCompanyId { get; set; }

    public long? SupplierId { get; set; }

    public long? AhLandMarkId { get; set; }

    public long? SourceId { get; set; }

    public long? FollowerId { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? ReferenceName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ReferenceNumber { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? OrganizationName { get; set; }

    public long? StatusId { get; set; }

    public long? SalesTeamId { get; set; }

    public byte[]? BuisnessCard { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Attention { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ClientCompanyId { get; set; }

    [StringLength(100)]
    public string? NativeNameBangla { get; set; }

    public long? BuyerTypeId { get; set; }

    [Column("BIN")]
    [StringLength(30)]
    [Unicode(false)]
    public string? Bin { get; set; }

    public long? BuyerSubGroupId { get; set; }

    public long? SupervisorId { get; set; }

   
}
