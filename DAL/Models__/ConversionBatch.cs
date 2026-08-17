using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ConversionBatch")]
[Index("ConversionBatchId", "Date", "CompanyId", "LocationId", Name = "NonClusteredIndex-20150531-133847")]
public partial class ConversionBatch
{
    [Key]
    public long ConversionBatchId { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string BatchNo { get; set; } = null!;

    [StringLength(250)]
    [Unicode(false)]
    public string Remarks { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    public long EntryBy { get; set; }

    public long CompanyId { get; set; }

    public long LocationId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime DateOfEntry { get; set; }

    [ForeignKey("CompanyId")]
    [InverseProperty("ConversionBatches")]
    public virtual Company Company { get; set; } = null!;

    [InverseProperty("ConversionBatch")]
    public virtual ICollection<ConversionBatchDetail> ConversionBatchDetails { get; } = new List<ConversionBatchDetail>();

    [InverseProperty("ConversionBatch")]
    public virtual ICollection<Conversion> Conversions { get; } = new List<Conversion>();

    [ForeignKey("EntryBy")]
    [InverseProperty("ConversionBatches")]
    public virtual SecurityUser EntryByNavigation { get; set; } = null!;

    [ForeignKey("LocationId")]
    [InverseProperty("ConversionBatches")]
    public virtual Location Location { get; set; } = null!;
}
