using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("FixedTaskTemplateDOCAccess")]
public partial class FixedTaskTemplateDocaccess
{
    [Key]
    [Column("FixedTaskTemplateDOCAccessId")]
    public long FixedTaskTemplateDocaccessId { get; set; }

    public long FixedTaskTemplateTaskId { get; set; }

    public long AssignedUserId { get; set; }

    public long UserId { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("AssignedUserId")]
    [InverseProperty("FixedTaskTemplateDocaccessAssignedUsers")]
    public virtual SecurityUser AssignedUser { get; set; } = null!;

    [ForeignKey("CompanyId")]
    [InverseProperty("FixedTaskTemplateDocaccesses")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("FixedTaskTemplateTaskId")]
    [InverseProperty("FixedTaskTemplateDocaccesses")]
    public virtual FixedTaskTemplateTask FixedTaskTemplateTask { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("FixedTaskTemplateDocaccessUsers")]
    public virtual SecurityUser User { get; set; } = null!;
}
