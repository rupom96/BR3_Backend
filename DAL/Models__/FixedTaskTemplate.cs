using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("FixedTaskTemplate")]
public partial class FixedTaskTemplate
{
    [Key]
    public long FixedTaskTemplateId { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = null!;

    public long CompanyId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("FixedTaskTemplates")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("FixedTaskTemplate")]
    public virtual ICollection<FixedTaskTemplateTaskPredesessor> FixedTaskTemplateTaskPredesessors { get; } = new List<FixedTaskTemplateTaskPredesessor>();

    [InverseProperty("FixedTaskTemplate")]
    public virtual ICollection<FixedTaskTemplateTask> FixedTaskTemplateTasks { get; } = new List<FixedTaskTemplateTask>();
}
