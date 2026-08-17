using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SecurityUserDetail")]
public partial class SecurityUserDetail
{
    [Key]
    public long SecurityUserDetailId { get; set; }

    public long SecurityUserId { get; set; }

    [StringLength(250)]
    [Unicode(false)]
    public string OldPassword { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime ChangeDate { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("SecurityUserDetails")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("SecurityUserId")]
    [InverseProperty("SecurityUserDetails")]
    public virtual SecurityUser SecurityUser { get; set; } = null!;
}
