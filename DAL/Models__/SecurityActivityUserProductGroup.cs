using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SecurityActivity_UserProductGroup")]
public partial class SecurityActivityUserProductGroup
{
    [Key]
    [Column("SeccurityActivity_UserProductGroupId")]
    public long SeccurityActivityUserProductGroupId { get; set; }

    public long? UserId { get; set; }

    public long? ProductGroupId { get; set; }

    public long CompanyId { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("SecurityActivityUserProductGroups")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("ProductGroupId")]
    [InverseProperty("SecurityActivityUserProductGroups")]
    public virtual ProductGroup? ProductGroup { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("SecurityActivityUserProductGroups")]
    public virtual SecurityUser? User { get; set; }
}
