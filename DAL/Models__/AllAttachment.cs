using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("AllAttachment")]
public partial class AllAttachment
{
    [Key]
    public long AllAttachmentId { get; set; }

    [StringLength(250)]
    public string Reference { get; set; } = null!;

    [StringLength(70)]
    public string Title { get; set; } = null!;

    [Column(TypeName = "text")]
    public string? Description { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfAttachment { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string FileExtension { get; set; } = null!;

    [StringLength(250)]
    [Unicode(false)]
    public string FilePathInServer { get; set; } = null!;

    public long AttachedBy { get; set; }

    [StringLength(250)]
    public string? Keywords { get; set; }

    [ForeignKey("AttachedBy")]
    [InverseProperty("AllAttachments")]
    public virtual SecurityUser AttachedByNavigation { get; set; } = null!;
}
