using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SecurityUser")]
[Index("UserName", Name = "SN")]
public partial class SecurityUser
{
    [Key]
    public long SecurityUserId { get; set; }

    public long DepartmentId { get; set; }

    public long LevelId { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? UserName { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string? Name { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string? Password { get; set; } = null!;

    [StringLength(50)]
    [Unicode(false)]
    public string? EmailAddress { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string? Active { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime InitiationDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public double? PasswordResetDays { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? LastPasswordChangeDate { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? FirstLogin { get; set; } = null!;

    public long? SecretQuestionId { get; set; }

    [StringLength(350)]
    [Unicode(false)]
    public string? SecretAnswer { get; set; }

    public long LocationId { get; set; }

    public long CompanyId { get; set; }

    public long? EntryBy { get; set; }

    public long? EmployeeId { get; set; }

    public bool? UserSpecificPermission { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? Initial { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Phone { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Phone2 { get; set; }



	public IList<SecurityUser>? SecurityUserList { get; set; }

}
