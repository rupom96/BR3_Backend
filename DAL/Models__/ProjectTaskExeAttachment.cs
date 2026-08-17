using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Project_TaskExe_Attachment")]
public partial class ProjectTaskExeAttachment
{
    [Key]
    public long TaskExeAttachmentId { get; set; }

    public long? ProjectTaskExeId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? AttachmentType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? AttachementDetail { get; set; }

    [Column("AttachmentURL")]
    [Unicode(false)]
    public string? AttachmentUrl { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EntryBy { get; set; }

    public long? ProjectTaskId { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("ProjectTaskExeAttachments")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("ProjectTaskId")]
    [InverseProperty("ProjectTaskExeAttachments")]
    public virtual ProjectTask? ProjectTask { get; set; }

    [ForeignKey("ProjectTaskExeId")]
    [InverseProperty("ProjectTaskExeAttachments")]
    public virtual ProjectTaskExe? ProjectTaskExe { get; set; }
}
