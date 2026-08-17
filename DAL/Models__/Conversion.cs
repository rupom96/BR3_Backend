using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("Conversion")]
[Index("ConversionNo", "Approved", "ApprovedBy", "CompanyId", "LocationId", Name = "NonClusteredIndex-20150524-163933")]
[Index("ConversionId", "ConversionNo", "Approved", "ApprovedBy", "CompanyId", Name = "NonClusteredIndex-20150531-133823")]
[Index("LocationId", Name = "NonClusteredIndex-20150728-122603")]
[Index("ConversionNo", "Approved", Name = "NonClusteredIndex-20150827-113725")]
public partial class Conversion
{
    [Key]
    public long ConversionId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string ConversionNo { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public long PreparedBy { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? Approved { get; set; }

    public long? ApprovedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Approvaltime { get; set; }

    public long ConversionBatchId { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? ConversionType { get; set; }

    public long? CancelledBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CancellationDateTime { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? CancelRemarks { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("ApprovedBy")]
    [InverseProperty("ConversionApprovedByNavigations")]
    public virtual SecurityUser? ApprovedByNavigation { get; set; }

    [ForeignKey("CancelledBy")]
    [InverseProperty("ConversionCancelledByNavigations")]
    public virtual SecurityUser? CancelledByNavigation { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("Conversions")]
    public virtual Company Company { get; set; } = null!;

    [ForeignKey("ConversionBatchId")]
    [InverseProperty("Conversions")]
    public virtual ConversionBatch ConversionBatch { get; set; } = null!;

    [InverseProperty("Conversion")]
    public virtual ICollection<ConversionDetailSerial> ConversionDetailSerials { get; } = new List<ConversionDetailSerial>();

    [InverseProperty("Conversion")]
    public virtual ICollection<ConversionDetail> ConversionDetails { get; } = new List<ConversionDetail>();

    [ForeignKey("LocationId")]
    [InverseProperty("Conversions")]
    public virtual Location Location { get; set; } = null!;

    [ForeignKey("PreparedBy")]
    [InverseProperty("ConversionPreparedByNavigations")]
    public virtual SecurityUser PreparedByNavigation { get; set; } = null!;
}
