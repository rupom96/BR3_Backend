using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Models;

[Table("ConversionDetailSerial")]
[Index("SerialNo", Name = "Ind")]
[Index("ConversionDetailSerialId", "ConversionDetailId", "ConversionId", "SerialNo", Name = "NonClusteredIndex-20150531-133931")]
[Index("ConversionDetailId", "SerialNo", Name = "NonClusteredIndex-20150531-133942")]
[Index("ConversionId", "ConversionDetailId", Name = "NonClusteredIndex-20150819-152314")]
[Index("ConversionId", Name = "NonClusteredIndex-20150819-152345")]
public partial class ConversionDetailSerial
{
    [Key]
    public long ConversionDetailSerialId { get; set; }

    public long ConversionDetailId { get; set; }

    public long ConversionId { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string SerialNo { get; set; } = null!;

    [StringLength(30)]
    [Unicode(false)]
    public string? AdditionalSerialNo { get; set; }

    [ForeignKey("ConversionId")]
    [InverseProperty("ConversionDetailSerials")]
    public virtual Conversion Conversion { get; set; } = null!;

    [ForeignKey("ConversionDetailId")]
    [InverseProperty("ConversionDetailSerials")]
    public virtual ConversionDetail ConversionDetail { get; set; } = null!;
}
