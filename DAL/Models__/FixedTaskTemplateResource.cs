using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("FixedTaskTemplateResource")]
public partial class FixedTaskTemplateResource
{
    [Key]
    public long FixedTaskTemplateResourceId { get; set; }

    public long FixedTaskTemplateTaskId { get; set; }

    public long UserId { get; set; }

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("FixedTaskTemplateResources")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("FixedTaskTemplateTaskId")]
    [InverseProperty("FixedTaskTemplateResources")]
    public virtual FixedTaskTemplateTask FixedTaskTemplateTask { get; set; } = null!;

    [InverseProperty("TaskManager")]
    public virtual ICollection<FixedTaskTemplateTask> FixedTaskTemplateTasks { get; } = new List<FixedTaskTemplateTask>();

    [ForeignKey("UserId")]
    [InverseProperty("FixedTaskTemplateResources")]
    public virtual SecurityUser User { get; set; } = null!;
}
