using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("SalesOrder_Attachment")]
public partial class SalesOrderAttachment
{
    [Key]
    public long SalesOrderAttachmentId { get; set; }

    public Guid SalesOrderId { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? AttachmentHead { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? FilePath { get; set; }

    [StringLength(500)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    public long? EntryBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DateOfEntry { get; set; }

    public long? CompanyId { get; set; }

    public long? Location { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("SalesOrderAttachments")]
    public virtual Company? Company { get; set; }

    [ForeignKey("EntryBy")]
    [InverseProperty("SalesOrderAttachments")]
    public virtual SecurityUser? EntryByNavigation { get; set; }

    [ForeignKey("Location")]
    [InverseProperty("SalesOrderAttachments")]
    public virtual Location? LocationNavigation { get; set; }
}
