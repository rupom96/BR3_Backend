using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("DefaultSupportUser")]
public partial class DefaultSupportUser
{
    [Key]
    public long DefaultSupportUserId { get; set; }

    public long UserId { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("DefaultSupportUsers")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("DefaultSupportUsers")]
    public virtual SecurityUser User { get; set; } = null!;
}
