using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("VehicleInformation_Attachment")]
public partial class VehicleInformationAttachment
{
    [Key]
    public long VehicleInformationAttachmentId { get; set; }

    public long? VehicleInformationId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? AttachmentType { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? AttachmentDetail { get; set; }

    [Column("AttachmentURL")]
    [Unicode(false)]
    public string? AttachmentUrl { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    public long EnteredBy { get; set; }

    [ForeignKey("EnteredBy")]
    [InverseProperty("VehicleInformationAttachments")]
    public virtual SecurityUser EnteredByNavigation { get; set; } = null!;

    [ForeignKey("VehicleInformationId")]
    [InverseProperty("VehicleInformationAttachments")]
    public virtual VehicleInformation? VehicleInformation { get; set; }
}
